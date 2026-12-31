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
    static void JulyInteriors(System.Action<string,float,float,float,float> at){}
}
