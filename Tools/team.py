# Convert DUST vertex colors and optional glasses into the Warsha portrait slot.
import numpy as np,sys,json,struct,pathlib
dest=pathlib.Path('Assets/Warsha/Characters/Resources/Cast')
dest.mkdir(exist_ok=True,parents=True)
for f in pathlib.Path(sys.argv[1]).glob('*.glb'):
 if f.stem=='Ziad':continue
 b=f.read_bytes();length=struct.unpack_from('<I',b,12)[0];g=json.loads(b[20:20+length])
 def read(i):
  a=g['accessors'][i];v=g['bufferViews'][a['bufferView']]
  assert 'byteStride' not in v
  k={'VEC3':3,'VEC4':4,'SCALAR':1}[a['type']]
  x=np.frombuffer(b,{5121:'u1',5125:'<u4',5126:'<f4'}[a['componentType']],a['count']*k,28+length+v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,k)
  return x/255 if a.get('normalized') else x
 vs=[];ts=[];offset=0
 for m in g['meshes']:
  p=m['primitives'][0];a=p['attributes'];v=read(a['POSITION']);c=read(a['COLOR_0'])[:,:3];n=read(a['NORMAL'])
  if offset==0:scale=.555/np.ptp(v[:,1]);lo=v[:,1].min()
  xyz=v*scale*[1,1,-1]+[0,1.257-lo*scale,0]
  vs.append(np.column_stack([xyz,n*[1,1,-1],np.clip(c,0,1)]));ts.append(read(p['indices']).flatten()+offset);offset+=len(v)
 ar=np.concatenate(vs);tri=np.concatenate(ts);assert tri.max()<len(ar)
 (dest/(f.stem+'.bytes')).write_bytes(struct.pack('<ii',len(ar),len(tri))+ar.astype('<f4').tobytes()+tri.astype('<i4').tobytes())
 print(f.stem,len(ar),ar[:,0].min(),ar[:,0].max(),ar[:,6:].mean())
