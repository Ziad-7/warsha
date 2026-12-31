"""Prepare the local Warsha asset archive. Re-run only when source art changes."""
import sys,json,struct
from pathlib import Path
import numpy as np
source=Path(sys.argv[1])
root=Path(__file__).resolve().parents[1]
target=root/'Assets/Art'
target.mkdir(parents=True,exist_ok=True)
out=open(root/'Tools/Ahwa.bin','wb')
def name(s):out.write(s.encode('ascii')+b'\0')
def piece(obj,mat,origin,v,n,uv,c,idx):
 name(obj);name(mat)
 idx=np.asarray(idx,'<u4')
 assert idx.max()<len(v) and len(idx)%3==0
 out.write(struct.pack('<3fii',origin[0],origin[1],-origin[2],len(v),len(idx)))
 a=np.column_stack([v,n,uv,c]).astype('<f4')
 assert a.shape==(len(v),12) and np.isfinite(a).all()
 a[:,[2,5]]*=-1
 out.write(a.tobytes());out.write(idx.tobytes())
for folder,model in [('ElAhwa','SM_ElAhwa'),('Service','Service')]:
 p=source/'SourceArt'/folder
 data=(p/(model+'.glb')).read_bytes()
 size=struct.unpack_from('<I',data,12)[0]
 g=json.loads(data[20:20+size])
 layout=json.loads((p/'layout.json').read_text())
 def read(i):
  a=g['accessors'][i];b=g['bufferViews'][a['bufferView']]
  return np.frombuffer(data,dtype='<u4' if a['type']=='SCALAR' else '<f4',count=b['byteLength']//4,offset=28+size+b.get('byteOffset',0)).reshape(a['count'],-1)
 for m,o in zip(g['meshes'],layout['objects'],strict=True):
  assert m['name']==o['name']
  x,z,y=np.array(o['origin'])/100
  for r in m['primitives']:
   pos,n,uv,c=[read(r['attributes'][key]) for key in ('POSITION','NORMAL','TEXCOORD_0','COLOR_0')]
   piece(o['name'],g['materials'][r['material']]['name'],[x,y,z],pos,n,uv*[1,-1]+[0,1],c,read(r['indices']))
(target/'Seats.json').write_text(json.dumps(dict(seats=layout['seats'])))
for p in json.loads((source/'Intermediate/hero.json').read_text()):
 v=np.array(p['pos']).reshape(-1,3)
 n=len(v);zone=p['zone']
 uv=np.array(p['uv']).reshape(n,2) if p['uv'] else np.zeros((n,2))
 col=np.ones((n,4));col[:,:3]=p['tint']
 if p['col']:
  rgb=np.array(p['col']).reshape(n,-1)[:,:3];col[:,:3]=rgb/(255 if rgb.max()>1 else 1)
 tex=p['mode']=='Clothes' or (zone.startswith('calf') and uv.max()<.51)
 if p['mode']=='Hoodie':col[:,:3]=[.149,.0196,.0314]
 if zone.startswith('thigh') and not tex:col[:,:3]=[.045,.065,.095]
 arm='arm' in zone
 pivot=np.array([(.215 if arm else .097)*(1 if zone.endswith('_l') else -1),1.26 if arm else .88,0]) if '_' in zone else np.zeros(3)
 piece('Ziad_'+zone,'Clothes' if tex else 'Paint',pivot,v-pivot,np.array(p['nor']).reshape(-1,3),uv,col,p['idx'] or np.arange(n))
out.close()
