r"""Plain, self-contained check of a stabilizer code given as check strings (I, X, Y, Z), one per line.
Shares no code with the other checkers.  It tests, by listing every case:
  - the checks commute with each other and are independent;
  - EVERY error on 1, 2 or 3 qubits is seen by at least one check (so the distance is at least 4);
  - some error on 4 qubits is seen by no check (so, as no product of the checks is that light, the distance is 4).
Usage: python -B -I brute_check.py <file of check strings>"""
import sys, itertools, time
t0 = time.time()
rows = [l.strip().lstrip("+-") for l in open(sys.argv[1]) if l.strip()]
n = len(rows[0]); r = len(rows)
assert all(len(x) == n and set(x) <= set("IXYZ") for x in rows)
def anti(a, b):                      # two single-qubit letters anticommute
    return a != "I" and b != "I" and a != b
bad = [(i, j) for i in range(r) for j in range(i + 1, r) if sum(anti(a, b) for a, b in zip(rows[i], rows[j])) % 2]
# independence over the two-bit form
vec = []
for x in rows:
    v = 0
    for q, c in enumerate(x):
        if c in "XY": v |= 1 << (2 * q)
        if c in "ZY": v |= 1 << (2 * q + 1)
    vec.append(v)
piv = {}
for v in vec:
    while v:
        h = v.bit_length() - 1
        if h not in piv: piv[h] = v; break
        v ^= piv[h]
rank = len(piv)
# reading (syndrome) of each single-qubit error
syn = []
for q in range(n):
    s = []
    for e in "XYZ":
        v = 0
        for i in range(r):
            if anti(e, rows[i][q]): v |= 1 << i
        s.append(v)
    syn.append(tuple(s))
c1 = sum(1 for q in range(n) for v in syn[q] if v == 0)
t1 = 3 * n
c2 = t2 = 0
for a in range(n):
    for b in range(a + 1, n):
        for u in syn[a]:
            for v in syn[b]:
                t2 += 1
                if u == v: c2 += 1
c3 = t3 = 0
for a in range(n):
    sa = syn[a]
    for b in range(a + 1, n):
        pair = [u ^ v for u in sa for v in syn[b]]
        for c in range(b + 1, n):
            sc = syn[c]
            t3 += 27
            for w in pair:
                if w == sc[0] or w == sc[1] or w == sc[2]: c3 += 1
# one unseen error on 4 qubits: two pairs of single errors with the same combined reading, on 4 different qubits
seen, four = {}, None
for a in range(n):
    for b in range(a + 1, n):
        for i, u in enumerate(syn[a]):
            for j, v in enumerate(syn[b]):
                w = u ^ v
                if w in seen:
                    p = seen[w]
                    if four is None and len({a, b, p[0], p[2]}) == 4: four = (p, (a, "XYZ"[i], b, "XYZ"[j]))
                else: seen[w] = (a, "XYZ"[i], b, "XYZ"[j])
    if four: break
print("%s: %d qubits, %d checks, independent %d, pairs of checks that do not commute: %d" % (sys.argv[1], n, r, rank, len(bad)))
print("  errors on 1 qubit:  %10d listed, unseen %d" % (t1, c1))
print("  errors on 2 qubits: %10d listed, unseen %d" % (t2, c2))
print("  errors on 3 qubits: %10d listed, unseen %d" % (t3, c3))
print("  total listed %d; an unseen error on 4 qubits: %s" % (t1 + t2 + t3, four))
ok = not bad and rank == r and c1 == c2 == c3 == 0 and four is not None
print("  VERDICT: [[%d,%d,4]] %s   (%.0f s)" % (n, n - rank, "HOLDS" if ok else "DOES NOT HOLD", time.time() - t0))
