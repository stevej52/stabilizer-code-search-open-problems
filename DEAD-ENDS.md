# Dead ends: what the code factory searched and did not find (24 to 28 December 2026)

Written 28 December 2026 and released 29 December 2026. Nothing here is a claim of a new code.

Source notes name files of the project's working record (paths relative to it). That record is not
published as a whole; the notes are kept so that each statement can be traced, and the files that matter for
rerunning the searches are in this repository (`tools/`, `data/`) or in the code repositories named in the README.

This file lists every search for qubit stabilizer codes [[n,k,d]] that we ran from 24 to 28 December 2026 and that
found nothing, or found only codes that later turned out to follow from published codes. It is written so that
someone else can skip these searches or do them better. The searches were run by AI coding agents (several sessions of OpenAI's Codex
and Google's Gemini, plus helpers of Anthropic's Claude), on one desktop (12 cores, 24 threads, 128 GB, one NVIDIA RTX 5070), one
Linux server (26 CPU lanes) and one laptop. Every distance quoted here was checked by at least one exact program.

The search for [[173,160,4]] (and the two 171 and 172 constructions it starts from) is written up separately in
`OPEN-173.md`. This file only points to it.

## 1. What we learned about where not to look

1. **Most places just above the public table at n <= 256 are reached by cutting down a published longer code.**
   Of the 303 places that were our candidates at some point on 28 December, 99 were removed: 83 by testing whether
   a published code reaches the place (deleting sites by Rains' puncture-code rule, adding checks, or Construction X),
   and 16 by reading the literature. The parents that did the striking: Tang, Wang and Ding's classical
   [257,241,8] over GF(4) (arXiv 2106.07840, Example 11; quantum [[257,225,8]] by the standard construction),
   Edel's twisted [[512,474,7]], QArena submissions #17 ([[455,431,5]]), #18 ([[244,222,5]], [[342,320,5]]) and
   #21 ([[245,223,5]]), Crick's [[255,233,5]], Galindo et al.'s [[255,213,8]] (arXiv 2612.11065), Volokitin's
   [[164,144,5]], the public BCH [[255,231,5]] and the table's own [[256,222,7]] and [[241,217,5]]. A search near
   these parents mostly rebuilds what they already give. As the project's coordination notes put it for two of them (248/210/7 and
   234/196/7): "the makers' codes cost hours; the published parent gives them in minutes".
2. **Look a place up first, in a map, before searching it.** On 28 December at 1:30 PM we started a map of every
   place n <= 256 (33,152 places). It lists for each place the table value, every published or derived value
   (standard rules applied to stated public codes and to published long parents), our own codes and which
   searches covered it. At its 17th pass: 3,796 places closed (the best known value meets the upper bound), 4,018
   where the table is already beaten by a published or derived code, 11,199 searched, 13,935 never searched, 89
   of our own holds plus 115 that follow from them, and 321 of our codes "not published, not new". Almost all
   wasted search time came before the map existed.
3. **Large random samples of big recipe classes gave almost nothing.** The maker sweeps of Sections 4.2 to 4.7
   tested about 99 million recipes (our sum of the counts quoted there). They reached nine places above the table:
   254/224/6, 242/216/6, 102/72/7, 126/94/7, 256/226/7, 234/196/7 and 248/210/7, all later struck (Section 3), and
   two that still stand on hold, [[218,176,8]] (PRODUCE3) and [[255,219,7]] (G-TWIST2; it now also follows from
   another of our holds). The cyclic sweep, the deepest quasi-cyclic sweep, the server production line and the
   laptop runs found nothing at all. Complete censuses of a whole family (Section 4.9) were more useful: they either
   give the code or prove the family has none.
4. **Exhaustive tree searches at small n cannot finish.** Estimates for [[18..22, k, 5..6]] run from 3.5e15 to
   1.25e27 years on the server (Section 4.1).
5. **Every find was one step above the table, and none was wrong.** No find was struck because its distance was
   wrong; every one was struck because a published code already reached it. The audit of 27 December found the
   same for the ten codes it reviewed: each was exactly one step above the table's lower value, none jumped by two.
6. **One outside search that says "not found" is weak evidence.** The parents that struck 254/224 (the CertBounds
   repository), 126/94 (a table in a 2026 journal paper) and 256/226 and 102/72 (an example inside a 2021 paper on
   classical codes) were each found only by a later, deeper search, and one outside search cited two DOIs that do
   not exist. Several deciding facts sat in repositories and tables (CertBounds, QArena entries, Edel's table of
   twisted codes) rather than in paper abstracts.
7. **"Unclear" is not "covered", and a parent's identity must be proved.** One map rule counted "unclear" as
   "already beaten" and mislabelled twelve places; another assumed our local [[255,233,5]] parent was Crick's code
   (the two have 514,641 and 511,071 weight-five logical operators, so they are different codes).

Sources: `code-factory\review\LOOKBACK-2026-12-28.md`, `review\REVIEW-DATA.md`, `map\MAP-STATE.md` (17th pass),
`quantum-code-record\AUDIT 2026-12-27 - how we got to 22 codes and how to do the next round better.md`.

## 2. How to read the entries

- **Proved (within the method):** every member of a stated finite family was decided, or a written argument rules
  the family out. It says nothing about codes outside that family.
- **Searched, not found:** a sample, a bounded run, or a search without a complete list. It proves nothing.
- A "class" or "recipe class" is a numbered family of codes made by one maker program at one (n, k). "Complete"
  means every number in the class was tested. "Sampled" means a fixed quota of draws spread over the class (in
  SWEEP1, for example, 1,024 draws per class).
- "Broken" means a logical operator lighter than the wanted distance was found and checked.
- "Follows from published work" or "not published, not new": a published code gives it by standard rules, but no
  one has stated the code at that place. We keep these codes and release them with that label.
- Times are the agent's working minutes from the coordination notes, or the run seconds the program printed. Agent-minutes
  add up parallel agents, so two at once count twice.

## 3. Finds that were struck (and the published code that gives each)

| find | search that made it | why struck | struck by |
|---|---|---|---|
| [[254,224,6]], 3 matrices | MAKERS2 (quasi-cyclic and quasi-twisted, index 2) | already public: CertBounds (23 Dec 2026) lists [[254,225,6]], which contains 254/224 | outside search, 34 min after the find |
| [[242,216,6]], 60 equivalent matrices | MAKERS3 (Construction X) | the table's [[241,217,5]] plus one site by the one-site extension of Dastbasteh and Lisonek (WCC 2024, Thm 6(i)); rebuilt with exact distance 6 | outside search, then a rebuild |
| [[126,94,7]] | QUASI2 | printed: Zhang, Li and Xing, Chin. Phys. B 35(4) 040303 (2026), Table 1 | reading the paper |
| [[102,72,7]] and [[256,226,7]] | QUASI2 and CONSX2 | follow from Tang-Wang-Ding [257,241,8]_4 by shortening; the same parent gives 206 places above the table (27 public, 179 follow) | reading the paper's table, 133 to 138 min after the find |
| 8 places at 24 checks, d = 5 (242/218 to 253/229) | PARENT1 (cyclic parents) and G-PARENT | 244/220/5 public (QArena #18); the other 7 follow from QArena #17 [[455,431,5]] by Rains shortening | outside search, 96 min |
| [[234,196,7]] | QUASI4 (its own [[273,235,7]] parent) | follows from Edel's twisted [[512,474,7]] (Bierbrauer-Edel table, line 1045) | 142 min |
| [[248,210,7]], 22 matrices; 2,126 more at 248/210 | G-TWIST3 and PRODUCE3 | the same Edel parent | 143 min; the 2,126 by the map at intake |
| 13 even lengths 230 to 254 with k = n - 38, d = 7 | PARENT2 (Edel's table as parents) | the same Edel row | by construction |
| [[238,214,5]] | 26 Dec wave, PARENT1, G-PARENT | the public BCH [[255,231,5]] with 17 sites deleted | at once |
| 53 places at 23 checks, d = 5 | PARENT2 (its own [[315,292,5]] parent) | all 53 follow from QArena's [[342,320,5]] (one of them stated in entry #18) | 125 to 149 min |
| 12 places [[n,n-22,5]], n = 173, 177, 179, 181, 183, 185, 193, 195, 197, 199, 201, 215 | CENSUS1 | follow from Crick's [[255,233,5]] and from QArena #21's [[245,223,5]] by shortening | map route test |
| 195/153/8, 199/157/8, 203/161/8, 207/165/8 and 7 derived places at d = 8 | CENSUS1, LONG1 | Galindo et al.'s [[255,213,8]] (arXiv 2612.11065) by shortening | map route test |
| [[225,203,5]] | CENSUS1, ARITH-GRID | Crick's [[255,233,5]] | map route test |
| [[133,112,5]] | ARITH-RING | Volokitin's [[164,144,5]]: delete 31 sites, giving [[133,113,5]], then add one check | map route test |
| 221/185/7, 222/186/7, 223/187/7 (and 222/185, 223/186) | CHORD1, CENSUS1 | Construction X (Ezerman et al., arXiv 2405.15057, Thm III.4) on the table's [[256,222,7]] (2009) | map route test |
| [[136,96,8]] | CENSUS1, LONG1 | printed: Zhang-Li-Xing (2026), example (3) and Table 1 | reading the paper |
| [[195,147,9]] | ARITH-SEAM | listed at 9 by CertBounds (23 Dec 2026) | lookup |
| 23 entries the arithmetic tracks called "not published, not new" (for example 57/18/10, 99/56/9, 255/212/8, 255/213/8, 255/216/7) | ARITH tracks | already listed at the place (de Messieres, nondoli11, Galindo, Demin), so published | map lookup |

From the distance-4 work of 24 to 26 December (Section 4.10): [[53,42,4]], [[57,46,4]], [[58,47,4]] (Zenodo
10.5281/zenodo.25250682) and [[60,49,4]] (Zenodo 10.5281/zenodo.23481970) were already public; the even sizes 122,
124 and 128 to 162 at 13 checks follow from the public 28-line code times the six hexacode tags (generalized
concatenation, Grassl-Shor-Zeng, arXiv 0905.0428) and shortening; 25 more sizes were rebuilt from public codes by
quantum Construction X or added lines. From the 26 December wave: [[78,0,20]], [[81,0,20]] and [[91,0,22]] equal
Seneviratne and Ezerman (arXiv 2105.12685, 2105.13021); 6 of 20 "above the table" cells were already in two public
GitHub lists (omar7550, 8 Dec 2026; thomasabirached1, 21 Nov 2026); 13 distance-5 cells were cut-downs of
Volokitin's public [[164,144,5]], [[207,185,5]] and [[210,188,5]].

Sources: `review\REVIEW-DATA.md` (b), `ledger\README.md`, `map\MAP-STATE.md` (passes 3 to 17),
`cap-products\README.md` ("What is already published"), `codex-wave\BOARD.md` (26 Dec).

## 4. Dead ends, grouped by method

### 4.1 Exhaustive tree search at small n

- **Targets:** [[19,7,5]], [[20,8,5]], [[21,9,5]], [[22,10,5]], [[18,4,6]], [[19,4,6]], [[19,5,6]].
- **Method:** a depth-first search over plane layouts (one tree per target), run on the server before the factory.
- **Searched:** 14.7 trillion steps, no candidate; stopped on 28 December at 4:30 AM. A separate job (SCANSIZE,
  14 min) estimated the size of each tree by random dives: log10 of the node count is 30.33 ([[18,4,6]]) to 42.63
  ([[22,10,5]]); share done at most 7e-18 per cent; server time left 3.46e15 to 1.25e27 years. Lower bounds that
  count only part of each tree: none can finish within a year ([[19,5,6]]), 16,600 years ([[18,4,6]]) or 500
  million years ([[19,4,6]]). 11 small controls came within 1.90 per cent of complete counts.
- **Result:** nothing found. Proved: nothing about the codes. Proved (as an estimate with stated lower bounds): the
  trees cannot be finished this way. Needed instead: a way to remove whole groups of layouts at once.
- The same holds at distance 4: exhausting a search for [[37,27,4]] (10 checks) would take about 1.3e43 days and
  for [[23,14,4]] (9 checks) about 1.1e15 days on eight threads, in the smaller of two estimates (the one that
  assumes purity; FRONTIER2, Section 4.10). These estimate exhaustion, not the time to a first solution.

Source: `map\inputs\tracks\SCANSIZE\RESULT.md`, `review\TRACKS.csv`.

### 4.2 Cyclic and level-set makers on open places

**SWEEP1** (Codex, 134 min; 5,925.80 s active, four CPU lanes).
- Targets: the open classes of the target list (1,024 through 36 checks) reachable by cyclic codes (127 lengths)
  and level-set codes (8 lengths, up to 256), at the target distance of the list.
- Searched: 5,167,144 candidates in 166 of 292 eligible classes (31 complete, 135 sampled); 126 classes untouched
  (4,727,199 planned trials; the untouched classes hold 1.58e15 recipes). All classes through 30 checks were
  covered, plus three at 31.
- Result: 0 reached the target. Proved: none of the 31 complete classes contains a code at the target distance.
  The 135 sampled classes prove nothing.

**LINE2** (Codex, 148 min; 5,536 s of production).
- Target: cyclic [[37,0]] at 37 checks (first class of the 37 to 46 check band).
- Searched: the whole class, 786,435 candidates, all broken. 350 classes at 37 to 46 checks untouched (3,528,856
  planned trials; 1.29e18 recipes before sampling).
- Result: proved: that one class has no code at the target. Nothing else.

**GUIDED** (Codex, 44 min). A method test, not a search of open places: guided walks inside cyclic classes
(bit edits, blocks, period and symmetry constraints) against blind random draws, at (63,32), (62,31) and (93,58).
Out of 300 starts per method: first walk 8 hits, alternate walk 7, blind 5; paired sign test p = 0.29 and 0.39. No
advantage shown, so the walk was not used for production. Small (15,5) enumerated completely (567 recipes).

**FAMILIES** (Codex, 21 min). Descendants of 22 of our held codes by the standard steps and by removing groups of
sites. 18,111 children at 2,787 places; 874 land on 26 open places and all fall short (666 have a weight-3 logical
where 4 is needed; 208 have distance 4 where 5 is needed). For the twelve large parents, removals are exact only
through 10 sites. Proved (as the agent states it): from those twelve, direct site removal cannot reach any of the
214 listed open distance-4 places through 172. This does not settle other constructions or distance-5 goals.

Sources: `map\inputs\tracks\SWEEP1\`, `LINE2\`, `GUIDED\`, `FAMILIES\RESULT.md`.

### 4.3 Quasi-cyclic and quasi-twisted codes

**MAKERS2** (Codex, 133 min; 3,103.81 s). Index 2 and 3 quasi-cyclic and quasi-twisted codes plus circulant graph
codes, n 1 to 256, 1 to 40 checks: 5,259,466 tested, 15 classes complete, 2,099 sampled. Only find: three matrices
at [[254,224,6]], already public (Section 3). Proved: the 15 complete classes hold nothing else at their targets.

**QUASI2** (Codex, 121 min; 5,568 s). Followed up the 254/224 hits: 666 classes sampled, 5,391,096 fresh tests. Finds
[[102,72,7]] and [[126,94,7]], both struck (Section 3). At n = 254 it reports that every recipe of the GF(4) book at
k = 226 has an error of weight <= 5, and the two-seed additive book fails at k = 225, 226 (d 6), 217 to 219 (d 7) and
231 to 233 (d 5). The one-seed additive book: 16,384 trials at k = 225 and 8,192 at k = 226, nothing. All samples.

**QUASI3** (Codex, 118 + 9 min; 5,888 s). The deepest quasi-cyclic sweep, with a compiled filter (accepted with
limits: distance 7 only below 117 sites, distance 8 only below 99): 45,109,599 trials over 489 classes, 0
survivors. This includes 35,000 one-seed trials at 254/226 (distance 6). Five classes finished completely (20/2,
22/1, 44/30, 242/221, 242/222) plus a complete subset at 162/145; the rest sampled. The map's note on it: more of
the same quasi-cyclic search at 256 or fewer sites "is not the plan".

**QUASI4** (Codex, 119 min). Long quasi-cyclic parents (two and three blocks, N 258 to 512, 1 to 40 checks, 14,611
classes at 170 lengths) cut down to n <= 256: 522,365 trials, no class fully enumerated. 42 places above the table:
41 already covered, and [[234,196,7]], struck (Section 3). Of 436,183 trials at 21 to 31 checks, 0 reached distance 6.

**Server production line and laptop runs** (PRODUCE1, PRODUCE2, lap01 to lap03, and the server's first sweep).
- Quasi-cyclic and Construction X recipes, strided samples of each class.
- Server: 11,881,161 recipes over 664 classes in 7,803.85 s (PRODUCE1 4,138,371; PRODUCE2 added 7,742,790), plus
  228,457 in the first production sweep (Construction X at goal 9 at 162/120, 156/114, 134/92, 192/150; quasi
  samples at 180/138 and 255/214). Laptop: lap01 148,125 (41 and 42 checks, 555.6 s), lap02 960,000 (10 to 17
  checks, 185.0 s), lap03 6,400,000 (160 classes, 18 to 30 checks, 2,645.5 s). lap01, lap02 and the 228,457
  first-sweep matrices were rebuilt on the desktop and every short witness rechecked.
- Result: 0 hits. The agent's own words: "Striding samples a class, never an exclusion."

**G-MAKER4** (Gemini, 89 min; 2,643 s). Binary symplectic quasi-cyclic codes (three forms, index 1 to 4), n 2 to
256, up to 32 checks: 452,166 candidates, 0 survivors. Of 3,027 queued places, 1,557 complete (but 1,555 of those
have no recipe in this maker at all), 329 sampled, 1,141 not reached (paused, resumable).

Sources: `map\inputs\tracks\MAKERS2\`, `QUASI2\`, `QUASI3\`, `QUASI4\`, `PRODUCE1\`, the server sweep's folder, `G-MAKER4\RESULT.md`.

### 4.4 Construction X and one-step extensions

**MAKERS3** (Codex, 136 min; 5,874.75 s). Quantum Construction X recipes (156,588 trials) and one-step extension
recipes (9,337,762 trials): 9,494,350 tested; 1,953 classes complete, 50 sampled, 3,023 untouched (7,520,549
planned tests remain). The extension recipes gave nothing; at 242/216 all 31,391 of them had a weight-4 witness.
Only find: [[242,216,6]] (60 equivalent matrices from Construction X), struck (Section 3).

**CONSX2** (Codex, 109 min; 5,628 s). Construction X classes (391 of 395 complete, 2 sampled, 1 stopped on its hit,
1 retired), 4 bare classes (complete) and 42 classes of other forms (3 complete, 39 sampled): 2,666,015 recipes over
430 places; 0 trials left in its plan. Only find: [[256,226,7]], struck. At 241/217 without added sites, 60 weight-5 witnesses; all 5,120 wider draws at five nearby distance-6
targets had witnesses of weight <= 4.

Proved: the complete classes hold no code at their targets other than the two struck finds.

Sources: `map\inputs\tracks\MAKERS3\`, `CONSX2\RESULT.md`.

### 4.5 Steane enlargement

**G-MAKER2 and G-MAKER3** (Gemini, 74 + 106 min). Steane enlargement of nested cyclic, extended cyclic and
quasi-cyclic codes (Steane 1999; Galindo, Hernando and Sastriques-Guardiola, arXiv 2612.11065), odd check counts.
- 21 to 31 checks, wanted distance 5 to 8: 194,950 candidates in 2,083.7 s; 516 places (206 complete, 310 sampled);
  0 survivors; 6 came one short (for example [[127,104,5]], [[219,198,4]], [[254,233,4]]).
- 33 to 43 checks, wanted 7 and 8: 194,036 candidates in 3,456.9 s; 303 places (107 finished, 196 sampled); 0.
- 25 to 31 checks again with partial basis splitting inside quasi-cyclic charts: 109,220 candidates in 1,209.5 s;
  387 places; 0.
- Not built: repeated-root even-period chains, so 554 odd-check places have no recipe in this maker at all.

Source: `map\inputs\tracks\G-MAKER2\RESULT.md`, `RESULT3.md`.

### 4.6 Additive twisted codes (Dastbasteh thesis, chapter 3)

**G-TWIST, G-TWIST2, G-TWIST3** (Gemini, 89 + 98 + 86 min) and **PRODUCE3** (server, 202 min).
- Up to 32 checks, chapter-3 twisted codes and their one-site extensions: all 371 eligible places (270 complete,
  101 sampled), 498,701 tested, 0 at the wanted distance (in the first run, the 217 that passed the filter all had
  exactly one less).
- Two added sites: 89 places (54 complete, 35 sampled), 200,842 candidates, 0.
- 33 to 40 checks, wanted 7 and 8: 106 of 133 places, 33,044 candidates; one pending case became a [[255,219,7]]
  (still on hold; the map now derives it from our [[255,220,7]], found later by the arithmetic track).
- Around 255/219: 61,818 candidates; 13 more [[255,219,7]] matrices; 22 at [[248,210,7]] (struck). In this family,
  8 neighbouring places are proved empty (255/220 to 222, 254/218 to 219, 255/216 to 218), 254/220 is complete (all
  10 broken), and 19 of 27 warning-only places are complete with 0 hits.
- Server, 200 to 256 sites, 33 to 44 checks: 2,639,343 recipes in 3,633 s; at all 28 clear places 100 per cent
  broke below the wanted distance. It gave the standing [[218,176,8]] and the struck 248/210 run.
- Of the 3,027 target places up to 32 checks, 2,656 have no admissible recipe in this family at all.

Sources: `map\inputs\tracks\G-TWIST\RESULT.md`, `RESULT2.md`, `RESULT3.md`, `PRODUCE1\RESULT.md` (PRODUCE3 part).

### 4.7 Two-dimensional cyclic (abelian grid) codes

**G-MAKER** (Gemini, 117 min; 8,592 s wall). GF(4) additive codes invariant under Z_a x Z_b on 28 grids whose sides
share a factor (5x5 to 7x35), up to 30 checks (coprime grids are ordinary cyclic codes and were left out):
1,045,735 candidates in 366 classes (80 complete, 286 sampled); 0 at the wanted distance. Proved: nothing at the
targets in the 80 complete classes (42 of them have no candidate at all).

Source: `map\inputs\tracks\G-MAKER\RESULT.md`, `RESULT2.md`.

### 4.8 Exchanging sites in held codes

**EXCHANGE** (Codex, 21 min). Delete 0 to 3 sites and insert 1 to 4, on parents of 59, 107, 170, 22, 36, 60, 110
sites and our three 172s, aiming one or two sites longer (60, 108 then 109, 171 or 172, 23, 37, 61, 111, 173):
2,812,235 trials, all misses. All deletion sets through three were covered on each miss; the rest was sampled.
Weakness: the three requested controls (59, 107, 170) failed at the first step and only a separate 21-to-22 control
passed, so these misses mean little. "No global exclusion follows."
A "stronger" pass (raise d from 4 to 5 at 47 of 706 places, 12 to 20 checks) ran 168,960 trials on CPU and the
RTX 5070; best [[24,11,4]], shortest harmful words from 233 down to 50, still distance 4.

Source: `map\inputs\tracks\EXCHANGE\RESULT.md`.

### 4.9 Long parents cut down to 256 sites or fewer (complete censuses)

These searches list a whole family of long codes exactly, then cut them down. They found many places above the
table, but almost all follow from published parents (Section 3). What each proves about its family:

- **PARENT1** (Codex, 116 min): every GF(4)-linear cyclic Hermitian code of odd length 257 to 1025 with up to 20
  check symbols: 86,134,829 codes, 467,016 classes, all with exact distance. Proved: only the Tang-Wang-Ding 257
  parent reaches 8; no other reaches 8, none reaches more. 367 places above the table: 178 listed elsewhere, 181
  follow from published parents, 8 later struck. Also: Roth and Zeh's classical [455,443,5] gives four 12-check
  instances, and all four fail Hermitian self-orthogonality.
- **G-PARENT** (Gemini, 206 min): every omega-constacyclic GF(4) code of length 257 to 1025 with a Hermitian
  self-orthogonal small side, up to 20 checks: 8,355 classes. Proved: the largest distance is 6 (d >= 7: 0). 59
  places above the table, all public or following from published parents (Section 3).
- **G-PARENT2** (Gemini, 154 min, server): all such parents at N = 273, 327, 657 with 21 to 27 check symbols:
  1,010,800 ideals, 27,358 classes, every class decided for d >= 7. 327 has none; 657 only at 27; 273 gives four
  [[273,231,8]]. Descent (from the top 150 to 300 parents only, so not complete) gave 66 places above the table, and
  none new for the map: 17 were already our holds, 3 follow from one of them, the rest public.
- **PARENT2** (Codex, 126 min): (A) all 578 rows of Edel's twisted-code table up to 48 checks and length 1025 as
  parents, exact distances (142 exceed the printed bounds); 203 places, 189 listed, 14 implied by Edel's rows;
  22,143 parent-and-length cases unresolved. (B) additive (not GF(4)-linear) cyclic codes of odd length 257 to 511:
  all 1,019,274,129 classes through 26 checks have exact distances; first unfinished rank 27. Its 53 holds were
  struck (QArena #18).
- **CAND3** (Codex, 60 min): all 784,911 zero sets of cyclic GF(4) codes of length 255 with 15 check symbols.
  Proved: only one family reaches distance 7 (giving [[256,226,7]] with one added site, struck); no survivors at 14
  checks; at 16 checks the two families have distances 8 and 7, and neither works with 0 or 1 added site.
- **LONG1** (helper, server, 61 min to its report; paused at 4:21 PM): cyclic and omega-twisted GF(4) codes of
  odd length 257 to 1025 with 21 to 24 check symbols: 922,873 classes decided at the report, length 765 still
  running (the checkpoint row: 2,401,206 classes at depth 7, "6,378 LARGE classes not run"; the run's own report says
  those 6,378 were done by a "wide key" extension, and the record does not settle which is right). Cut lists exhaustive only when the puncture space has dimension 32 or less, otherwise sampled. 123
  places above the table, 98 already listed; its other 25 are holds.
- **G-LEADS and G-LEADS2** (Gemini, 60 + 50 min, reading): 126 leads from printed weight enumerators in 20 papers
  (68 open sources read in full), and 160 printed codes of length 257 to 320 (152 rebuildable). None at 256 sites or
  fewer beats the table; among the near parents only the Tang-Wang-Ding 257 parent gives anything by standard
  rules. G-LEADS2 also argued that printed codes at 259 sites or more lose too many sites to reach a hold, but the
  coordinating agent found the yardstick in its order wrong, so that part is not relied on here.

Lesson from these: near the top of the range, the gains come from zero-cost shortening of long parents, and the long
parents that matter are mostly published. A census of a new long family is worth doing only if it is checked against
published parents (the map's shortening engine) before any distance proofs are spent.

Sources: `map\inputs\tracks\PARENT1\`, `G-PARENT\`, `G-PARENT2\GPARENT2-RESULT.md`, `PARENT2\`, `CAND3\`,
`G-LEADS\RESULT.md`, `RESULT2.md`, `candidates\long1\RESULT.md`, `BOARD.md` (4:08 PM).

### 4.10 Distance 4 at 9 to 13 checks (24 to 28 December)

The laptop and desktop searches of 24 and 25 December, the 26 December wave and two factory jobs. A code with n
qubits, r checks and distance 4 is treated as n "lines" in a space of r bits (the cap picture of `capgeom.py`).
The searches for 171, 172 and 173 qubits at 13 checks, and their tools (`tagsolve`, `repgen`), are in `OPEN-173.md`.

- **Formula families** (55 structures at 9 to 13 checks): controls found the known 28 and 168; nothing above the
  known sizes; a few cases ran out of time. Searched, not found.
- **Matrix modules of SL(2,q), q = 4, 8, 16, 32** (188 modules, 6 to 13 checks): complete. Only one family appears
  (6, 28, 2 x 28, 120, 121 lines). Proved within the family.
- **Unions of orbits of rotation groups** (largest union that is a cap): order 17: 17, 35, 52, 121 lines at 9 to 12
  checks, complete (at 12 checks only 120 and 121 occur, and only 120 is a code); order 11: 33 and 55, complete; order 23: 46 and 92 complete, 138 at 13 checks not complete;
  order 13: 78 at 12 checks, not complete; order 65: 65 and 130; order 89: 89; order 9: 28 at 9 and 10 checks
  (complete), 56 at 11 (not complete); orders 31, 33, 35, 39, 45, 51, 91, 105, 117, 195, 273, 315: nothing. The
  108-symmetry group of the public 65-line code: 65 is the most, complete.
- **Swaps** (take out j lines, put in a different number with the same wedge sum; control: finds the known 167 from
  the 168): from either 168 with j = 4, nothing at 169 to 171; from the 120, nothing with j up to 4; from the public
  22-line code, nothing at 23, 25, 26, 27 with j up to 7; from the 169 and 170, nothing at 171 to 174 with j up to 4,
  complete; from the 170 with j = 5, all 1,115,034,284 sets tried, nothing at 171 to 173, complete (504 s).
- **Sub-collections:** no 111 or 113 inside the 120- and 121-line sets; no 61 to 63 inside the 65-line sets.
- **Shortening the public 168** (the 28-line code times the hexacode tags): proved, the subsets that are codes form a
  space of dimension 109 and all have even size; no subset of size 164 or 166 exists.
- **Shortening the table's [[126,114,4]]:** proved by an exact count of all 2^36 words of its small companion code:
  no subset of size 107, 109, ..., 119 or 121 to 125 is a code (an odd removed set must take an odd number from each
  of 21 groups of six, so at least 21 sites).
- **Our 59-qubit code at 11 checks** (first release): it does not fall out of either public 65-qubit code, nor of
  the public 63 or 60, by shortening. So no published route to it was found among those tried.
- **Prescribed symmetry for a cap of 29 lines in 9 bits** (which would give [[174,161,4]] by the product with the
  hexacode tags): proved, no 29-line cap shares 13 or more lines with the public 28-line base (near28, complete
  for removing 7 to 15 lines, 1.3 billion steps at 15); a cap with a symmetry of order 7 or 9 has at most 28 lines;
  order 17 (and 51, 85, 255): 17; order 31: 2. So a cap of 29 or more lines, if one exists, can have symmetries of
  order 2, 3 and one kind of 5 only. Settled by Codex's written arguments (not rechecked; see `OPEN-173.md` 2.9):
  order 5 with one block and five fixed bits gives at most 27 lines (17 found), and order 3 with one block at most 8
  (8 found); if these hold, order 5 is excluded altogether. Not completed: order 3 with three or two blocks (28 and 22
  found), order 2 (one kind tried, 24 found). The literature values:
  refereed record 22 lines, public record 28, proven ceiling 42.
- **FRONTIER** (Codex, 52 min): the "+8" two-petal exchange on the 166 and 167 parents toward [[174,161,4]] and
  [[175,162,4]]. Proved in the saved pinned affine model: all 464,270 relative orientations and all 26,104 reuse
  orientations impossible, zero undecided (496,756 keys). The unrestricted 174 and 175 questions stay open.
- **FRONTIER2** (Codex, 24 min): exchange "+2" and "+8" at 11 and 12 checks. Proved within the models: all 37
  exchange classes toward [[111,99,4]] and all 48 toward [[61,50,4]] are impossible (85 classes; 4,066,549,878 and
  152,116,636 deletion sets through six sites per gain). Also proved: from the original 121-site pool there are no
  commuting supports at 111 or 117; from the 126-site pool none at 115; a [[61,50,4]] must change at least seven
  original sites of the 59, and the same at 111 against 109. At 10 and 9 checks only size estimates (Section 4.1).
- **26 December wave, empty passes:** PROPAGATE pass 2 (72 min) settled all 210 parents for one extra check,
  Construction X and local lengthening, 14 thousand million dropped-check choices across 1,615 parents and 637,761
  punctures of the table's codes: nothing above the baseline except [[238,214,5]] (struck, Section 3). A later gap
  pass: no gain at 64 to 100 qubits. SEARCH pass 11: a partial concatenation sweep, no further gain. The audit of 27
  December: "Each family was sampled, not swept", so apart from the exact clearing-out above none of these is an
  exclusion.

Sources: `cap-products\README.md` ("Searches that found nothing above the known sizes", "Past 172", "Typed tag sets",
"What is already published"), `map\inputs\tracks\FRONTIER\`, `FRONTIER2\RESULT.md`, `codex-wave\BOARD.md`.

### 4.11 Pattern ideas suggested by Steven Joseph Johnson

Steven Joseph Johnson, who directed the work, suggested several geometric and physical patterns as code designs
(among them three of his starting ideas: the Mobius strip, the piano pattern, and Brennan's 1905 twin-gyrostat
linkage as a gear pair). The agents turned each into a precise construction, controlled it against known codes
and searched it. Three of the four leading holds at the end of
28 December came from these ideas: [[118,58,12]] from the gear (GEAR1), [[126,82,9]] from the piano (CHORD2), and
[[75,43,8]] first from the waves (WAVE1) and again from the arithmetic of check patterns (ARITH-GRID, under which
the hold file lists it). The fourth, [[218,176,8]], came from the twisted-code line (PRODUCE3). What follows is the
part of each idea that came to nothing.

**Mobius strip and other shapes** (SHAPE1, 91 min; SHAPE2, 76 min; Gemini, CPU).
- Constructions: even double rings with a twist (the Mobius strip), diamond chains and their twisted form (unequal
  orbits M + 2M), octahedra and rings of octahedra, wrapped sheets of tiles with Klein-bottle seams, rising spirals,
  small rings; then one- and two-site symmetry-breaking extensions and exact maximum cuts.
- Searched: 1,384 shape jobs, 513,421 distinct commuting matrices, 1,490 exact places; then 434 exact places from
  82 parents of distance 6 or more.
- Result: 358 and 58 places equal the table; 0 above. Proved: the maximum zero-cost cuts are exact for 76 of the 82
  parents (the other 6 are bracketed). Controlled comparisons: the Mobius twist helps at even half-length (50 wins,
  491 ties, 46 losses), twisted octahedron rings beat plain ones (76, 410, 11), the Klein-bottle sheet is strictly
  worse than the flat torus (0, 185, 86). Why the 255- and 256-site twisted parents cannot cut into n = 247 to 254:
  proved, their puncture codes have no deletion of weight 1 to 11 (resp. 12).
- Not done: three or more added sites; the 6 bracketed cut problems.

**Piano chords** (CHORD1, 85 min; CHORD2, 119 min; Codex). Chords as defining sets on GF(4) rings and coupled
"hands" on two or three rings. CHORD1 sampled rings up to 4,095 sites (3,048,237 labels; not an enumeration): 84
places above the table, 78 covered by wider records, 2 follow from Edel; its [[222,186,7]] was later struck by
Construction X (Section 3). Rules that did not hold: raising the last note of a dominant seventh can drop the
distance from 8 to 5 on 65 sites, and it lost 29 fresh additive comparisons on multiples of three; a chord that skips
one of the three key groups lets a three-site error through (64 shapes ruled out for distance 4). CHORD2, proved: on
two twisted 111-site hands, all 68,719,476,735 nonzero couplings of the shared full-degree note were classified;
531,545,922 reach 7 and none reach 8, so this family has no [[222,186,8]].

**Chladni figures and standing waves** (WAVE1, Codex, 118 min; four helper checks, 34 + 32 + 18 + 30 min).
- Blueprint B (masks on an open 13 x 13 plate): proved useless, distance at most 2 (X masks alternating and Z masks
  symmetric matrices are each other's complement; all 13 singles and 78 doubles went unseen in sample codes).
- Tone codes on the 13 x 13 torus: best distance 2, 4, 6 for one, two, three directions (table 3, 5, 7).
- Four directions, [[169,121]]: proved, every four-tone code has d <= 9 (table 9), and 8 is attained; whether 9 is
  attained was left open there (see Section 6). Four tones plus one global check, [[169,120]]: proved d <= 9 (table
  9). The note's "crystal" codes [[169,13]], [[169,25]], [[169,37]]: proved d = 5 (table 24 to 30).
- Fourteen directions, [[169,1]]: proved d <= 33 by an explicit weight-33 logical (table 33); below 33 only
  searched, not proved. Two varied-profile versions: proved d <= 35; no proof of more than 7 (see Section 6).

**Brennan's twin-gyrostat linkage as a gear pair** (GEAR1, Codex, 118 min). The mirrored, conjugated pair of rings
(a(x), abar(1/x)) commutes for every a (53,400 shifts tested). It is a restriction of ordinary two-ring codes (in
binary form the known bicycle codes), not a new family. It gave the standing [[118,58,12]]; its other 57 places above
the table had another route for 56 of them, and [[254,224,6]] equals CertBounds. The rows of the note on rollers,
shelves and gimbal lock describe a device in time and cannot be tested against the table. A roller-and-shelf
simulator was built on the laptop, outside the factory, for learning; by design it cannot give a table entry.

**Five two-block (bicycle) patterns** (FIVE1, Gemini, 99 min). Two of the five prototypes are the published
bivariate bicycle codes [[108,8,10]] and [[144,12,12]] (Bravyi et al., Nature 627, 2024); the others are beaten or
dominated by published sparse codes of the same check weight ([[126,4,12]]; [[156,4,14]], the note's 16 refuted;
[[178,2,12]]); the 105-site ring pick has distance 5 (table 7); the odd 7 x 7 Klein seam gives k = 0, and all 216
nearby choices have d <= 4. Proved: on the 13 x 6 sheet, d = 14 is the exact ceiling at k = 4 across all 3,692
resonant three-term pairs. Of its sparse leads,
all but [[100,8,8]] at check weight 6 are already published (a later literature job); that one stays open as a
sparse code, not as a table entry (the table value at 100/8 is 19 without a weight limit).

**Arithmetic of check patterns** (ARITH-SEAM, -RING, -TWIST, -GRID; 28 December afternoon). The project
lead's note on "geometric arithmetic" applied to every geometry above: combining commuting check patterns on rings,
twisted boards, seams and grids. Dead parts:
- ARITH-SEAM, proved: seam rings exhausted up to 48 checks (exchange wrap up to 127 sites: all 1,008,507 spaces;
  rotation wrap up to 255 sites: all 747,631 spaces); one place above the table, [[195,147,9]], already published.
  Seam grids: complete only inside a 5 x 5 window, check weight up to 8; 0 above the table.
- ARITH-TWIST, proved: on all 237 twisted boards with an odd reversing axis, the single central symmetric pattern
  cannot improve the table within 60 checks (the bound covers 18,768,666,864 classes on 4,922 open rows). At 126/82,
  none of 4,050 doubled samples reached 9.
- ARITH-GRID, proved: on the 13 x 13 torus the maxima with 4, 5 and 6 directions are 9, 11 and 13 (table 9, 11, 12),
  so only six directions beat the table.
- ARITH-RING: of 1,151 eligible places, 32 have an example above the table; 22 publicly covered and 6 already in the
  map; 295 places remain sampled.

**Not tried:** regular and semi-regular solids (order written, held before it ran); 25 geometries from biology
(one literature reading, parked until the map is done). **Robinson tiling:** used only toward 173 qubits; see
`OPEN-173.md`.

Sources: `map\inputs\tracks\SHAPE1\`, `SHAPE2\`, `CHORD1\`, `CHORD2\`, `WAVE1\`, `GEAR1\`, `FIVE1\`, `ARITH-SEAM\`,
`ARITH-TWIST\`, `ARITH-GRID\`, `ARITH-RING\RESULT.md`; `candidates\wave1\sharp\`, `mixed\`, `dir14\`,
`varied14\RESULT.md`; `BOARD.md` (10:44 AM to 12:49 PM, 4:09 PM, 4:25 PM, 9:38 PM).

## 5. Published parents that were proved NOT to reach a place

These negative route tests are what keep our remaining holds on hold. They may save someone a computation.

- The table's [[256,214,8]] cannot lose 38 or 34 sites and keep its distance: no route to [[218,176,8]] or
  [[222,180,8]] (CUT256, 15 min).
- The table's [[141,95,9]] (Ezerman et al.): its puncture code has weights 47, 94 and 141 only, so it cannot be cut
  to 138, 139 or 140 sites.
- The table's 128/68/12 entry supports only the empty set and all 128 sites; Edel's extended [[128,70,12]] (all 126
  field choices rebuilt) has no shortening to 118. The table's [[128,84,10]] has a puncture space of dimension 1, so
  it shortens to nothing: no route to 126/82. The table's 85/53/8 and 86/56/8 also shorten to nothing (no route to
  75/43/8), and the four table codes at 86/53 to 89/56 give no route to 75/42 or 76/43.
- The puncture code of the table's [[256,222,7]] has distance at least 24 (all moments through p_22 vanish), so
  neither it nor any of its subcodes can be cut by fewer than 24 sites. This removes a public screen's suggested
  route to 255/219/7. In addition: Steane BCH codes of length 511 need at least 45 checks; a binary Steane
  enlargement at n = 255, d >= 7 needs at least 37 checks; 0 of 32,640 generalized GF(4) BCH intervals with
  designed distance 7 and at most 18 zeros are Hermitian dual-containing.
- Crick's [[255,233,5]] (lightest product of checks 164) and QArena #21's [[245,223,5]] (152) cannot give a 21-check
  code at 189, 147 or 153 sites. Volokitin's [[164,144,5]] has no shortening of length 141 to 163. QArena #18's
  two parents have only even supports, so they reach no odd length.
- Rows from the roots [[255,207,9]], [[256,214,8]] and [[256,222,7]]: 77 of 77 proved absent by two separate
  programs. All 125 table-parent pairs that had been untested (over 42 holds): proved absent, with no purity of a
  held code assumed.
- Construction X from known parents: 533 of 583 tested routes proved absent (488 Construction X, 45 shortening),
  50 undecided. Adding checks to a published code: one check 96 of 96 absent; two checks 47 of 95 absent, 48
  undecided; three checks 27 of 93 absent, 66 undecided. At the four leading holds 91 of 96 routes are proved
  absent; 5 (two or three added checks) are undecided.
- The shortening target list has 1,697 parent-hold pairs and 0 untested.

Sources: `review\TRACKS.csv` (CUT256), `map\MAP-STATE.md` (passes 6, 9 to 20), `map\inputs\tracks\G-TWIST\RESULT3.md`,
`BOARD.md` (1:52 PM, 9:42 PM, 9:50 PM).

## 6. Open questions

1. **173 qubits at 13 checks**, and what was tried: see `OPEN-173.md`.
2. **Is there a cap of 29 lines in 9 bits?** It would give [[174,161,4]] at once. Open in the literature (records 22
   refereed and 28 public, ceiling 42). Settled by Codex's written arguments (not rechecked): order 5 with one
   block (at most 27 lines) and order 3 with one block (at most 8 lines). Not settled: order 3 with three or two
   blocks, order 2, or no symmetry. The unrestricted [[174,161,4]] and [[175,162,4]] are open beyond the FRONTIER model.
3. **The first open distance-4 places at 9 to 12 checks:** [[23,14,4]], [[37,27,4]], [[61,50,4]], [[111,99,4]]. The
   exchange models are closed; a solution at 61 or 111 must change at least seven sites of our 59 or 109.
4. **Four tones on the 13 x 13 torus:** the four-tone search left open whether distance 9 is attained at [[169,121]]
   (only the 251,964 + 198,072 type choices with U = 9 can have it). ARITH-GRID later reports the maximum with four
   directions is exactly 9 (not rechecked here); whether the two families are the same is not stated in the record.
5. **The two varied-profile [[169,1]] codes:** d <= 35 is proved, the proved lower bound is only 7, and the search
   found nothing below 35. If d is 34 or 35 it beats the table's 33. Open.
6. **Untouched or sampled classes,** in case a reader wants to finish them: SWEEP1, 126 classes; LINE2, 350 classes
   at 37 to 46 checks; MAKERS3, 3,023 classes; G-MAKER4, 1,141 places; G-MAKER2, the even-period chains (554
   places with no recipe); PARENT2-B, ranks 27 and up; LONG1, its large classes and every cut list above dimension
   32; QUASI4, open masks on 1,584 distance-6 parents; SHAPE2, the 6 bracketed cut problems; CENSUS1, binary cyclic
   codes above 23 checks and below 195 sites. Sampled classes are not exclusions.
7. **Where should a new search go?** The map's target list (29,354 places) has no place where every known route from
   every known parent is proved absent ("class A": 0, the map's count; ROUTINE3's later screen of all 21,676
   class C places found 33 class A places on its 1,689-matrix catalogue, see `OPEN-ROUTES.md` section 5). 21,676 places have some route untested, 7,678 have no known
   parent at all. "Untested" does not mean open.
8. **The five undecided routes to the four leading holds** (two or three checks added to a published code, at 118/58/12,
   126/82/9, 75/43/8 and 218/176/8) and the four paywalled papers on the blocking list for 255/219/7
   (DOIs 10.1007/s10623-024-01552-1, 10.1109/TIT.2026.3727257, 10.1007/s10623-014-9934-8, 10.1109/TIT.2010.2050828).
9. **Ideas not yet tried:** codes on regular and semi-regular solids; the biology geometries ranked open by one
   reading (13 open of 25: twisted-plywood screw stacks, unequal coaxial rings, even-width microtubule seams, virus
   shells with unequal orbits, scutoid bilayers, Weaire-Phelan foam and clathrin cages, grid-cell modules of coprime
   sizes, and others); codes with checks of weight 6 for current hardware, now that a list of published sparse codes
   exists (6,495 records to 400 qubits at check weight 6 or less).
