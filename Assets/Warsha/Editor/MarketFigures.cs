using UnityEngine;
using UnityEditor;
using Warsha.EnvironmentArt;
using System.Collections.Generic;

public static partial class Quarter
{
    // Author a single low-poly skinned mesh per outfit. The game avatars are never used.
    sealed class Tailor
    {
        readonly List<Vector3> points=new();
        readonly List<int> faces=new();
        readonly List<Color> tint=new();
        readonly List<Transform> bones=new();
        readonly List<BoneWeight> weights=new();

        Transform Joint(Transform parent,string name,float x,float y,float z){
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition=new Vector3(x,y,z);
            bones.Add(t);
            return t;
        }
        void Form(Transform joint,string color,float x,float z,params (float y,float w,float d)[] rings){
            const int sides=10;
            ColorUtility.TryParseHtmlString("#"+color,out Color c);
            var bone=new BoneWeight{boneIndex0=bones.IndexOf(joint),weight0=1};
            int start=points.Count;
            for(int i=0;i<rings.Length;i++){
                var r=rings[i];
                for(int j=0;j<sides;j++){
                    float a=(j+.5f)*Mathf.PI*2/sides;
                    int k=points.Count;
                    points.Add(joint.TransformPoint(x+Mathf.Cos(a)*r.w,r.y,z+Mathf.Sin(a)*r.d));
                    weights.Add(bone);tint.Add(c.linear);
                    int l=j==sides-1?k+1-sides:k+1;
                    if(i>0)faces.AddRange(new[]{k-sides,k,l-sides,k,l,l-sides});
                    if(j>0 && j<sides-1){
                        if(i==0) faces.AddRange(new[]{start,k,l});
                        if(i==rings.Length-1)faces.AddRange(new[]{start+i*sides,l,k});
                    }
                }
            }
        }
        public void Make(string name,MarketPose.Role role,string shirt,string pants,string skin,bool cap){
            Begin(name);
            var pose=root.AddComponent<MarketPose>();
            pose.role=role;
            var pelvis=Joint(root.transform,"Pelvis",0,0,0);
            var body=pose.torso=Joint(pelvis,"Spine",0,.89f,0);
            var head=pose.head=Joint(body,"Head",0,.585f,0);
            const string hair="251E19",leather="473330";
            Form(body,shirt,0,0,(-.095f,.18f,.13f),(.04f,.17f,.138f),(.29f,.19f,.138f),(.47f,.223f,.115f),(.53f,.097f,.093f));
            Form(body,skin,0,0,(.5f,.072f,.07f),(.62f,.07f,.068f));
            Form(body,"E1D2A0",0,0,(.5f,.17f,.108f),(.518f,.15f,.103f));
            if(role==MarketPose.Role.Shopper)for(int k=0;k<3;k++){
                float y=.24f+k*.05f;
                Form(body,"CBC8A7",0,0,(y,.21f,.143f),(y+.013f,.212f,.143f));
            }
            if(role==MarketPose.Role.Seller){
                Form(body,"DACCAC",0,.052f,(-.29f,.198f,.123f),(.06f,.18f,.12f),(.38f,.123f,.119f));
                Form(body,"7C4833",0,.17f,(-.05f,.098f,.013f),(.054f,.1f,.014f));
            }
            Form(head,skin,0,.019f,(-.018f,.066f,.087f),(.066f,.104f,.115f),(.17f,.109f,.108f),(.236f,.066f,.08f));
            Form(head,hair,0,-.005f,(.151f,.113f,.133f),(.218f,.112f,.128f),(.257f,.071f,.083f));
            Form(head,skin,0,.143f,(.055f,.021f,.02f),(.115f,.012f,.007f));
            Form(head,hair,0,.133f,(.032f,.049f,.009f),(.054f,.042f,.012f));
            foreach(float s in new[]{-1f,1f}){
                Form(head,hair,s*.044f,.122f,(.09f,.016f,.008f),(.105f,.015f,.009f));
                Form(head,hair,s*.046f,.12f,(.119f,.031f,.009f),(.129f,.032f,.009f));
                Form(head,skin,s*.102f,.004f,(.052f,.017f,.019f),(.122f,.018f,.022f));
            }
            if(cap){
                Form(head,shirt,0,0,(.165f,.122f,.144f),(.24f,.112f,.136f),(.275f,.053f,.08f));
                Form(head,shirt,0,.133f,(.152f,.105f,.092f),(.17f,.106f,.091f));
            }
            pose.hips=new Transform[2];pose.knees=new Transform[2];pose.shoes=new Transform[2];
            pose.shoulders=new Transform[2];pose.elbows=new Transform[2];
            for(int i=0;i<2;i++){
                int s=i==0?-1:1;
                var hip=pose.hips[i]=Joint(pelvis,"Thigh"+i,.093f*s,.87f,0);
                var knee=pose.knees[i]=Joint(hip,"Shin"+i,0,-.4f,0);
                var foot=pose.shoes[i]=Joint(knee,"Shoe"+i,0,-.386f,0);
                Form(hip,pants,0,0,(-.427f,.074f,.08f),(-.2f,.084f,.104f),(.046f,.1f,.118f));
                Form(knee,pants,0,0,(-.397f,.072f,.084f),(-.23f,.07f,.084f),(.043f,.077f,.08f));
                Form(foot,leather,0,.055f,(-.083f,.08f,.149f),(-.045f,.079f,.148f),(.023f,.071f,.09f));
                var arm=pose.shoulders[i]=Joint(body,"Sleeve"+i,.22f*s,.404f,0);
                var elbow=pose.elbows[i]=Joint(arm,"Forearm"+i,0,-.282f,0);
                Form(arm,shirt,0,0,(-.219f,.069f,.074f),(-.023f,.082f,.083f),(.064f,.056f,.06f));
                Form(arm,skin,0,0,(-.31f,.046f,.051f),(-.2f,.055f,.06f));
                Form(elbow,skin,0,0,(-.339f,.042f,.052f),(-.24f,.036f,.036f),(-.06f,.055f,.05f),(.029f,.045f,.05f));
            }
            string path=Root+"Environment/"+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}
            mesh.Clear();mesh.SetVertices(points);mesh.SetColors(tint);mesh.SetTriangles(faces,0);
            mesh.RecalculateNormals();
            mesh.boneWeights=weights.ToArray();
            mesh.bindposes=bones.ConvertAll(t=>t.worldToLocalMatrix).ToArray();
            EditorUtility.SetDirty(mesh);
            var r=root.AddComponent<SkinnedMeshRenderer>();
            r.bones=bones.ToArray();r.rootBone=pelvis;r.sharedMesh=mesh;r.sharedMaterial=Lit("Paint");
            r.localBounds=new Bounds(Vector3.up*.85f,new Vector3(1.65f,2.1f,2));
            var lod=root.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.035f,new Renderer[]{r})});lod.RecalculateBounds();
            Finish("EnvironmentalNPCs");
        }
    }

    static Transform Person(string name,Vector3 pos,float yaw=0,Transform parent=null){
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"EnvironmentalNPCs/"+name+".prefab");
        var t=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).transform;
        if(parent)t.SetParent(parent,false);
        t.localPosition=pos;t.localRotation=Quaternion.Euler(0,yaw,0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        return t;
    }
    static void Market(){
        new Tailor().Make("Regular",MarketPose.Role.Shopper,"284E47","354052","A46642",false);
        new Tailor().Make("Apprentice",MarketPose.Role.Shopper,"8D4332","423F42","B97751",true);
        new Tailor().Make("FruitSeller",MarketPose.Role.Seller,"465862","54483D","995D3F",true);
        new Tailor().Make("Courier",MarketPose.Role.Rider,"3A5869","333E52","BC805C",true);
        new Tailor().Make("Reader",MarketPose.Role.Reader,"A28B6A","464946","9E6747",false);
        var a=Person("Regular",new Vector3(-1,0,14)).gameObject.AddComponent<LaneRoutine>();
        a.stops=new[]{new Vector3(4.24f,0,14),new Vector3(4.24f,0,12.99f),new Vector3(4.24f,0,14),a.transform.position};
        a.pause=2.4f;a.speed=1.06f;
        var b=Person("Apprentice",new Vector3(15.4f,0,14.8f)).gameObject.AddComponent<LaneRoutine>();
        b.stops=new[]{new Vector3(10,0,14.8f),new Vector3(10,0,13.27f),new Vector3(10,0,14.8f),b.transform.position};
        b.pause=2.65f;b.speed=.87f;
        Person("FruitSeller",new Vector3(9.27f,.034f,11.1f));
        Person("Reader",new Vector3(-9.52f,-.279f,15.15f),180);
        Begin("EveningPaper");
        for(int j=-1;j<=1;j+=2){
            Box(j*.142f,0,0,.289f,.32f,.009f,"E2D7BA","Paint",j*13,"Cube",-25);
            for(int k=0;k<6;k++)Box(j*.142f,.083f-k*.036f,-.022f+k*.017f,.234f,k==0?.03f:.009f,.009f,"706856","Paint",j*13,"Cube",-25);
        }
        Finish();
        Place("EveningPaper",-9.52f,.84f,14.78f);
    }
}

