from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
root=Path(__file__).resolve().parents[1]
build=root/'BuildPhase4B'
out=root/'Builds/Warsha-Friends.zip'
out.parent.mkdir(exist_ok=True)
with ZipFile(out,'w',compression=ZIP_DEFLATED,compresslevel=2) as z:
 for f in build.rglob('*'):
  if not f.is_file() or 'DontShip' in str(f) or f.suffix.lower() in ('.wav','.png','.log','.pdb','.jsonl','.dat.tmp'):continue
  z.write(f,Path('Warsha')/f.relative_to(build))
 for doc in ('PHASE4A.md','PHASE4B.md','MULTIPLAYER.md','CREDITS.md','PLAY.md'):
  z.write(root/doc,'Warsha/'+doc)
with ZipFile(out) as z:
 assert z.testzip() is None
 assert 'Warsha/Warsha.exe' in z.namelist()
 print(len(z.namelist()),out.stat().st_size)
