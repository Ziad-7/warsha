using UnityEngine;
using System.Collections.Generic;

// Metres, seconds, world-space pose. The scanned character faces local -Z.
public enum JulyAction { None, Wave, Point, Laugh, Clap, Greet, Beckon, Celebrate, Frustrated, Sip, Domino, Handoff }
public enum JulyItem { Empty, Tea, Coffee, Phone }
public struct JulyPose {
    public int actorId,seatId;
    public Vector3 position,localVelocity;
    public Quaternion rotation;
    public Vector3? lookTarget;
    public bool grounded,phoneOpen,calling;
    public JulyItem held;
    public uint sequence;
    public JulyAction action;
}

public sealed class PortraitRig {
    readonly Transform root;
    readonly Transform[] joints=new Transform[15];
    readonly SkinnedMeshRenderer skin;
    readonly Mesh mesh;
    readonly GameObject phone,cup;
    readonly List<Mesh> props=new List<Mesh>();
    int owner;
    uint last;
    float phase,pace,sit,time,age;
    JulyAction action;
    public Transform Root=>root;
    public PortraitRig(Transform source){
        root=new GameObject("July portrait").transform;
        void Joint(int n,string name,int parent,Vector3 point){
            var j=joints[n]=new GameObject(name).transform;
            j.SetParent(parent<0?root:joints[parent],false);
            j.position=point;
        }
        Joint(0,"Hips",-1,new(0,.88f,0));
        Joint(1,"Chest",0,new(0,1,0));
        Joint(2,"Neck",1,new(0,1.435f,0));
        for(int i=0;i<2;i++){
            string suffix=i==0?"_l":"_r";
            int j=3+6*i;
            var hip=source.Find("Ziad_thigh"+suffix).localPosition;
            var arm=source.Find("Ziad_upperarm"+suffix).localPosition;
            Joint(j,"Hip"+suffix,0,hip);
            Joint(j+1,"Knee"+suffix,j,hip+Vector3.down*.405f);
            Joint(j+2,"Ankle"+suffix,j+1,hip+Vector3.down*.755f);
            Joint(j+3,"Shoulder"+suffix,1,arm);
            Joint(j+4,"Elbow"+suffix,j+3,arm+Vector3.down*.30f);
            Joint(j+5,"Hand"+suffix,j+4,arm+Vector3.down*.59f);
        }
        var bind=new Matrix4x4[joints.Length];
        for(int i=0;i<bind.Length;i++)bind[i]=joints[i].worldToLocalMatrix;
        var combine=new List<CombineInstance>();
        var weights=new List<BoneWeight>();
        var materials=new List<Material>();
        var faceMap=new MaterialPropertyBlock();
        int portrait=-1;
        // Merge by material. Isolate the scan so its UV map never bleeds into the sleeves.
        var groups=new List<List<int>>();
        foreach(var part in source.GetComponentsInChildren<MeshFilter>(true)){
            var t=part.transform.parent;
            while(t&&t!=source&&!t.name.StartsWith("Ziad_"))t=t.parent;
            if(!t||t==source)continue;
            var original=part.sharedMesh;
            var renderer=part.GetComponent<MeshRenderer>();
            bool face=original.vertexCount>10000;
            int index=face?-1:materials.FindLastIndex(m=>m==renderer.sharedMaterial);
            if(index<0||index==portrait){
                index=materials.Count;materials.Add(renderer.sharedMaterial);groups.Add(new List<int>());
            }
            if(face){portrait=index;renderer.GetPropertyBlock(faceMap);}
            string name=t.name;
            int side=name.EndsWith("_r")?9:3;
            bool leg=name.Contains("thigh")||name.Contains("calf");
            bool arm=name.Contains("arm");
            Vector3 offset=leg?joints[side].position:arm?joints[side+3].position:Vector3.zero;
            int start=weights.Count;
            foreach(int tri in original.triangles)groups[index].Add(start+tri);
            combine.Add(new CombineInstance{mesh=original,transform=Matrix4x4.Translate(offset)});
            foreach(var v in original.vertices){
                int a=0,b=1;
                float w=Mathf.InverseLerp(.87f,1.16f,v.y);
                if(face){a=1;b=2;w=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.34f,1.51f,v.y));}
                if(leg||arm){
                    float h=-v.y;
                    int k=arm?side+3:side;
                    float mid=arm?.30f:.405f;
                    if(h<(arm?.49f:.64f)){a=k;b=k+1;w=Mathf.InverseLerp(mid-.055f,mid+.055f,h);}
                    else{a=k+1;b=k+2;w=Mathf.InverseLerp(arm?.53f:.68f,arm?.60f:.76f,h);}
                }
                weights.Add(new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-w,weight1=w});
            }
        }
        mesh=new Mesh{name="Weighted portrait",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.CombineMeshes(combine.ToArray());
        mesh.subMeshCount=groups.Count;
        for(int i=0;i<groups.Count;i++)mesh.SetTriangles(groups[i],i,false);
        mesh.bindposes=bind;mesh.boneWeights=weights.ToArray();
        skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=mesh;skin.bones=joints;skin.rootBone=root;skin.sharedMaterials=materials.ToArray();
        if(portrait>=0)skin.SetPropertyBlock(faceMap,portrait);
        skin.localBounds=new Bounds(Vector3.up,Vector3.one*2.65f);
        phone=Prop("MISR 61",materials[portrait],true);
        cup=Prop("Shai",materials[portrait],false);
        Reset();
    }
    GameObject Prop(string name,Material mat,bool handset){
        var obj=new GameObject(name);
        obj.transform.SetParent(joints[8],false);
        var blocks=new List<CombineInstance>();
        void Part(Vector3 p,Vector3 size,Color color){
            var cube=Object.Instantiate(Resources.GetBuiltinResource<Mesh>(handset?"Cube.fbx":"Cylinder.fbx"));
            var colors=new Color[cube.vertexCount];System.Array.Fill(colors,color.linear);cube.colors=colors;
            blocks.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(p,Quaternion.identity,size)});
        }
        if(handset){
            Part(Vector3.zero,new(.061f,.133f,.031f),new(.09f,.15f,.22f));
            Part(new(0,.029f,.017f),new(.046f,.044f,.004f),new(.64f,.78f,.47f));
            for(int i=0;i<12;i++)Part(new((i%3-1)*.016f,-.009f-.014f*(i/3),.017f),new(.012f,.009f,.004f),Color.gray);
        }else{
            Part(Vector3.zero,new(.074f,.055f,.074f),new(.54f,.23f,.09f));
            Part(Vector3.up*.052f,new(.079f,.006f,.079f),new(.89f,.79f,.58f));
        }
        var m=new Mesh();m.CombineMeshes(blocks.ToArray());props.Add(m);
        foreach(var block in blocks)Object.Destroy(block.mesh);
        obj.AddComponent<MeshFilter>().sharedMesh=m;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
        obj.SetActive(false);return obj;
    }
    public void Dispose(){
        if(root)Object.Destroy(root.gameObject);
        if(mesh)Object.Destroy(mesh);
        foreach(var p in props)if(p)Object.Destroy(p);
    }
    public void Reset(){
        last=0;phase=pace=sit=time=0;age=10;action=JulyAction.None;owner=-1;
        phone.SetActive(false);cup.SetActive(false);
    }
    public void Apply(JulyPose p,float dt){
        bool seated=p.seatId>=0;
        if(owner!=p.actorId){Reset();owner=p.actorId;sit=seated?1:0;root.SetPositionAndRotation(p.position,p.rotation);}
        if(p.sequence>last){last=p.sequence;action=p.action;age=0;}
        dt=Mathf.Clamp(dt,0,.1f);time+=dt;age+=dt;
        float target=seated?1:0;
        bool movingSeat=sit!=target;
        sit=Mathf.MoveTowards(sit,target,dt*2.6f);
        float blend=Mathf.SmoothStep(0,1,sit);
        float k=movingSeat?1-Mathf.Exp(-dt*13):1;
        root.position=Vector3.Lerp(root.position,p.position,k);
        root.rotation=Quaternion.Slerp(root.rotation,p.rotation,1-Mathf.Exp(-dt*22));
        float speed=new Vector2(p.localVelocity.x,p.localVelocity.z).magnitude;
        float run=Mathf.InverseLerp(2,4.4f,speed);
        pace=Mathf.MoveTowards(pace,seated||!p.grounded?0:Mathf.Clamp01(speed/1.85f),dt*8);
        if(p.grounded&&!seated)phase+=Mathf.Min(speed,5)*dt*Mathf.PI/Mathf.Lerp(.71f,1.02f,run);
        // Lower the pelvis by the lost vertical reach of the planted leg.
        float angle=Mathf.Sin(phase)*pace*(24+run*10)*Mathf.Deg2Rad;
        float compression=.755f*(1-Mathf.Cos(angle))*(1-blend);
        float breath=Mathf.Sin(time*2.25f);
        float act=Mathf.Clamp01(age*8)*Mathf.Clamp01(((action==JulyAction.Sip?.86f:1.65f)-age)*6);
        bool usePhone=p.phoneOpen||p.calling||p.held==JulyItem.Phone;
        float laugh=action==JulyAction.Laugh?act*Mathf.Sin(age*21):0;
        joints[0].localPosition=new(0,.88f-.365f*blend-compression,.05f*blend);
        joints[1].localRotation=Quaternion.Euler(-pace*(3+run*6)-13*Mathf.Sin(sit*Mathf.PI)+breath*1.1f+laugh*5,Mathf.Sin(phase)*pace*5,0);
        var look=p.lookTarget.HasValue?root.InverseTransformDirection(p.lookTarget.Value-joints[2].position):Vector3.back;
        float yaw=look.z<0?Mathf.Clamp(Mathf.Atan2(-look.x,-look.z)*Mathf.Rad2Deg,-27,27):0;
        joints[2].localRotation=Quaternion.Slerp(joints[2].localRotation,Quaternion.Euler(usePhone&&!p.calling?-18:Mathf.Clamp(look.normalized.y*25,-12,12),yaw,laugh*3),1-Mathf.Exp(-dt*7));
        for(int i=0;i<2;i++){
            int j=3+i*6;float s=i==0?1:-1;
            float swing=Mathf.Sin(phase)*s*pace;
            float bend=Mathf.Max(0,Mathf.Cos(phase)*s)*pace;
            float thigh=Mathf.Lerp(swing*(24+run*10)+bend*16,89,blend);
            float knee=Mathf.Lerp(-bend*(34+run*22),-87,blend);
            if(!p.grounded&&!seated){thigh=i==0?28:8;knee=i==0?-48:-25;}
            joints[j].localRotation=Quaternion.Euler(thigh,0,0);
            joints[j+1].localRotation=Quaternion.Euler(knee,0,0);
            joints[j+2].localRotation=Quaternion.Euler(-(thigh+knee)*(1-bend),0,0);
            float arm=-swing*(17+run*10)+breath+25*blend,elbow=8+pace*17+40*blend,spread=s*3;
            float wave=Mathf.Sin(age*13);
            void Reach(float a,float e,float z,float f){
                arm=Mathf.Lerp(arm,a,f);elbow=Mathf.Lerp(elbow,e,f);spread=Mathf.Lerp(spread,z,f);
            }
            if(i==0&&usePhone)Reach(p.calling?83:58,p.calling?107:89,p.calling?-12:-18,1);
            else if(i==0&&p.held!=JulyItem.Empty&&action!=JulyAction.Sip)Reach(26,70,2,1);
            else if(i==0||action==JulyAction.Clap||action==JulyAction.Celebrate||action==JulyAction.Frustrated){
                switch(action){
                    case JulyAction.Wave:Reach(92,69,27+wave*13,act);break;
                    case JulyAction.Point:Reach(87,4,1,act);break;
                    case JulyAction.Greet:Reach(45,98,-22,act);break;
                    case JulyAction.Laugh:Reach(32,88+wave*7,-18,act);break;
                    case JulyAction.Beckon:Reach(76,55+wave*27,14,act);break;
                    case JulyAction.Clap:Reach(62,51,-s*(17+wave*6),act);break;
                    case JulyAction.Celebrate:Reach(140,28,s*24,act);break;
                    case JulyAction.Frustrated:Reach(34,132,-s*12,act);break;
                    case JulyAction.Domino:Reach(48+wave*4,22,-12,act);break;
                    case JulyAction.Handoff:Reach(67,24,0,act);break;
                    case JulyAction.Sip:Reach(79,98,-26,act);break;
                }
            }
            joints[j+3].localRotation=Quaternion.Euler(arm,0,spread);
            joints[j+4].localRotation=Quaternion.Euler(elbow,0,0);
        }
        phone.SetActive(usePhone);
        cup.SetActive(!usePhone&&(p.held==JulyItem.Tea||p.held==JulyItem.Coffee||action==JulyAction.Sip&&act>.02f));
        var prop=usePhone?phone:cup;
        if(prop.activeSelf){
            prop.transform.SetPositionAndRotation(joints[8].position+root.rotation*new Vector3(prop==cup?-.064f:-.044f,.033f,-.01f),root.rotation*Quaternion.Euler(prop==phone?12:action==JulyAction.Sip?-24*act:0,0,0));
        }
    }

}
