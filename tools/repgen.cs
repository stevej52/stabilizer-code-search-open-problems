// repgen: finds replacements (q, T) for the 28-group product code, aiming at ROOM for the tags, not at depth of a
// tag search.  Complete inside its limits: for a given set q of punctured groups it lists EVERY set T of
// (|q| + gain) new lines that
//   - uses only points a replacement may use (base part not zero; a base point only on a punctured line, tag 0),
//   - is a cap, with every line different from the removed sites,
//   - has the wedge sum of the removed sites,
//   - has no line that the triangle rule forbids (see Triangle below; tri=0 switches this off),
//   - has a room score (the estimate of tag_rank.py) of at least room=<R>.
// Public setting: Farhan's 28-line base (doi:10.5281/zenodo.23295497) and the six hexacode tags; see tagsolve.cs.
//
// Room score = log10(expected number of tag settings)
//   = 4.935 per full group + 3.305 per punctured group - cost of every conflict - cost of every banned tag.
// A new point with base part n meets one conflict for each pair of base points (on two base lines) adding up to n.
// Cost: 1.475 (both lines full), 1.220 (one punctured), 1.146 / 0.962 (both punctured, tag zero / not zero).
//
// Method.  Tags of the new lines use k bits (k=0: zero-tag lines; k=1: tags 0 and 1; ...), so points live in 9+k
// bits.  All lines are sorted by cost.  A depth-first search picks the |T|-2 cheapest lines of T (the cost limit
// cuts it); the two dearest lines come from a table of all pairs of lines, looked up by the wedge sum still missing.
//
// Usage:
//   repgen <base file> <generator file of the base's symmetries> <out file> t=<punctured> s=<gain> [k=0] [room=21]
//          [q=i,j,...] [keep=200] [threads=<n>] [maxpairs=<n>] [maxnodes=<n>] [from=<i>] [count=<n>] [fbits=33] [tri=0]
//          [h=2|3] [maxtable=<entries>] [log=<file to append the progress lines to>] [pool=b6|ab6|ab60|nb1]
//   pool= narrows the lines to the kinds seen in every replacement found so far (see InPool); the list is then
//   complete only for replacements made of those kinds, but far larger gains can be searched.
//   Memory: 8 bytes for each pair of usable lines (about 3 GB at k=0) plus the filter (2^fbits bits; above 33 it
//   needs repgen.exe.config with gcAllowVeryLargeObjects).
//   Without q= it runs one q for each family of t-sets under the base's 1,512 symmetries.
// Out rows (as tagsolve reads them):  <name> <q> <T as a,b;a,b;...>
// Build: csc /nologo /o+ /platform:x64 /out:repgen.exe repgen.cs     (repgen.exe.config allows the big tables)
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

static class Base
{
    public const int NB = 28;
    public static int[][] BP = new int[NB][];
    public static int[] ptLine = new int[512];
    public static int[][] conf = new int[512][];          // pairs of base lines (i, k) whose points add up to n
    public static List<int[]> perms = new List<int[]>();  // the symmetry group as permutations of the 28 lines
    public static readonly double LF = Math.Log10(86016.0), LP = Math.Log10(2016.0);
    public static readonly double C66 = -Math.Log10(15.0 / 448), C56 = -Math.Log10(27.0 / 448);
    public static readonly double C55Z = -Math.Log10(12.0 / 168), C55N = -Math.Log10(55.0 / 504);
    public static readonly double B6 = -Math.Log10(10.0 / 16), B5 = -Math.Log10(10.0 / 15);

    static int Apply(int[] img, int v)
    {
        int o = 0;
        for (int i = 0; v != 0; i++, v >>= 1) if ((v & 1) != 0) o ^= img[i];
        return o;
    }
    public static void Load(string baseFile, string genFile)
    {
        int row = 0;
        foreach (string s in File.ReadAllLines(baseFile))
        {
            string u = s.Trim();
            if (u.Length == 0 || u[0] == '#') continue;
            string[] p = u.Split(',');
            int x = int.Parse(p[0]), z = int.Parse(p[1]);
            BP[row++] = new int[] { x, z, x ^ z };
        }
        if (row != NB) throw new Exception("base file must hold 28 lines");
        for (int i = 0; i < 512; i++) ptLine[i] = -1;
        for (int i = 0; i < NB; i++) for (int j = 0; j < 3; j++) ptLine[BP[i][j]] = i;
        List<int>[] cf = new List<int>[512];
        for (int n = 0; n < 512; n++) cf[n] = new List<int>();
        for (int i = 0; i < NB; i++) for (int k = i + 1; k < NB; k++) for (int j = 0; j < 3; j++) for (int l = 0; l < 3; l++)
                    {
                        int n = BP[i][j] ^ BP[k][l];
                        if (ptLine[n] >= 0) throw new Exception("the base is not a cap");
                        cf[n].Add(i); cf[n].Add(k);
                    }
        for (int n = 0; n < 512; n++) conf[n] = cf[n].ToArray();
        // the group, as permutations of the lines
        List<int[]> gens = new List<int[]>();
        foreach (string s in File.ReadAllLines(genFile))
        {
            string u = s.Trim();
            if (u.Length == 0 || u[0] == '#') continue;
            int[] img = u.Split(',').Select(int.Parse).ToArray();
            int[] pm = new int[NB];
            for (int i = 0; i < NB; i++)
            {
                int li = ptLine[Apply(img, BP[i][0])];
                if (li < 0 || li != ptLine[Apply(img, BP[i][1])]) throw new Exception("a generator does not keep the base");
                pm[i] = li;
            }
            gens.Add(pm);
        }
        HashSet<string> seen = new HashSet<string>();
        Queue<int[]> todo = new Queue<int[]>();
        int[] id = Enumerable.Range(0, NB).ToArray();
        seen.Add(string.Join(",", id)); todo.Enqueue(id); perms.Add(id);
        while (todo.Count > 0)
        {
            int[] a = todo.Dequeue();
            foreach (int[] g in gens)
            {
                int[] b = new int[NB];
                for (int i = 0; i < NB; i++) b[i] = g[a[i]];
                if (seen.Add(string.Join(",", b))) { todo.Enqueue(b); perms.Add(b); }
            }
        }
    }
    // one t-set out of each family of t-sets that the symmetries carry into each other (the smallest as a bit mask)
    public static List<int[]> Reps(int t)
    {
        List<int[]> reps = new List<int[]>();
        int[][] P = perms.ToArray();
        uint mask = (1u << t) - 1, lim = 1u << NB;
        while (mask < lim)
        {
            bool rep = true;
            for (int g = 0; g < P.Length && rep; g++)
            {
                uint im = 0; int[] pm = P[g];
                for (uint x = mask; x != 0; x &= x - 1) im |= 1u << pm[Low(x)];
                if (im < mask) rep = false;
            }
            if (rep) reps.Add(Enumerable.Range(0, NB).Where(i => (mask >> i & 1) != 0).ToArray());
            uint c = mask & (uint)(-(int)mask), rr = mask + c;
            mask = (((rr ^ mask) >> 2) / c) | rr;
        }
        return reps;
    }
    static int Low(uint x) { int n = 0; while ((x & 1) == 0) { x >>= 1; n++; } return n; }
}

class Rec { public double room; public int[] lines; }

class QSolver
{
    public int k, r, NP, t, s, m, keep, maxFbits = 33, dropped, pool = 0, droppedPool; public bool tri = true; public int[] q; public bool[] punct = new bool[Base.NB];
    public double R0, budget, baseRoom;
    bool[] allowed; double[] pcost;
    public int NL, N1; public int[] la, lb, lc; public double[] lcost; public ulong[] lw;
    public ulong target;
    const int BB = 12, NBUCK = 1 << BB;
    public ulong[][] pval;                 // per bucket: sets of h lines (21 bits each, cheapest first), sorted by wedge sum
    public int h = 2, hWanted = 0;         // h = 2: table of pairs; h = 3: table of triples (far fewer lookups, more memory)
    public ulong[] filt; public int fshift; // a bit filter in front of the table: bucket bk owns 2^fshift bits
    public long nPairs, nodes, lookups, filterHits, wedgeHits, capOk, good, maxPairs, maxNodes, prefixes; public bool complete = true; public string note = "";
    public List<Rec> best = new List<Rec>();
    ulong[][] E;

    ulong Wedge(int a, int b)
    {
        ulong w = 0;
        for (int u = 0; a != 0; u++, a >>= 1) if ((a & 1) != 0) w ^= E[u][b];
        return w;
    }
    public static int Bucket(ulong key) { return (int)((key * 0x9E3779B97F4A7C15UL) >> (64 - BB)); }
    public long FiltIdx(int bk, ulong key) { return ((long)bk << fshift) | (long)((key * 0xC2B2AE3D27D4EB4FUL) >> (64 - fshift)); }
    static bool Meets(int a0, int a1, int a2, int b0, int b1, int b2)
    {
        return b0 == a0 || b0 == a1 || b0 == a2 || b1 == a0 || b1 == a1 || b1 == a2 || b2 == a0 || b2 == a1 || b2 == a2;
    }

    // The triangle rule (exact, whatever the tags): if base points p, p', p'' on three base lines have
    // p^p' = n1, p^p'' = n3, p'^p'' = n2 for one new line {n1, n2, n3}, their three tag lists must be pairwise apart.
    // Lists hold 6 tags (5 in a punctured group) out of 16, so this needs at least two of the three groups punctured.
    bool Triangle(int n1, int n2, int n3)
    {
        if (Base.ptLine[n1] >= 0 || Base.ptLine[n2] >= 0 || Base.ptLine[n3] >= 0) return false;
        for (int i = 0; i < Base.NB; i++) for (int j = 0; j < 3; j++)
            {
                int p = Base.BP[i][j], l1 = Base.ptLine[p ^ n1], l3 = Base.ptLine[p ^ n3];
                if (l1 < 0 || l3 < 0) continue;
                if ((punct[i] ? 1 : 0) + (punct[l1] ? 1 : 0) + (punct[l3] ? 1 : 0) <= 1) return true;
            }
        return false;
    }

    // pool=b6: only the two kinds of line that every replacement found for 171 and 172 is mostly made of: a line
    // through two punctured base points, and a line of three off-base points that each have exactly 6 conflicts.
    // pool=ab6: also lines through one punctured base point.  pool=ab60: also lines through the one point with none.
    bool InPool(int n1, int n2, int n3)
    {
        int nb = 0, six = 0, zero = 0;
        foreach (int n in new int[] { n1, n2, n3 })
        {
            if (Base.ptLine[n] >= 0) nb++;
            else if (Base.conf[n].Length == 12) six++;
            else if (Base.conf[n].Length == 0) zero++;
        }
        if (pool == 4) return nb != 1;     // pool=nb1: every line except those through exactly one punctured base point
        if (nb == 2 || six == 3) return true;
        if (pool >= 2 && nb == 1) return true;
        if (pool >= 3 && zero == 1) return true;
        return false;
    }

    public void Run(int threads)
    {
        r = 9 + k; NP = 1 << r; t = q.Length; m = t + s;
        if (m < 4) { note = "needs at least 4 new lines"; complete = false; return; }
        h = hWanted == 0 ? (m >= 6 ? 3 : 2) : hWanted;
        if (m < h + 2) h = 2;
        foreach (int i in q) punct[i] = true;
        baseRoom = Base.LF * (Base.NB - t) + Base.LP * t; budget = baseRoom - R0;
        int[,] pidx = new int[r, r]; int np2 = 0;
        for (int u = 0; u < r; u++) for (int v = u + 1; v < r; v++) { pidx[u, v] = np2; pidx[v, u] = np2; np2++; }
        E = new ulong[r][];
        for (int u = 0; u < r; u++)
        {
            E[u] = new ulong[NP];
            for (int p = 0; p < NP; p++) { ulong w = 0; for (int v = 0; v < r; v++) if (v != u && (p >> v & 1) != 0) w ^= 1UL << pidx[u, v]; E[u][p] = w; }
        }
        target = 0;
        foreach (int i in q) target ^= Wedge(Base.BP[i][0], Base.BP[i][1]);
        allowed = new bool[NP]; pcost = new double[NP];
        for (int n = 1; n < 512; n++)
        {
            int li = Base.ptLine[n];
            if (li >= 0) { if (punct[li]) allowed[n] = true; continue; }
            for (int tau = 0; tau < (1 << k); tau++)
            {
                double c = 0; int[] cf = Base.conf[n];
                for (int e = 0; e < cf.Length; e += 2)
                {
                    bool pa = punct[cf[e]], pb = punct[cf[e + 1]];
                    c += pa && pb ? (tau == 0 ? Base.C55Z : Base.C55N) : (pa || pb ? Base.C56 : Base.C66);
                }
                allowed[n | (tau << 9)] = true; pcost[n | (tau << 9)] = c;
            }
        }
        List<int> A = new List<int>(), B = new List<int>(); List<double> Cc = new List<double>();
        for (int a = 1; a < NP; a++)
        {
            if (!allowed[a]) continue;
            int lia = Base.ptLine[a & 511];
            for (int b = a + 1; b < NP; b++)
            {
                if (!allowed[b]) continue;
                int c = a ^ b;
                if (c < b || !allowed[c]) continue;
                if (lia >= 0 && a < 512 && b < 512 && Base.ptLine[b] == lia) continue;       // a removed site itself
                if (tri && Triangle(a & 511, b & 511, c & 511)) { dropped++; continue; }
                if (pool != 0 && !InPool(a & 511, b & 511, c & 511)) { droppedPool++; continue; }
                A.Add(a); B.Add(b); Cc.Add(pcost[a] + pcost[b] + pcost[c]);
            }
        }
        NL = A.Count;
        int[] ord = Enumerable.Range(0, NL).ToArray(); double[] keyc = Cc.ToArray();
        Array.Sort(keyc, ord);
        la = new int[NL]; lb = new int[NL]; lc = new int[NL]; lcost = keyc; lw = new ulong[NL];
        for (int i = 0; i < NL; i++) { la[i] = A[ord[i]]; lb[i] = B[ord[i]]; lc[i] = la[i] ^ lb[i]; lw[i] = Wedge(la[i], lb[i]); }
        if (NL < m) { note = "too few lines"; return; }
        double[] minSum = new double[m + 1];
        for (int j = 1; j <= m; j++) minSum[j] = minSum[j - 1] + lcost[j - 1];
        if (minSum[m] > budget) { note = "even the cheapest lines cost too much"; return; }
        double lim1 = budget - minSum[m - 1] + 1e-9;
        N1 = 0; while (N1 < NL && lcost[N1] <= lim1) N1++;
        if (N1 >= (1 << 21)) { complete = false; note = "too many lines"; return; }
        ParallelOptions po = new ParallelOptions { MaxDegreeOfParallelism = threads };
        // ---- table of all sets of h lines (the h dearest lines of T), by wedge sum
        long[] counts = null;
        for (; ; )
        {
            counts = new long[NBUCK];
            long[] cc = counts; int hh = h; double tabLim = budget - minSum[m - hh] + 1e-9;
            Parallel.For(0, N1, po, () => new Tab(this), (a, st, tb) => { tb.Scan(a, hh, tabLim, null, null); return tb; },
                tb => { lock (cc) { for (int i = 0; i < NBUCK; i++) cc[i] += tb.loc[i]; } });
            nPairs = counts.Sum();
            if (nPairs <= maxPairs) break;
            if (h == 3) { h = 2; continue; }
            complete = false; note = "table too big (" + nPairs + ")"; return;
        }
        pval = new ulong[NBUCK][]; int[] pos = new int[NBUCK];
        for (int i = 0; i < NBUCK; i++) pval[i] = new ulong[counts[i]];
        {
            int hh = h; double tabLim = budget - minSum[m - hh] + 1e-9;
            Parallel.For(0, N1, po, () => new Tab(this), (a, st, tb) => { tb.Scan(a, hh, tabLim, pval, pos); return tb; }, tb => { });
        }
        int fbits = 20; while (fbits < maxFbits && (1L << fbits) < 12 * nPairs) fbits++;
        fshift = fbits - BB;
        filt = new ulong[1L << (fbits - 6)];
        Parallel.For(0, NBUCK, po, bk =>
        {
            ulong[] pv = pval[bk]; ulong[] ks = new ulong[pv.Length];
            for (int e = 0; e < pv.Length; e++) ks[e] = KeyOf(pv[e]);
            Array.Sort(ks, pv);
            for (int e = 0; e < ks.Length; e++) { long f = FiltIdx(bk, ks[e]); filt[f >> 6] |= 1UL << (int)(f & 63); }
        });
        // ---- the search: the m-h cheapest lines of T by depth-first search, split over the threads by their first lines
        int dl = m - h - 1;                       // lines put in before the leaf line
        int P = Math.Min(2, dl);
        List<long> pre = new List<long>();
        {
            Work w0 = new Work(this);
            for (int i0 = 0; i0 < N1 && m * lcost[i0] <= budget + 1e-9; i0++)
            {
                if (P == 1) { pre.Add(((long)i0 << 32) | 0xFFFFFFFFL); continue; }
                w0.Add(i0);
                for (int i1 = i0 + 1; i1 < N1 && lcost[i0] + (m - 1) * lcost[i1] <= budget + 1e-9; i1++)
                    if (w0.CanAdd(i1)) pre.Add(((long)i0 << 32) | (uint)i1);
                w0.Remove(i0);
            }
        }
        prefixes = pre.Count;
        object lk = new object(); long doneNodes = 0; bool stop = false;
        Parallel.ForEach(Partitioner.Create(pre.ToArray(), true), po, () => new Work(this), (pf, st, w) =>
        {
            if (stop) return w;
            int i0 = (int)(pf >> 32), i1 = (int)(pf & 0xFFFFFFFFL);
            long before = w.nodes + w.lookups;
            w.Add(i0);
            if (P == 1) w.Rec(1, i0 + 1, lcost[i0], lw[i0]);
            else { w.Add(i1); w.Rec(2, i1 + 1, lcost[i0] + lcost[i1], lw[i0] ^ lw[i1]); w.Remove(i1); }
            w.Remove(i0);
            if (Interlocked.Add(ref doneNodes, w.nodes + w.lookups - before) > maxNodes) stop = true;
            return w;
        }, w =>
        {
            lock (lk)
            {
                nodes += w.nodes; lookups += w.lookups; filterHits += w.filterHits; wedgeHits += w.wedgeHits; capOk += w.capOk; good += w.good;
                best.AddRange(w.best);
                if (best.Count > 4 * keep) best = best.OrderByDescending(x => x.room).Take(keep).ToList();
            }
        });
        best = best.OrderByDescending(x => x.room).Take(keep).ToList();
        if (stop) { complete = false; note = "node limit reached"; }
        pval = null; filt = null; E = null;
    }
    public ulong KeyOf(ulong v)
    {
        ulong key = lw[(int)(v & 0x1FFFFF)] ^ lw[(int)(v >> 21 & 0x1FFFFF)];
        return h == 3 ? key ^ lw[(int)(v >> 42)] : key;
    }
    public string Row(Rec rc, int rank)
    {
        return "gen-k" + k + "-t" + t + "-q" + string.Join(".", q) + "#" + rank + ":room" + rc.room.ToString("F1") + ":gain" + s + " " + string.Join(",", q) + " "
            + string.Join(";", rc.lines.Select(i => la[i] + "," + lb[i]));
    }
}

class Tab                                    // one thread's view while the table is counted and filled
{
    QSolver S; public long[] loc = new long[4096]; int[] mark; int stamp;
    public Tab(QSolver s) { S = s; mark = new int[s.NP]; }
    // all sets {a < b (< c)} of lines that share no point and, for three, are a cap among themselves
    public void Scan(int a, int h, double lim, ulong[][] pval, int[] pos)
    {
        int[] la = S.la, lb = S.lb, lc = S.lc; double[] lcost = S.lcost; ulong[] lw = S.lw; int N1 = S.N1;
        int a0 = la[a], a1 = lb[a], a2 = lc[a]; double ca = lcost[a]; ulong wa = lw[a];
        for (int b = a + 1; b < N1; b++)
        {
            double cab = ca + lcost[b];
            if (cab + (h == 3 ? lcost[b] : 0) > lim) break;
            int b0 = la[b], b1 = lb[b], b2 = lc[b];
            if (b0 == a0 || b0 == a1 || b0 == a2 || b1 == a0 || b1 == a1 || b1 == a2 || b2 == a0 || b2 == a1 || b2 == a2) continue;
            ulong wab = wa ^ lw[b];
            if (h == 2)
            {
                int bk = QSolver.Bucket(wab);
                if (pval == null) loc[bk]++; else pval[bk][Interlocked.Increment(ref pos[bk]) - 1] = ((ulong)b << 21) | (uint)a;
                continue;
            }
            stamp++;
            mark[a0] = stamp; mark[a1] = stamp; mark[a2] = stamp; mark[b0] = stamp; mark[b1] = stamp; mark[b2] = stamp;
            mark[a0 ^ b0] = stamp; mark[a0 ^ b1] = stamp; mark[a0 ^ b2] = stamp; mark[a1 ^ b0] = stamp; mark[a1 ^ b1] = stamp; mark[a1 ^ b2] = stamp;
            mark[a2 ^ b0] = stamp; mark[a2 ^ b1] = stamp; mark[a2 ^ b2] = stamp;
            for (int c = b + 1; c < N1; c++)
            {
                if (cab + lcost[c] > lim) break;
                if (mark[la[c]] == stamp || mark[lb[c]] == stamp || mark[lc[c]] == stamp) continue;
                int bk = QSolver.Bucket(wab ^ lw[c]);
                if (pval == null) loc[bk]++; else pval[bk][Interlocked.Increment(ref pos[bk]) - 1] = ((ulong)c << 42) | ((ulong)b << 21) | (uint)a;
            }
        }
    }
}

class Work
{
    QSolver S; byte[] occ; int[] cnt; int[] pts; int np; int[] chosen; int[] stamp; int curStamp;
    public long nodes, lookups, filterHits, wedgeHits, capOk, good; public List<Rec> best = new List<Rec>();
    public Work(QSolver s) { S = s; occ = new byte[s.NP]; cnt = new int[s.NP]; pts = new int[3 * s.m]; chosen = new int[s.m]; stamp = new int[s.NP]; }
    public bool CanAdd(int i)
    {
        int a = S.la[i], b = S.lb[i], c = S.lc[i];
        return occ[a] == 0 && occ[b] == 0 && occ[c] == 0 && cnt[a] == 0 && cnt[b] == 0 && cnt[c] == 0;
    }
    public void Add(int i)
    {
        int a = S.la[i], b = S.lb[i], c = S.lc[i];
        for (int e = 0; e < np; e++) { int x = pts[e]; cnt[a ^ x]++; cnt[b ^ x]++; cnt[c ^ x]++; }
        occ[a] = 1; occ[b] = 1; occ[c] = 1; chosen[np / 3] = i; pts[np++] = a; pts[np++] = b; pts[np++] = c;
    }
    public void Remove(int i)
    {
        int a = S.la[i], b = S.lb[i], c = S.lc[i];
        np -= 3; occ[a] = 0; occ[b] = 0; occ[c] = 0;
        for (int e = 0; e < np; e++) { int x = pts[e]; cnt[a ^ x]--; cnt[b ^ x]--; cnt[c ^ x]--; }
    }
    public void Rec(int depth, int start, double cost, ulong w)        // depth lines are in; lines m-3 .. m-1 are still to come
    {
        if (depth == S.m - S.h - 1) { Leaf(start, cost, w); return; }
        nodes++;
        int left = S.m - depth; double[] lcost = S.lcost;
        for (int i = start; i < S.N1; i++)
        {
            if (cost + left * lcost[i] > S.budget + 1e-9) break;
            if (!CanAdd(i)) continue;
            Add(i);
            Rec(depth + 1, i + 1, cost + lcost[i], w ^ S.lw[i]);
            Remove(i);
        }
    }
    public void Leaf(int start, double cost, ulong w)                  // the last line before the table's h dearest lines
    {
        nodes++;
        double[] lcost = S.lcost; ulong[] lw = S.lw, filt = S.filt; ulong tw = S.target ^ w; double budget = S.budget + 1e-9;
        int h = S.h, hp1 = h + 1;
        for (int i = start; i < S.N1; i++)
        {
            double ci = lcost[i];
            if (cost + hp1 * ci > budget) break;
            if (!CanAdd(i)) continue;
            lookups++;
            ulong key = tw ^ lw[i]; int bk = QSolver.Bucket(key);
            long f = S.FiltIdx(bk, key);
            if ((filt[f >> 6] >> (int)(f & 63) & 1UL) == 0) continue;
            filterHits++;
            ulong[] pv = S.pval[bk];
            int lo = 0, hi = pv.Length;
            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                if (S.KeyOf(pv[mid]) < key) lo = mid + 1; else hi = mid;
            }
            bool added = false; double c1 = cost + ci;
            for (int e = lo; e < pv.Length; e++)
            {
                ulong v = pv[e];
                if (S.KeyOf(v) != key) break;
                int a = (int)(v & 0x1FFFFF), b = (int)(v >> 21 & 0x1FFFFF), c = h == 3 ? (int)(v >> 42) : -1;
                if (a <= i) continue;
                double c2 = c1 + lcost[a] + lcost[b] + (c >= 0 ? lcost[c] : 0);
                if (c2 > budget) continue;
                wedgeHits++;
                if (!added) { Add(i); added = true; }
                if (!CanAdd(a)) continue;
                Add(a);
                if (CanAdd(b))
                {
                    Add(b);
                    if (c < 0 || CanAdd(c))
                    {
                        if (c >= 0) Add(c);
                        capOk++;
                        double room = S.baseRoom - c2 - Bans();
                        if (room >= S.R0 - 1e-9)
                        {
                            good++;
                            best.Add(new Rec { room = room, lines = (int[])chosen.Clone() });
                            if (best.Count > 4 * S.keep) best = best.OrderByDescending(x => x.room).Take(S.keep).ToList();
                        }
                        if (c >= 0) Remove(c);
                    }
                    Remove(b);
                }
                Remove(a);
            }
            if (added) Remove(i);
        }
    }
    double Bans()
    {
        curStamp++; double c = 0;
        for (int u = 0; u < np; u++) for (int v = u + 1; v < np; v++)
            {
                if (u / 3 == v / 3) continue;
                int sum = pts[u] ^ pts[v], n = sum & 511;
                if (n == 0) continue;
                int li = Base.ptLine[n];
                if (li < 0 || stamp[sum] == curStamp) continue;
                stamp[sum] = curStamp;
                if (S.punct[li]) { if ((sum >> 9) != 0) c += Base.B5; } else c += Base.B6;
            }
        return c;
    }
}

static class Program
{
    static void Say(string logFile, string text)
    {
        Console.WriteLine(text);
        if (logFile != null) File.AppendAllText(logFile, text + "\n");
    }
    static int Main(string[] args)
    {
        if (args.Length < 5) { Console.WriteLine("usage: see the head of repgen.cs"); return 1; }
        Base.Load(args[0], args[1]);
        string outFile = args[2];
        int t = 0, s = 0, k = 0, keep = 200, threads = Math.Max(1, Environment.ProcessorCount - 2), from = 0, count = -1;
        double room = 21; long maxPairs = 400000000L, maxNodes = long.MaxValue; int[] qOne = null; int fbits = 33, hw = 0, pool = 0; bool tri = true; string logFile = null;
        for (int i = 3; i < args.Length; i++)
        {
            string[] kv = args[i].Split('=');
            if (kv[0] == "t") t = int.Parse(kv[1]);
            else if (kv[0] == "s") s = int.Parse(kv[1]);
            else if (kv[0] == "k") k = int.Parse(kv[1]);
            else if (kv[0] == "room") room = double.Parse(kv[1]);
            else if (kv[0] == "keep") keep = int.Parse(kv[1]);
            else if (kv[0] == "threads") threads = int.Parse(kv[1]);
            else if (kv[0] == "maxpairs") maxPairs = long.Parse(kv[1]);
            else if (kv[0] == "maxnodes") maxNodes = long.Parse(kv[1]);
            else if (kv[0] == "from") from = int.Parse(kv[1]);
            else if (kv[0] == "count") count = int.Parse(kv[1]);
            else if (kv[0] == "fbits") fbits = int.Parse(kv[1]);
            else if (kv[0] == "tri") tri = kv[1] != "0";
            else if (kv[0] == "h") hw = int.Parse(kv[1]);
            else if (kv[0] == "pool") pool = kv[1] == "b6" ? 1 : kv[1] == "ab6" ? 2 : kv[1] == "ab60" ? 3 : kv[1] == "nb1" ? 4 : 0;
            else if (kv[0] == "maxtable") maxPairs = long.Parse(kv[1]);
            else if (kv[0] == "log") logFile = kv[1];
            else if (kv[0] == "q") qOne = kv[1].Split(',').Select(int.Parse).ToArray();
        }
        Say(logFile, "symmetries of the base: " + Base.perms.Count + "   [" + string.Join(" ", args.Skip(2)) + "]");
        List<int[]> qs;
        if (qOne != null) { qs = new List<int[]> { qOne }; t = qOne.Length; }
        else { qs = Base.Reps(t); Say(logFile, "families of " + t + "-sets of groups: " + qs.Count); }
        if (count < 0 || from + count > qs.Count) count = qs.Count - from;
        File.WriteAllText(outFile, "");
        long totalGood = 0; int incomplete = 0; double bestRoom = -999; DateTime t0 = DateTime.Now;
        for (int qi = from; qi < from + count; qi++)
        {
            DateTime t1 = DateTime.Now;
            QSolver S = new QSolver { q = qs[qi], k = k, s = s, R0 = room, keep = keep, maxPairs = maxPairs, maxNodes = maxNodes, maxFbits = fbits, tri = tri, hWanted = hw, pool = pool };
            S.Run(threads);
            List<string> rows = new List<string>();
            for (int i = 0; i < S.best.Count; i++) rows.Add(S.Row(S.best[i], i));
            File.AppendAllLines(outFile, rows);
            totalGood += S.good; if (!S.complete) incomplete++;
            string rowNote = ""; S.la = null; S.lb = null; S.lc = null; S.lw = null; S.lcost = null;
            if (S.best.Count > 0 && S.best[0].room > bestRoom) bestRoom = S.best[0].room;
            Say(logFile, "q " + (qi + 1) + "/" + qs.Count + " [" + string.Join(",", S.q) + "]: lines " + S.NL + " (dropped by the triangle rule " + S.dropped + (S.pool != 0 ? ", by the pool choice " + S.droppedPool : "") + "), usable " + S.N1 + ", table of " + (S.h == 3 ? "triples " : "pairs ") + S.nPairs + ", starts " + S.prefixes + ", search nodes " + S.nodes
                + ", lookups " + S.lookups + ", past the filter " + S.filterHits + ", wedge matches " + S.wedgeHits + ", caps " + S.capOk + ", room>=" + room + ": " + S.good
                + (S.best.Count > 0 ? ", best room " + S.best[0].room.ToString("F1") : "") + (S.complete ? ", complete" : ", NOT complete") + (S.note.Length > 0 ? " (" + S.note + ")" : "")
                + "  [" + (int)(DateTime.Now - t1).TotalSeconds + " s]");
            S = null; GC.Collect();
        }
        Say(logFile, "RESULT t=" + t + " s=" + s + " k=" + k + " room>=" + room + ": sets q run " + count + ", not complete " + incomplete + ", replacements found " + totalGood
            + (bestRoom > -999 ? ", best room " + bestRoom.ToString("F1") : "") + "  [" + (int)(DateTime.Now - t0).TotalSeconds + " s]");
        return 0;
    }
}
