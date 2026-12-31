using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static partial class Quarter {
    const string ArtPath="Assets/Warsha/Presentation/";
    const string SetName="July 2006";
    // Separate authoring pass. No collisions, interaction transforms or scene lighting changes.
    [MenuItem("Warsha/Art review/Rebuild July props")]
    public static void DressSaved(){
        if(EditorApplication.isPlayingOrWillChangePlaymode) return;
        var prior=SceneManager.GetActiveScene();
        var s=SceneManager.GetSceneByPath(PathName);
        if(!s.isLoaded)s=EditorSceneManager.OpenScene(PathName,OpenSceneMode.Additive);
        if(s.isDirty)throw new System.Exception("Save environment edits first");
        SceneManager.SetActiveScene(s);
        try{
            foreach(var o in s.GetRootGameObjects())if(o.name==SetName)Object.DestroyImmediate(o);
            July();
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(s))throw new System.IO.IOException(PathName);
        }finally{SceneManager.SetActiveScene(prior);}
    }
    static void Print(string name,Vector3 pos,Vector3 rotation,float width){
        string path=ArtPath+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){
            mat=new Material(Lit("Paint"));
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(ArtPath+name+".png"));
            AssetDatabase.CreateAsset(mat,path);
        }
        var t=Node(name,pos.x,pos.y,pos.z);
        t.localRotation=Quaternion.Euler(rotation);
        t.localScale=new Vector3(width,width*.375f,1);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    static void Glass(float x,float y,float z){
        Round(x,y+.006f,z,.114f,.012f,"E0D2B5");
        Round(x,y+.021f,z,.063f,.019f,"99A699");
        Round(x,y+.061f,z,.071f,.079f,"843615");
        Round(x,y+.097f,z,.074f,.018f,"BB5522");
        Round(x,y+.111f,z,.075f,.012f,"C7C5AB");
        Round(x,y+.117f,z,.068f,.002f,"5E2411");
        Box(x-.016f,y+.097f,z,.006f,.134f,.007f,"DED5BC","Paint",0,"Cube",0,13);
        Box(x+.02f,y+.075f,z+.031f,.007f,.063f,.002f,"E5AD71");
    }
    static void Paper(float x,float y,float z){
        Box(x,y+.005f,z,.31f,.009f,.213f,"A89163");
        Box(x,y+.012f,z,.307f,.007f,.21f,"DBC69D");
        Print("Edition",new(x,y+.016f,z+.052f),new(90,180,0),.248f);
        for(int i=0;i<3;i++)for(int j=0;j<8;j++)
            Box(x+(i-1)*.095f,y+.016f,z-.014f-j*.01f,j==7?.046f:.083f,.002f,.0038f,j==0?"6C2918":"85714E");
    }
    static void July(){
        var group=new GameObject(SetName).transform;
        void At(string id,float x,float y,float z,float yaw=0){
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Props/W4"+id+".prefab");
            var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab,group)).transform;
            t.SetPositionAndRotation(new(x,y,z),Quaternion.Euler(0,yaw,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        }
        Begin("W4Service");
        // The middle and both front corners of the checked cloth belong to tiles and drink anchors.
        Round(0,.008f,0,.258f,.016f,"867566");
        Round(0,.017f,0,.247f,.006f,"DDC798");
        Round(0,.021f,0,.232f,.004f,"AE9574");
        Glass(.046f,.024f,.013f);
        Round(-.056f,.065f,-.012f,.085f,.085f,"E4D6AB");
        Round(-.056f,.074f,-.012f,.086f,.012f,"257572");
        Round(-.056f,.11f,-.012f,.092f,.014f,"D9AF59");
        Round(-.056f,.124f,-.012f,.021f,.022f,"85603A");
        for(int i=0;i<3;i++)Box(-.054f+i*.022f,.035f,.069f,.018f,.019f,.02f,"FCE6BC","Paint",8*i);
        Finish();
        At("Service",3.87f,.761f,2.155f);
        At("Service",-6.79f,.755f,1.86f,27);
        At("Service",-25.38f,.787f,11.04f,-20);
        Begin("W4Gazette");
        Paper(0,0,0);Finish();
        At("Gazette",4.142f,.761f,2.128f,7);
        At("Gazette",-24.7f,.628f,10.115f,170);
        At("Gazette",-8.93f,.537f,15.18f,12);
        Begin("W4Rail");
        Box(0,0,0,.93f,.036f,.026f,"874230","Timber");
        for(int i=0;i<20;i++){
            Box((i-9.5f)*.045f,0,.015f,.031f,.018f,.004f,i%2==0?"D5A955":"4C3021");
            if(i%3==0)Box((i-9.5f)*.045f,.013f,.015f,.022f,.004f,.003f,"D1945D");
        }
        Finish();At("Rail",3.86f,.544f,2.323f);
        Begin("W4Counter");
        for(int i=0;i<6;i++)Glass(-.43f+i*.144f,0,0);
        Round(.57f,.106f,0,.238f,.206f,"A96235");
        Round(.57f,.205f,0,.265f,.025f,"CF9352");
        Round(.57f,.232f,0,.054f,.036f,"382821");
        Box(.75f,.175f,0,.195f,.04f,.042f,"462618","Paint",0,"Cube",0,15);
        Finish();At("Counter",3.19f,1.052f,6.89f);
        Begin("W4Bakery");
        Print("Bread",new(0,0,0),Vector3.zero,1.24f);
        Box(0,0,.024f,1.31f,.53f,.043f,"56331C","Timber");
        Finish();At("Bakery",5.39f,2.65f,8.83f);
        Begin("W4Victory");
        Print("Cup",new(0,0,0),Vector3.zero,1.36f);
        for(int i=0;i<16;i++){
            float x=(i-7.5f)*.084f;
            Box(x,-.32f,0,.064f,i%2==0?.144f:.108f,.014f,i%2==0?"D9AF77":"A42E25");
        }
        Finish();At("Victory",1.02f,2.72f,8.74f);
        JulyInteriors(At);
    }
    // Rings built from short tangent segments leave the centre open.
    static void Loop(float x,float y,float z,float radius,float thickness,string tint,int n=24){
        for(int k=0;k<n;k++){
            float a=360f*k/n,rad=a*Mathf.Deg2Rad;
            Box(x+radius*Mathf.Cos(rad),y+radius*Mathf.Sin(rad),z,thickness,6.42f*radius/n,thickness,
                tint,"Paint",0,"Cube",0,a);
        }
    }
    static void JulyInteriors(System.Action<string,float,float,float,float> at){
        Begin("W4Garage");
        Print("Patch",new(0,2.55f,3.439f),new(0,180,0),1.86f);
        Box(0,2.55f,3.426f,1.96f,.764f,.02f,"B47C46","Timber");
        for(int k=0;k<3;k++){
            float x=-1.1f+k*.55f;
            Loop(x,2.357f,.155f,.213f,.062f,"24201C");
            Box(x,2.574f,.15f,.054f,.046f,.19f,"AC8E60");
            Box(x+.211f,2.347f,.189f,.049f,.091f,.01f,"92442C");
        }
        for(int k=0;k<5;k++){
            float y=.948f+.035f*k;
            Box(-.88f,y,.54f,.38f,.032f,.245f,k==4?"7B2923":"CBAC7D","Paint",k*3);
            Box(-.88f,y+.017f,.54f,.167f,.003f,.08f,"DEBD88","Paint",k*3);
        }
        for(int i=0;i<8;i++){
            float x=-.41f+i*.04f;
            Box(x,.944f,.61f,.037f,.022f,.19f,"D8C591");
            for(int j=0;j<4;j++)Box(x,.956f,.55f+j*.032f,.021f,.002f,.006f,"4B4543");
        }
        for(int i=0;i<3;i++){
            float x=.28f+i*.17f;
            Round(x,1.06f,.41f,.136f,.257f,i==1?"B83922":"2D5960");
            Round(x,1.09f,.41f,.139f,.07f,"D6C593");
            Round(x,1.201f,.41f,.066f,.034f,"24231E");
        }
        for(int i=0;i<11;i++)Box(-1.29f+i*.208f,.45f,.812f,.183f,.835f,.027f,"865532","Timber");
        Box(-.25f,.86f,.837f,2.33f,.049f,.056f,"C28652");
        Loop(-1.08f,1.36f,1.57f,.123f,.024f,"726758");
        Box(-1.08f,1.36f,1.56f,.21f,.21f,.019f,"DDD0AE");
        Box(-1.046f,1.388f,1.59f,.018f,.103f,.014f,"9B2822","Paint",0,"Cube",0,-42);
        Finish();at("Garage",-29.9f,0,9.45f,0);
        Begin("W4Home");
        Box(.4f,1.81f,.102f,1.67f,.91f,.049f,"693C24","Timber");
        Box(.4f,1.81f,.136f,1.55f,.802f,.02f,"E8CE98");
        Box(.4f,1.81f,.154f,1.425f,.69f,.02f,"7C9692");
        Round(.4f,1.525f,.184f,.19f,.034f,"F9D285");
        // Three stepped pyramid silhouettes in the wall textile.
        for(int k=0;k<3;k++)for(int j=0;j<9;j++){
            float h=k==1?.054f:.033f;
            Box(-.05f+k*.456f,1.55f+j*h,.18f+.002f*k,.056f*(9-j),h,.012f,k==1?"E2AD66":"9E5C36");
        }
        for(int i=0;i<17;i++)Box(-.29f+i*.086f,1.412f,.161f,.069f,.112f,.014f,i%2==0?"833624":"DBAD56");
        for(int i=0;i<2;i++){
            float x=i==0?-.57f:1.63f;
            Box(x,.777f,.645f,.406f,.372f,.137f,i==0?"BB8443":"426F63","Kilim",i==0?15:-14,"Cube",-11);
        }
        for(int i=0;i<6;i++)Box(1.96f,.15f+.055f*i,1.38f,.36f,.048f,.23f,i%2==0?"6F2A1D":"B1966D","Timber",i*5);
        for(int i=0;i<8;i++)Box(1.68f+i*.053f,1.65f,3.58f,.058f,1.64f,.045f,i%2==0?"A55C37":"864427","Kilim");
        Finish();at("Home",-25.8f,0,9.45f,0);
        Begin("W4Booth");
        // Partial dividers leave the monitor-to-camera line and all six existing anchors free.
        Box(-.676f,1.055f,.174f,.036f,.486f,.858f,"996438","Timber");
        Box(-.676f,1.306f,.174f,.042f,.024f,.875f,"C6985F");
        Box(-.676f,1.055f,-.259f,.043f,.5f,.026f,"594330");
        for(int i=0;i<4;i++)Box(-.651f,1.228f-i*.014f,-.185f,.003f,.006f,.059f,"D8AF75");
        for(int i=0;i<9;i++)Box(.584f,1.11f-i*.023f,.313f,.022f,.007f,.009f,"B6AD91");
        for(int i=0;i<10;i++){
            float a=i*.28f;
            Box(.488f+.083f*Mathf.Cos(a),.848f+.167f*Mathf.Sin(a),.206f,.014f,.059f,.014f,"282221","Paint",0,"Cube",0,a*Mathf.Rad2Deg);
        }
        for(int i=0;i<8;i++)Box(-.47f+.022f*i,.822f,-.19f,.018f,.018f,.02f,i%3==0?"272728":"C8B385");
        Finish();
        for(int row=0;row<2;row++)for(int i=0;i<5;i++)
            at("Booth",row==0?8.93f:13.07f,0,7.5f-1.4f*i,row==0?-90:90);
        Begin("W4Repair");
        for(int i=0;i<3;i++){
            Round(-.12f,.86f+i*.018f,.156f,.116f,.012f,i==2?"85AAA8":"ACA686");
            Round(-.12f,.868f+i*.018f,.156f,.023f,.004f,"574D36");
        }
        Box(-.14f,.92f,.29f,.22f,.143f,.03f,"1F5638");
        for(int i=0;i<6;i++)Box(-.225f+.031f*i,.94f,.31f,.021f,.071f,.014f,"201E1B");
        Finish();at("Repair",8.32f,0,.59f,0);
    }
}
