using Warsha.EnvironmentArt;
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
    static Material Lit(string key){
        if(key=="Lane")return AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/Lane.mat");
        string path=Root+"Materials/"+key+".mat";
        var shared=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!shared){
            shared=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/"+key+".mat"));
            shared.shader=Shader.Find("Warsha/LaneLight");
            shared.enableInstancing=true;
            AssetDatabase.CreateAsset(shared,path);
        }
        return shared;
    }
    static void Finish(string folder="Props"){
        foreach(var pair in parts){
            string path=Root+"Environment/"+root.name+"_"+pair.Key+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool fresh=!mesh;
            if(fresh)mesh=new Mesh();
            mesh.Clear();
            mesh.CombineMeshes(pair.Value.ToArray());
            mesh.Optimize();
            if(fresh)AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
            var t=Node(pair.Key,0,0,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=Lit(pair.Key);
            if(pair.Key=="Glow" || pair.Key=="Lane" || mesh.bounds.size.magnitude<1.2f)
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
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
    static void Wheels(float spacing,float width){
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            Box(i*spacing,.335f,j*width,.335f,.21f,.335f,"19191C","Paint",0,"Cylinder",90);
            Box(i*spacing,.335f,j*(width+.11f),.18f,.038f,.18f,"969A94","Paint",0,"Cylinder",90);
        }
    }
    static LaneRoutine Actor(string name,Vector3 pos){
        var t=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Props/"+name+".prefab"));
        t.transform.position=pos;
        PrefabUtility.RecordPrefabInstancePropertyModifications(t.transform);
        return t.AddComponent<LaneRoutine>();
    }
    static void Sound(string name,Vector3 position,float gain,float near,float far){
        Begin(name+"Source");
        var a=root.AddComponent<AudioSource>();
        a.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"EnvironmentAudio/"+name+".wav");
        a.volume=gain;a.loop=true;a.playOnAwake=true;a.spatialBlend=1;
        a.minDistance=near;a.maxDistance=far;a.dopplerLevel=0;a.rolloffMode=AudioRolloffMode.Linear;
        root.AddComponent<LaneAmbience>();
        Finish("EnvironmentAudio");
        Place(name+"Source",position.x,position.y,position.z,0,"EnvironmentAudio");
    }
    public static void Build(){
        if(Application.isPlaying)throw new System.InvalidOperationException();
        var active=SceneManager.GetActiveScene();
        var previous=SceneManager.GetSceneByPath(PathName);
        if(previous.IsValid()){
            if(previous.isDirty)throw new System.InvalidOperationException("Save environment edits first");
            EditorSceneManager.CloseScene(previous,true);
        }
        foreach(var dir in new[]{"Scenes","Props","Architecture","Environment","Materials","EnvironmentAudio"})Directory.CreateDirectory(Root+dir);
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
            Stage4();
            Stage5();
            Stage6();
            Stage7();
            Stage8();
            Stage9();
            Stage10();
            DetailPass();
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
    static void Stage4(){
        Begin("MahattaMicrobus");
        Box(0,.69f,0,4.62f,.73f,1.76f,"E0DAC5");
        Box(0,1.46f,0,4.48f,.88f,1.68f,"36474C");
        Box(0,1.95f,0,4.56f,.12f,1.76f,"F4ECD7");
        for(int s=-1;s<=1;s+=2){
            Box(0,.81f,s*.887f,4.6f,.17f,.02f,"287B9C");
            Box(0,.69f,s*.887f,4.6f,.04f,.02f,"C05634");
            for(int j=0;j<6;j++)Box(-2.22f+j*.89f,1.47f,s*.837f,.073f,.9f,.07f,"E3DCC9");
            Box(s*2.31f,.41f,0,.15f,.17f,1.84f,"343435");
            Box(2.32f,.71f,s*.61f,.04f,.19f,.35f,"FFF0C7");
            Box(-2.32f,.75f,s*.72f,.04f,.36f,.18f,"A83526");
            Box(1.86f,1.27f,s*.99f,.11f,.24f,.19f,"252824");
            Box(1.86f,1.24f,s*.9f,.04f,.04f,.19f,"252824");
            for(int i=0;i<3;i++)Box(-.9f+i*.94f,.96f,s*.9f,.18f,.043f,.04f,"333337");
        }
        for(int i=0;i<4;i++)Box(2.324f,.61f+i*.06f,0,.04f,.04f,.79f,"252928");
        Wheels(1.49f,.84f);
        Solid(0,1,0,4.65f,2,1.8f);
        Finish();
        Place("MahattaMicrobus",-22,0,-13.42f,180);
        Begin("GizaTaxi");
        Box(0,.64f,0,4.12f,.65f,1.66f,"272729");
        Box(-.15f,1.22f,0,2.36f,.55f,1.51f,"44575B");
        Box(-.15f,1.53f,0,2.4f,.1f,1.55f,"ECE2CD");
        Box(.18f,1.67f,0,.42f,.19f,.18f,"E8BD58");
        for(int s=-1;s<=1;s+=2){
            Box(-.15f,.71f,s*.836f,2.46f,.48f,.025f,"F5EEE0");
            for(int i=-1;i<=1;i++)Box(-.15f+i*1.15f,1.22f,s*.754f,.068f,.58f,.052f,"29292A");
            Box(s*2.06f,.43f,0,.12f,.13f,1.72f,"A9AEA9");
            Box(2.07f,.76f,s*.57f,.04f,.19f,.32f,"F7E6BE");
            Box(-2.07f,.77f,s*.57f,.04f,.18f,.35f,"BA3A21");
        }
        Wheels(1.34f,.81f);
        Solid(0,.78f,0,4.14f,1.56f,1.68f);
        Finish();
        Place("GizaTaxi",22,0,-7.78f);
        Begin("LaundryLine");
        Box(0,0,0,4.2f,.022f,.022f,"393230");
        string[] colors={"E4DDBD","537D96","C05633","EDE0AD","4C6761"};
        for(int i=0;i<5;i++){
            float x=-1.55f+i*.77f;
            Box(x,-.48f,0,.65f,.96f,.036f,colors[i],i==2?"Kilim":"Paint",i*2-5);
            for(int j=-1;j<=1;j+=2){
                Box(x+j*.25f,0,0,.036f,.12f,.062f,"CB985B");
                Box(x,-.85f+j*.03f,-.044f,.62f,.022f,.018f,"EDD9C0");
            }
        }
        for(int i=-1;i<=1;i+=2)Box(i*2,.05f,.45f,.045f,.06f,1,"3C3839");
        Finish();
        Place("LaundryLine",20,5.1f,-1.55f);
        Place("LaundryLine",-27,7.95f,-1.51f,3);
        Begin("PowerSpan");
        Round(0,3.42f,0,.17f,6.84f,"66574A");
        Box(0,6.42f,0,.09f,.1f,1.45f,"423F3E");
        Solid(0,3.42f,0,.19f,6.84f,.19f);
        for(int j=-1;j<=1;j++){
            Round(0,6.54f,j*.56f,.1f,.2f,"939787");
            for(int i=0;i<16;i++){
                float a=(i-8)/8f,b=(i-7)/8f;
                float sag=.7f+.13f*j;
                Box(i+.5f,6.61f-sag*(1-(a*a+b*b)*.5f),j*.56f,1.05f,.028f,.028f,"252423","Paint",0,"Cube",0,Mathf.Atan(sag*(b*b-a*a))*Mathf.Rad2Deg);
            }
        }
        Finish();
        Begin("EndPole");
        Round(0,3.42f,0,.17f,6.84f,"66574A");
        Box(0,6.42f,0,.09f,.1f,1.45f,"423F3E");
        for(int i=-1;i<=1;i++)Round(0,6.54f,i*.56f,.1f,.2f,"939787");
        Finish();
        Place("EndPole",39,0,-15.06f);
        Begin("RingRoadBridge");
        Box(0,5.4f,0,9,1.2f,58,"A79F8B","Stucco");
        for(int i=-1;i<=1;i+=2){
            Box(0,2.4f,i*6,5,4.8f,1.4f,"B7AC95","Stucco");
            Box(0,4.5f,i*6,7,.7f,2.4f,"B7AC95","Stucco");
            Box(i*4.44f,6.3f,0,.22f,.72f,58,"C9BCA4");
            for(int j=-15;j<=15;j++)Box(i*4.57f,5.78f,j*1.84f,.05f,.4f,1.84f,j%2==0?"544E43":"E6D6B8");
        }
        for(int i=-3;i<=3;i++){
            float h=7+(i*i*7+4)%11;
            Box(15,h/2,i*8,7,h,8,i%2==0?"DDB79B":"C49574","Brick");
            for(int j=0;2+j*2.4f<h-.8f;j++)for(int k=0;k<3;k++)
                Box(11.45f,2+j*2.4f,i*8+2*k-2,.18f,1.5f,1.1f,"51433B");
        }
        Finish("Architecture");
        Place("RingRoadBridge",44,0,-10.5f,0,"Architecture");
        Place("RingRoadBridge",-44,0,-10.5f,180,"Architecture");
        for(int x=-25;x<=23;x+=16)Place("PowerSpan",x,0,-15.06f);
    }
    static void Stage5(){
        Begin("GardenBasin");
        Round(0,.11f,0,1.86f,.22f,"C6AE85");
        Round(0,.29f,0,1.68f,.18f,"397879");
        Round(0,.4f,0,1.82f,.1f,"D8BD90");
        Round(0,.455f,0,1.56f,.022f,"47898C");
        Round(0,.61f,0,.28f,.35f,"CAAC7D");
        Round(0,.83f,0,.54f,.12f,"DEBE90");
        for(int i=0;i<24;i++){
            float a=i*15*Mathf.Deg2Rad;
            Box(.845f*Mathf.Sin(a),.29f,.845f*Mathf.Cos(a),.176f,.11f,.035f,i%2==0?"ECE0BE":"60ADA6","Paint",i*15);
        }
        Solid(0,.23f,0,1.65f,.46f,1.65f);
        Node("Anchor_Audio",0,.9f,0);
        Finish();
        Place("GardenBasin",-14.85f,0,8.66f);
        Begin("GardenLight");
        Round(0,.4f,0,.075f,.8f,"354841");
        Round(0,.08f,0,.19f,.16f,"36443A");
        Round(0,.82f,0,.24f,.09f,"4C6156");
        Box(0,.96f,0,.09f,.23f,.09f,"FBD797","Glow",0,"Cylinder");
        Round(0,1.095f,0,.27f,.06f,"354841");
        Round(0,1.15f,0,.15f,.07f,"546A62");
        Solid(0,.56f,0,.16f,1.12f,.16f);
        Finish();
        Place("GardenLight",-14.85f,0,7.4f);
        Place("GardenLight",-16.1f,0,8.9f);
        Begin("BaladiPlanter");
        Round(0,.17f,0,.4f,.34f,"B05632");
        Round(0,.32f,0,.45f,.07f,"DC8650");
        Round(0,.36f,0,.37f,.02f,"493424");
        for(int i=0;i<12;i++){
            float a=i*137*Mathf.Deg2Rad;
            float x=Mathf.Sin(a)*.14f,z=Mathf.Cos(a)*.14f;
            Box(x,.51f,z,.087f,.4f,.047f,i%2==0?"5F8238":"7A9D45","Paint",i*137,"Cube",42);
            Box(1.6f*x,.66f,1.6f*z,.114f,.11f,.117f,i%3==0?"ED9E3F":"C93731","Paint",i*137,"Cube",35);
        }
        Solid(0,.2f,0,.4f,.4f,.4f);
        Finish();
        Place("BaladiPlanter",-21,0,3.41f);
        Place("BaladiPlanter",-20.9f,0,5.39f,64);
        Place("BaladiPlanter",-4.3f,0,12.27f);
    }
    static void Stage6(){
        Begin("BeigeCRT");
        Box(0,1.06f,.49f,.55f,.44f,.42f,"CEC4A3");
        Box(0,1.06f,.272f,.44f,.33f,.023f,"5280A8");
        Box(0,.837f,.45f,.32f,.07f,.24f,"D4D1BE");
        Box(0,.83f,.04f,.46f,.038f,.14f,"D8CDAE");
        Box(.36f,.832f,.05f,.074f,.044f,.11f,"D2C8C0");
        for(int i=0;i<4;i++)Box(0,.854f,i*.03f,.42f,.012f,.022f,"8F8C84");
        Finish();
        Begin("CyberStation");
        Node("Anchor_Seat",0,.46f,-.63f);
        Node("Anchor_Monitor",0,1.064f,.264f);
        Node("Anchor_MonitorCamera",0,1.064f,-.21f);
        Node("Anchor_Keyboard",0,.85f,.04f);
        Node("Anchor_Mouse",.36f,.85f,.05f);
        Node("Anchor_Interact",0,0,-1.24f);
        Box(.5f,1.046f,.54f,.21f,.48f,.41f,"343839");
        for(int i=0;i<3;i++)Box(.5f,1.22f-.055f*i,.328f,.18f,.042f,.02f,"585858");
        Box(.54f,1.036f,.319f,.044f,.013f,.02f,"94C776","Glow");
        for(int i=0;i<5;i++)Box(.5f,.86f+i*.025f,.324f,.14f,.01f,.02f,"12191D");
        Box(.39f,.81f,.084f,.27f,.009f,.25f,"385674");
        Box(.37f,.826f,.225f,.014f,.015f,.24f,"1E211E","Paint",-18);
        Box(.29f,.826f,.368f,.17f,.012f,.014f,"21211E","Paint",23);
        var hardware=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Props/BeigeCRT.prefab"))).transform;
        hardware.SetParent(root.transform,false);
        Finish();
        for(int row=0;row<2;row++)for(int i=0;i<5;i++){
            var t=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Props/CyberStation.prefab"))).transform;
            t.SetPositionAndRotation(new Vector3(row==0?8.93f:13.07f,0,7.5f-1.4f*i),Quaternion.Euler(0,row==0?-90:90,0));
            // The reference scene already supplies each display, keyboard and mouse.
            var existing=t.Find("BeigeCRT").gameObject;
            existing.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(existing);
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        }
        Begin("CyberReception");
        Box(0,.49f,0,1.75f,.98f,.62f,"A5784C","Timber");
        Box(0,1,0,1.83f,.06f,.72f,"DDD6BD");
        Solid(0,.52f,0,1.82f,1.04f,.7f);
        Box(-.47f,1.09f,0,.52f,.12f,.36f,"444A49");
        for(int i=0;i<8;i++)Box(-.67f+.055f*i,1.1f,-.19f,.022f,.022f,.03f,i==4?"DE9422":"9BD35B","Glow");
        for(int i=0;i<4;i++)Box(.47f,1.046f+i*.027f,.03f,.35f,.025f,.24f,i==3?"DFDAB6":"536383","Paint",i*5);
        Node("Anchor_Stand",0,0,.76f);
        Finish();
        Place("CyberReception",11,0,8.1f);
        Begin("SplitCooler");
        Box(0,0,0,1.45f,.44f,.3f,"D6D2BA");
        for(int i=0;i<4;i++)Box(0,-.072f-i*.032f,-.15f,1.27f,.019f,.03f,"373B3B");
        Box(.55f,.08f,-.154f,.069f,.02f,.03f,"95D074","Glow");
        Node("Anchor_Audio",0,-.2f,-.19f);
        Finish();
        Place("SplitCooler",11,3.13f,8.7f);
    }
    static void Stage7(){
        Directory.CreateDirectory(Root+"Materials");
        AssetDatabase.Refresh();
        string path=Root+"Materials/Lane.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){
            mat=new Material(Shader.Find("Warsha/Limestone"));
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/Lane.png"));
            mat.SetFloat("_Lit",0);
            AssetDatabase.CreateAsset(mat,path);
        }
        for(int i=0;i<4;i++){
            Begin("Sign"+i);
            Box(0,0,0,2.6f,.65f,.04f,"FFFFFF","Lane");
            var mesh=scratch[0];var uv=mesh.uv;
            var vertices=mesh.vertices;
            for(int j=0;j<uv.Length;j++){
                var v=vertices[j];
                uv[j]=new Vector2(.5f+(v.z>0?-v.x:v.x),(3.5f-i+v.y)*.25f);
            }
            mesh.uv=uv;
            Finish();
        }
        Place("Sign3",11,2.89f,.37f);
        string[] names={"Oven","Greengrocer","Grocer"};
        for(int i=0;i<3;i++){
            float x=i==2?14.45f:5+i*5;
            Begin(names[i]);
            if(i==0){
                Wall(-1.16f,1.53f,0,2.08f,3.06f,.14f);
                Wall(1.59f,1.53f,0,1.22f,3.06f,.14f);
                Wall(.43f,2.68f,0,1.1f,.76f,.14f);
            }else Wall(0,1.53f,0,4.4f,3.06f,.14f);
            Wall(-2.14f,1.53f,1.5f,.12f,3.06f,3);
            if(i!=1)Wall(2.14f,1.53f,1.5f,.12f,3.06f,3);
            Wall(0,3.15f,1.5f,4.55f,.18f,3.25f);
            Wall(0,2.66f,2.94f,4.4f,.81f,.14f);
            Box(0,.018f,1.54f,4.3f,.036f,3,"DECAAD","Paving");
            for(int j=0;j<14;j++){
                string tint=j%2==0?"F5E5BE":i==0?"B2512B":i==1?"34704C":"296178";
                Box(-2.08f+j*.32f,2.28f,3.34f,.32f,.05f,.89f,tint,"Paint",0,"Cube",12);
                Box(-2.08f+j*.32f,2.13f,3.77f,.32f,.16f,.04f,tint);
            }
            Box(-.86f,.49f,2.52f,2.24f,.96f,.68f,"C7A077","Timber");
            Solid(-.86f,.49f,2.52f,2.24f,.96f,.68f);
            Box(-.86f,.985f,2.52f,2.31f,.075f,.73f,"BD9569");
            if(i==0){
                Box(-1.13f,1.16f,.49f,1.82f,2.3f,.82f,"B68265","Brick");
                Box(-1.13f,1.22f,.91f,1.53f,.69f,.05f,"31251A");
                Box(-1.13f,.96f,.94f,1.35f,.09f,.07f,"CE5E29","Glow");
                Solid(-1.13f,1.16f,.49f,1.82f,2.3f,.82f);
                for(int j=0;j<6;j++)for(int k=0;k<3;k++)Round(-1.8f+j*.35f,1.04f+.047f*k,2.53f,.318f,.05f,k==2?"DEAD65":"B47C47");
            }else if(i==1){
                for(int j=0;j<3;j++){
                    Box(-1.59f+j*.73f,1.1f,2.52f,.69f,.16f,.62f,"8D633F");
                    for(int k=0;k<16;k++)Box(-1.82f+j*.73f+k%4*.15f,1.23f,2.31f+k/4*.14f,.073f,.078f,.073f,j==0?"D04422":j==1?"EEA134":"719345","Paint",k*31,"Sphere");
                }
            }else{
                for(int j=0;j<5;j++){
                    Box(0,.43f+j*.41f,.34f,3.8f,.05f,.52f,"5D493A");
                    for(int k=0;k<14;k++)Box(-1.69f+k*.26f,.6f+j*.41f,.41f,.22f,.295f,.24f,(j+k/4)%3==0?"D99B44":j%2==0?"A74032":"608B68");
                }
                Solid(0,1,.34f,3.8f,2.2f,.52f);
            }
            Node("Anchor_Stand",-.8f,0,1.61f);
            Node("Anchor_Interact",-.8f,0,3.37f);
            Node("Anchor_Door",1.12f,0,3);
            Finish("Architecture");
            Place(names[i],x,0,9.4f,0,"Architecture");
            Place("Sign"+i,x,2.7f,12.46f,0);
        }
    }
    static void Stage8(){
        Begin("BackStairs");
        for(int f=0;f<2;f++){
            float z=f==0?11.95f:10.22f;
            for(int j=0;j<36;j++){
                float x=18+.29f*(f==0?j+.5f:35.5f-j);
                float y=(f*36+j+1)*.17f;
                Box(x,y-.12f,z,.3f,.24f,1.65f,"C6B69D");
                if(j%3==0)for(int s=-1;s<=1;s+=2)Box(x,y+.42f,z+s*.79f,.044f,1,.044f,"504437");
            }
            for(int s=-1;s<=1;s+=2){
                float angle=f==0?30.38f:-30.38f;
                Box(23.22f,4.06f+6.12f*f,z+s*.79f,12.23f,.06f,.06f,"6C5240","Paint",0,"Cube",0,angle);
                var guard=Node("Rail",23.22f,3.56f+6.12f*f,z+s*.79f);
                guard.localRotation=Quaternion.Euler(0,0,angle);
                guard.gameObject.AddComponent<BoxCollider>().size=new Vector3(12.09f,1.15f,.06f);
            }
            var slope=Node("Slope",23.22f,3.015f+f*6.12f,z);
            slope.localRotation=Quaternion.Euler(0,0,f==0?30.38f:-30.38f);
            slope.gameObject.AddComponent<BoxCollider>().size=new Vector3(12.1f,.18f,1.58f);
        }
        Wall(29.26f,6.02f,11.08f,1.66f,.2f,3.38f);
        Wall(30,6.56f,11.08f,.14f,.9f,3.38f);
        for(float z=9.47f;z<13;z+=3.24f)Wall(29.26f,6.56f,z,1.66f,.9f,.13f);
        for(int i=0;i<3;i++){
            float height=(3+i*4)*.586f-.17f;
            Wall(21+i*4,height/2,11.95f,.26f,height,.32f);
            Wall(21+i*4,(12.07f-height)/2,10.22f,.26f,12.07f-height,.32f);
        }
        Wall(29.26f,3,11.08f,.45f,6,.45f);
        Finish("Architecture");
        Place("BackStairs",0,0,0,0,"Architecture");
        Begin("RoofLanding");
        Wall(20,12.12f,4.64f,9.74f,.24f,9.18f);
        Wall(16.59f,12.12f,10.06f,2.84f,.24f,1.74f);
        for(int i=0;i<3;i++){
            float x=i==0?15.22f:i==1?24.77f:20;
            float z=i==2?.15f:4.7f;
            float w=i==2?9.5f:.17f,d=i==2?.17f:9.12f;
            Box(x,12.64f,z,w,.8f,d,"D59873","Brick");
            Solid(x,12.64f,z,w,.8f,d);
        }
        Wall(15.23f,12.65f,10,.15f,.82f,1.9f);
        Wall(16.59f,12.65f,10.88f,2.8f,.82f,.13f);
        Wall(21.35f,12.65f,9.15f,6.94f,.82f,.13f);
        Round(23.62f,13.16f,7.47f,1.55f,1.83f,"343D42");
        for(int i=0;i<6;i++)Round(23.62f,12.43f+i*.29f,7.47f,1.62f,.064f,"485053");
        Round(23.62f,14.12f,7.47f,.63f,.14f,"26292E");
        Solid(23.62f,13.16f,7.47f,1.5f,1.87f,1.5f);
        for(int s=-1;s<=1;s+=2)Round(20.5f+2*s,13.21f,9.08f,.082f,1.96f,"373C35");
        Node("Anchor_Activity",18,12.24f,3);
        Finish("Architecture");
        Place("RoofLanding",0,0,0,0,"Architecture");
        Place("TeaStool",17,12.24f,3.3f,20);
        Place("TeaStool",17.9f,12.24f,3.36f,-30);
        Place("ReedScreen",17.5f,12.24f,4.1f,0,"Architecture");
        Place("LaundryLine",20.5f,14.1f,8.21f);
    }
    static void Stage9(){
        Begin("AlleyCat");
        Box(0,.245f,0,.19f,.22f,.42f,"C98240");
        Box(0,.37f,.215f,.2f,.18f,.17f,"CE8445");
        for(int s=-1;s<=1;s+=2){
            Box(.062f*s,.477f,.218f,.058f,.073f,.054f,"9C552E","Paint",0,"Cube",0,s*18);
            Box(.05f*s,.39f,.305f,.028f,.028f,.012f,"223321");
            for(int j=-1;j<=1;j+=2)Box(s*.064f,.09f,.14f*j,.052f,.18f,.06f,"F7D7A0");
        }
        Box(0,.337f,-.27f,.041f,.27f,.042f,"994624","Paint",0,"Cube",-34);
        Finish();
        Begin("Pigeon");
        Box(0,0,0,.09f,.087f,.168f,"788694","Paint",0,"Sphere");
        Box(0,.083f,.117f,.06f,.06f,.062f,"455962","Paint",0,"Sphere");
        Box(0,.08f,.19f,.03f,.03f,.072f,"DA984F");
        for(int s=-1;s<=1;s+=2)Box(s*.18f,.034f,0,.31f,.034f,.136f,"4A5562","Paint",s*17,"Cube",0,s*16);
        Finish();
        Begin("Steam");
        Box(0,0,0,.026f,.044f,.024f,"DAD0C2","Paint",0,"Sphere");
        Finish();
        Begin("DeliveryBike");
        for(int s=-1;s<=1;s+=2){
            Box(0,.29f,s*.6f,.29f,.125f,.29f,"262324","Paint",0,"Cylinder",0,90);
            Box(0,.29f,s*.6f,.19f,.139f,.19f,"888D86","Paint",0,"Cylinder",0,90);
            Box(0,.51f,s*.47f,.075f,.63f,.073f,"85877B","Paint",0,"Cube",-s*30);
        }
        Box(0,.48f,0,.33f,.42f,.61f,"444641");
        Box(0,.74f,.23f,.38f,.26f,.44f,"922F27");
        Box(0,.82f,-.23f,.36f,.13f,.58f,"282422");
        Box(0,1,-.64f,.57f,.47f,.43f,"B4854A","Timber");
        Box(0,.98f,.51f,.68f,.045f,.05f,"464440");
        Box(0,.86f,.56f,.21f,.17f,.1f,"FFE6AF");
        Finish();
        var s0=SceneManager.GetActiveScene();
        var people=GameObject.Find("Giza");
        if(!people)throw new System.InvalidOperationException("Open Ahwa2006 as the active reference before baking");
        for(int i=0;i<3;i++){
            var person=Object.Instantiate(people.transform.Find(i==1?"Neighbour_02":"Neighbour_01").gameObject);
            SceneManager.MoveGameObjectToScene(person,s0);
            person.name=i==0?"Bread queue":i==1?"Fruit seller":"Shopper";
            person.transform.position=i==0?new Vector3(1,0,14):i==1?new Vector3(9.2f,0,11):new Vector3(16,0,14.85f);
            var r=person.AddComponent<LaneRoutine>();
            if(i==1){
                person.transform.rotation=Quaternion.Euler(0,90,0);
                r.action=LaneRoutine.Action.Turn;r.bob=29;r.speed=.7f;
            }else{
                r.heading=180;r.pause=3.6f;r.speed=i==0?1.04f:.83f;
                r.stops=i==0?new[]{new Vector3(4.25f,0,14),new Vector3(4.25f,0,12.93f),new Vector3(4.25f,0,14),person.transform.position}
                    :new[]{new Vector3(10,0,14.85f),new Vector3(10,0,13.25f),new Vector3(10,0,14.85f),person.transform.position};
            }
        }
        var cat=Actor("AlleyCat",new Vector3(-4,0,13));
        cat.stops=new[]{new Vector3(3,0,13),new Vector3(-4,0,13)};cat.speed=.72f;
        var bike=Actor("DeliveryBike",new Vector3(8,0,-7.65f));
        bike.stops=new[]{new Vector3(3,0,-7.65f),new Vector3(8,0,-7.65f)};
        bike.pause=6;bike.speed=1.8f;bike.bob=0;
        for(int i=0;i<4;i++){
            var bird=Actor("Pigeon",new Vector3(-18+i,6+i*.43f,10));
            bird.stops=new[]{new Vector3(-5,6+i*.43f,13+i),new Vector3(-14,7+i*.43f,19),bird.transform.position};
            bird.pause=0;bird.speed=3.8f+i*.25f;bird.bob=.12f;
            var puff=Actor("Steam",new Vector3(-2.82f,1.49f,9.93f));
            puff.action=LaneRoutine.Action.Steam;puff.offset=i*.25f;puff.bob=.49f;
        }
        foreach(var o in s0.GetRootGameObjects()){
            if(o.name!="LaundryLine" && o.name!="BaladiPlanter")continue;
            var breeze=o.AddComponent<LaneRoutine>();
            breeze.action=LaneRoutine.Action.Sway;breeze.speed=1.6f;
            breeze.bob=o.name=="LaundryLine"?.33f:1.4f;breeze.offset=o.transform.position.x;
        }
    }
    static void Stage10(){
        Sound("RoofWind",new Vector3(19,13.7f,5),.32f,2,11);
        Sound("OvenFan",new Vector3(4,1.2f,10.5f),.29f,1,6);
        Sound("Cooler",new Vector3(11,3,8.4f),.16f,1,5);
        Begin("PorchLight");
        Box(0,0,0,.26f,.08f,.14f,"332C22");
        Box(0,-.09f,0,.21f,.12f,.12f,"F6DA93","Glow");
        Finish();
        Place("PorchLight",17.5f,13.8f,4);
        Place("PorchLight",29.92f,7.08f,11.08f,90);
    }
}
