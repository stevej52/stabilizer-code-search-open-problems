# Open routine routes at the held codes, and the places where every route is closed

Written 29 December 2026 from the reports of OpenAI's Codex (28 December 2026). The held codes themselves are published,
with status word "possibly new", in
[stevej52/possibly-new-qubit-stabilizer-codes](https://github.com/stevej52/possibly-new-qubit-stabilizer-codes).
Before a held code can be called more than "possibly new", every routine route from a published code to its size must be
decided. These are the routes that were worked hardest and are still open. Each is a finite, exactly stated problem.

The table is in [`data/routine-routes-worked.csv`](data/routine-routes-worked.csv) (27 routes: 21 undecided, 6 proved
absent). "Parent" is the public code the route starts from; "the table's code" means the matrix printed at that cell of
codetables.de. "Absorption" means that one of the parent's short logical operators becomes a stabilizer of the child.
A blank `absorption` cell means the report gives no separate absorption result for that route. The steps are
published methods: added checks by Theorem 6 of A. R. Calderbank, E. M. Rains, P. W. Shor and N. J. A. Sloane (1998,
[arXiv:quant-ph/9608006](https://arxiv.org/abs/quant-ph/9608006)); Construction X by P. Lisonek and V. Singh (2014) and M. F. Ezerman et al.
([arXiv:2405.15057](https://arxiv.org/abs/2405.15057), Theorem III.4); cutting down by Rains's puncture code
(E. M. Rains, 1999). The table is Markus Grassl's codetables.de, through Marin Girard's snapshot of codetables.de taken 4 November 2026 (`comparison/codetables-2026-11-04.csv` in his repository [MarinAndreGirard/qubit-stabilizer-codes-2026](https://github.com/MarinAndreGirard/qubit-stabilizer-codes-2026), which accompanies [arXiv:2611.08744](https://arxiv.org/abs/2611.08744) and is MIT for code and CC BY 4.0 for his own codes and data; the snapshot itself is Markus Grassl's published data and is not covered by those licences). We quote single cell values from it as cited
facts.

## 1. The four leading holds (five routes, all undecided)

| Target | Parent | Added checks | Short classes | What is proved | What remains |
|---|---|---:|---:|---|---|
| `[[118,58,12]]` | table `[[118,60]]` | 2 | 1,251 | no absorption; no single-letter added row | 32 reduced systems; general mixed-letter pairs |
| `[[118,58,12]]` | table `[[118,61]]` | 3 | 58,861 | no absorption (all 37,079 directions); no pure-letter row or rotated pair | three checks on 122 logical coordinates |
| `[[126,82,9]]` | table `[[126,85]]` | 3 | 66,445 | no absorption (36,159 directions) | three checks on 170 logical coordinates; independence over GF(4) required |
| `[[75,43,8]]` | table `[[75,46]]` | 3 | 26,937 | no absorption; must break every symmetry of a tested group of order 657; 17,776,668 first checks excluded | three checks on 92 logical coordinates |
| `[[218,176,8]]` | table `[[218,179]]` | 3 | 162,165 | no absorption (62,877 directions); rank at least 2 on a 308-dimensional subspace; 82,505 of 87,381 projected directions excluded | 4,876 projected directions; the rank-3 case; 358 logical coordinates |

## 2. Five further holds (13 routes: 6 proved absent, 7 undecided)

- **Proved absent:** `[[169,97,13]]` from the table's `[[169,100]]` by three checks (odd quadratic and cubic relations);
  `[[75,52,6]]` from the table's `[[75,54]]` by two checks, and by Construction X from the table's `[[106,83]]`
  (delete 33, add back 2), the table's `[[128,105]]` (delete 54 add 1; delete 55 add 2) and the CertBounds `[[128,105]]`
  (delete 55, add 2).
- **Undecided:** `[[125,65,12]]` from `[[125,67]]` (2 checks) and `[[125,68]]` (3 checks; 3,783 mixed exceptions left);
  `[[255,220,7]]` from `[[255,222]]` (2 checks) and `[[255,223]]` (3 checks, two equivalent forms); `[[75,52,6]]` from
  `[[75,55]]` (3 checks; all 11,329 short classes must be detected); `[[117,92,6]]` from `[[117,95]]` (3 checks; all
  106,256 short classes must be detected).

## 3. Nine holds at distance 8 (nine routes, all undecided)

Each is "three added checks" on the table's code with three more logical qubits and distance 7. On all nine, absorption
is proved impossible (1,014,190 distinct short classes in all). What remains is to find three commuting checks that
detect every short class, or to prove that none exist.

| Target | Short classes | What remains |
|---|---:|---|
| `[[135,95,8]]` | 162,560 | a direction of degree four or five in the site labels is needed |
| `[[179,139,8]]` | 68,385 | rank three on the restricted subspace |
| `[[181,141,8]]` | 74,373 | rank three |
| `[[183,143,8]]` | 81,171 | rank three |
| `[[185,145,8]]` | 87,042 | rank three, or part of rank two |
| `[[187,147,8]]` | 94,386 | rank three |
| `[[189,149,8]]` | 101,034 | rank three |
| `[[191,151,8]]` | 108,960 | rank three |
| `[[222,180,8]]` | 236,279 | rank three, or part of rank two |

## 4. The whole screen of the 89 primary holds

ROUTINE3 (Codex) on all 89 primary holds: cutting down is ruled out at all 89; added checks at 22 (67 undecided);
Construction X at 11 (78 undecided). 86 holds have at least one open route. Three pass all three tests on the catalogue:
`[[45,10,10]]`, `[[138,92,9]]` and `[[189,168,5]]`. Passing the screen is not a proof of novelty.

## 5. Places where every routine route is closed ("class A")

ROUTINE3 also ran over the map's 21,676 target places of "class C" (some route untested), with parameters only:
25 reached (from a Construction X repair of a published classical code, giving `[[241,209,7]]` and consequences; these
are not ours to claim), **33 class A**, and 21,618 undecided (21,301 lack a parent of some needed dimension in the
catalogue, 123 have all three sizes but stay inconclusive, 194 have `k = 0`).

[`data/class-a-places.csv`](data/class-a-places.csv) lists the 33 class A places: the map has no published or derived
code at the target distance, and all three routine steps from every parent in the catalogue are proved absent (6 at
distance 6, 9 at 7, 14 at 8, 4 at 9). At 8 of them the target distance equals the table's upper bound. **Class A is a
list of places to search, not a statement that a code exists there.**

## What would settle these

- The undecided added-check routes are each a finite system: three (or two) binary masks that must be independent,
  commute, and give a nonzero syndrome to every listed short class. A complete search modulo the symmetries, or an
  algebraic certificate, settles each one. Retesting absorption or counting failed samples cannot.
- The exact systems (in logical coordinates) are in the project record. They are built from the table's matrices,
  which carry no licence, so they are not included here; each can be rebuilt from the parent page and the method in
  the reports.

Sources (project record): Codex's reports and route tables LEADERS5, FINISH2, FINISH3 and ROUTINE3-RUN (RESULT.md,
ROUTES.csv, CLASS-A.csv; copies read on 29 December 2026), and ROUTINE3's report (the 1,689-matrix catalogue).
