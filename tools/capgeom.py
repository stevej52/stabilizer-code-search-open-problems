"""Shared helpers for the cap-product search (2026-12-24, laptop).  Standard library only.

Setting: a pure [[n, n-r, 4]] stabilizer code = n "lines" (x, z) in F_2^r (x, z, x^z are the syndromes of the Z, X, Y
error on that qubit... any labelling works), such that
  1. no two lines share a point,
  2. no point of a line is the sum of two points on two other lines,
  3. the wedge products x^z sum to zero (the checks commute),
  4. the points span F_2^r.
A set of lines with 1 and 2 only is called a CAP here.

Product fact used throughout (checked numerically by product_test.py):
  for ANY cap of m lines in F_2^a, the 6m lines (x + a_j<<a, z + b_j<<a), (a_j, b_j) the six hexacode tags,
  form a cap in F_2^(a+4) and their wedge products sum to zero.  So a cap with no commutation condition at all
  gives a code [[6m, 6m-(a+4), 4]].
"""
import json

HEX_TAGS = [(0, 0), (1, 2), (4, 8), (6, 11), (9, 14), (10, 15)]


def cap_ok(lines, r):
    """Conditions 1 and 2, by the blocked-set rule.  lines: list of (x, z)."""
    N = 1 << r
    blocked = bytearray(N)
    blocked[0] = 1
    P = []
    for x, z in lines:
        y = x ^ z
        if x == 0 or z == 0 or y == 0:
            return False
        if blocked[x] or blocked[z] or blocked[y]:
            return False
        for p in (x, z, y):
            for q in P:
                blocked[p ^ q] = 1
        for p in (x, z, y):
            blocked[p] = 1
            P.append(p)
    return True


def wedge(lines, r):
    """Sum of x^z over the lines, as a dict-free integer bitset over pairs i<j (bit index i*r+j)."""
    w = 0
    for x, z in lines:
        for i in range(r):
            xi, zi = x >> i & 1, z >> i & 1
            if not (xi or zi):
                continue
            for j in range(i + 1, r):
                if (xi & (z >> j & 1)) ^ (zi & (x >> j & 1)):
                    w ^= 1 << (i * r + j)
    return w


def rank(vecs):
    piv = {}
    for v in vecs:
        while v:
            h = v.bit_length() - 1
            if h not in piv:
                piv[h] = v
                break
            v ^= piv[h]
    return len(piv)


def span_rank(lines):
    return rank([p for x, z in lines for p in (x, z)])


def rows_from_lines(lines, r):
    """Check strings: row i has, at qubit q, the letter for (x bit i, z bit i)."""
    return ["".join("IXZY"[(x >> i & 1) + 2 * (z >> i & 1)] for x, z in lines) for i in range(r)]


def lines_from_rows(rows):
    r, n = len(rows), len(rows[0])
    out = []
    for q in range(n):
        x = sum(1 << i for i in range(r) if rows[i][q] in "XY")
        z = sum(1 << i for i in range(r) if rows[i][q] in "ZY")
        out.append((x, z))
    return out


def hex_product(lines, a, tags=HEX_TAGS):
    return [(x + (ta << a), z + (tb << a)) for x, z in lines for ta, tb in tags]


def is_code(lines, r):
    """True when the lines are a pure distance-4 code on exactly r independent checks."""
    return cap_ok(lines, r) and wedge(lines, r) == 0 and span_rank(lines) == r


def load_seed28(path):
    return [tuple(p) for p in json.loads(open(path, encoding="utf-8").read())["pairs"]]
