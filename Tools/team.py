"""Fit DUST busts to Warsha's existing collar. Preserve embedded glTF base-color maps."""
import json, pathlib, struct, sys
import numpy as np

dest = pathlib.Path("Assets/Warsha/Characters/Resources/Cast")
dest.mkdir(exist_ok=True, parents=True)

def smooth(x):
    t = np.clip(x, 0, 1)
    return t*t*(3-2*t)

def convert(path):
    data = path.read_bytes()
    length = struct.unpack_from("<I", data, 12)[0]
    g = json.loads(data[20:20+length])
    def view(i):
        v = g["bufferViews"][i]
        assert "byteStride" not in v
        start = 28+length+v.get("byteOffset", 0)
        return data[start:start+v["byteLength"]]
    def read(i):
        a = g["accessors"][i]
        width = {"VEC2":2, "VEC3":3, "VEC4":4, "SCALAR":1}[a["type"]]
        fmt = {5121:"u1",5123:"<u2",5125:"<u4",5126:"<f4"}[a["componentType"]]
        x = np.frombuffer(view(a["bufferView"]), fmt, a["count"]*width, a.get("byteOffset",0))
        x = x.reshape(-1,width)
        return x/255 if a.get("normalized") else x

    verts, indices, offset = [], [], 0
    for mesh in g["meshes"]:
        for p in mesh["primitives"]:
            a = p["attributes"]
            v, c, n = read(a["POSITION"]), read(a["COLOR_0"])[:,:3], read(a["NORMAL"])
            uv = np.zeros((len(v),2))
            if "TEXCOORD_0" in a:
                uv = read(a["TEXCOORD_0"])*[1,-1]+[0,1]
                material = g["materials"][p["material"]]["pbrMetallicRoughness"]
                tex = g["textures"][material["baseColorTexture"]["index"]]
                image = g["images"][tex["source"]]
                assert image["mimeType"]=="image/png"
                (dest/(path.stem+".png")).write_bytes(view(image["bufferView"]))
            if not offset:
                scale = .555/np.ptp(v[:,1])
                base = v[:,1].min()
            xyz = v*scale*[1,1,-1]+[0,1.257-base*scale,0]
            # Seif includes more torso below the neck. Enlarge the head uniformly
            # about the crown and ease the compression into the lower shirt.
            if path.stem=="Seif":
                xyz[:,[0,2]] *= 1.39
                y=xyz[:,1]
                xyz[:,1]=np.where(y>1.59,1.812+(y-1.812)*1.39,1.257+(y-1.257)*(.555-.222*1.39)/.333)
            normals=n*[1,1,-1]
            if not offset:
                bottom=xyz[:,1]<1.292
                shirt=np.median(c[bottom],axis=0)
                lo,hi=np.percentile(xyz[bottom], [1,99],axis=0)
                w=smooth((1.455-xyz[:,1])/.16)
                for j,r,center in [(0,.279,0),(2,.162,.006)]:
                    fitted=(xyz[:,j]-(lo[j]+hi[j])/2)*(2*r/(hi[j]-lo[j]))+center
                    xyz[:,j]+=w*(fitted-xyz[:,j])
                # Pull the flat base inside the chest, not out over the arms.
                # Match the torso's rounded cross-section at the transition.
                y=xyz[:,1]
                taper=smooth((1.339-y)/.08)
                radial=xyz[:,[0,2]]/[.215,.155]
                radius=np.maximum(np.linalg.norm(radial,axis=1),.001)
                target=np.minimum(radius,.87+.17*(1-taper))
                xyz[:,[0,2]]*=((1-taper)+taper*target/radius)[:,None]
                normal=xyz*[1/.215**2,0,1/.155**2]
                normal/=np.maximum(np.linalg.norm(normal,axis=1,keepdims=True),1e-5)
                blend=smooth((1.365-y)/.077)[:,None]
                normals=normals*(1-blend)+normal*blend
                normals/=np.maximum(np.linalg.norm(normals,axis=1,keepdims=True),1e-5)
                xyz[:,1]-=.022*w
                mix=smooth((1.353-xyz[:,1])/.08)[:,None]
                c=c*(1-mix)+shirt*mix
            verts.append(np.column_stack([xyz,normals,np.clip(c,0,1),uv]))
            indices.append(read(p["indices"]).flatten()+offset)
            offset+=len(v)
    ar,tri=np.concatenate(verts),np.concatenate(indices)
    assert tri.max()<len(ar) and np.isfinite(ar).all()
    header=struct.pack("<4sii3f",b"WSC2",len(ar),len(tri),*shirt)
    (dest/(path.stem+".bytes")).write_bytes(header+ar.astype("<f4").tobytes()+tri.astype("<i4").tobytes())
    print(path.stem,len(ar),shirt)

for path in pathlib.Path(sys.argv[1]).glob("*.glb"):
    if path.stem!="Ziad": convert(path)


