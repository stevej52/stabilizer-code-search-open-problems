import os, sys
sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(sys.argv[0])))
import capgeom as g
# usage: lines_to_checks.py <lines file> <out folder>
lines = [tuple(map(int, t.split(","))) for t in open(sys.argv[1]).read().split()]
r = max(max(x, z) for x, z in lines).bit_length()
n, rk = len(lines), g.span_rank(lines)
assert rk == r
name = "n%d_k%d_d4.txt" % (n, n - rk)
open(os.path.join(sys.argv[2], name), "w").write("\n".join(g.rows_from_lines(lines, r)) + "\n")
print(name, "cap", g.cap_ok(lines, r), "wedge zero", g.wedge(lines, r) == 0, "rank", rk)
