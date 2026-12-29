# Open problems and dead ends of a search for qubit stabilizer codes

**Publisher:** Steven Joseph Johnson  
**Version:** 1.0.0, 29 December 2026

## What this is

From 24 to 28 December 2026 a group of AI coding agents searched, under Steven Joseph Johnson's direction, for qubit
stabilizer codes `[[n,k,d]]` (n up to 256) better than the lower bounds of the public table at
[codetables.de](https://www.codetables.de/), maintained by Markus Grassl. This repository writes down **where the searches got stuck, what was
tried, and what might be tried next**, so that others can skip the dead ends or do them better. The aim, in the
publisher's words: "my goal is to further the research".

Nothing here is a claim of a new code. The codes that came out of the work are published separately (see
[Related repositories](#related-repositories)), with the status word "possibly new" meaning "not found in any public
source we checked by 29 December 2026". No claim of publication priority is made. This repository holds no codes,
so it has no `verify.py`; the codes and their checking program are in the related repositories.

Words used throughout: **proved** means an exhaustive computation, or a written argument, inside a stated model;
**searched and not found** means a search that did not cover its whole model and proves nothing; **undecided** means a
search that stopped at a limit without an answer.

## Contents

| File | What it is |
|---|---|
| [`OPEN-173.md`](OPEN-173.md) | **173 and 174 qubits with 13 checks at distance 4.** How `[[171,158,4]]` and `[[172,159,4]]` were reached, every route tried for `[[173,160,4]]` and `[[174,161,4]]`, what is proved and what was only searched, and seven open questions and a list of unread sources (Q1 to Q8; the first: is there a cap of 29 lines in PG(8,2)? It would give `[[174,161,4]]` at once) |
| [`ROUTES-171-172.md`](ROUTES-171-172.md) | whether a published code gives `[[171,158,4]]` or `[[172,159,4]]` by a routine step: no eligible parent for cutting down or Construction X; three added checks on the table's `[[171,161,3]]` and `[[172,162,3]]` proved impossible (Codex), with the absorption part rechecked independently |
| [`OPEN-ROUTES.md`](OPEN-ROUTES.md) | the 21 routine routes still undecided at other held codes, and the 33 "class A" places where every routine route from every parent in the 1,689-matrix catalogue is closed (a list of places to search, not a statement that a code exists) |
| [`DEAD-ENDS.md`](DEAD-ENDS.md) | every search of 24 to 28 December that found nothing, or only codes that follow from published ones: places, method, effort, what each proves, and the lessons |
| `data/routine-routes-worked.csv` | the 27 routes of `OPEN-ROUTES.md` with verdict and what remains (a blank `absorption` cell means the report gives no separate absorption result for that route) |
| `data/class-a-places.csv` | the 33 class A places |
| `data/base28.txt` | the 28 base lines in 9 bits, in group order, from the deposit of Mohamed Farhan S. (CC BY 4.0, see below) |
| `data/aut_q28.txt` | four generators of the 1,512 symmetries of the base (as maps of the 9 bits) |
| `tools/` | the programs of the 171 to 173 searches: `repgen.cs`, `tagsolve.cs`, `tag_rank.py`, `capgeom.py`, `lines_to_checks.py`, `brute_check.py` |
| `SHA256SUMS.txt` | SHA-256 of every file except itself |

The two most useful starting points for someone who wants to continue:

1. **Q1 of `OPEN-173.md`: a cap of 29 lines in 9 bits.** Nothing in the record rules it out. It must share at most 12
   lines with the known 28 and, if Codex's written argument for one kind of order-5 symmetry holds (not rechecked),
   its symmetry group has order `2^a 3^b` (possibly 1). The searches without symmetry never passed 21 lines although 28 exists, so they say nothing about 29; a method that reaches 28 from
   scratch in a fair share of restarts is the first thing to build.
2. **Q2: a repair of the 168-qubit product with a net gain of 5.** Two punctured groups (incomplete list), three
   punctured groups below room -16 in four of six group sets, four to six punctured groups (only sampled), and new
   lines with nonzero tags are open. The record's advice: list every replacement and let the exact solver decide,
   with a large step limit (the two hardest rows closed at about 400,000 steps after resisting 22 runs at 300,000).

## The tools

The programs in `tools/` are byte for byte those of the project record (SHA-256 as listed in `OPEN-173.md`, part 5).
They take every file name as an argument and need no private path.

- `tagsolve.cs`: exact yes or no for the tags of one replacement (C#). Build: `csc -optimize+ -out:tagsolve.exe
  tagsolve.cs` (the .NET Framework compiler `csc.exe` is in `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\`, or use
  a .NET SDK project). Self-test: `tagsolve.exe selftest data/base28.txt`. Solve a file of replacement rows:
  `tagsolve.exe solve data/base28.txt ROWS OUT maxnodes=3000000 threads=2`.
- `repgen.cs`: lists every replacement for a given set of punctured groups and gain (complete inside its limits). Build
  the same way; `repgen.exe BASE AUT OUT key=value...` (see the comment at the top of the file).
- `tag_rank.py`: the room score (no search). `capgeom.py`: the cap rules and the tags. `lines_to_checks.py`: lines to
  check strings. `brute_check.py`: a stand-alone count of every error on one, two or three qubits.

**Tested for this release** (laptop, under a memory-capped launcher): `tagsolve.cs` and `repgen.cs` compiled from these
copies with the .NET Framework 4 compiler; `tagsolve.exe selftest` passed (86,016 full frames and 2,016 punctured
frames, every frame a cap, as stated in `OPEN-173.md` 1.4); and the two hard rows of `OPEN-173.md` 2.1 were solved
again with the compiled copy and the release `data/base28.txt` (3,000,000-step limit, 1,500 MB cap, two threads; the
two rows are the record's file `open173-rerun/rows_g5_t2_two.txt`, not included): both came out INFEASIBLE-search
(no tags exist, by complete search) at 384,148 and 416,648 steps, in 706 s with a peak of 54.9 MB, exit 0. These are
the step counts of the record's run of the same source (428 s, peak 55 MB). The `tagsolve.cs` used has the SHA-256
listed in `SHA256SUMS.txt`.

## Related repositories

- [stevej52/possibly-new-qubit-stabilizer-codes](https://github.com/stevej52/possibly-new-qubit-stabilizer-codes): the
  "possibly new" codes, including the three `[[171,158,4]]` and the three (plus two) `[[172,159,4]]` codes, with check
  matrices and a checking program.
- [stevej52/derived-qubit-stabilizer-codes](https://github.com/stevej52/derived-qubit-stabilizer-codes): codes that
  follow from published work but were stated nowhere we found.
- [stevej52/qubit-stabilizer-code-map](https://github.com/stevej52/qubit-stabilizer-code-map): the map of all 33,152
  places with `n <= 256`, and the target list.
- [stevej52/stabilizer-code-tools](https://github.com/stevej52/stabilizer-code-tools): the distance programs,
  ROUTINE3 and the other tools.
- [stevej52/qubit-code-table-existence-bounds](https://github.com/stevej52/qubit-code-table-existence-bounds):
  existence bounds above the table (no matrices).
- The two earlier releases:
  [stevej52/new-qubit-stabilizer-codes](https://github.com/stevej52/new-qubit-stabilizer-codes) and
  [stevej52/distance-four-stabilizer-codes](https://github.com/stevej52/distance-four-stabilizer-codes).

## Earlier work this builds on

- The 28-line base is the `[[28,19,4]]` code of Mohamed Farhan S. (Indian Institute of Technology Patna), *New optimal
  pure stabilizer codes of minimum distance 4 (15 qubit codes, 1 qutrit code)*, Zenodo, version 1.0, 11 October 2026,
  [doi:10.5281/zenodo.23295497](https://doi.org/10.5281/zenodo.23295497), CC BY 4.0. `data/base28.txt` holds its 28
  lines in the coordinates used here.
- The product with the six hexacode tags is generalized concatenation: M. Grassl, P. Shor and B. Zeng,
  [arXiv:0905.0428](https://arxiv.org/abs/0905.0428) (Theorem 4, Example 5); its classical form is Mukhopadhyay's
  product (1978), as stated by Y. Edel and J. Bierbrauer (1999). The method is not ours.
- Caps of lines and additive codes: J. Bierbrauer, G. Faina, M. Giulietti, S. Marcugini and F. Pambianco (2008,
  Theorem 2.6); A. Blokhuis and A. E. Brouwer (2004); the 22-line cap of J. Bierbrauer, S. Marcugini and F. Pambianco,
  [arXiv:1804.02468](https://arxiv.org/abs/1804.02468).
- The public `[[65,54,4]]` codes of Mohamed Farhan S. (same deposit) and of M. de Messieres,
  [doi:10.5281/zenodo.23481970](https://doi.org/10.5281/zenodo.23481970) (19 October 2026, CC BY 4.0).
- Shortening by the puncture code: E. M. Rains (1999). Construction X for quantum codes: P. Lisonek and V. Singh (2014);
  M. F. Ezerman et al., [arXiv:2405.15057](https://arxiv.org/abs/2405.15057), Theorem III.4.
- Adding checks and adding sites (making a logical operator a check, or adding a site, does not lower the distance):
  A. R. Calderbank, E. M. Rains, P. W. Shor and N. J. A. Sloane, *Quantum error correction via codes over GF(4)*,
  IEEE Trans. Inf. Theory 44 (1998), [arXiv:quant-ph/9608006](https://arxiv.org/abs/quant-ph/9608006), Theorem 6.
- The table of best known qubit codes: M. Grassl, [codetables.de](https://www.codetables.de/). The project's frozen
  copy of it is Marin Girard's snapshot of codetables.de taken 4 November 2026 (`comparison/codetables-2026-11-04.csv` in his repository [MarinAndreGirard/qubit-stabilizer-codes-2026](https://github.com/MarinAndreGirard/qubit-stabilizer-codes-2026), which accompanies [arXiv:2611.08744](https://arxiv.org/abs/2611.08744) and is MIT for code and CC BY 4.0 for his own codes and data; the snapshot itself is Markus Grassl's published data and is not covered by those licences). We quote single cell values from it as cited facts.
- `DEAD-ENDS.md` names, for each struck find, the published code that already gives it (Tang, Wang and Ding; Edel's
  twisted codes; QArena submissions; Crick; Galindo et al.; Volokitin; CertBounds; Zhang, Li and Xing; Dastbasteh and
  Lisonek; Seneviratne and Ezerman; and others), with the source.

## Credit

Steven Joseph Johnson publishes this work and directed it. The ideas, constructions, programs, computations and writing
were done almost entirely by AI systems: Anthropic's Claude, OpenAI's Codex and Google's Gemini. Per part, as the
record shows it:

- the 171 and 172 constructions, `repgen`, `tagsolve`, `tag_rank.py`, `capgeom.py` and the rechecks marked "ours":
  **Claude**, in interactive sessions on the laptop, 24 to 28 December (the model is not recorded in these files);
- the drafts of `OPEN-173.md` and `DEAD-ENDS.md` (28 December): **Claude**, as coordinating agent (model not recorded
  in the files); `ROUTES-171-172.md`, `OPEN-ROUTES.md`, the release edits and the independent absorption recheck
  (29 December): **Claude Opus 5.5**;
- the 169 and 170 codes, the hybrid and pi `[[172,159,4]]` codes, most of the 173 layouts of `OPEN-173.md` 2.2 and 2.7
  to 2.10, ROUTINE3 and the route proofs of `ROUTES-171-172.md` and `OPEN-ROUTES.md`: **Codex**;
- the searches of `DEAD-ENDS.md`: Codex and Gemini as named per search there (G-names are Gemini's), with Claude
  helpers for the laptop runs and the map;
- the geometric and physical pattern ideas of `DEAD-ENDS.md` 4.11 were suggested by Steven Joseph Johnson, among them
  three of his starting ideas: the Mobius strip (SHAPE1, SHAPE2), the piano pattern (CHORD1, CHORD2) and Brennan's 1905
  twin-gyrostat linkage as a gear pair (GEAR1). The constructions, searches and proofs are the agents' work, as
  named per search in `DEAD-ENDS.md`.

## Limits

- **Pure codes only.** Every impossibility statement about 173 and 174 qubits assumes a pure code inside a stated
  family. An impure `[[173,160,4]]` or `[[174,161,4]]` lies outside all of it. The general questions are open.
- **Rechecks.** Results marked "Codex, not rechecked" in `OPEN-173.md` were not rerun with a second program. The
  added-check proof of `ROUTES-171-172.md` is by two implementations of one agent, and both its steps were then
  reproduced by an independent agent's own programs (29 December 2026; the detection step by one run of one method).
  It covers only the stored codetables.de matrices.
- **Searches.** Literature and catalogue searches were made by AI agents, on free sources only (arXiv, Zenodo, GitHub,
  public tables and abstracts); papers behind paywalls were not read. Those that may matter are named in the files:
  `OPEN-173.md` Q8 (Li, Fu, Guo and Li 2016; Tonchev 2008; Li and Li 2004; Fu et al. 2015; Guo et al. 2017) and
  `DEAD-ENDS.md` section 6, item 8 (four DOIs).
- **The table** is Markus Grassl's codetables.de as read on 4 November 2026, through Marin Girard's snapshot of codetables.de taken 4 November 2026 (`comparison/codetables-2026-11-04.csv` in his repository [MarinAndreGirard/qubit-stabilizer-codes-2026](https://github.com/MarinAndreGirard/qubit-stabilizer-codes-2026), which accompanies [arXiv:2611.08744](https://arxiv.org/abs/2611.08744) and is MIT for code and CC BY 4.0 for his own codes and data; the snapshot itself is Markus Grassl's published data and is not covered by those licences),
  the copy used by the project's map, with live checks of single cells where the files say so. The snapshot is not
  included here. We quote single cell values from it as cited facts, among them the `table_upper` column of
  `data/class-a-places.csv`.
- **Numbers.** Each number was taken from a record file named in the source notes. For this release the numbers of
  the two long files were cross-checked automatically against the project record (numbers of three or more digits).
  `OPEN-173.md`: 328 number mentions (each counted once per section): 273 found in that section's cited source files;
  the other 55 mentions are 45 distinct numbers, 37 found elsewhere in the record and 8 code parameters such as
  `[[171,158,4]]` that the checker reads as one number. `DEAD-ENDS.md`: 573 number mentions (each counted once per
  section): 382 found in that section's cited source files; the other 191 mentions are 150 distinct numbers, 100 found
  elsewhere in the record and 50 code parameters such as `[[255,233,5]]` that the checker reads as one number (all 50
  read by a reviewer). A match means the digits occur in the file, not that their meaning was checked. Counts quoted
  from the agents' own reports were not all recomputed.
- **Record files.** The source notes name files of the project's working record, which is not published as a whole.

## Licence

The text, `data/routine-routes-worked.csv`, `data/class-a-places.csv` and `data/aut_q28.txt`:
[CC BY 4.0](LICENSE-CC-BY-4.0.txt). `data/base28.txt` is taken from the deposit of Mohamed Farhan S. under CC BY 4.0
(credit above; the lines are written in our coordinates and group order). The programs in `tools/`:
[MIT](LICENSE-MIT.txt).

## How to cite

Steven Joseph Johnson, *Open problems and dead ends of a search for qubit stabilizer codes*, version 1.0.0,
29 December 2026. https://github.com/stevej52/stabilizer-code-search-open-problems

## Versions

- **1.0.0** (29 December 2026): first release.
