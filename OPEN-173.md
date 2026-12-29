# Open problem: 173 and 174 qubits with 13 checks at distance 4

Written 28 December 2026 from the project record and released 29 December 2026. Every number below is taken from
a record file, and the source note at the end of each part names the file.

Source notes name files of the project's working record (paths relative to it). That record is not
published as a whole; the notes are kept so that each statement can be traced, and the files that matter for
rerunning the searches are in this repository (`tools/`, `data/`) or in the code repositories named in the README.

Words used. **Proved** means an exhaustive computation, or a written argument, inside a model that is stated.
**Searched and not found** means a search that did not cover its whole model. **Undecided** means a search that
stopped at a step limit without an answer. Results that only the second search effort in this project (the Codex
agent) computed, and that we did not rerun with our own programs, are marked **(Codex, not rechecked)**.

## Summary

- We hold three [[171,158,4]] codes and three [[172,159,4]] codes (files and hashes in part 5). Codex later made
  two more [[172,159,4]] codes, and two of our own programs confirmed them. The public table (codetables.de) shows
  3-4 at both places.
- We have no [[173,160,4]] and no [[174,161,4]]. The table shows 3-4 at both places too, so distance 4 there would
  meet the table's upper bound.
- All our 13-check codes come from one construction: a public cap of 28 lines in 9 bits, times the six hexacode
  tags (168 qubits), followed by a local repair that removes a few qubits and puts in a larger number of new ones.
  Each extra qubit lowered the estimated freedom left for the tags: the room score (part 1.6) falls from +54.9 at
  169 to +27.9, +8.6 and -5.6 at 170, 171 and 172. The best 173 candidates found score -16.8 or lower, and none
  was found to have tags. Large parts of the family were never searched completely (parts 3 and 4).
- Two questions would settle the most. **Q1:** is there a cap of 29 lines in PG(8,2)? A yes gives [[174,161,4]] at
  once, and nothing here rules it out. **Q2:** is there a repair of the 168 with a net gain of 5? Part 3 says
  exactly which repairs are excluded and which were only sampled.

## 1. The construction, and how 171 and 172 were reached

### 1.1 Lines and caps

Take a pure qubit stabilizer code with n qubits and r independent checks. For qubit i, let x and z be its X and Z
columns of the check matrix, read as vectors in F_2^r. Then x, z and x+z are the three nonzero points of a
2-dimensional subspace, which we call a line. The code has distance at least 4 and is pure exactly when:

1. no two lines share a point;
2. no three points taken from three different lines add up to zero;
3. the wedge products x ∧ z add up to zero (this is the condition that the checks commute);
4. the points span F_2^r (so the r checks are independent).

A set of lines that obeys rules 1 and 2 alone is called a **cap** here. In coding terms, a cap of n lines in r bits
is an additive quaternary code of length n and strength 3. This dictionary is published: Bierbrauer, Faina,
Giulietti, Marcugini and Pambianco (2008), Theorem 2.6, for quantum codes, and Blokhuis and Brouwer (2004) for
additive codes as sets of lines. Every search below assumes a pure code.

### 1.2 The base: 28 lines in 9 bits

The base is the 28 lines of the public [[28,19,4]] code of Mohamed Farhan S. (Indian Institute of Technology Patna),
"New optimal pure stabilizer codes of minimum distance 4 (15 qubit codes, 1 qutrit code)", Zenodo, version 1.0,
11 October 2026, doi:10.5281/zenodo.23295497, CC BY 4.0. The deposit says the code was found by an exact search
for line sets that are invariant under a cyclic group. Facts we use, each checked by our own programs:

- Its symmetry group has order 1,512 and is PΓL(2,8).
- A research note in our record found that it is the code obtained from the dual binary code of the Ree unital on
  28 points (on the unital: Nagy, arXiv:2007.10464; Tonchev and Wassermann 2022).
- It is rigid. Take out any 7 lines or fewer and only the same lines fit back. It contains no smaller code.
- Of the 427 nonzero points that lie on no base line, exactly one is not a sum of two base points on two different
  lines. That point has value 448 (bits 6, 7 and 8 set), and every symmetry fixes it. The other points are such a
  sum in 6 ways (63 points), 7 ways (216), 9 ways (84) or 12 ways (63), which makes 3,402 pairs in all.

### 1.3 The product with the six hexacode tags (a published method)

The six tags are the pairs (a, b) of 4-bit numbers (0,0), (1,2), (4,8), (6,11), (9,14) and (10,15). Write
c = a XOR b. These pairs form a "typed set": a_j XOR b_l XOR c_k = 0 only when j = l = k. The a's add up to zero,
the b's add up to zero, and the tags' own wedge sum is zero.

A base line {x, z, x+z} with tag (a, b) gives the line {(x,a), (z,b), (x+z,c)} in 9 + 4 = 13 bits (the tag sits in
bits 9 to 12, so the value is x + 512a). For **any** cap of m lines in r bits, the 6m tagged lines form a cap in
r + 4 bits, and their wedge sum is zero whatever the wedge sum of the cap. So every cap gives a code
[[6m, 6m - r - 4, 4]].

This is generalized concatenation (Grassl, Shor and Zeng, arXiv:0905.0428, Theorem 4 and Example 5, which prints
[[36,26,4]]). Its classical form is Mukhopadhyay's product (1978), as stated by Edel and Bierbrauer (1999). The
method is not ours. Our literature reading found no source that states the general rule or uses it with an odd
number of checks.

- 28 lines x 6 tags = [[168,155,4]].
- The 22 lines in 9 bits printed by Bierbrauer, Marcugini and Pambianco ("Additive quaternary codes related to
  exceptional linear quaternary codes", arXiv:1804.02468, submitted 6 April 2018) give [[132,119,4]] the same way.
- Shortening, by Rains's puncture code. The subsets of the 168 lines that are codes again form a space of dimension
  109, and every one of them has even size. With 13 checks every even size from 120 to 162 occurs, and 164 and 166
  do not. So the product and shortening alone never give an odd size, and with the caps known today they give no
  size between 168 and 174.

### 1.4 How much freedom the tags have

Inside one group (one base line times six tags), the tag frame can be changed by an invertible linear map of the
four tag bits, plus separate shifts of the two tag columns. Such a change keeps the group's wedge sum at zero. The
six tags keep their shape under 60 of these maps, and under 10 once the (0,0) tag is removed. So a full group has
86,016 tag settings, and a group with its (0,0) site removed has 2,016.

Above one point of a base line, a full group shows a list of 6 of the 16 tags. There are 448 possible lists, in 28
classes of 16 shifts each. Two lists are disjoint only if their classes are "partners" (each class has 15 partners),
and then for exactly one relative shift. So each condition "these two lists must be disjoint" is a rigid equation.

Why the tags must be changed (Codex, not rechecked): in the plain product, where every group uses the same frame,
keeping 25 groups fixed lets at most 18 sites come back after three groups are opened. So neither 171 nor 172 can be
reached without re-tagging groups.

### 1.5 The repair: puncture and replace

Choose a set q of t groups (the "punctured groups"). Remove the (0,0)-tag site of each one (t qubits). Insert t + s
new lines with zero tags, for a net gain of s. Then choose new tag settings for the other groups. The new lines must:

- (i) use only points that are still free;
- (ii) keep the whole set a cap;
- (iii) have a wedge sum equal to that of the removed sites, which is the sum of x_g ∧ z_g over the groups g in q.

**Conflicts.** Suppose a point p of a new zero-tag line is a sum p1 + p2 of base points on two different groups g
and h. Then the tag list of g above p1 and the tag list of h above p2 must be disjoint. If they were not, the new
point and two old points would add up to zero. Each such pair is one "conflict", and by 1.4 each conflict is a
rigid equation between the frames of two groups.

**Triangle rule** (exact, whatever the tags). Suppose the three points of one new line are the pairwise sums of
base points p, p' and p'' on three different groups. Then the three tag lists must be pairwise disjoint. A list
holds 6 of the 16 tags (5 in a punctured group), so this is possible only if at least two of the three groups are
punctured. The rule forbids about 25,000 of the about 27,600 possible new lines for each q.

### 1.6 The two tools

- `repgen` lists every set of new lines for a given q and gain s that satisfies (i) to (iii), the triangle rule and a
  lower bound on the room score (below). It is a complete list, not a sample. It runs one q from each family of q
  under the 1,512 symmetries: 6 families of three groups and 21 of four. Controls:
  - with q = 0,1,17 at gain 1 it lists 26,890 replacements with room 21 or more, among them Codex's replacement for
    its 169;
  - with q = 0,1,3,26 at gain 2 it lists 170 replacements with room 19 or more, among them Codex's replacement for
    its 170;
  - three different builds list exactly the same sets.
- `tagsolve` gives an exact yes or no for the tags of one replacement. A "no" is a proof. Checks:
  - its model agrees with the plain cap test on 5,820 random tag settings;
  - against plain enumeration on the known 169 and 170 it gives 208 yes and 180 no, with 0 disagreements;
  - two encodings for a standard SAT solver agree with it on all 19 and all 23 cases that both decided.

  Two cautions about "undecided":
  - The solver seeds its search from the row's position in its input file. One of the 172s was undecided at 60,000
    steps in one position and solved in 13,295 steps in another. "Impossible" does not depend on the seed;
    "undecided" does.
  - The solver restarts with a growing allowance, so a step limit can run out early in a run that would have
    finished. A larger limit can then settle the row quickly (see the two hard rows in 2.1).
- **Room score** (`tag_rank.py`, no search). It estimates log10 of the expected number of tag settings:
  - plus 4.935 for each full group and 3.305 for each punctured group;
  - minus 1.475 for each conflict between two full groups, 1.22 for each conflict between a full and a punctured
    group, and about 0.96 for each conflict between two punctured groups;
  - minus 0.2 for each banned tag.

  It is a rough guide, not a threshold.

### 1.7 From 169 to 172

| Code | Who | Room score | Conflicts |
|---|---|---|---|
| 169 | Codex | +54.9 | |
| 170 | Codex (we also found 61, and in a separate run 37, other 170s) | +27.9 | 67 to 76 in our 61 working 170s |
| 171 | ours | +8.6 | candidates for 171: 85 to 98 |
| 172 | ours | -5.6 | 95 (Codex's count for the working 172s) |

- **[[171,158,4]].** q = {1, 2, 5}. Groups are numbered from 0 in the order of `base28.txt`. Three sites were
  removed and six zero-tag lines added (gain 3). `tagsolve` needed 1,521 to 17,364 steps.
  - We listed all 1,086 zero-tag replacements with three punctured groups and room -5 or more (all 6 families).
    Tags exist for 3 of them, 894 are proved impossible, and 189 were undecided at 20,000 steps.
  - The 171s need a new line through point 448.
  - The three codes are different line sets, sharing 7 lines. Whether they are equivalent was not tested.
- **[[172,159,4]].** q = {1, 5, 10}. Seven zero-tag lines were added (gain 4), room -5.6.
  - `repgen` listed all 22 replacements of this kind with room -10 or more, in six families. Tags exist for 3,
    16 are proved impossible, and 3 were undecided at 60,000 steps.
  - The shape of the three that work: three "bridge" lines, each through two punctured base points (one for each
    pair of punctured groups), and four lines whose three points each have exactly six conflicts with the base.
- **Every full group ends up with its own tag map.** There are 11 list shapes in the 172s and 23 to 25 in the
  171s, so there is no simple shift pattern to copy.
- **Checks.** Four separate programs passed all six codes: an exact distance by matching halves; a direct test of
  the geometric conditions; an independent code checker; and a stand-alone count of every error on one, two or
  three qubits, none of which goes unseen (22,239,063 errors for each 171 and 22,633,050 for each 172). A
  weight-4 logical operator exists in each code. Codex's independent verifier gave the same counts on all six.
- **Two more [[172,159,4]] codes (Codex).** These are the "hybrid" and "pi" codes, refits of our 172 code 2 in which
  groups 6, 16 and 24 are re-tagged. Two programs of ours confirmed both (pure; distance exactly 4).
  - Stabilizers of weight 117: 46 (hybrid) and 50 (pi), against 47, 47 and 43 for our three codes.
  - The full weight lists differ, so no qubit relabelling or local change of basis turns one of them into
    another.
  - They fill a place we already hold; they are not a new place.
- **Lesson from 171.** The 171s were found at room +8.6, far below the +18 to +28 at which 170s had tags. So the
  room score cannot be used as a gate.

Source note, part 1: `cap-products\README.md` (sections "What was found", "Past 170: can the tags be placed at
all?", "Past 170: a complete generator", "What is already published"); `cap-products\found171\README.md`;
`cap-products\found172\README.md`; `cap-products\capgeom.py` (rules and tags; the typed-set property and zero
sums of the tags were rechecked for this note with a capped one-line test);
`literature\reports\Distance 4 quantum code literature.md` (citations, the Ree unital note, the 1.3 statements);
`prior\codex-rebuild173-2026-12-28\v2\RESULT.md` ("Important control distinction");
`prior\codex-robinson-hybrid-2026-12-28\SOURCE.txt` and `pi\SOURCE.txt`; Codex's `Past-172\RESULTS.md`
(copy in `code-factory\for-code-factory\publish\open173-sources\`); `code-factory\BOARD.md` (1:05 PM entry, the
count of 95).

## 2. Every route tried for 173 and 174

### 2.1 Zero-tag repairs of the 168 with gain 5 (our searches)

t is the number of punctured groups.

| t | What was listed | Result |
|---|---|---|
| 1 | every replacement at gains 3, 4 and 5 | none exists (complete) |
| 2 | gain 3 | none exists (complete) |
| 2 | gain 4: 227 with room -80 or more (best -10.2) | all 227 proved impossible: 222 at the first pass (95 at the first step, 127 by search, at 60,000 steps) and the other 5 on a rerun with a larger limit (81,518 to 113,364 steps) |
| 2 | gain 5: 9,787 listed before the step limit (not complete); best room -16.8 | none has tags: all listed rows proved impossible, the last two on 28 December (below) |
| 3 | gain 5, room -16 or more, in the two best group sets | none exists (complete for those two sets) |
| 3 | gain 5, room -22 or more | none listed before the step limit (not complete) |
| 3 | gain 5, room -28 or more | 2 found (room -26.7); both proved impossible at the first step |
| 4 | gain 4 (172 only), room -5 or more | none (complete, 21 families) |

The best room score of any 173 candidate in this family was -16.8 (t = 2, incomplete list) and about -27 (t = 3).
The 172s have -5.6.

**The two hard rows** (gen-k0-t2-q0.1#2 and #3, two punctured groups, gain 5, room -18.5): **closed, by our own
rerun and by Codex.**
- On 25 December they stayed undecided at 60,000 steps.
- Then 11 more seeds each at 300,000 steps: all 22 runs undecided.
- Then a standard SAT solver on a model with 71,372 variables and 672,280 clauses gave no verdict in 9 minutes, and
  then none in one 3-hour run per row (about 300 MB each).
- Codex's log (`search173\pending.out`; its input is byte for byte our row file, on the same base file) shows both
  impossible by complete search, at 81,282 and 198,380 nodes. Codex used its own variant of our solver, with a
  limit of 1,500,000 and no restarts.
- On 28 December we reran both rows with our own `tagsolve` and a limit of 3,000,000 steps, under a 1,500 MB
  memory cap. Both are **proved impossible by complete search**, at 384,148 and 416,648 steps, in 428 s in all,
  with a peak of 55 MB.

Why the 300,000-step runs stayed undecided: `tagsolve` restarts with an allowance that starts at 64 and grows by
half each time. Its first 19 runs use 283,316 steps, which left the 20th run only 16,684 steps under a 300,000
limit. The finishing 20th run needed 100,832 and 133,332 steps. So "undecided" was a matter of the step budget, not
of hardness. Both solvers come from one lineage, so the two closures check each other's runs; they are not two
independent mathematical methods.

### 2.2 Codex's sampled repairs with 4, 5 or 6 punctured groups

These rows are the 300 best rows per case by room score, from a sample (not a complete list). All were judged at
60,000 steps.

| Qubits | Punctured groups | Rows | Best room | Worst room | Impossible at the first step | Impossible by search |
|---|---|---|---|---|---|---|
| 173 | 4 | 300 | -34.716 | -53.922 | 208 | 92 |
| 173 | 5 | 300 | -47.916 | -65.561 | 271 | 29 |
| 173 | 6 | 300 | -69.047 | -87.266 | 300 | 0 |
| 174 | 4 | 300 | -58.819 | -102.739 | 293 | 7 |
| 174 | 5 | 300 | -79.479 | -97.634 | 299 | 1 |
| 174 | 6 | 300 | -95.117 | -121.778 | 300 | 0 |

- With the pilot run, 2,397 different trials were rejected and none was left unresolved.
- Codex's own limits:
  - its faster sampler keeps one entry per hash bucket and "can miss candidates";
  - the four-group samples leave out the narrow pool of 2.3;
  - direct sampling with five and six groups was sparse, and most of the larger samples came from extending smaller
    replacements.

### 2.3 Restricted pools of new lines (complete for the pool; our searches)

The pools:
- `b6`: only the two kinds of line the 172s are made of (bridges through two punctured base points, and lines of
  three off-base points with exactly six conflicts each);
- `ab6`: also lines through one punctured base point;
- `ab60`: also lines through point 448;
- `nb1`: every line except those through exactly one punctured base point.

Results:
- `b6`, t = 3: at gain 4, 12 replacements (the three 172s are among them); at gains 3, 5, 6, 7 and 8, none.
- `b6`, t = 4: at gain 4, 52 (best room -12.3); at gain 5, 1 (room -39.6, proved impossible); at gain 6, 51
  (best -64.0, all proved impossible); at gains 3, 7 and 8, none.
- `b6`, t = 5: at gain 3, 21 (best room -0.3); larger gains not finished.
- `nb1`, t = 3: at gain 3, 3,417; at gain 4, 29,018 (best -4.7, in the group set 1, 5, 10); gain 5 not finished.

So with the narrow pool and three or four punctured groups, there is no 173 and no 174 (proved).

### 2.4 New lines with nonzero tags

- **Codex's candidate lists.** These held 446,577 nonzero-tag replacements of gain 3 or more, put to our `tagsolve`:
  - 443,242 proved impossible, 385,129 of them by propagation alone;
  - 3,335 undecided: 2 of the 493 with room -10 or more stayed undecided after a million steps, and the other
    3,333 all score below -10;
  - none has tags.
- **One tag bit on the new lines** (171 only, three punctured groups, room +15 or more, all 6 families): 81
  replacements, all impossible at the first step. The smallest impossible subsets have 2 lines (23 cases), 3 (56)
  and 4 (2).
- The record has **no complete list of nonzero-tag replacements at gain 5 or 6**.

### 2.5 What the allowed lines look like (group set 1, 5, 10)

- Before any rule, 27,057 zero-tag lines are allowed. The triangle rule removes 25,110, search removes 3 more, and
  1,944 can carry tags on their own.
- Of 6,000 sampled pairs of these lines, 5,289 are possible together, 609 are impossible and 102 are undecided.
  So tests on pairs remove only about a tenth.
- Small local moves do not exist. Taking two lines out and putting three in inside a 4-dimensional subspace always
  breaks the cap rule, and three lines never have wedge sum zero.

### 2.6 Swaps from existing codes

Our program `tradew` takes out d lines and puts in a different number of lines with the same wedge sum. As a
control, it finds Codex's 167 from the 168.
- From either of the two 168-line products in the record, with d = 4: nothing at 169 to 171.
- From Codex's 169 and 170 (17 and 15 free points, no line can be added): nothing at 171 to 174 with d up to 4
  (complete).
- From the 170 with d = 5: all 1,115,034,284 sets were tried, and nothing came out at 171 to 173 (complete, 504 s).

Codex's "exchange" track (take out up to 3 sites, put in up to 4) missed all three of its controls: 59 to 60, 107
to 109, and 170 to 171 or 172. So its 2.8 million trials, including those at 173, carry little weight.

### 2.7 Opening whole groups of the 172s (Codex; part rechecked)

There were six fixed 172 parents: our three codes, the hybrid, the pi code, and a third Codex matrix named "Random"
(Codex notes these need not be inequivalent). From each, Codex
released d = 1, 2 or 3 of the 25 untouched groups together with the four non-bridge repair qubits (6d + 4 sites)
and asked for 6d + 5 new sites. That is 150 + 1,800 + 13,800 = 15,750 cases, and all were proved impossible:

- **8,560 by a capacity bound.** At most six new lines can project onto one base line, since 3(m - 1) <= 15. At
  least five must lie outside the released projections, and fewer than five candidates exist there.
- **7,190 by a parity bound.** The required projected wedge, with one parity bit added, lies outside the span of the
  candidates' projected wedges.

Codex's own second program agreed (1,197,686 subset visits, 0 undecided).

Our recheck, with our own programs:
- All 150 one-group cases are impossible by plain exhaustive search: no set of 11 lines exists, at 35,923 to
  1,933,541 nodes per case and 264 s in all.
- As controls, asking for 10 lines returned the original sites in all 150 cases. In 18 cases there are four other
  refills. The refills of two of these cases were checked as full codes; they are valid 172s, and none is a 173.
- 20 of the 15,600 two- and three-group cases were rechecked (both obstructions re-derived, plus a full 13-bit span
  test). The other 15,580 were not rechecked.

Codex also reported that in each of the six 172s only 11 points are free and all lie over one 9-bit point, so no
line can be added (relayed in the record; not rechecked).

### 2.8 Codex's other layouts for 173 (all Codex, not rechecked)

- **Nine groups changed, fixed openings.** Seven starting codes, times all 6,906,900 choices of nine groups, makes
  48,348,300 cases; group sizes and projected base lines stay fixed.
  - 294 projected sets survived; 281 of them failed the mixed commutation equations, and 13 forced two errors to
    share a syndrome above point 448.
  - Codex's conclusion: in this fixed-size family, at least ten groups must change. This does not show that ten
    are enough.
- **9 to 12 groups changed, movable openings.**

  | Groups | Cases | Projected survivors | Full-label survivors |
  |---|---|---|---|
  | 9 | 150,006 | 0 | 0 |
  | 10 | 214,788 | 81 | 0 |
  | 11 | 305,844 | 619 | 0 |
  | 12 | 215,748 | 10,276 | 0 |

  Of the 10,976 projected survivors, 8,449 failed linear constraints, 2,517 forced duplicate labels at 448, and 10
  failed the complete label check.
- **All groups variable** (2,772 label classes): all excluded.
- **Four opened corners plus five repairs.** 1,851 inputs, all excluded. In the alternate assignment, 3,403 of
  3,428 were excluded, and later the last 25 were excluded too.
- **13 to 16 groups free.** No case completed. At 16 groups: 2,209,897 processed, 8,244 kept, 2,104 tested, all
  infeasible. Positive control: the known seven-line projections were recovered in all 12 tests.
- **Changing base lines.** Codex checked all 191,718,187 choices of 1 to 15 base lines to remove (128,708 up to
  symmetry). None admits the same number of fresh lines, so any other 28-line cap in the same coordinates replaces
  at least 16 lines.
- **Moving the base against the repairs.** 751 base sets gave 5,238 inputs, all failed; 83 classes were also
  rejected by a relaxed search.
- **One group spread over several lines.**
  - 13,039,533 projected rows, 26,034 of which passed the collision test; 18,612 labelled arrangements.
  - 18,549 arrangements were excluded, and 63, in 11 classes, are undecided.
  - 45,607 complete inputs were tested, and all failed.
- **Other Codex layouts.**
  - "Shells": 186 partial arrangements, 26 layouts, 207 tag classes and 210 other projected layouts, all ruled out.
  - "Resonance": 1,103 geometries and 13,626 cases, all resolved, none works.
  - "Open chain": 369,147 tagged cases. 146,034 were removed by a parity test, and the other 223,113 were all
    decided (213,309 by propagation, 9,804 by branching). None completes.
  - "Split chains": 11,403 layouts; 11,876 tag cases reached assembly, and none completes.
- **174 and 175 from Codex's 166 and 167 ("+8"):** 496,756 cases in a stated model ("saved pinned affine"), all
  impossible, none undecided. Codex itself notes that the general questions at 174 and 175 stay open.

Codex's own summary of all of these: "The negative results apply to these constrained pure stabilizer searches.
They do not settle general existence of a code at 173."

### 2.9 The 29-line question (gives 174 directly)

**Typed tag sets.** A typed set of size m in r2 bits, times a cap of N lines in r1 bits, is a cap of Nm lines in
r1 + r2 bits. With the hexacode tags the product is always a code, so **any cap of 29 lines in 9 bits gives
[[174,161,4]] at once**, whether or not the cap is a code itself. Largest typed sets found:

| Bits | Size | How |
|---|---|---|
| 3, 4, 5 | 2, 6, 7 | complete |
| 6 | 16 found | search; simple bound 22 |
| 7 | 28 found, once in about 90,000 restarts | the public 28-line base; sets invariant under squaring in GF(128) have at most 22 (complete) |
| 8 | 35 found | 36 exists as the hexacode times itself |

The plain search for caps of lines without structure is weak: it found 24 in 9 bits, where 28 exists.

**What is settled about a 29-line cap in 9 bits.** These come from our own complete searches unless marked.
- **Closeness to the base.** Take any k lines out of the 28-line base (one set per family under its 1,512
  symmetries) and look for k + 1 lines that fit. For k = 1 to 6, only the lines taken out fit. For k = 7 to 15,
  no k + 1 lines fit (1.3 billion search steps at k = 15). So **no 29-line cap shares 13 or more lines with the
  base**.
- **Order 7.** A cap with a symmetry of order 7 has at most 28 lines (all five kinds of such a map).
- **Order 9.** Both kinds give 28.
- **Orders 17, 51, 85 and 255** give 17; **order 31** gives 2; **orders 73, 127, 511, 15, 21 and 63** give 1 or
  none.
- **Order 5.** Two blocks: 20. One block and five fixed bits: our search found 17 and was not complete; Codex
  proved at most 27 by a written argument checked by a field computation (Codex, not rechecked).
- **Order 3.** Four blocks: at most 17. One block: Codex proved at most 8 (not rechecked). Three blocks and two
  blocks are open; our searches found 28 and 22, and were not complete.
- **Order 2.** One kind was tried: 24 found, not complete. Codex proved at most 18 when the rank of g - I is one
  (not rechecked). Ranks 2, 3 and 4 are open.
- **Subgroups of the base's own group** of order 6 or more (15 kinds, orders 6 to 168): 28.
- The only primes dividing the order of GL(9,2) are 2, 3, 5, 7, 17, 31, 73 and 127. So **a 29-line cap, if one
  exists, has a symmetry group whose order has no prime factor other than 2 and 3**, possibly the trivial group.
  (For the prime 5 this rests on Codex's argument for the one-block case.)
- **Only one kind of 28 turned up.** All 2,484 caps of 28 lines that these searches wrote have the base's own
  pattern of point counts. A separate cyclic search by Codex made 1,386 bases, and an explicit change of basis
  identifies each one with the original.
- **Upper bound 42.** This is in print (Blokhuis and Brouwer 2004, with Beutelspacher 1975). Codex gave a short
  argument: in the quotient by any one line, the other lines stay disjoint in 7 bits.
- **The literature.** Our reading found 22 lines published (Bierbrauer, Marcugini and Pambianco, arXiv:1804.02468,
  2018), 28 in a public deposit (the base),
  and no publication of 29 or more, of a bound below 42, or of a classification. The 7-bit maximum (7 lines) and the
  8-bit maximum (17 lines, unique) are published. A deposit by K. Kim (Zenodo 10.5281/zenodo.25678337) bounds only
  the balanced case, [[n, n-9, 4]] with n <= 33 (not rechecked).

**Codex's three-CPU-hour run (28 December).** Six branches ran for about 1,800 CPU seconds each, 10,799.66 in all,
with 95,299,520 decisions:

| Branch | Largest partial set | Verdict |
|---|---|---|
| Order 3, three moving blocks | 21 | undecided |
| Order 3, two moving blocks | 20 | undecided |
| Order 2, rank four | 18 | undecided |
| Order 2, rank three | 18 | undecided |
| Order 2, rank two | 18 | undecided |
| No symmetry assumed (two starts) | 19 | undecided |

None of the 72 subdivisions was exhausted. The only control was easy: rebuilding the 28 from 19 kept lines. Our
reading: a search that never passed 21 lines, although a 28 exists, says nothing about 29 either way.

### 2.10 The public 65-qubit codes as a guide (Codex; structure rechecked)

At 11 checks the six-tag product gives at most 42 (7 lines in 7 bits, times 6), yet two public codes reach
[[65,54,4]]:
- one in the same deposit as the base (Mohamed Farhan S., doi:10.5281/zenodo.23295497, 11 October 2026);
- one by Michel de Messieres ("Qubit stabilizer codes improving lower bounds in M. Grassl's code table (v2)",
  doi:10.5281/zenodo.23481970, 19 October 2026, CC BY 4.0). That record credits the first [[65,54,4]] to Farhan and
  says "our [[65,54,4]] is a different code with the same parameters".

Codex found the following. Our own subspace search and the order-9 map were rechecked with our programs, but the
files were not compared with the deposits.

- **Structure.**
  - Quotienting by one particular 2-dimensional subspace turns each 65 into the 28 base lines, each taken twice,
    plus nine single lines.
  - Each 65 is two fixed lines plus seven cycles of nine under a map of order 9 (65 = 2 + 7 x 9).
  - The symmetry groups have orders 108 and 36.
- **Proved impossible (Codex):**
  - 28 balanced groups of six plus five of the nine projected singles (173), whatever the singles' new labels. The
    nine singles' projected wedges have rank 8, and the only balanced subsets are the empty set and all nine.
  - 28 groups of six plus all nine singles with their 11-bit images kept (177).
- **Restricted doubling.** A two-bit doubling that keeps every projected line among the original lines gives at
  most [[130,117,4]] and [[128,115,4]], sizes already known.
- **The table's [[64,53,4]]** is an algebraic code of another kind (symmetry order 24,192).

### 2.11 Other families at 13 checks with nothing above the known sizes

- Unions of orbits of cyclic groups: order 23 gave 138 (not complete), order 65 gave 130, order 89 gave 89.
- SL(2,8) and SL(2,16) with extra untouched bits gave 168 (the control; not complete).
- 188 matrix modules of SL(2,q), q = 4, 8, 16, 32, at 6 to 13 checks (complete) gave only the family 6, 28, 120
  (and 2 x 28, 121).
- 55 formula structures at 9 to 13 checks found the known 28 and 168 as controls and nothing larger. A few cases ran
  out of time.

Source note, part 2: `cap-products\README.md` (sections "Searches for 171", "Searches for 172 and more",
"Past 172: what was tried for 173 and 174", "Typed tag sets", "Searches that found nothing above the known sizes",
"The two undecided 173 candidates"); `open173-sources\Past-172-RESULTS.md` (2.2, copied read-only from Codex's
folder); `cap-products\repgen.cs` lines 180-195 (pool definitions);
`prior\codex-rebuild173-2026-12-28\v2\RESULT.md` and `v2\COVERAGE.csv` (2.7, 2.9, 2.10);
`prior\codex-rebuild173-2026-12-28\check\RESULT.md` (our recheck);
`prior\codex-robinson-hybrid-2026-12-28\hybrid-README.md`, `pi\geometry-README.md`, `next173\*` (2.8);
`code-factory\BOARD.md` entries 1:31 AM (+8), 1:41 AM (exchange), 11:40 AM, 12:09 PM, 12:30 PM and 1:05 PM
(Codex's other layouts), 4:43 PM (11 free points), 5:59 PM (literature reading); `code-factory\map\inputs\
tracks\FRONTIER\RESULT.md`; `literature\reports\Distance 4 quantum code literature.md`;
`cap-products\for-codex-173\REDO-AFTER-CPU3.md` (K. Kim; the 42 bound's sources);
`cap-products\gen\out_small_t2_s4.txt` and `gen\out_g4_undecided8.txt` (the 227 gain-4 rows);
`cap-products\gen\out_g5_t2_retry.txt` (the 22 retries of the two hard rows); Codex's `search173\pending.txt`,
`pending.out` and `README.md` (copies in `publish\open173-sources\search173\`); our rerun in
`publish\open173-rerun\`; the public pages arxiv.org/abs/1804.02468, zenodo.org/api/records/23295497 and
zenodo.org/api/records/23481970 (read 28 Dec 2026).

## 3. Proved impossible, against searched and not found

Every statement here assumes a **pure** code. An impure [[173,160,4]] or [[174,161,4]] lies outside all of it.

### 3.1 Proved (inside the stated model)

| Statement | Who | Rechecked by a second program? |
|---|---|---|
| One punctured group: no zero-tag replacement of gain 3, 4 or 5 exists | ours | no |
| Two punctured groups: no zero-tag replacement of gain 3 exists | ours | no |
| Three punctured groups, gain 5, room -16 or more, two best group sets: none exists | ours | no |
| The 2 three-group gain-5 replacements at room -26.7 have no tags | ours (tagsolve) | no |
| Narrow pool `b6`, three groups: no replacement at gains 5 to 8; four groups: the 1 at gain 5 and the 51 at gain 6 have no tags, none at gains 7 and 8 | ours | no |
| Every replacement that `tagsolve` marked impossible (all lists above, and 443,242 nonzero-tag ones from Codex's lists) | ours | the solver itself was checked against plain enumeration and two SAT encodings (part 1.6) |
| From Codex's 169 and 170: no swap of up to 4 lines gives 171 to 174; from the 170, no swap of 5 lines gives 171 to 173 | ours | no |
| Releasing 1, 2 or 3 whole groups plus the four repairs in six fixed 172s, with all other columns fixed: no 173 (15,750 cases) | Codex | all 150 one-group cases by our own exhaustive search; 20 of the other 15,600 sampled |
| The two hard gain-5 rows (two punctured groups) have no tags | ours (rerun 28 Dec) and Codex | yes, two runs of one solver lineage: our `tagsolve` (384,148 and 416,648 steps) and Codex's variant (81,282 and 198,380 nodes) |
| Two punctured groups, gain 4: none of the 227 replacements at room -80 or more has tags | ours | no |
| Nine groups changed in seven codes, sizes and projections fixed: no 173; so at least ten groups must change in that family | Codex | no |
| Movable openings, 9 to 12 groups; the "+8" model at 174 and 175; shells, resonance, open and split chains | Codex | no |
| A 29-line cap in 9 bits shares at most 12 lines with the base | ours | no |
| No 29-line cap has a symmetry of order 5, 7, 9, 17, 31, 73 or 127 | ours (orders 7, 9, 17, 31, 73, 127 and two-block 5); Codex (one-block 5, by argument) | no |
| Order 3 with one or four moving blocks, order 2 of rank one: at most 8, 17 and 18 lines | ours (four blocks); Codex (the others, by argument) | no |
| A cap of lines in 9 bits has at most 42 lines | published; Codex's own argument | no |
| 28 groups of six plus five singles of a public 65 cannot give 173; 28 groups plus all nine singles with their images kept cannot give 177 | Codex | the 65 structure only |
| Product and shortening of the 168 give only even sizes up to 162 | ours | no |

### 3.2 Searched and not found (no proof)

- Two punctured groups, gain 5: the list stopped at 9,787 replacements and is not complete.
- Three punctured groups, gain 5: complete only at room -16 or more, in two of the six group sets. At room -22 the
  list stopped early, and below room -28 nothing was listed.
- Four, five and six punctured groups, at gain 5 (173) and gain 6 (174): only Codex's 300 best rows per case from a
  sampler that can miss candidates.
- Nonzero tags on the new lines at gain 5 or 6: no complete list.
- The pools `ab6`, `ab60` and `nb1` at gain 5, and `b6` with five punctured groups above gain 3: not finished, or
  not run.
- A 29-line cap with a symmetry of order 2 (ranks 2 to 4), with a symmetry of order 3 (two or three moving
  blocks), or with no symmetry: our partial searches reached 28 and 22, and Codex's three-CPU-hour run reached 21.
  None of these is calibrated.
- Codex's 63 partial arrangements in 11 classes (one group spread over several lines) are undecided.
- The general question at 173 and 174, inside or outside this construction, is open. Our literature reading found
  no publication of a 13-check distance-4 code with 171 or more qubits.

Source note, part 3: the files of the source note to part 2; `code-factory\map\SEARCHED.csv` rows
CODEX-APP REBUILD173-* and CODEX-APP Robinson pi (173), and `map\MAP.csv` rows 173/160 and 174/161 (table 3-4).

## 4. What was not tried, and the next steps (open questions)

- **Q1. Does a cap of 29 lines exist in PG(8,2)?** It would give [[174,161,4]] at once. It must share at most 12
  lines with the known 28 and, if Codex's written argument for one kind of order-5 symmetry holds (not rechecked),
  its symmetry group has order 2^a 3^b (possibly 1).
  - A first step was written as a plan on 28 December, and the record shows no run of it: build a second,
    different search (local search with restarts, no symmetry assumed) and measure how often it reaches the known
    28 from nothing.
  - Only a method that reaches 28 in a fair share of restarts should be spent on 29, including with the open
    symmetry types imposed.
  - A method that stays below 27 says nothing about 29.
- **Q2. Is there a repair of the 168 with gain 5?** Open parts:
  - two punctured groups (the list is incomplete);
  - three punctured groups below room -16 in the other four group sets;
  - four to six punctured groups (only sampled);
  - new lines with nonzero tags;
  - the pools `ab6`, `ab60` and `nb1`.

  The room score is not a gate (the 171s were found at +8.6), so the record's advice is to list every replacement
  and let the exact solver decide, with at least 20,000 steps, and to retry "undecided" rows in other positions.
- **Q3. Repairs of a 172 that also re-tag the kept groups.** The 15,750 release cases kept every other column fixed.
  Codex states as open: re-tagging the groups that were kept, moving the bridges, and a different starting matrix.
  Its nine-group result says at least ten groups must change when group sizes and projected lines stay fixed.
- **Q4. The family between the public 65s and the 172s** (planned, exact, not run):
  - keep nine, then eight, then seven of a 65's single qubits, each with its 9-bit image and any 4-bit labels;
  - keep the 28 groups with the six tags, but let up to four group sites be left out, so that the total is at
    least 173;
  - keep the three cap and wedge conditions.

  For fixed left-out sites the wedge condition is linear in the labels. Controls: the 65's own labels must give the
  65 back, and a 172's seven extra qubits must give a 172 back. Also open: all nine singles with changed 11-bit
  images (177).
- **Q5. Rings of nine at 13 checks** (planned, not run): 172 = 1 + 19 x 9, 173 = 2 + 19 x 9, 174 = 3 + 19 x 9.
  - The control comes first: with a 65's own order-9 map on 11 bits, recover a 65 from nothing. Our own order-9
    search at 11 checks (not complete) stopped at 56, although the 65s have this symmetry, so it would not pass.
  - Then list the ways a map of order 9 can act on 13 bits while acting as the 65's map on 11 of them, and search
    for 19 rings plus 1, 2 or 3 fixed lines.
  - A literature reading (not rechecked) found published distance-4 constructions with a map of order 9 at 9, 11
    and 12 checks ([[10,2,4]], [[19,10,4]], [[21,12,4]], [[28,19,4]], and Glynn's 126-cap behind [[126,114,4]]),
    and none at 13.
- **Q6. The undecided cases.** For 173 there are Codex's 63 partial arrangements of 2.8. There are also the 3,335
  undecided nonzero-tag rows of gain 3 or more from Codex's lists (2.4): 3,333 of them were judged at 3,000 steps
  each, and 2 at a million.
  The two hard rows of 2.1 resisted 22 runs at 300,000 steps and two 3-hour SAT runs. They closed in about seven
  minutes once our solver's limit was raised to 3,000,000. So the first thing to try on any "undecided" row is a
  larger step limit. The record's other suggestion, for SAT, is to make the model smaller first (fix more tags by
  the symmetries, or split on the groups).
- **Q7. Other product splits.** A typed set in r2 bits times a cap in 13 - r2 bits. The record lists the typed sets
  found (part 2.9) but did not study the wedge condition for typed sets other than the hexacode.
- **Q8. Sources not read** (paywalled): the body of Li, Fu, Guo, Li (Quantum Inf. Process. 15, 2016); Tonchev,
  "Quantum codes from caps" (Discrete Math. 308, 2008); Li and Li 2004; Fu et al. 2015; Guo et al. 2017.

Source note, part 4: `cap-products\for-codex-173\REDO-AFTER-CPU3.md` (Q1, Q4, Q5 and the literature reading);
`cap-products\README.md` (lessons on the room score and on "undecided"; the SAT note; order-9 search results);
`prior\codex-rebuild173-2026-12-28\v2\RESULT.md` (Q3, Q4); `code-factory\BOARD.md` 5:12 PM (the order-9
observation, marked unverified there); `literature\reports\Distance 4 quantum code literature.md` (Q8).

## 5. Files a reader needs

Paths are those of the project record. In this repository the tools are in `tools/` and the base and symmetry files
in `data/`; the code files themselves are published with the possibly new codes (see the README). Check files
hold 13 check strings of I, X, Y and Z. `lines.txt` holds the same code as lines "x,z" of 13-bit numbers.
`lines_to_checks.py` converts between the two. All hashes were recomputed on 28 December 2026 and match the
`SHA256SUMS.txt` files.

| File | What it is | SHA-256 |
|---|---|---|
| `cap-products\found171\code1\n171_k158_d4.txt` | [[171,158,4]] code 1, check strings | 40c9778ed8d06472a56d3688fd89c57d2a2250466d7018a3e6fef0f109f87fe0 |
| `cap-products\found171\code2\n171_k158_d4.txt` | [[171,158,4]] code 2 | c974f79f78345ac983a6c7f1e2b6ac0f5f3c7c1fd1ffcfb11dc2ccd1830f5ca1 |
| `cap-products\found171\code3\n171_k158_d4.txt` | [[171,158,4]] code 3 | 6302467593db10be8943dea4601d9c47ec40cce800dec3f8fca0b7a0f8f5bfe3 |
| `cap-products\found171\code1\lines.txt` | code 1 as lines | 06080068bdd2b153ab95d9d051f0fe79a4bdbf1fa09696e15af2d6d75fd48bdc |
| `cap-products\found171\code2\lines.txt` | code 2 as lines | 330a07f74317a75ff33cf1c817ebc69cd701d415966bda43e7c9a620b035fa41 |
| `cap-products\found171\code3\lines.txt` | code 3 as lines | d76f9b5d4f8087b4e715341eb022cea55684506756e738e84d61ea4dafffaf8b |
| `cap-products\found171\replacements.txt` | the three replacements (punctured groups 1, 2, 5; the six new lines) | 98aed658eeba248cdb4fd279c667278eb25674beead9f63883c169fc803826ff |
| `cap-products\found172\code1\n172_k159_d4.txt` | [[172,159,4]] code 1, check strings | 3e8335d98c2c375f397ba07d8d4036a2ad5bc08364cd90cc62201e5f4298109a |
| `cap-products\found172\code2\n172_k159_d4.txt` | [[172,159,4]] code 2 | b72b528443cf32c9533a0701b7c2924218a2ee756654314d39bf0b41f091e44b |
| `cap-products\found172\code3\n172_k159_d4.txt` | [[172,159,4]] code 3 | d9ec5ee8e45c21284a105b7e6768954e376c2a03a46dfec077368c0148d093d0 |
| `cap-products\found172\code1\lines.txt` | code 1 as lines | c8ad2149d94093a7e110315c685349295f06cdf2f14a65dd16d146d0c5c14a31 |
| `cap-products\found172\code2\lines.txt` | code 2 as lines | b377f4db8fea68442df8f02dfbcd21fdd773ccc651bd7266d13b6b6555aea240 |
| `cap-products\found172\code3\lines.txt` | code 3 as lines | 2bd76eda0b08b25207036ae87fbbb661e9329d1b3377f2e19d219f65dd20816d |
| `cap-products\found172\replacements.txt` | the three replacements (punctured groups 1, 5, 10; the seven new lines) | e171149eef724fb51d841b873630021d8f0afac156c137637b4df773a9c0e48f |
| `cap-products\tags\base28.txt` | the 28 base lines in 9 bits, in group order (from the Farhan deposit, CC BY 4.0) | b4eb2601639963f422c75d3acfb7f1d38db9dcd70b90e7d20663e48280ca3b23 |
| `cap-products\found171\brute_check.py` (same file in `found172\`) | stand-alone check of all errors on 1 to 3 qubits | 53eb730dc0a6f29a567fcf87f7631cbe1f299c77a09b0c4ae936ce069e328ce4 |

Tools, for anyone who wants to rerun or extend the searches:

| File | SHA-256 |
|---|---|
| `cap-products\repgen.cs` | 6ad7d88afcffd91e897b443e7b8377952ae7b309d9875194a65b57b43aa8c852 |
| `cap-products\tagsolve.cs` | 64696fe96a9cd72f0519f0608c0710f94d8a00a3b63ef9e117244499e02a9bbb |
| `cap-products\tag_rank.py` | 14f59181f1edce08ea0f8509be6c654357f8e3b4595c61c3cb248a18b3774478 |
| `cap-products\lines_to_checks.py` | 08fdeb4ec18db2dcb9d485cecdaea87b4b4b33c75c3a0b161b80a3ae5bc9d1bb |
| `cap-products\capgeom.py` | 0503d327148d82a30cd56350b3dea50cb53a09c6125bf3b57a299a50b6fc2211 |
| `cap-products\groups\aut_q28.txt` (four generators of the 1,512 symmetries) | 72defcfb69207fd66ca74f9e23418267a3eee9aa056a07aa8f264b5d3a1d4359 |

Codex's two further [[172,159,4]] matrices (record files):

| File | SHA-256 |
|---|---|
| `prior\codex-robinson-hybrid-2026-12-28\hybrid172.txt` | 0bb8582ea5f548faf8677e97ece19803cc5acdb0195e1519c36195ddf755cd9f |
| `prior\codex-robinson-hybrid-2026-12-28\pi\pi172.txt` | ca6a786433721c4ca2cf04f3489ea81cc26afd06e1bec320c1f0322c9c5d03c2 |

Source note, part 5: `cap-products\found171\SHA256SUMS.txt`, `cap-products\found172\SHA256SUMS.txt`,
`prior\codex-robinson-hybrid-2026-12-28\SOURCE.txt`, `pi\SOURCE.txt`; hashes recomputed with sha256sum on
28 December 2026; `code-factory\for-code-factory\publish\PUBLISH-INVENTORY.csv` rows 171/158/4 and 172/159/4
("include").
