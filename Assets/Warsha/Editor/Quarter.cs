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
    static void Round(float x,float y,float z,float d,float h,string color){
        Box(x,y,z,d*.5f,h,d*.5f,color,"Paint",0,"Cylinder");
    }
    static void Wall(float x,float y,float z,float w,float h,float d){
        Box(x,y,z,w,h,d,"EBD4B4","Stucco"); Solid(x,y,z,w,h,d);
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
            Stage3();
            // stages
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(s,PathName))throw new IOException(PathName);
        }finally{SceneManager.SetActiveScene(active);}
    }
    static void Stage3(){
        Begin("TeaCabinet");
        Box(0,0,0,1.62f,1.15f,.06f,"50311F");
        for(int j=0;j<3;j++){
            float y=j*.34f-.48f;
            Box(0,y,-.12f,1.7f,.05f,.28f,"AD713A");
            for(int i=-4;i<=4;i++){
                float x=.165f*i;
                if(j==2){
                    Round(x,y+.13f,-.14f,.136f,.21f,"BC623A");
                    Round(x,y+.24f,-.14f,.14f,.03f,"DCB26A");
                }else{
                    Round(x,y+.096f,-.14f,.094f,.14f,"90B3B1");
                    Round(x,y+.16f,-.14f,.104f,.014f,"E3F0DF");
                }
            }
        }
        for(int i=-1;i<=1;i+=2)Box(.81f*i,0,-.1f,.05f,1.14f,.24f,"92532B");
        Finish();
        Place("TeaCabinet",-.65f,1.53f,8.74f);
        Place("TeaCabinet",2.65f,1.53f,8.74f);
        Begin("StaffAnnex");
        Wall(0,1.39f,0,6,2.78f,.14f);
        foreach(float x in new[]{-2.93f,1f,2.93f})Wall(x,1.39f,1.38f,.14f,2.78f,2.76f);
        Wall(-1.8f,1.4f,2.7f,2.4f,2.8f,.14f);
        Wall(1,1.4f,2.7f,.75f,2.8f,.14f);
        Wall(2.76f,1.4f,2.7f,.48f,2.8f,.14f);
        Wall(0,2.54f,2.7f,6,.51f,.14f);
        Wall(0,2.85f,1.43f,6.3f,.16f,3);
        Box(0,.012f,1.38f,5.96f,.035f,2.72f,"E0DAC2","Ceramic");
        for(int i=0;i<2;i++){
            float x=i==0?0:1.95f;
            Node(i==0?"Anchor_Staff":"Anchor_Door",x,0,2.72f);
            Box(x,2.65f,2.81f,1.34f,.09f,.09f,"ECE1A4","Glow");
            Box(x+.51f,1.12f,2.16f,.08f,2.21f,1.04f,"42817D","Shutter");
            Solid(x+.51f,1.12f,2.16f,.08f,2.21f,1.04f);
            for(int j=0;j<3;j++)Box(x+.455f,.25f+j*.85f,2.16f,.03f,.08f,1.03f,"20514A");
        }
        Solid(2.66f,.86f,1.36f,.43f,.21f,.56f);
        Box(-1.88f,1.42f,2.79f,1.92f,1.32f,.05f,"305359");
        for(int i=0;i<10;i++)Box(-1.88f,1+i*.11f,2.84f,1.87f,.064f,.08f,"699684");
        Box(-1.06f,.45f,.48f,3.58f,.86f,.73f,"895431","Timber");
        Box(-1.06f,.92f,.48f,3.6f,.08f,.79f,"D7C99D");
        Solid(-1.06f,.5f,.48f,3.6f,1,.79f);
        for(int i=0;i<4;i++){
            float x=-2.38f+i*.86f;
            Box(x,.49f,.851f,.8f,.72f,.04f,"A76B46");
            Box(x,.73f,.883f,.21f,.03f,.05f,"E1B771");
        }
        Box(-.19f,.97f,.5f,.77f,.03f,.52f,"6D857E");
        Box(-.19f,1.12f,.25f,.05f,.35f,.05f,"D5DDCD");
        Box(-.19f,1.29f,.35f,.05f,.05f,.24f,"D5DDCD");
        for(int i=0;i<3;i++){
            float x=-2.45f+i*.62f;
            Round(x,1,.53f,.44f,.08f,"232323");
            Round(x,1.19f,.53f,.34f,.33f,i==1?"CC8953":"A5A89C");
            Round(x,1.38f,.53f,.39f,.04f,"D5C6AA");
            Round(x,1.42f,.53f,.075f,.06f,"372922");
            Box(x+.23f,1.24f,.53f,.22f,.05f,.06f,"472E25");
        }
        Round(-2.5f,.5f,1.31f,.45f,.9f,"477475");
        Round(-2.5f,.98f,1.31f,.23f,.15f,"A6794A");
        Solid(-2.5f,.55f,1.31f,.46f,1.1f,.46f);
        Box(2,.72f,.27f,.52f,.58f,.26f,"EBE7D6");
        Round(2,.24f,.58f,.42f,.48f,"EEE9DF");
        Round(2,.48f,.58f,.51f,.08f,"D9DCD0");
        Round(2,.53f,.58f,.34f,.02f,"678986");
        Solid(2,.38f,.51f,.53f,.76f,.74f);
        Box(2.66f,.86f,1.36f,.43f,.21f,.56f,"DFE3D6");
        Box(2.83f,1.52f,1.36f,.05f,.79f,.52f,"9BAEA9");
        Finish("Architecture");
        Place("StaffAnnex",-1,0,9.4f,0,"Architecture");
        Place("TeaCabinet",-2.6f,2.08f,9.52f,180);
    }
}
