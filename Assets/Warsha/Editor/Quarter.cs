using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

// Each module bakes its tinted geometry into one mesh per shared surface.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static partial class Quarter {
    const string Root="Assets/Warsha/", PathName=Root+"Scenes/Environment.unity";
    static GameObject root;
    static Dictionary<string,List<CombineInstance>> parts;
    static List<Mesh> scratch;
    static Transform Node(string name,float x,float y,float z){
        var t=new GameObject(name).transform;
        t.SetParent(root.transform,false);
        t.localPosition=new Vector3(x,y,z);
        return t;
    }
    static void Begin(string name){
        root=new GameObject(name);
        parts=new Dictionary<string,List<CombineInstance>>();
        scratch=new List<Mesh>();
    }
    static void Box(float x,float y,float z,float w,float h,float d,string tint,string surface="Paint",float angle=0, string shape="Cube",float tilt=0,float roll=0){
        var mesh=Object.Instantiate(Resources.GetBuiltinResource<Mesh>(shape+".fbx"));
        ColorUtility.TryParseHtmlString("#"+tint,out var color);
        var colors=new Color[mesh.vertexCount];
        System.Array.Fill(colors,color.linear);
        mesh.colors=colors;
        scratch.Add(mesh);
        if(!parts.ContainsKey(surface))parts[surface]=new List<CombineInstance>();
        parts[surface].Add(new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(new Vector3(x,y,z),Quaternion.Euler(tilt,angle,roll),new Vector3(w,shape=="Cylinder"?h*.5f:h,d))});
    }
    static void Solid(float x,float y,float z,float w,float h,float d){
        var b=root.AddComponent<BoxCollider>();b.center=new Vector3(x,y,z);b.size=new Vector3(w,h,d);
    }
    static void Finish(string folder="Props"){
        foreach(var pair in parts){
            string path=Root+"Environment/"+root.name+"_"+pair.Key+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh=!mesh;
            if(fresh)mesh=new Mesh();
            mesh.Clear();
            mesh.CombineMeshes(pair.Value.ToArray());
            if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
            var t=Node(pair.Key,0,0,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/"+pair.Key+".mat");
        }
        foreach(var m in scratch)Object.DestroyImmediate(m);
        PrefabUtility.SaveAsPrefabAsset(root,Root+folder+"/"+root.name+".prefab");
        Object.DestroyImmediate(root);
    }
    static void Place(string name,float x,float y,float z,float yaw=0,string folder="Props"){
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+folder+"/"+name+".prefab");
        var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
        t.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }
    public static void Build(){
        if(Application.isPlaying)throw new System.InvalidOperationException();
        var active=SceneManager.GetActiveScene();
        var previous=SceneManager.GetSceneByPath(PathName);
        if(previous.IsValid()){
            if(previous.isDirty)throw new System.InvalidOperationException("Save environment edits first");
            EditorSceneManager.CloseScene(previous,true);
        }
        foreach(var dir in new[]{"Scenes","Props","Architecture","Environment"})Directory.CreateDirectory(Root+dir);
        AssetDatabase.Refresh();
        var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(s);
        try{
            Begin("ReedScreen");
            for(int i=-1;i<=1;i+=2)Box(i*.72f,.76f,0,.085f,1.52f,.085f,"BC906A","Timber");
            for(int i=0;i<3;i++)Box(0,.18f+i*.59f,0,1.44f,.075f,.075f,"925F35");
            for(int i=-11;i<=11;i++)Box(i*.059f,.76f,.04f,.049f,1.25f,.024f,i%3==0?"BD8551":"D6A368");
            Solid(0,.76f,0,1.52f,1.52f,.12f);
            Finish("Architecture");
            Begin("TeaStool");
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Box(i*.135f,.21f,j*.135f,.043f,.42f,.043f,"784629");
            Box(0,.22f,0,.305f,.035f,.035f,"945331");
            Box(0,.43f,0,.36f,.06f,.36f,"B37748");
            Box(0,.47f,0,.34f,.03f,.34f,"BA6441","Kilim");
            Solid(0,.24f,0,.35f,.48f,.35f);
            Node("Anchor_Seat",0,.49f,0);Node("Anchor_Interact",0,0,-.62f);
            Finish();
            Place("ReedScreen",-21.6f,0,4.4f,90,"Architecture");
            Place("TeaStool",-21f,0,4.82f);
            Place("TeaStool",-21f,0,3.98f,180);
            // stages
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(s,PathName))throw new IOException(PathName);
        }finally{SceneManager.SetActiveScene(active);}
    }
}
