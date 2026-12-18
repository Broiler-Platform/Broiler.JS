import sys, tarfile
src, dst = sys.argv[1], sys.argv[2]
with tarfile.open(src, 'r:gz') as t:
    t.extractall(dst, filter='data')
