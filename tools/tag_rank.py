"""Rank candidate replacements by how much room the tags have, without any search.

Fact used (checked by this program each run): a tag list at a point of a full group is one of 448 six-sets of the 16
tags; they fall into 28 classes of 16 shifted copies, and two lists can be apart only if their classes are one of 15
"partner" classes of each other, and then for exactly ONE relative shift.  So a given list has exactly 15 partners
among the 448: every conflict between two full groups is a rigid equation that a random pair of lists passes with
chance 15/448.  A full group has 86,016 frames, a punctured one 2,016.

Estimate:  log10(expected number of tag settings) =
     4.935 * (full groups) + 3.305 * (punctured groups) + sum over conflicts of log10(chance the two lists are apart)
     + sum over banned tags of log10(chance the list avoids it)
It treats the conflicts as independent, so it is a guide for ranking, not a proof; the exact solver (tagsolve) gives
the proof either way.  Measured on 2026-12-25 against tagsolve's verdicts: the known 169 and 170 score +54.9 and
+27.9; of 240 zero-tag replacements for 170, tags exist for 61, all scoring +21 or more (and 170 others scoring up
to +38 are still impossible); nothing scoring below +21 has tags.  The score also counts every answer once per tag
symmetry of the replacement (20,160 for zero-tag ones: take off 4.3; 1,344: 3.1; 96: 2.0).

Use:  python -B -I tag_rank.py <base file> <instances file> <out file> [verdicts=<tagsolve out file>]
Out rows, most room first:  <estimate> <name> full=<n> punct=<n> c66=<n> c56=<n> c55=<n> bans=<n>
"""
import itertools, math, sys, collections

HA = [0, 1, 4, 6, 9, 10]
HB = [0, 2, 8, 11, 14, 15]
HC = [a ^ b for a, b in zip(HA, HB)]


def gl4():
    for c in itertools.product(range(1, 16), repeat=4):
        im = [0] * 16
        ok = True
        for v in range(1, 16):
            r = 0
            for b in range(4):
                if v >> b & 1:
                    r ^= c[b]
            if r == 0:
                ok = False
                break
            im[v] = r
        if ok:
            yield im


def mask(s):
    m = 0
    for t in s:
        m |= 1 << t
    return m


def shift(m, s):
    r = 0
    for t in range(16):
        if m >> t & 1:
            r |= 1 << (t ^ s)
    return r


def tables():
    six0, five = set(), set()
    for im in gl4():
        for S in (HA, HB, HC):
            six0.add(mask(im[t] for t in S))
            five.add(mask(im[t] for t in S if t))
    six = set(shift(m, s) for m in six0 for s in range(16))
    assert len(six) == 448 and len(five) == 168, (len(six), len(five))
    six, five = sorted(six), sorted(five)
    part = collections.Counter(sum(1 for b in six if a & b == 0) for a in six)
    assert dict(part) == {15: 448}, part                      # every six-list has exactly 15 partners
    p66 = 15 / 448
    # five-list (shifted by tau) against a six-list, and five against five
    p56 = sum(1 for a in five for b in six if a & b == 0) / (len(five) * len(six))
    p55 = []
    for tau in range(16):
        n = sum(1 for a in five for b in five if shift(a, tau) & b == 0)
        p55.append(n / (len(five) ** 2))
    return p66, p56, p55


def main():
    base_file, inst_file, out_file = sys.argv[1:4]
    opt = dict(a.split("=", 1) for a in sys.argv[4:])
    B = []
    for row in open(base_file):
        if row.strip() and not row.startswith("#"):
            x, z = map(int, row.strip().split(","))
            B.append((x, z, x ^ z))
    point = {}
    for i, pts in enumerate(B):
        for j, p in enumerate(pts):
            point[p] = i
    conf = collections.defaultdict(list)
    for i in range(28):
        for k in range(i + 1, 28):
            for a in B[i]:
                for b in B[k]:
                    conf[a ^ b].append((i, k))
    p66, p56, p55 = tables()
    print("chance two lists are apart: six-six %.5f (15 of 448), five-six %.5f, five-five by shift: %s"
          % (p66, p56, " ".join("%.4f" % v for v in p55)))
    L66, L56 = math.log10(p66), math.log10(p56)
    L55 = [math.log10(v) if v > 0 else -99.0 for v in p55]
    LF, LP = math.log10(86016), math.log10(2016)
    LB6, LB5 = math.log10(10 / 16), math.log10(10 / 15)
    out = []
    for row in open(inst_file):
        if not row.strip() or row.startswith("#"):
            continue
        p = row.split()
        q = set() if p[1] == "-" else set(map(int, p[1].split(",")))
        T = [tuple(map(int, pr.split(","))) for pr in p[2].split(";")]
        pts = [(v, li) for li, (a, b) in enumerate(T) for v in (a, b, a ^ b)]
        c66 = c56 = c55 = 0
        est = LF * (28 - len(q)) + LP * len(q)
        dead = False
        for v, li in pts:
            n, tau = v & 511, v >> 9
            if n == 0 or (n in point and (point[n] not in q or tau)):
                dead = True
                break
            if n in point:
                continue
            for i, k in conf.get(n, ()):
                pi, pk = i in q, k in q
                if pi and pk:
                    c55 += 1
                    est += L55[tau]
                elif pi or pk:
                    c56 += 1
                    est += L56
                else:
                    c66 += 1
                    est += L66
        bans = set()
        for u in range(len(pts)):
            for w in range(u + 1, len(pts)):
                if pts[u][1] == pts[w][1]:
                    continue
                s = pts[u][0] ^ pts[w][0]
                if s & 511 in point:
                    bans.add((s & 511, s >> 9))
        for n, t in bans:
            g = point[n]
            if g in q:
                est += LB5 if t else 0.0
            else:
                est += LB6
        if dead:
            est = -999.0
        out.append((est, p[0], 28 - len(q), len(q), c66, c56, c55, len(bans)))
    out.sort(key=lambda r: -r[0])
    with open(out_file, "w") as f:
        for r in out:
            f.write("%.2f %s full=%d punct=%d c66=%d c56=%d c55=%d bans=%d\n" % r)
    print("replacements: %d" % len(out))
    hist = collections.Counter(int(math.floor(r[0] / 5.0)) * 5 for r in out)
    print("estimate (log10 of expected tag settings), in bands of 5:")
    for k in sorted(hist, reverse=True):
        print("   %5d to %5d : %d" % (k, k + 5, hist[k]))
    print("ten with the most room:")
    for r in out[:10]:
        print("   %.2f %s full=%d punct=%d c66=%d c56=%d c55=%d bans=%d" % r)
    if "verdicts" in opt:
        est_of = {r[1]: r[0] for r in out}
        by = collections.defaultdict(list)
        for row in open(opt["verdicts"]):
            p = row.split()
            if len(p) >= 2 and p[0] in est_of:
                by[p[1]].append(est_of[p[0]])
        print("solver verdicts against the estimate:")
        for v, xs in sorted(by.items()):
            xs.sort()
            print("   %-20s n=%-6d estimate: least %.1f, middle %.1f, most %.1f" % (v, len(xs), xs[0], xs[len(xs) // 2], xs[-1]))


if __name__ == "__main__":
    main()
