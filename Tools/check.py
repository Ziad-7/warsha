"""Verify the whole import archive without an installed editor."""
from pathlib import Path
import struct,json,wave,collections
root=Path(__file__).resolve().parents[1]
art=root/'Assets/Art'
data=(root/'Tools/Ahwa.bin').read_bytes()
offset=0
groups=collections.Counter()
materials=set()
triangles=0
while offset<len(data):
 end=data.index(0,offset)
 group=data[offset:end].decode()
 offset=end+1
 end=data.index(0,offset)
 mat=data[offset:end].decode()
 offset=end+1
 x,y,z,n,count=struct.unpack_from('<3fii',data,offset)
 assert n>0 and count>0 and count%3==0
 groups[group]+=1
 materials.add(mat)
 triangles+=count//3
 offset+=20+n*48+count*4
assert offset==len(data)
for m in materials-{'Glow','Paint'}:
 assert (art/('people.png' if m=='Clothes' else 'T_'+m+'.png')).exists(),m
for name in ['Ahwa_01','Terrace_01','Garden_01','Cyber_01','Ziad_body','Seated','RestArm','Tea','Coffee','SipTea','SipCoffee','ServerBody','LegLeft','LegRight','Waiter_01']:
 assert name in groups,name
seats=json.loads((art/'Seats.json').read_text())['seats']
assert len(seats)==12
for name in ('Courtyard','Sip','Glass','Step'):
 with wave.open(str(art/(name+'.wav'))) as f: assert f.getnframes()>0
print(len(groups),'groups',sum(groups.values()),'meshes',len(materials),'surfaces',triangles,'triangles',len(seats),'seats')
print([name for name in groups if name.startswith('Ziad_')])
