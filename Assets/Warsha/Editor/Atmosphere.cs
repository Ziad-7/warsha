using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static partial class Quarter
{
    static void Atmosphere(){
        Begin("MatchScreen");
        Box(0,0,0,.814f,.642f,.012f,"FFFFFF","Glow");
        Finish();
        foreach(float x in new[]{-2.65f,4.15f}) Place("MatchScreen",x,2.78f,7.916f);
        Begin("Tube");
        Box(0,.025f,0,1.29f,.056f,.12f,"514C44");
        Box(0,-.011f,0,1.187f,.046f,.064f,"FFF0BE","Glow");
        Finish();
        Place("Tube",1,3.55f,6.15f);
        Place("Tube",-1.5f,2.67f,11.25f);
        foreach(float x in new[]{5,10,14.45f}) Place("Tube",x,2.93f,11);
        Air("Shisha",false,16);
        Air("SunDust",true,84);
        foreach(var p in new[]{new Vector2(4.39f,4.18f),new Vector2(4.42f,1.31f),new Vector2(-2.91f,-2.33f),
            new Vector2(-.58f,-3.01f),new Vector2(-9.32f,-1.67f),new Vector2(-6.19f,-1.67f)}) Place("Shisha",p.x,.88f,p.y);
        Place("SunDust",1,.27f,.1f);
        Place("SunDust",-7,.37f,-.5f,87);
        Place("SunDust",7,.51f,13.6f,25);
        BakeProbes();
        foreach(var go in SceneManager.GetActiveScene().GetRootGameObjects()){
            bool stationary=!go.GetComponentInChildren<Warsha.EnvironmentArt.LaneRoutine>() &&
                !go.GetComponentInChildren<Warsha.EnvironmentArt.MarketPose>();
            foreach(var mr in go.GetComponentsInChildren<MeshRenderer>()){
                if(mr.sharedMaterial.name=="Air")continue;
                if(stationary && go.name!="PowerSpan" && go.name!="CyberStation"){
                    GameObjectUtility.SetStaticEditorFlags(mr.gameObject,StaticEditorFlags.BatchingStatic);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(mr.gameObject);
                }
            }
        }
    }
    static Material Motion(string key,int mode){
        string path=Root+"Materials/"+key+mode+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(Lit(key));AssetDatabase.CreateAsset(mat,path);}
        mat.shader=Shader.Find("Warsha/LaneLight");
        mat.enableInstancing=true;
        mat.SetFloat("_Motion",mode);
        EditorUtility.SetDirty(mat);
        return mat;
    }
    static void Air(string name,bool dust,int count){
        Begin(name);
        var rng=new System.Random(27);
        var verts=new List<Vector3>();var uv=new List<Vector2>();var settings=new List<Vector2>();var indices=new List<int>();
        for(int i=0;i<count;i++){
            var center=dust?new Vector3((float)rng.NextDouble()*4-2,(float)rng.NextDouble(),(float)rng.NextDouble()*2-1):Vector3.zero;
            for(int j=0;j<4;j++){
                verts.Add(center);
                uv.Add(new Vector2(j%2*2-1,j/2*2-1));
                settings.Add(new Vector2((float)i/count,dust?1:0));
            }
            int k=i*4;indices.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});
        }
        string file=Root+"Environment/"+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
        if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,file);}
        mesh.Clear();mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetUVs(1,settings);mesh.SetTriangles(indices,0);
        mesh.bounds=new Bounds(Vector3.up*(dust?1.5f:.5f),dust?new Vector3(5,3.5f,3):new Vector3(.8f,1.4f,.8f));
        EditorUtility.SetDirty(mesh);
        const string air=Root+"Materials/Air.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(air);
        if(!mat){mat=new Material(Shader.Find("Warsha/LocalAir"));AssetDatabase.CreateAsset(mat,air);}
        root.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mr=root.AddComponent<MeshRenderer>();mr.sharedMaterial=mat;
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        Finish();
    }

    // One-metre irradiance grid for the limestone shader. Red stores sky
    // visibility, green and blue store occluded warm and cool lamp influence.
    static void BakeProbes(){
        Physics.SyncTransforms();
        const int w=64,h=16,d=36;
        const string path=Root+"Lighting/LaneProbes.asset";
        var grid=AssetDatabase.LoadAssetAtPath<Texture3D>(path);
        if(!grid){
            grid=new Texture3D(w,h,d,TextureFormat.RGBA32,false);
            AssetDatabase.CreateAsset(grid,path);
        }
        grid.wrapMode=TextureWrapMode.Clamp;
        grid.filterMode=FilterMode.Bilinear;
        var data=new Color32[w*h*d];
        var lamps=new Vector3[]{new(5,2.7f,11),new(10,2.7f,11),new(14.45f,2.7f,11),
            new(-1.5f,2.52f,11.25f),new(-16.1f,1.2f,8.9f),new(-14.85f,1.2f,7.4f),
            new(17.5f,13.75f,3.9f),new(29.7f,7,11),new(1,3.35f,6.15f),new(-25.75f,2.84f,11.3f),new(-29.9f,2.7f,11.45f),new(11,3.37f,4)};
        var sky=new Vector3[]{Vector3.up,new(1,1,0),new(-1,1,0),new(0,1,1),new(0,1,-1)};
        for(int z=0;z<d;z++)for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            var p=new Vector3(x-31.5f,y+.5f,z-17.5f);
            float sun=0,warm=0,cool=0;
            foreach(var ray in sky)if(!Physics.Raycast(p,ray,12))sun+=.2f;
            for(int i=0;i<lamps.Length;i++){
                float energy=1-(p-lamps[i]).sqrMagnitude/19;
                if(energy<=0 || Physics.Linecast(p,lamps[i]))continue;
                if(i==lamps.Length-1)cool=energy;
                else warm=Mathf.Max(warm,energy);
            }
            data[x+w*(y+h*z)]=new Color(sun,warm,cool,1);
        }
        grid.SetPixels32(data);grid.Apply();EditorUtility.SetDirty(grid);
        foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{Root+"Materials"})){
            var m=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            if(!m.HasProperty("_LaneProbes"))continue;
            m.SetTexture("_LaneProbes",grid);
            EditorUtility.SetDirty(m);
        }
    }
}

