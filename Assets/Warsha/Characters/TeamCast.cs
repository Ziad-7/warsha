using UnityEngine;
using System.IO;
using System.Collections.Generic;
public sealed class TeamCast {
    public static readonly string[] Names={"Ziad","Essmat","Fathallah","Gomaa","Hesham","Seif","Wageeh"};
    readonly Dictionary<int,Mesh> cache=new Dictionary<int,Mesh>();
    public TeamCast(Transform hero,Transform seated){
        cache[0]=Face(hero).sharedMesh;cache[10]=Face(seated).sharedMesh;
    }
    static MeshFilter Face(Transform root){
        MeshFilter best=null;
        foreach(var mesh in root.GetComponentsInChildren<MeshFilter>(true))if(best==null||mesh.sharedMesh.vertexCount>best.sharedMesh.vertexCount)best=mesh;
        return best;
    }
    public void Apply(Transform root,int skin,bool sit=false){
        int key=skin+(sit?10:0);
        if(!cache.TryGetValue(key,out var result)){
            var src=Resources.Load<TextAsset>("Cast/"+Names[skin]);
            using var r=new BinaryReader(new MemoryStream(src.bytes));
            int count=r.ReadInt32(),indices=r.ReadInt32();
            var baseMesh=cache[10];int original=cache[0].vertexCount;
            int total=count+(sit?baseMesh.vertexCount-original:0);
            var v=new Vector3[total];var n=new Vector3[total];var colors=new Color[total];
            var q=Quaternion.Euler(-5.16f,0,0);
            Vector3 V()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            for(int i=0;i<count;i++){
                v[i]=V();n[i]=V();var c=V();colors[i]=new Color(c.x,c.y,c.z);
                if(sit){v[i]=q*(v[i]-Vector3.up*1.54f)+new Vector3(0,1.221f,-.06f);n[i]=q*n[i];}
            }
            var tris=new List<int>(indices+12000);
            for(int i=0;i<indices;i++)tris.Add(r.ReadInt32());
            if(sit){
                System.Array.Copy(baseMesh.vertices,original,v,count,total-count);
                System.Array.Copy(baseMesh.normals,original,n,count,total-count);
                System.Array.Copy(baseMesh.colors,original,colors,count,total-count);
                foreach(var t in baseMesh.triangles)if(t>=original)tris.Add(t-original+count);
            }
            result=new Mesh{name=Names[skin],indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,vertices=v,normals=n,colors=colors};
            result.SetTriangles(tris,0);cache[key]=result;
        }
        Face(root).sharedMesh=result;
    }
}
