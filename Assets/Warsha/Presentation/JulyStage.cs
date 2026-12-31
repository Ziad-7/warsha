using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(600)]
public sealed class JulyStage : MonoBehaviour {
    Cafe cafe;
    void Awake(){cafe=GetComponent<Cafe>();}
    void LateUpdate(){if(cafe&&cafe.enabled)cafe.DrawPortraits();}
    void OnGUI(){if(cafe&&cafe.enabled)cafe.JulyInk();}
    void OnDestroy(){if(!ReferenceEquals(cafe,null))cafe.ClearPortraits();}
}

public partial class Cafe {
    // Read-only adapter for the Phase 3 presentation state. No room or transport writes.
    sealed class Display {
        public PortraitRig rig;
        public int castIndex=-1;
        public Transform source;
        public Vector3 previous;
        public JulyAction active;
        public uint serial;
        Renderer[] tea,coffee;
        public void Table(Transform glass,Transform mug,bool sipping){
            tea??=glass.GetComponentsInChildren<Renderer>(true);
            coffee??=mug.GetComponentsInChildren<Renderer>(true);
            foreach(var r in tea)r.forceRenderingOff=sipping;
            foreach(var r in coffee)r.forceRenderingOff=sipping;
        }
        public void Show(int id,int index,Transform body,Transform sitter,Transform rest,int place,
                         bool visible,bool grounded,int pose,bool talking,Vector3? gaze,float dt){
            if(index!=castIndex||source!=body){
                rig?.Dispose();rig=new PortraitRig(body);
                source=body;previous=body.position;castIndex=index;
                Hide(body);Hide(sitter);Hide(rest);
                active=JulyAction.None;serial=0;
            }
            rig.Root.gameObject.SetActive(visible);
            var t=place<0?body:sitter;
            var velocity=(body.position-previous)/Mathf.Max(.001f,dt);
            previous=body.position;
            var next=pose==11?JulyAction.Domino:pose==10?JulyAction.Sip:pose>=1&&pose<=8?(JulyAction)pose:JulyAction.None;
            if(next!=active){active=next;serial++;}
            rig.Apply(new JulyPose{
                actorId=id,seatId=place,position=t.position,rotation=t.rotation,
                localVelocity=place<0?body.InverseTransformDirection(velocity):Vector3.zero,
                grounded=grounded||place>=0,lookTarget=gaze,phoneOpen=pose==9,calling=talking,
                action=next,sequence=serial
            },dt);
        }
        public static void Hide(Transform t){
            foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
        }
    }
    readonly Dictionary<int,Display> portraits=new Dictionary<int,Display>();
    readonly List<int> retired=new List<int>();
    Transform seatedModel,restModel;
    float lastTile;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ShowCast(){
        if(ArtFlag("-classicRig")||ArtFlag("-castReview")||ArtFlag("-artProof"))return;
        var c=Object.FindAnyObjectByType<Cafe>();
        if(c&&!c.GetComponent<JulyStage>())c.gameObject.AddComponent<JulyStage>();
    }
    internal void DrawPortraits(){
        if(!seatedModel){
            seatedModel=world.Find("Seated");restModel=world.Find("RestArm");
            Display.Hide(world.Find("SipTea"));Display.Hide(world.Find("SipCoffee"));
        }
        Display Actor(int id){
            if(!portraits.TryGetValue(id,out var d))portraits.Add(id,d=new Display());
            return d;
        }
        float dt=Time.deltaTime;
        if(paused&&!Online&&panel==4)dt=Time.unscaledDeltaTime;
        Vector3? target=null;float range=3.2f;
        var pos=seat==null?hero.position:seatedModel.position;
        foreach(var pair in others){
            var a=pair.Value;
            var at=a.chair<0?a.body.position:a.seated.position;
            float distance=Vector3.Distance(pos,at);
            if(distance<range){range=distance;target=at+Vector3.up*(a.chair<0?1.59f:1.26f);}
            // Use the same sip marker to hide the table glass while it is in the hand.
            Actor(pair.Key).Table(a.tea,a.coffee,a.gesture==10);
            Actor(pair.Key).Show(pair.Key,a.skin,a.body,a.seated,a.arm,a.chair,true,true,a.gesture,false,
                distance<3.2f?pos+Vector3.up*(seat==null?1.59f:1.26f):(Vector3?)null,dt);
        }
        retired.Clear();
        foreach(var pair in portraits)if(pair.Key!=0&&!others.ContainsKey(pair.Key))retired.Add(pair.Key);
        foreach(int id in retired){portraits[id].rig.Dispose();portraits.Remove(id);}
        if(domino&&Input.GetKeyDown(KeyCode.Return))lastTile=Time.time+.64f;
        int pose=phone.open?9:sipping>0?10:domino&&lastTile>Time.time?11:gestureUntil>Time.time?gesture:0;
        Actor(0).Show(0,skin,hero,seatedModel,restModel,seat==null?-1:System.Array.IndexOf(seats,seat),
            seat==null?hero.gameObject.activeInHierarchy:seatedModel.gameObject.activeInHierarchy,
            controller.isGrounded||paused||Mathf.Abs(controller.velocity.y)<.01f,pose,call!=0,target,dt);
    }
    internal void ClearPortraits(){
        foreach(var d in portraits.Values)d.rig?.Dispose();
        portraits.Clear();
    }
}
