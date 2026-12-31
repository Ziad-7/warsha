using UnityEngine;
using System.IO;
using System.Collections.Generic;
public sealed class TeamCast {
    public static readonly string[] Names={"Ziad","Essmat","Fathallah","Gomaa","Hesham","Seif","Wageeh"};
    readonly Dictionary<int,Mesh> cache=new Dictionary<int,Mesh>();
    readonly Dictionary<Mesh,Mesh> originals=new Dictionary<Mesh,Mesh>();
    readonly Dictionary<(Mesh,int),Mesh> fabric=new Dictionary<(Mesh,int),Mesh>();
    readonly Color[] shirts=new Color[Names.Length];
    readonly Texture2D[] maps=new Texture2D[Names.Length];
    public TeamCast(Transform hero,Transform seated){
        cache[0]=Face(hero).sharedMesh;cache[10]=Face(seated).sharedMesh;
    }
    static MeshFilter Face(Transform root){
        MeshFilter best=null;
        foreach(var mesh in root.GetComponentsInChildren<MeshFilter>(true))if(best==null||mesh.sharedMesh.vertexCount>best.sharedMesh.vertexCount)best=mesh;
        return best;
    }
    static bool Hoodie(Color c)=>Mathf.Abs(c.r-.149f)<.001f&&Mathf.Abs(c.g-.0196f)<.001f&&Mathf.Abs(c.b-.0314f)<.001f;
    // Always start from the untinted mesh, even if this is a clone of another player.
    public void Dress(Transform root,int skin,MeshFilter skip=null){
        foreach(var part in root.GetComponentsInChildren<MeshFilter>(true)){
            if(part==skip)continue;
            if(!originals.TryGetValue(part.sharedMesh,out var source))source=part.sharedMesh;
            if(skin==0){part.sharedMesh=source;continue;}
            if(!fabric.TryGetValue((source,skin),out var result)){
                var colors=source.colors;
                bool changed=false;
                for(int i=0;i<colors.Length;i++)if(Hoodie(colors[i])){colors[i]=shirts[skin];changed=true;}
                result=source;
                if(changed){
                    result=Object.Instantiate(source);result.colors=colors;
                    originals[result]=source;
                }
                fabric[(source,skin)]=result;
            }
            part.sharedMesh=result;
        }
    }
    public void Apply(Transform root,int skin,bool sit=false){
        int key=skin+(sit?10:0);
        if(!cache.TryGetValue(key,out var result)){
            var src=Resources.Load<TextAsset>("Cast/"+Names[skin]);
            using var r=new BinaryReader(new MemoryStream(src.bytes));
            if(new string(r.ReadChars(4))!="WSC2")throw new InvalidDataException("Reimport cast");
            int count=r.ReadInt32(),indices=r.ReadInt32();
            Color RGB()=>new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            shirts[skin]=RGB();
            maps[skin]=Resources.Load<Texture2D>("Cast/"+Names[skin]);
            if(maps[skin])maps[skin].wrapMode=TextureWrapMode.Clamp;
            var baseMesh=cache[10];int original=cache[0].vertexCount;
            int total=count+(sit?baseMesh.vertexCount-original:0);
            var v=new Vector3[total];var n=new Vector3[total];var colors=new Color[total];var uv=new Vector2[total];
            // Same rigid transform as the reference portrait in the seated pose.
            var q=Quaternion.Euler(-5.327f,0,0);
            Vector3 V()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            for(int i=0;i<count;i++){
                v[i]=V();n[i]=V();colors[i]=RGB();
                uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                if(sit){v[i]=q*v[i]+new Vector3(0,-.3082f,.081695f);n[i]=q*n[i];}
            }
            var tris=new List<int>(indices+12000);
            for(int i=0;i<indices;i++)tris.Add(r.ReadInt32());
            if(sit){
                System.Array.Copy(baseMesh.vertices,original,v,count,total-count);
                System.Array.Copy(baseMesh.normals,original,n,count,total-count);
                System.Array.Copy(baseMesh.colors,original,colors,count,total-count);
                for(int i=count;i<total;i++)if(Hoodie(colors[i]))colors[i]=shirts[skin];
                foreach(var t in baseMesh.triangles)if(t>=original)tris.Add(t-original+count);
            }
            result=new Mesh{name=Names[skin],indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,vertices=v,normals=n,colors=colors,uv=uv};
            result.SetTriangles(tris,0);cache[key]=result;
        }
        var face=Face(root);
        face.sharedMesh=result;
        var renderer=face.GetComponent<MeshRenderer>();
        if(maps[skin]){
            var props=new MaterialPropertyBlock();
            props.SetTexture("_BaseMap",maps[skin]);renderer.SetPropertyBlock(props);
        }else renderer.SetPropertyBlock(null);
        Dress(root,skin,face);
    }
}
