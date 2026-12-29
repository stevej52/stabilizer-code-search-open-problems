// tagsolve: EXACT yes/no for "can the 28 groups be given tags so that this replacement gives a code?"
//
// Setting (public: Farhan's 28-line base, doi:10.5281/zenodo.23295497, and the six hexacode tags).
//   Base: 28 lines (x_i, z_i) in 9 bits.  A group is the base line i copied with 4-bit tags: sites
//   (x_i + a<<9, z_i + b<<9) for (a,b) in a "frame".  Frames allowed:
//     full group       : (M a_j + u, M b_j + v), j = 0..5, M an invertible 4x4 bit matrix, u, v any 4-bit shifts
//     punctured group  : (M a_j, M b_j), j = 1..5   (the zero-tag site is taken out; it is replaced by lines of T)
//   with (a_j, b_j) the tags (0,0) (1,2) (4,8) (6,11) (9,14) (10,15).
//   A replacement is (q, T): q = the punctured groups, T = new 13-bit lines.  Its wedge sum must equal that of the
//   removed sites; then the whole set is a code exactly when it is a cap (rules 1 and 2 of capgeom.py).
// What the frames must satisfy, in terms of the three tag lists of a group (tags at x, at z, at x^z):
//   U1  a new point (base point j of line i, tag t): only allowed when i is punctured and t = 0;
//       a new point with base part 0 is never allowed            (a group fills its own 6 bits: see selftest)
//   U2  two new points on different new lines adding up to (base point j of line i, tag t): t not in list j of i
//   B   a new point (n, t) with n = point j of line i + point l of line k, i != k:
//       (list j of group i, shifted by t) and (list l of group k) have no tag in common
// Nothing else can go wrong (three old points on three base lines never add up to zero: the base is a cap).
// So this is a constraint problem with 28 unknowns.  It is solved completely:
//   1. tag symmetry: invertible tag maps that fix every tag that matters carry answers to answers, so one punctured
//      group is pinned to one frame per family (one case per family), and one more point to one list per family;
//   2. propagation (arc consistency on the tag lists, with the frame tying a group's three lists together);
//   3. optional probing (probe=<rounds>): each remaining list tried on its own;
//   4. depth-first search with propagation, one connected component at a time, restarts with a growing allowance.
// "INFEASIBLE" is a proof (every case searched to the end), not a failed attempt; "UNDECIDED" = step limit reached.
// Every FEASIBLE answer is rebuilt as lines and re-checked by the plain rules (cap, wedge sum zero, rank 13).
// Checks of the program itself: selftest, modeltest, searchtest (against plain enumeration), sym=0 (same verdicts
// without the symmetry step), and tag_sat.py / tag_sat2.py (the same question put to a standard SAT solver).
//
// Usage:
//   tagsolve selftest <base file>
//   tagsolve known <base file> <rows with known tags>     replays a known answer and solves it again from scratch
//   tagsolve modeltest <base file> <trials> <seed>        model against brute-force cap test on random cases
//   tagsolve searchtest <base file> <trials> <seed> [<instances file>]   solver against plain enumeration on small domains
//   tagsolve solve <base file> <instances file> <out file> [maxnodes=<n>] [threads=<t>] [from=<i>] [count=<n>] [sym=0] [probe=<rounds>]
//       maxnodes is the step limit for one replacement (all its symmetry cases together); up to 5,000 rows are also
//       appended to <out file>.partial as each one finishes.
// Base file: 28 rows "x,z".  Instances file: one per row:  <name> <q, comma list or -> <T as a,b;a,b;...>
// Build: csc /nologo /o+ /platform:x64 /nowarn:0675 /out:tagsolve.exe tagsolve.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

static class Tab
{
    public const int NB = 28;
    public static int[][] BP = new int[NB][];
    public static int[] ptLine = new int[512], ptIdx = new int[512];
    public static int[][] conf = new int[512][];                 // quadruples i,j,k,l flattened
    public static readonly int[] HA = { 0, 1, 4, 6, 9, 10 }, HB = { 0, 2, 8, 11, 14, 15 };
    public static int[] nStates = new int[2];                    // 0 full, 1 punctured
    public static Dictionary<int, int> listId;                   // tag mask -> list id
    public static List<int[]> GL;                                // the 20,160 invertible tag maps, as images of the 16 tags
    public static ushort[][] stList = new ushort[2][];           // [type][state*3+j] = list id
    public static byte[][] stTags = new byte[2][];               // [type][state*12 + 2*site (+1)]
    public static int[] nSites = { 6, 5 };
    public static int nLists, W;
    public static ushort[] listMask;
    public static int[][][][] inv = new int[2][][][];            // [type][j][list] = states
    public static int[][][][] invOther = new int[2][][][];       // [type][j][list] = for each such state: list at j+1 | list at j+2 << 10
    public static ulong[][][] compat = new ulong[16][][];        // [tau][list] = lists that avoid it
    public static ulong[][] tagLists = new ulong[16][];          // [tag] = lists that contain the tag
    public static int[][][] cnt0 = new int[2][][];               // [type][j][list]
    public static ulong[][][] pres0 = new ulong[2][][];
    public static int[][] presCount0 = new int[2][];

    public static int Shift(int mask, int tau)
    {
        int r = 0;
        for (int b = 0; b < 16; b++) if ((mask >> b & 1) != 0) r |= 1 << (b ^ tau);
        return r;
    }

    public static void Build(string baseFile)
    {
        int row = 0;
        foreach (string s in File.ReadAllLines(baseFile))
        {
            string t = s.Trim();
            if (t.Length == 0 || t[0] == '#') continue;
            string[] p = t.Split(',');
            int x = int.Parse(p[0]), z = int.Parse(p[1]);
            BP[row++] = new int[] { x, z, x ^ z };
        }
        if (row != NB) throw new Exception("base file must hold 28 lines");
        for (int i = 0; i < 512; i++) { ptLine[i] = -1; ptIdx[i] = -1; }
        for (int i = 0; i < NB; i++) for (int j = 0; j < 3; j++)
            {
                if (ptLine[BP[i][j]] >= 0 || BP[i][j] == 0) throw new Exception("base lines share a point");
                ptLine[BP[i][j]] = i; ptIdx[BP[i][j]] = j;
            }
        List<int>[] cf = new List<int>[512];
        for (int n = 0; n < 512; n++) cf[n] = new List<int>();
        for (int i = 0; i < NB; i++) for (int k = i + 1; k < NB; k++) for (int j = 0; j < 3; j++) for (int l = 0; l < 3; l++)
                    {
                        int n = BP[i][j] ^ BP[k][l];
                        if (ptLine[n] >= 0) throw new Exception("the base is not a cap");
                        cf[n].Add(i); cf[n].Add(j); cf[n].Add(k); cf[n].Add(l);
                    }
        for (int n = 0; n < 512; n++) conf[n] = cf[n].ToArray();

        // invertible 4x4 bit matrices, as the images of the 16 tags
        List<int[]> gl = new List<int[]>();
        for (int c0 = 1; c0 < 16; c0++) for (int c1 = 1; c1 < 16; c1++) for (int c2 = 1; c2 < 16; c2++) for (int c3 = 1; c3 < 16; c3++)
                    {
                        int[] im = new int[16]; bool ok = true;
                        for (int v = 1; v < 16 && ok; v++)
                        {
                            int r = 0;
                            if ((v & 1) != 0) r ^= c0; if ((v & 2) != 0) r ^= c1; if ((v & 4) != 0) r ^= c2; if ((v & 8) != 0) r ^= c3;
                            if (r == 0) ok = false;
                            im[v] = r;
                        }
                        if (ok) gl.Add(im);
                    }
        if (gl.Count != 20160) throw new Exception("GL(4,2) count " + gl.Count);
        GL = gl;

        listId = new Dictionary<int, int>();
        List<ushort> masks = new List<ushort>();
        for (int type = 0; type < 2; type++)
        {
            Dictionary<ulong, int> seen = new Dictionary<ulong, int>();
            List<ushort> sl = new List<ushort>(); List<byte> tg = new List<byte>();
            int first = type == 0 ? 0 : 1, shifts = type == 0 ? 256 : 1;
            foreach (int[] im in gl)
                for (int uv = 0; uv < shifts; uv++)
                {
                    int u = uv & 15, v = uv >> 4, mx = 0, mz = 0, mxz = 0;
                    for (int j = first; j < 6; j++)
                    {
                        int a = im[HA[j]] ^ u, b = im[HB[j]] ^ v;
                        mx |= 1 << a; mz |= 1 << b; mxz |= 1 << (a ^ b);
                    }
                    ulong key = (ulong)mx | ((ulong)mz << 16) | ((ulong)mxz << 32);
                    if (seen.ContainsKey(key)) continue;
                    seen[key] = sl.Count / 3;
                    foreach (int m in new int[] { mx, mz, mxz })
                    {
                        int id;
                        if (!listId.TryGetValue(m, out id)) { id = masks.Count; listId[m] = id; masks.Add((ushort)m); }
                        sl.Add((ushort)id);
                    }
                    for (int j = 0; j < 6; j++)
                    {
                        if (j < first) continue;
                        tg.Add((byte)(im[HA[j]] ^ u)); tg.Add((byte)(im[HB[j]] ^ v));
                    }
                    if (type == 1) { tg.Add(0); tg.Add(0); }          // pad to 12 bytes
                }
            nStates[type] = sl.Count / 3; stList[type] = sl.ToArray(); stTags[type] = tg.ToArray(); stateOf[type] = seen;
        }
        nLists = masks.Count; listMask = masks.ToArray(); W = (nLists + 63) / 64;
        for (int type = 0; type < 2; type++)
        {
            inv[type] = new int[3][][]; invOther[type] = new int[3][][]; cnt0[type] = new int[3][]; pres0[type] = new ulong[3][]; presCount0[type] = new int[3];
            for (int j = 0; j < 3; j++)
            {
                List<int>[] tmp = new List<int>[nLists];
                for (int L = 0; L < nLists; L++) tmp[L] = new List<int>();
                for (int s = 0; s < nStates[type]; s++) tmp[stList[type][s * 3 + j]].Add(s);
                inv[type][j] = new int[nLists][]; invOther[type][j] = new int[nLists][]; cnt0[type][j] = new int[nLists]; pres0[type][j] = new ulong[W];
                for (int L = 0; L < nLists; L++)
                {
                    inv[type][j][L] = tmp[L].ToArray(); cnt0[type][j][L] = tmp[L].Count;
                    invOther[type][j][L] = tmp[L].Select(s => (int)stList[type][s * 3 + (j + 1) % 3] | ((int)stList[type][s * 3 + (j + 2) % 3] << 10)).ToArray();
                    if (tmp[L].Count > 0) { pres0[type][j][L >> 6] |= 1UL << (L & 63); presCount0[type][j]++; }
                }
            }
        }
        for (int t = 0; t < 16; t++)
        {
            tagLists[t] = new ulong[W];
            for (int L = 0; L < nLists; L++) if ((listMask[L] >> t & 1) != 0) tagLists[t][L >> 6] |= 1UL << (L & 63);
        }
        for (int tau = 0; tau < 16; tau++)
        {
            compat[tau] = new ulong[nLists][];
            for (int L = 0; L < nLists; L++)
            {
                int sm = Shift(listMask[L], tau);
                ulong[] bs = new ulong[W];
                for (int L2 = 0; L2 < nLists; L2++) if ((sm & listMask[L2]) == 0) bs[L2 >> 6] |= 1UL << (L2 & 63);
                compat[tau][L] = bs;
            }
        }
    }

    public static int Pop(ulong x)
    {
        x = x - ((x >> 1) & 0x5555555555555555UL);
        x = (x & 0x3333333333333333UL) + ((x >> 2) & 0x3333333333333333UL);
        return (int)((((x + (x >> 4)) & 0x0F0F0F0F0F0F0F0FUL) * 0x0101010101010101UL) >> 56);
    }
    static readonly int[] DB = MakeDB();
    static int[] MakeDB()
    {
        int[] t = new int[64];
        for (int i = 0; i < 64; i++) t[(int)(((1UL << i) * 0x03F79D71B4CB0A89UL) >> 58)] = i;
        return t;
    }
    public static int Low(ulong x) { return DB[(int)(((x & (~x + 1)) * 0x03F79D71B4CB0A89UL) >> 58)]; }
    public static Dictionary<ulong, int>[] stateOf = new Dictionary<ulong, int>[2];
    public static int StateOfTags(int type, List<int[]> tags)
    {
        int mx = 0, mz = 0, mxz = 0;
        foreach (int[] t in tags) { mx |= 1 << t[0]; mz |= 1 << t[1]; mxz |= 1 << (t[0] ^ t[1]); }
        int s;
        return stateOf[type].TryGetValue((ulong)mx | ((ulong)mz << 16) | ((ulong)mxz << 32), out s) ? s : -1;
    }

    // ---- plain geometry on 13-bit lines, used only to CHECK answers and to test the model ----
    public static bool IsCap(List<int[]> lines)
    {
        int n = lines.Count; int[] pts = new int[3 * n]; int[] owner = new int[8192];
        for (int i = 0; i < 8192; i++) owner[i] = -1;
        for (int i = 0; i < n; i++)
        {
            int a = lines[i][0], b = lines[i][1], c = a ^ b;
            if (a == 0 || b == 0 || c == 0) return false;
            pts[3 * i] = a; pts[3 * i + 1] = b; pts[3 * i + 2] = c;
            for (int j = 0; j < 3; j++) { int p = pts[3 * i + j]; if (owner[p] >= 0) return false; owner[p] = i; }
        }
        for (int u = 0; u < 3 * n; u++) for (int v = u + 1; v < 3 * n; v++)
            {
                if (u / 3 == v / 3) continue;
                int s = pts[u] ^ pts[v];
                if (owner[s] >= 0) return false;       // s lies on a line: a third line, or one of these two (shared point)
            }
        return true;
    }
    public static void Wedge(int a, int b, ref ulong lo, ref ulong hi)
    {
        int idx = 0;
        for (int u = 0; u < 13; u++) for (int v = u + 1; v < 13; v++)
            {
                int bit = ((a >> u) & (b >> v) & 1) ^ ((a >> v) & (b >> u) & 1);
                if (bit != 0) { if (idx < 64) lo ^= 1UL << idx; else hi ^= 1UL << (idx - 64); }
                idx++;
            }
    }
    public static int Rank(List<int[]> lines)
    {
        int[] basis = new int[13]; int rk = 0;
        foreach (int[] ln in lines)
            for (int t = 0; t < 2; t++)
            {
                int v = ln[t];
                for (int b = 12; b >= 0 && v != 0; b--)
                {
                    if ((v >> b & 1) == 0) continue;
                    if (basis[b] == 0) { basis[b] = v; rk++; v = 0; } else v ^= basis[b];
                }
            }
        return rk;
    }
}

class Instance
{
    public string name; public int[] q; public List<int[]> T = new List<int[]>();
    public static Instance Parse(string row)
    {
        string[] p = row.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        Instance x = new Instance(); x.name = p[0];
        x.q = p[1] == "-" ? new int[0] : p[1].Split(',').Select(int.Parse).ToArray();
        foreach (string pr in p[2].Split(';'))
        {
            if (pr.Length == 0) continue;
            string[] ab = pr.Split(',');
            x.T.Add(new int[] { int.Parse(ab[0]), int.Parse(ab[1]) });
        }
        return x;
    }
}

class Solver
{
    // What is kept: for each group and each of its three points, the set of tag lists still possible there.
    // A frame of the group is still possible exactly when its three lists are; so nothing is kept per frame.
    const int NV = Tab.NB * 3, TERN = 40000;
    public int[] type = new int[Tab.NB];
    ulong[][] pres = new ulong[NV][];
    int[] presCount = new int[NV];
    int[][] residue = new int[NV][];
    ushort[][] resArc = new ushort[2048][];
    int[] trail = new int[NV * 1024]; int tp;
    List<int> arcSrc = new List<int>(), arcDst = new List<int>(), arcTau = new List<int>();
    List<int>[] arcsFrom = new List<int>[NV];
    bool[] inQ = new bool[TERN + NV]; int[] queue = new int[1 << 16]; int qh, qt, qn;
    ulong[] allowed;
    public long nodes, maxNodes;
    public bool aborted;
    public int[] ban = new int[NV];
    public string reason = "";
    public int[] weight = new int[1 << 15];
    Random rng = new Random(20261225);
    long runNodes, runCutoff;
    public int restarts;
    public void Reseed(int s) { rng = new Random(s); }

    public Solver()
    {
        for (int v = 0; v < NV; v++) { pres[v] = new ulong[Tab.W]; arcsFrom[v] = new List<int>(); residue[v] = new int[Tab.nLists]; }
        allowed = new ulong[Tab.W];
        for (int a = 0; a < resArc.Length; a++) resArc[a] = new ushort[Tab.nLists];
    }

    // Sets up domains, bans and arcs.  Returns false when the replacement is impossible whatever the tags are.
    public bool Load(int[] q, List<int[]> T)
    {
        tp = 0; qh = qt = qn = 0; nodes = 0; aborted = false; reason = ""; restarts = 0;
        for (int a = 0; a < arcSrc.Count; a++) inQ[a] = false;
        for (int v = 0; v < NV; v++) inQ[TERN + v] = false;
        arcSrc.Clear(); arcDst.Clear(); arcTau.Clear();
        for (int v = 0; v < NV; v++) { arcsFrom[v].Clear(); ban[v] = 0; }
        for (int g = 0; g < Tab.NB; g++) type[g] = 0;
        foreach (int i in q) type[i] = 1;
        for (int v = 0; v < NV; v++)
        {
            int ty = type[v / 3];
            Array.Copy(Tab.pres0[ty][v % 3], pres[v], Tab.W);
            presCount[v] = Tab.presCount0[ty][v % 3];
        }
        int m = T.Count; int[] np = new int[3 * m];
        for (int i = 0; i < m; i++) { np[3 * i] = T[i][0]; np[3 * i + 1] = T[i][1]; np[3 * i + 2] = T[i][0] ^ T[i][1]; }
        HashSet<long> have = new HashSet<long>();
        for (int u = 0; u < 3 * m; u++)
        {
            int n = np[u] & 511, tau = np[u] >> 9;
            if (n == 0) { reason = "a new point has base part zero"; return false; }
            if (Tab.ptLine[n] >= 0)
            {
                int i = Tab.ptLine[n];
                if (type[i] == 0) { reason = "a new point sits on a base line that is not punctured"; return false; }
                if (tau != 0) { reason = "a new point sits on a punctured base line with a nonzero tag"; return false; }
                continue;
            }
            int[] cf = Tab.conf[n];
            for (int e = 0; e < cf.Length; e += 4)
            {
                int a = cf[e] * 3 + cf[e + 1], b = cf[e + 2] * 3 + cf[e + 3];
                AddArc(a, b, tau); AddArc(b, a, tau);
                have.Add(((long)a << 20) | ((long)b << 8) | (long)tau); have.Add(((long)b << 20) | ((long)a << 8) | (long)tau);
            }
        }
        for (int u = 0; u < 3 * m; u++) for (int v = u + 1; v < 3 * m; v++)
            {
                if (u / 3 == v / 3) continue;
                int s = np[u] ^ np[v], n = s & 511;
                if (n != 0 && Tab.ptLine[n] >= 0) ban[Tab.ptLine[n] * 3 + Tab.ptIdx[n]] |= 1 << (s >> 9);
            }
        // three lists that must be pairwise apart (in one common shift) need 6+6+6, 6+6+5, 6+5+5 or 5+5+5 tags out of 16
        for (int a1 = 0; a1 < arcSrc.Count; a1++)
        {
            int a = arcSrc[a1], b = arcDst[a1];
            if (a > b) continue;
            List<int> fb = arcsFrom[b];
            for (int e = 0; e < fb.Count; e++)
            {
                int c = arcDst[fb[e]];
                if (c <= b) continue;
                if (!have.Contains(((long)a << 20) | ((long)c << 8) | (long)(arcTau[a1] ^ arcTau[fb[e]]))) continue;
                int need = (6 - type[a / 3]) + (6 - type[b / 3]) + (6 - type[c / 3]);
                if (need > 16) { reason = "three tag lists would have to be pairwise apart and need " + need + " of the 16 tags"; return false; }
            }
        }
        return true;
    }
    void AddArc(int a, int b, int tau)
    {
        int id = arcSrc.Count;
        if (id >= resArc.Length) throw new Exception("too many arcs");
        arcSrc.Add(a); arcDst.Add(b); arcTau.Add(tau); arcsFrom[a].Add(id); inQ[id] = false; weight[id >> 1] = 1;
    }

    void Enqueue(int item)
    {
        if (inQ[item]) return;
        inQ[item] = true; queue[qt] = item; qt = (qt + 1) & 0xFFFF; qn++;
    }
    void ClearQueue()
    {
        while (qn > 0) { inQ[queue[qh]] = false; qh = (qh + 1) & 0xFFFF; qn--; }
    }
    bool Present(int v, int L) { return (pres[v][L >> 6] >> (L & 63) & 1UL) != 0; }
    void RemoveList(int v, int L)
    {
        if (!Present(v, L)) return;
        pres[v][L >> 6] &= ~(1UL << (L & 63)); presCount[v]--; trail[tp++] = (v << 10) | L;
        List<int> af = arcsFrom[v];
        for (int e = 0; e < af.Count; e++) Enqueue(af[e]);
        int g3 = v - v % 3;
        for (int j = 0; j < 3; j++) if (g3 + j != v) Enqueue(TERN + g3 + j);
    }
    void Undo(int mark)
    {
        while (tp > mark)
        {
            int e = trail[--tp], v = e >> 10, L = e & 1023;
            pres[v][L >> 6] |= 1UL << (L & 63); presCount[v]++;
        }
    }
    // a list stays at point j of a group only while some frame has it there and has its other two lists still possible
    bool ReviseGroup(int v)
    {
        int g = v / 3, j = v % 3, va = g * 3 + (j + 1) % 3, vb = g * 3 + (j + 2) % 3;
        int[][] other = Tab.invOther[type[g]][j]; int[] res = residue[v];
        ulong[] pa = pres[va], pb = pres[vb];
        for (int w = 0; w < Tab.W; w++)
        {
            ulong x = pres[v][w];
            while (x != 0)
            {
                int L = (w << 6) + Tab.Low(x); x &= x - 1;
                int[] arr = other[L]; int r = res[L];
                if (r < arr.Length)
                {
                    int la = arr[r] & 1023, lb = arr[r] >> 10;
                    if ((pa[la >> 6] >> (la & 63) & 1UL) != 0 && (pb[lb >> 6] >> (lb & 63) & 1UL) != 0) continue;
                }
                bool found = false;
                for (int k = 0; k < arr.Length; k++)
                {
                    int la = arr[k] & 1023, lb = arr[k] >> 10;
                    if ((pa[la >> 6] >> (la & 63) & 1UL) != 0 && (pb[lb >> 6] >> (lb & 63) & 1UL) != 0) { res[L] = k; found = true; break; }
                }
                if (!found) RemoveList(v, L);
            }
        }
        return presCount[v] > 0;
    }
    // a list stays at the far end of a constraint only while some list at the near end has no tag in common with it
    bool ReviseArc(int a)
    {
        int src = arcSrc[a], dst = arcDst[a]; ulong[][] cp = Tab.compat[arcTau[a]];
        int W = Tab.W; ulong[] ps = pres[src], pd = pres[dst]; ushort[] res = resArc[a];
        for (int w = 0; w < W; w++)
        {
            ulong x = pd[w];
            while (x != 0)
            {
                int L = (w << 6) + Tab.Low(x); x &= x - 1;
                ulong[] c = cp[L]; int r = res[L];
                if (((ps[r >> 6] & c[r >> 6]) >> (r & 63) & 1UL) != 0) continue;
                bool found = false;
                for (int k = 0; k < W; k++)
                {
                    ulong y = ps[k] & c[k];
                    if (y != 0) { res[L] = (ushort)((k << 6) + Tab.Low(y)); found = true; break; }
                }
                if (!found) RemoveList(dst, L);
            }
        }
        return presCount[dst] > 0;
    }
    bool Propagate()
    {
        while (qn > 0)
        {
            int item = queue[qh]; qh = (qh + 1) & 0xFFFF; qn--; inQ[item] = false;
            if (item >= TERN) { if (!ReviseGroup(item - TERN)) { ClearQueue(); return false; } }
            else if (!ReviseArc(item)) { weight[item >> 1]++; ClearQueue(); return false; }
        }
        return true;
    }
    // bans, then consistency over everything
    public bool Root()
    {
        for (int v = 0; v < NV; v++)
        {
            if (ban[v] == 0) continue;
            for (int L = 0; L < Tab.nLists; L++)
                if (Present(v, L) && (Tab.listMask[L] & ban[v]) != 0) RemoveList(v, L);
            if (presCount[v] == 0) { ClearQueue(); return false; }
        }
        for (int a = 0; a < arcSrc.Count; a++) Enqueue(a);
        for (int v = 0; v < NV; v++) Enqueue(TERN + v);
        return Propagate();
    }
    public long probes;
    // Probing (singleton consistency): try each list still possible at each point on its own; if propagation then
    // empties some point, that list can never be used and is removed for good.  Repeats until nothing changes or
    // the given number of rounds is used.  False = some point lost every list: no answer exists.
    public bool Probe(int rounds)
    {
        int[] vals = new int[Tab.nLists];
        for (int round = 0; round < rounds; round++)
        {
            bool changed = false;
            for (int v = 0; v < NV; v++)
            {
                if (arcsFrom[v].Count == 0 || presCount[v] <= 1) continue;
                int nv = 0;
                for (int w = 0; w < Tab.W; w++) { ulong x = pres[v][w]; while (x != 0) { vals[nv++] = (w << 6) + Tab.Low(x); x &= x - 1; } }
                for (int i = 0; i < nv; i++)
                {
                    int L = vals[i];
                    if (!Present(v, L)) continue;
                    int mark = tp; probes++;
                    for (int w = 0; w < Tab.W; w++)
                    {
                        ulong x = pres[v][w];
                        while (x != 0) { int L2 = (w << 6) + Tab.Low(x); x &= x - 1; if (L2 != L) RemoveList(v, L2); }
                    }
                    bool ok = Propagate();
                    ClearQueue(); Undo(mark);
                    if (ok) continue;
                    RemoveList(v, L); changed = true;
                    if (presCount[v] == 0 || !Propagate()) { ClearQueue(); return false; }
                }
            }
            if (!changed) break;
        }
        return true;
    }
    public int ListsLeft() { int n = 0; for (int v = 0; v < NV; v++) if (arcsFrom[v].Count > 0) n += presCount[v]; return n; }
    public int symOrder = 1, symPivot = -1, symKept = 0, sym2Order = 1, sym2Point = -1;
    List<int[]> symMaps = new List<int[]>(); public List<int> symReps = new List<int>();
    // Tag symmetry.  An invertible map of the 16 tags that leaves in place every tag that matters here (the tags of
    // the new points that cause conflicts, and the banned tags) carries a full frame to a full frame, a punctured
    // frame to a punctured frame, and an answer to an answer.  So one punctured group (the pivot) needs only one
    // frame out of each family of frames that these maps carry into each other: if any answer exists, one exists
    // with the pivot on one of these frames.  FindSymmetry lists those frames; the caller then solves one case per
    // frame (UseCase), and the replacement is impossible only if every case is.
    public void FindSymmetry()
    {
        symOrder = 1; symPivot = -1; symKept = 0; sym2Order = 1; sym2Point = -1; symMaps.Clear(); symReps.Clear();
        int theta = 0;
        for (int a = 0; a < arcTau.Count; a++) theta |= 1 << arcTau[a];
        for (int v = 0; v < NV; v++) theta |= ban[v];
        foreach (int[] im in Tab.GL)
        {
            bool ok = true;
            for (int t = 1; t < 16 && ok; t++) if ((theta >> t & 1) != 0 && im[t] != t) ok = false;
            if (ok) symMaps.Add(im);
        }
        symOrder = symMaps.Count;
        if (symMaps.Count <= 1) return;
        int best = -1, bestArcs = -1;
        for (int g = 0; g < Tab.NB; g++)
        {
            if (type[g] != 1) continue;
            int n = arcsFrom[g * 3].Count + arcsFrom[g * 3 + 1].Count + arcsFrom[g * 3 + 2].Count;
            if (n > bestArcs) { bestArcs = n; best = g; }
        }
        if (best < 0) return;
        int ns = Tab.nStates[1]; bool[] seen = new bool[ns];
        for (int s = 0; s < ns; s++)
        {
            if (seen[s]) continue;
            symReps.Add(s);
            foreach (int[] im in symMaps) seen[ImageOfPunctured(im, s)] = true;
        }
        symPivot = best; symKept = symReps.Count;
    }
    // Case c: the pivot sits on its c-th frame.  The maps that also keep that frame still carry answers of this case
    // to answers of this case, so at one more point (the one with the most conflicts outside the pivot) only one
    // list out of each family of lists that these maps carry into each other is kept.
    public void UseCase(int c)
    {
        sym2Order = 1; sym2Point = -1;
        int rep = symReps[c];
        RestrictLists(symPivot, new int[] { rep });
        List<int[]> S1 = new List<int[]>();
        foreach (int[] im in symMaps) if (ImageOfPunctured(im, rep) == rep) S1.Add(im);
        sym2Order = S1.Count;
        if (S1.Count <= 1) return;
        int v1 = -1, most = 0;
        for (int v = 0; v < NV; v++)
        {
            if (v / 3 == symPivot) continue;
            if (arcsFrom[v].Count > most) { most = arcsFrom[v].Count; v1 = v; }
        }
        if (v1 < 0) return;
        bool[] seenL = new bool[Tab.nLists]; List<int> drop = new List<int>();
        for (int L = 0; L < Tab.nLists; L++)
        {
            if (!Present(v1, L)) continue;
            if (seenL[L]) { drop.Add(L); continue; }
            foreach (int[] im in S1)
            {
                int m = Tab.listMask[L], m2 = 0;
                for (int t = 0; t < 16; t++) if ((m >> t & 1) != 0) m2 |= 1 << im[t];
                int L2;
                if (!Tab.listId.TryGetValue(m2, out L2)) throw new Exception("a tag map took a list outside the lists");
                seenL[L2] = true;
            }
        }
        foreach (int L in drop) RemoveList(v1, L);
        sym2Point = v1;
    }
    static int ImageOfPunctured(int[] im, int s)
    {
        byte[] tg = Tab.stTags[1]; int mx = 0, mz = 0, mxz = 0;
        for (int k = 0; k < 5; k++)
        {
            int a = im[tg[s * 12 + 2 * k]], b = im[tg[s * 12 + 2 * k + 1]];
            mx |= 1 << a; mz |= 1 << b; mxz |= 1 << (a ^ b);
        }
        int t2;
        if (!Tab.stateOf[1].TryGetValue((ulong)mx | ((ulong)mz << 16) | ((ulong)mxz << 32), out t2)) throw new Exception("a tag map took a punctured frame outside the punctured frames");
        return t2;
    }
    // for tests: keep, at each point of a group, only the lists of the given frames.  Returns every frame that then remains.
    public int[] RestrictLists(int g, IEnumerable<int> keepStates)
    {
        ushort[] sl = Tab.stList[type[g]];
        bool[][] ok = new bool[3][];
        for (int j = 0; j < 3; j++) ok[j] = new bool[Tab.nLists];
        foreach (int s in keepStates) for (int j = 0; j < 3; j++) ok[j][sl[s * 3 + j]] = true;
        for (int j = 0; j < 3; j++) for (int L = 0; L < Tab.nLists; L++) if (!ok[j][L]) RemoveList(g * 3 + j, L);
        List<int> left = new List<int>();
        for (int s = 0; s < Tab.nStates[type[g]]; s++) if (ok[0][sl[s * 3]] && ok[1][sl[s * 3 + 1]] && ok[2][sl[s * 3 + 2]]) left.Add(s);
        return left.ToArray();
    }

    // 1 = every constraint settled, 0 = this subtree holds no answer, -1 = this run's node allowance is used up.
    // Variable order: fewest lists left divided by the weight of its open constraints (a constraint gains weight
    // each time it empties a domain).  Value order: random.  Both only change speed, never the verdict.
    int Search(List<int> vars)
    {
        int best = -1; double bs = double.MaxValue;
        for (int e = 0; e < vars.Count; e++)
        {
            int v = vars[e], c = presCount[v];
            if (c <= 1) continue;
            List<int> af = arcsFrom[v]; int wd = 0;
            for (int k = 0; k < af.Count; k++) if (presCount[arcDst[af[k]]] > 1) wd += weight[af[k] >> 1];
            if (wd == 0) continue;                          // all its partners are fixed: any list left for it will do
            double sc = (double)c / wd;
            if (sc < bs) { bs = sc; best = v; }
        }
        if (best < 0) return 1;
        // split on one tag: is it in the list at this point, or not?  Take the tag that splits the lists most evenly.
        ulong[] pb = pres[best]; int W = Tab.W, bt = -1, bal = -1, total = presCount[best];
        int start = rng.Next(16);
        for (int q = 0; q < 16; q++)
        {
            int t = (start + q) & 15, cin = 0; ulong[] tl = Tab.tagLists[t];
            for (int w = 0; w < W; w++) cin += Tab.Pop(pb[w] & tl[w]);
            int m = Math.Min(cin, total - cin);
            if (m > bal) { bal = m; bt = t; }
        }
        ulong[] snap = (ulong[])pb.Clone(); ulong[] tlb = Tab.tagLists[bt];
        int first = rng.Next(2);
        for (int side = 0; side < 2; side++)
        {
            if (runNodes >= runCutoff) return -1;
            runNodes++; nodes++;
            bool keepIn = (side ^ first) == 0; int mark = tp;
            for (int w = 0; w < W; w++)
            {
                ulong x = keepIn ? (snap[w] & ~tlb[w]) : (snap[w] & tlb[w]);
                while (x != 0) { RemoveList(best, (w << 6) + Tab.Low(x)); x &= x - 1; }
            }
            int r = 0;
            if (Propagate()) r = Search(vars);
            if (r == 1) return 1;
            ClearQueue(); Undo(mark);
            if (r == -1) return -1;
        }
        return 0;
    }
    // Complete search, component by component, with restarts (the allowance grows each time, so a run that ends
    // inside its allowance has tried everything).  1 = tags exist, 0 = proven impossible, -1 = node limit reached.
    public int Solve()
    {
        int[] comp = new int[Tab.NB];
        for (int g = 0; g < Tab.NB; g++) comp[g] = g;
        for (int a = 0; a < arcSrc.Count; a++)
        {
            int x = arcSrc[a] / 3, y = arcDst[a] / 3;
            while (comp[x] != x) x = comp[x];
            while (comp[y] != y) y = comp[y];
            if (x != y) comp[x] = y;
        }
        for (int g = 0; g < Tab.NB; g++) { int x = g; while (comp[x] != x) x = comp[x]; comp[g] = x; }
        Dictionary<int, List<int>> byComp = new Dictionary<int, List<int>>();
        for (int v = 0; v < NV; v++)
        {
            if (arcsFrom[v].Count == 0) continue;
            int c = comp[v / 3];
            if (!byComp.ContainsKey(c)) byComp[c] = new List<int>();
            byComp[c].Add(v);
        }
        foreach (List<int> vars in byComp.Values.OrderBy(l => l.Count))
        {
            long cutoff = 64; int rootMark = tp;
            while (true)
            {
                runNodes = 0; runCutoff = cutoff;
                if (maxNodes > 0) runCutoff = Math.Min(runCutoff, Math.Max(1, maxNodes - nodes));
                int r = Search(vars);
                if (r == 1) break;
                if (r == 0) return 0;
                if (tp != rootMark) throw new Exception("undo mismatch");
                if (maxNodes > 0 && nodes >= maxNodes) { aborted = true; return -1; }
                cutoff += cutoff / 2; restarts++;
            }
        }
        return 1;
    }
    // one frame per group whose three lists are all still possible
    public int[] Answer()
    {
        int[] ans = new int[Tab.NB];
        for (int g = 0; g < Tab.NB; g++)
        {
            ans[g] = -1; ushort[] sl = Tab.stList[type[g]];
            for (int s = 0; s < Tab.nStates[type[g]]; s++)
                if (Present(g * 3, sl[s * 3]) && Present(g * 3 + 1, sl[s * 3 + 1]) && Present(g * 3 + 2, sl[s * 3 + 2])) { ans[g] = s; break; }
        }
        return ans;
    }
    public int ArcCount { get { return arcSrc.Count / 2; } }

    // the model's verdict on one complete choice of states (used by the tests)
    public bool ModelOk(int[] ans)
    {
        for (int v = 0; v < NV; v++)
        {
            int g = v / 3;
            if (ban[v] != 0 && (Tab.listMask[Tab.stList[type[g]][ans[g] * 3 + v % 3]] & ban[v]) != 0) return false;
        }
        for (int a = 0; a < arcSrc.Count; a++)
        {
            int s = arcSrc[a], d = arcDst[a];
            int ms = Tab.listMask[Tab.stList[type[s / 3]][ans[s / 3] * 3 + s % 3]];
            int md = Tab.listMask[Tab.stList[type[d / 3]][ans[d / 3] * 3 + d % 3]];
            if ((Tab.Shift(ms, arcTau[a]) & md) != 0) return false;
        }
        return true;
    }
}

static class Program
{
    public static List<int[]> BuildLines(int[] type, int[] ans, List<int[]> T)
    {
        List<int[]> lines = new List<int[]>();
        for (int g = 0; g < Tab.NB; g++)
        {
            byte[] tg = Tab.stTags[type[g]];
            for (int s = 0; s < Tab.nSites[type[g]]; s++)
                lines.Add(new int[] { Tab.BP[g][0] | (tg[ans[g] * 12 + 2 * s] << 9), Tab.BP[g][1] | (tg[ans[g] * 12 + 2 * s + 1] << 9) });
        }
        foreach (int[] t in T) lines.Add(new int[] { t[0], t[1] });
        return lines;
    }
    static bool WedgeMatches(int[] q, List<int[]> T)
    {
        ulong lo = 0, hi = 0;
        foreach (int i in q) Tab.Wedge(Tab.BP[i][0], Tab.BP[i][1], ref lo, ref hi);
        foreach (int[] t in T) Tab.Wedge(t[0], t[1], ref lo, ref hi);
        return lo == 0 && hi == 0;
    }
    static bool WedgeZero(List<int[]> lines)
    {
        ulong lo = 0, hi = 0;
        foreach (int[] t in lines) Tab.Wedge(t[0], t[1], ref lo, ref hi);
        return lo == 0 && hi == 0;
    }

    static void SelfTest()
    {
        Console.WriteLine("full frames: " + Tab.nStates[0] + ", punctured frames: " + Tab.nStates[1] + ", tag lists: " + Tab.nLists);
        // a group in its own 6 bits (2 for the line, 4 for the tags): which points are neither on a site nor a sum of two sites?
        for (int type = 0; type < 2; type++)
        {
            int worstFree = -1, bestFree = 99, wrong = 0; bool allCaps = true;
            for (int s = 0; s < Tab.nStates[type]; s++)
            {
                bool[] used = new bool[64]; List<int[]> pts = new List<int[]>(); bool cap = true;
                for (int k = 0; k < Tab.nSites[type]; k++)
                {
                    int a = Tab.stTags[type][s * 12 + 2 * k], b = Tab.stTags[type][s * 12 + 2 * k + 1];
                    int[] p = { 1 | (a << 2), 2 | (b << 2), 3 | ((a ^ b) << 2) };
                    foreach (int x in p) { if (used[x]) cap = false; used[x] = true; }
                    pts.Add(p);
                }
                bool[] cov = (bool[])used.Clone();
                for (int k = 0; k < pts.Count; k++) for (int k2 = k + 1; k2 < pts.Count; k2++)
                        foreach (int x in pts[k]) foreach (int y in pts[k2]) { if (used[x ^ y]) cap = false; cov[x ^ y] = true; }
                int free = 0; bool onlyRemoved = true;
                for (int x = 1; x < 64; x++) if (!cov[x]) { free++; if (x != 1 && x != 2 && x != 3) onlyRemoved = false; }
                if (!cap) allCaps = false;
                worstFree = Math.Max(worstFree, free); bestFree = Math.Min(bestFree, free);
                if (type == 1 && !(free == 3 && onlyRemoved)) wrong++;
                if (type == 0 && free != 0) wrong++;
            }
            Console.WriteLine((type == 0 ? "full" : "punctured") + " groups: every frame a cap: " + allCaps + "; free points in the group's own 6 bits: "
                + bestFree + " to " + worstFree + (type == 1 ? " (must be exactly the 3 points of the removed site)" : " (must be 0)") + "; frames breaking this: " + wrong);
        }
        long disj = 0;
        for (int L = 0; L < Tab.nLists; L++) { int c = 0; for (int w = 0; w < Tab.W; w++) c += Tab.Pop(Tab.compat[0][L][w]); disj += c; }
        Console.WriteLine("average number of lists with no tag in common with a given list: " + (disj / (double)Tab.nLists).ToString("F1") + " of " + Tab.nLists);
    }

    static Instance RandomInstance(Random rng, int maxLines)
    {
        Instance x = new Instance(); x.name = "rnd";
        int t = rng.Next(0, 4); HashSet<int> qs = new HashSet<int>();
        while (qs.Count < t) qs.Add(rng.Next(Tab.NB));
        x.q = qs.OrderBy(v => v).ToArray();
        int m = rng.Next(1, maxLines + 1);
        for (int tries = 0; tries < 200 && x.T.Count < m; tries++)
        {
            int a, b; int kind = rng.Next(6);
            if (kind == 0 && x.q.Length > 0) { int i = x.q[rng.Next(x.q.Length)]; a = Tab.BP[i][rng.Next(3)]; b = rng.Next(1, 8192); }      // through a removed-site point
            else if (kind == 1) { a = Tab.BP[rng.Next(Tab.NB)][rng.Next(3)] | (rng.Next(16) << 9); b = rng.Next(1, 8192); }                // through some base point, any tag
            else if (kind == 2) { a = rng.Next(1, 512); b = rng.Next(1, 512); }                                                          // zero tags
            else { a = rng.Next(1, 8192); b = rng.Next(1, 8192); }
            if (a == b) continue;
            x.T.Add(new int[] { a, b });
            if (!Tab.IsCap(x.T)) x.T.RemoveAt(x.T.Count - 1);
        }
        return x;
    }

    static void ModelTest(int trials, int seed)
    {
        Random rng = new Random(seed); Solver S = new Solver();
        long agreeOk = 0, agreeBad = 0, disagree = 0, loadFalse = 0, loadFalseCapFound = 0, solved = 0, unsolved = 0;
        for (int it = 0; it < trials; it++)
        {
            Instance x = RandomInstance(rng, 3);
            if (x.T.Count == 0) continue;
            bool loaded = S.Load(x.q, x.T);
            int[] ans = new int[Tab.NB];
            if (!loaded)
            {
                // the model says: impossible whatever the tags.  Try many random tag choices by brute force.
                loadFalse++;
                for (int r = 0; r < 200; r++)
                {
                    for (int g = 0; g < Tab.NB; g++) ans[g] = rng.Next(Tab.nStates[S.type[g]]);
                    if (Tab.IsCap(BuildLines(S.type, ans, x.T))) loadFalseCapFound++;
                }
                continue;
            }
            int[] baseAns = null;
            S.maxNodes = 20000;
            if (S.Root() && S.Solve() == 1) { baseAns = S.Answer(); solved++; } else unsolved++;
            for (int r = 0; r < 60; r++)
            {
                for (int g = 0; g < Tab.NB; g++) ans[g] = (baseAns != null) ? baseAns[g] : rng.Next(Tab.nStates[S.type[g]]);
                if (baseAns != null)
                {
                    int changes = rng.Next(0, 4);
                    for (int c = 0; c < changes; c++) { int g = rng.Next(Tab.NB); ans[g] = rng.Next(Tab.nStates[S.type[g]]); }
                }
                bool model = S.ModelOk(ans), cap = Tab.IsCap(BuildLines(S.type, ans, x.T));
                if (model && cap) agreeOk++; else if (!model && !cap) agreeBad++; else disagree++;
            }
        }
        Console.WriteLine("model test: both say fine " + agreeOk + ", both say broken " + agreeBad + ", DISAGREE " + disagree);
        Console.WriteLine("  cases the model calls impossible for any tags: " + loadFalse + "; random tag choices that were caps anyway (must be 0): " + loadFalseCapFound);
        Console.WriteLine("  random cases solved " + solved + ", not solved " + unsolved);
    }

    // With a file of replacements (rows as for solve) the test uses those in turn; otherwise random small ones.
    static void SearchTest(int trials, int seed, string file)
    {
        Random rng = new Random(seed); Solver S = new Solver();
        string[] rows = file == null ? null : File.ReadAllLines(file).Where(r => r.Trim().Length > 0 && r[0] != '#').ToArray();
        int agreeYes = 0, agreeNo = 0, disagree = 0, skipped = 0;
        for (int it = 0; it < trials; it++)
        {
            Instance x = rows == null ? RandomInstance(rng, 2) : Instance.Parse(rows[it % rows.Length]);
            S.Reseed(seed * 7919 + it);
            if (x.T.Count == 0 || !S.Load(x.q, x.T)) { skipped++; continue; }
            S.maxNodes = 20000;
            if (!(S.Root() && S.Solve() == 1)) { skipped++; continue; }
            int[] sol = S.Answer();
            // fresh copy; every group fixed to the solution except a few, which get a small random domain
            S.Load(x.q, x.T);
            int nFree = rng.Next(2, 7); HashSet<int> freeG = new HashSet<int>();
            while (freeG.Count < nFree) freeG.Add(rng.Next(Tab.NB));
            List<int[]> dom = new List<int[]>(); List<int> fg = freeG.OrderBy(v => v).ToList();
            bool dropSolution = rng.Next(2) == 0; long prod = 1;
            for (int g = 0; g < Tab.NB; g++)
            {
                HashSet<int> keep = new HashSet<int>();
                if (freeG.Contains(g))
                {
                    int k = rng.Next(2, 9);
                    while (keep.Count < k) keep.Add(rng.Next(Tab.nStates[S.type[g]]));
                    if (!dropSolution) keep.Add(sol[g]);
                }
                else keep.Add(sol[g]);
                int[] left = S.RestrictLists(g, keep);
                if (freeG.Contains(g)) { dom.Add(left); prod *= left.Length; }
            }
            if (prod > 60000) { skipped++; continue; }
            // brute force over the small domains with the plain cap test
            bool brute = false; int[] ans = (int[])sol.Clone(); int[] idx = new int[fg.Count];
            while (true)
            {
                for (int e = 0; e < fg.Count; e++) ans[fg[e]] = dom[e][idx[e]];
                if (Tab.IsCap(BuildLines(S.type, ans, x.T))) { brute = true; break; }
                int p = 0;
                while (p < fg.Count && ++idx[p] == dom[p].Length) { idx[p] = 0; p++; }
                if (p == fg.Count) break;
            }
            S.maxNodes = 0;
            bool solver = S.Root() && S.Solve() == 1;
            if (solver && !Tab.IsCap(BuildLines(S.type, S.Answer(), x.T))) { disagree++; continue; }
            if (solver == brute) { if (brute) agreeYes++; else agreeNo++; } else disagree++;
        }
        Console.WriteLine("search test: both say yes " + agreeYes + ", both say no " + agreeNo + ", DISAGREE " + disagree + ", skipped " + skipped);
    }

    // partial=1: the rows are PARTS of replacements (any lines that form a cap); the wedge rule is not asked for, and a
    // yes is reported as TAGS-OK-PART (the tags can be placed around these lines), never as a code.
    static bool partialOk = false;

    static void SolveFile(string instFile, string outFile, long maxNodes, int threads, int from, int count, bool useSym, int probeRounds)
    {
        string[] rows = File.ReadAllLines(instFile).Where(r => r.Trim().Length > 0 && r[0] != '#').ToArray();
        if (count < 0 || from + count > rows.Length) count = rows.Length - from;
        string[] res = new string[count];
        long feasible = 0, infRoot = 0, infLoad = 0, infSearch = 0, undecided = 0, badInput = 0, done = 0, totalNodes = 0, maxSeen = 0, infProbe = 0;
        DateTime t0 = DateTime.Now; object lk = new object();
        bool keepPartial = count <= 5000;                 // small runs: each finished row is also appended to <out>.partial at once
        if (keepPartial) File.WriteAllText(outFile + ".partial", "");
        ThreadLocal<Solver> tl = new ThreadLocal<Solver>(() => new Solver());
        Parallel.For(0, count, new ParallelOptions { MaxDegreeOfParallelism = threads }, idx =>
        {
            Solver S = tl.Value; Instance x = Instance.Parse(rows[from + idx]); S.Reseed(1000003 + from + idx);
            string verdict = ""; string extra = "";
            if (!Tab.IsCap(x.T) || (!partialOk && !WedgeMatches(x.q, x.T))) { verdict = "BADINPUT"; Interlocked.Increment(ref badInput); }
            else if (!S.Load(x.q, x.T)) { verdict = "INFEASIBLE-any-tags"; extra = S.reason; Interlocked.Increment(ref infLoad); }
            else
            {
                if (useSym) S.FindSymmetry();
                int cases = useSym && S.symPivot >= 0 ? S.symReps.Count : 1;
                int nRoot = 0, nProbe = 0, nSearch = 0, nOpen = 0, arcs = S.ArcCount, restarts = 0; long nodes = 0, probes = 0; bool found = false;
                string sym = S.symOrder + "/" + cases, sym2 = "";
                for (int c = 0; c < cases && !found; c++)
                {
                    if (maxNodes > 0 && nodes >= maxNodes) { nOpen += cases - c; break; }      // the step limit is for the whole replacement
                    if (c > 0) S.Load(x.q, x.T);
                    if (useSym && S.symPivot >= 0) { S.UseCase(c); sym2 += (c > 0 ? "," : "") + S.sym2Order; }
                    S.maxNodes = maxNodes > 0 ? maxNodes - nodes : 0; S.probes = 0;
                    if (!S.Root()) { nRoot++; continue; }
                    if (probeRounds > 0 && !S.Probe(probeRounds)) { nProbe++; probes += S.probes; continue; }
                    probes += S.probes;
                    int r = S.Solve();
                    nodes += S.nodes; restarts += S.restarts;
                    if (r == 0) nSearch++;
                    else if (r < 0) nOpen++;
                    else
                    {
                        found = true;
                        List<int[]> lines = BuildLines(S.type, S.Answer(), x.T);
                        bool good = Tab.IsCap(lines) && (partialOk || (WedgeZero(lines) && Tab.Rank(lines) == 13));
                        verdict = good ? (partialOk ? "TAGS-OK-PART" : "FEASIBLE") : "MODEL-ERROR";
                        extra = "n=" + lines.Count + " LINES " + string.Join(" ", lines.Select(l => l[0] + "," + l[1]));
                        Interlocked.Increment(ref feasible);
                    }
                }
                Interlocked.Add(ref totalNodes, nodes);
                lock (lk) { if (nodes > maxSeen) maxSeen = nodes; }
                if (!found)
                {
                    if (nOpen > 0) { verdict = "UNDECIDED"; Interlocked.Increment(ref undecided); extra = "cases-open=" + nOpen; }
                    else if (nSearch > 0) { verdict = "INFEASIBLE-search"; Interlocked.Increment(ref infSearch); }
                    else if (nProbe > 0) { verdict = "INFEASIBLE-probe"; Interlocked.Increment(ref infProbe); }
                    else { verdict = "INFEASIBLE-root"; Interlocked.Increment(ref infRoot); }
                }
                extra = "arcs=" + arcs + " nodes=" + nodes + " restarts=" + restarts + " sym=" + sym + (sym2.Length > 0 ? "/" + sym2 : "") + (probeRounds > 0 ? " probes=" + probes : "") + " " + extra;
            }
            res[idx] = x.name + " " + verdict + " " + extra;
            if (keepPartial) lock (lk) { File.AppendAllText(outFile + ".partial", res[idx] + "\r\n"); }
            long d = Interlocked.Increment(ref done);
            if (d % 20000 == 0 || (probeRounds > 0 && d % 10 == 0)) Console.WriteLine("  done " + d + " of " + count + "; feasible " + feasible + ", undecided " + undecided + "  [" + (int)(DateTime.Now - t0).TotalSeconds + " s]");
        });
        File.WriteAllLines(outFile, res);
        Console.WriteLine("RESULT: " + count + " replacements; tags exist: " + feasible + "; proven impossible: " + (infLoad + infRoot + infProbe + infSearch)
            + " (whatever the tags " + infLoad + ", by propagation alone " + infRoot + ", by probing " + infProbe + ", by complete search " + infSearch + "); undecided at the node limit: " + undecided
            + "; bad input: " + badInput + "; search nodes in all " + totalNodes + ", most for one " + maxSeen + "  [" + (int)(DateTime.Now - t0).TotalSeconds + " s]");
    }

    // rows: <name> <q> <T> <tags: groups separated by |, tags as a.b separated by :>   -- a known answer, to test the model
    static void Known(string file)
    {
        Solver S = new Solver();
        foreach (string row in File.ReadAllLines(file))
        {
            if (row.Trim().Length == 0) continue;
            Instance x = Instance.Parse(row);
            string[] p = row.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string[] groups = p[3].Split('|');
            bool loaded = S.Load(x.q, x.T);
            int[] ans = new int[Tab.NB]; int missing = 0;
            for (int g = 0; g < Tab.NB; g++)
            {
                List<int[]> tags = groups[g].Split(':').Select(t => t.Split('.').Select(int.Parse).ToArray()).ToList();
                ans[g] = Tab.StateOfTags(S.type[g], tags);
                if (ans[g] < 0) missing++;
            }
            Console.WriteLine(x.name + ": replacement accepted by the model: " + loaded + "; T a cap: " + Tab.IsCap(x.T) + "; wedge matches: " + WedgeMatches(x.q, x.T)
                + "; groups whose tags are NOT among my frames: " + missing);
            if (missing > 0 || !loaded) continue;
            List<int[]> lines = BuildLines(S.type, ans, x.T);
            Console.WriteLine("   the known tags: model says fine: " + S.ModelOk(ans) + "; plain test: cap " + Tab.IsCap(lines) + ", wedge zero " + WedgeZero(lines) + ", rank " + Tab.Rank(lines) + ", lines " + lines.Count);
            S.maxNodes = 0; DateTime t1 = DateTime.Now;
            bool root = S.Root(); int r = root ? S.Solve() : 0;
            Console.Write("   solved from scratch: " + (r == 1 ? "tags exist" : "NO TAGS") + ", arcs " + S.ArcCount + ", search nodes " + S.nodes + ", restarts " + S.restarts + ", " + (DateTime.Now - t1).TotalMilliseconds.ToString("F0") + " ms");
            if (r == 1) { List<int[]> l2 = BuildLines(S.type, S.Answer(), x.T); Console.Write("; its own answer: cap " + Tab.IsCap(l2) + ", wedge zero " + WedgeZero(l2) + ", rank " + Tab.Rank(l2)); }
            Console.WriteLine();
            // negative control: forbid the known frame of one group and all frames with the same tag list at x for it
            S.Load(x.q, x.T);
            for (int g = 0; g < Tab.NB; g++) S.RestrictLists(g, new int[] { g != 5 ? ans[g] : (ans[g] == 0 ? 1 : 0) });
            bool neg = S.Root() && S.Solve() == 1;
            Console.WriteLine("   negative control (one group forced to a wrong frame, the rest fixed): " + (neg ? "tags exist" : "no tags"));
        }
    }

    static int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("usage: see the head of tagsolve.cs"); return 1; }
        DateTime t0 = DateTime.Now;
        Tab.Build(args[1]);
        Console.WriteLine("tables built in " + (DateTime.Now - t0).TotalSeconds.ToString("F1") + " s");
        if (args[0] == "known") { Known(args[2]); return 0; }
        if (args[0] == "selftest") SelfTest();
        else if (args[0] == "modeltest") ModelTest(int.Parse(args[2]), int.Parse(args[3]));
        else if (args[0] == "searchtest") SearchTest(int.Parse(args[2]), int.Parse(args[3]), args.Length > 4 ? args[4] : null);
        else if (args[0] == "solve")
        {
            long maxNodes = 200000; int threads = Math.Max(1, Environment.ProcessorCount - 2), from = 0, count = -1, probeRounds = 0; bool useSym = true;
            for (int i = 4; i < args.Length; i++)
            {
                if (args[i].StartsWith("maxnodes=")) maxNodes = long.Parse(args[i].Substring(9));
                else if (args[i].StartsWith("threads=")) threads = int.Parse(args[i].Substring(8));
                else if (args[i].StartsWith("from=")) from = int.Parse(args[i].Substring(5));
                else if (args[i].StartsWith("count=")) count = int.Parse(args[i].Substring(6));
                else if (args[i] == "sym=0") useSym = false;
                else if (args[i] == "partial=1") partialOk = true;
                else if (args[i].StartsWith("probe=")) probeRounds = int.Parse(args[i].Substring(6));
            }
            SolveFile(args[2], args[3], maxNodes, threads, from, count, useSym, probeRounds);
        }
        return 0;
    }
}
