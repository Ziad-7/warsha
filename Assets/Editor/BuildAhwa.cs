using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class BuildAhwa {
    const string folder="Assets/Generated/";
    const string scenePath="Assets/Ahwa2006.unity";
    [InitializeOnLoadMethod] static void FirstVisit() {
        if(!File.Exists(scenePath) && !Application.isBatchMode)
            EditorApplication.delayCall += Create;
    }
    static string Label(BinaryReader r) {
        var s=new StringBuilder();
        for(int b;(b=r.ReadByte())!=0;) s.Append((char)b);
        return s.ToString();
    }
    static Vector3 Vec(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
    static T Save<T>(T obj,string id) where T:UnityEngine.Object {
        string path=folder+id+".asset";
        AssetDatabase.CreateAsset(obj,path);
        return obj;
    }
    public static void Create() {
        if(File.Exists(scenePath)) return;
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(!AssetDatabase.IsValidFolder("Assets/Generated")) AssetDatabase.CreateFolder("Assets","Generated");
        PlayerSettings.colorSpace=ColorSpace.Linear;
        var renderer=Save(ScriptableObject.CreateInstance<UniversalRendererData>(),"Forward");
        var pipeline=Save(UniversalRenderPipelineAsset.Create(renderer),"Courtyard");
        pipeline.shadowDistance=42;
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.renderPipeline=pipeline;
        var shader=Shader.Find("Warsha/Limestone");
        if(!shader) throw new Exception("Missing courtyard shader");
        var nodes=new Dictionary<string,Transform>();
        var mats=new Dictionary<string,Material>();
        var world=new GameObject("Giza").transform;
        var hero=new GameObject("Ziad").transform;
        var server=new GameObject("Server").transform;
        int count=0;
        using(var r=new BinaryReader(File.OpenRead("Tools/Ahwa.bin"))) {
            while(r.BaseStream.Position<r.BaseStream.Length) {
                string id=Label(r), surface=Label(r);
                Vector3 origin=Vec(r);
                int size=r.ReadInt32(), length=r.ReadInt32();
                if(!nodes.TryGetValue(id,out var root)) {
                    root=nodes[id]=new GameObject(id).transform;
                    root.parent=id.StartsWith("Ziad_")?hero:
                        (id=="ServerBody"||id.StartsWith("Leg"))?server:world;
                    root.localPosition=origin;
                }
                var positions=new Vector3[size];var normals=new Vector3[size];
                var colors=new Color[size];var uv=new Vector2[size];var tri=new int[length];
                for(int i=0;i<size;i++) {
                    positions[i]=Vec(r);normals[i]=Vec(r);
                    uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    colors[i]=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                }
                for(int i=0;i<length;i++) tri[i]=r.ReadInt32();
                var mesh=new Mesh { indexFormat=IndexFormat.UInt32,vertices=positions,normals=normals,colors=colors,uv=uv,triangles=tri };
                Save(mesh,id+"_"+count++);
                if(!mats.TryGetValue(surface,out var mat)) {
                    mat=mats[surface]=new Material(shader);
                    if(surface!="Paint" && surface!="Glow") {
                        string file=surface=="Clothes"?"people":"T_"+surface;
                        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/"+file+".png");
                        if(!tex) throw new Exception(file);
                        mat.SetTexture("_BaseMap",tex);
                    }
                    mat.SetFloat("_Lit",surface=="Artwork"||surface=="Glow"?0:1);
                    AssetDatabase.CreateAsset(mat,folder+surface+".mat");
                }
                var go=new GameObject(surface);
                go.transform.SetParent(root,false);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=mat;
                if(id.StartsWith("Table")||id.StartsWith("Ahwa")||id.StartsWith("Cyber")||
                    id.StartsWith("Block")||id.StartsWith("Terrace")||id.StartsWith("Garden")||id.StartsWith("Fittings"))
                    go.AddComponent<MeshCollider>().sharedMesh=mesh;
            }
        }
        nodes["Waiter_01"].gameObject.SetActive(false);
        server.position=new Vector3(1.5f,0,5.8f);
        nodes["LegLeft"].localPosition=new Vector3(-.097f,.88f,0);
        nodes["LegRight"].localPosition=new Vector3(.097f,.88f,0);
        foreach(string id in new[]{"Seated","RestArm","Tea","Coffee","SipTea","SipCoffee"}) nodes[id].gameObject.SetActive(false);
        var player=new GameObject("Player");
        player.transform.position=new Vector3(.32f,.04f,-5.44f);
        hero.SetParent(player.transform,false);
        hero.localRotation=Quaternion.Euler(0,180,0);
        var cc=player.AddComponent<CharacterController>();
        cc.center=Vector3.up*.91f;cc.height=1.76f;cc.radius=.26f;cc.stepOffset=.19f;
        var ground=new GameObject("Walkable pavement").AddComponent<BoxCollider>();
        ground.size=new Vector3(100,.2f,80);ground.center=Vector3.down*.1f;
        var cam=new GameObject("Street camera").AddComponent<Camera>();
        cam.tag="MainCamera";cam.gameObject.AddComponent<AudioListener>();
        cam.nearClipPlane=.045f;cam.farClipPlane=500;cam.fieldOfView=62;
        cam.transform.position=player.transform.position+new Vector3(0,1.82f,-2.65f);
        cam.transform.rotation=Quaternion.Euler(9,0,0);
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.67f,.81f,.88f);
        var sun=new GameObject("Afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(48,36,0);sun.color=new Color(1,.91f,.78f);sun.intensity=1.14f;
        RenderSettings.sun=sun;
        var cafe=player.AddComponent<Cafe>();
        cafe.view=cam;cafe.server=server;cafe.world=world;cafe.hero=hero;
        cafe.layout=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Art/Seats.json");
        AudioClip Clip(string id)=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Art/"+id+".wav");
        cafe.steps=Clip("Step");cafe.glass=Clip("Glass");cafe.sip=Clip("Sip");
        var audio=player.AddComponent<AudioSource>();audio.clip=Clip("Courtyard");audio.loop=true;audio.volume=.52f;
        if(!EditorSceneManager.SaveScene(scene,scenePath)) throw new Exception("Scene save failed");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log($"WARSHA assembled {nodes.Count} groups, {count} meshes, {mats.Count} materials.");
    }
}
