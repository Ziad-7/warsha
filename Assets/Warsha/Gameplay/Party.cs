using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;

public partial class Cafe {
    class Avatar {
        public Transform body,seated,arm,cup,tea,coffee;
        public int skin,chair=-1,gesture;
        public Vector3 destination;
        public float yaw,phase;
        public Renderer[] renderers;
        public Transform[] limbs;
        public VoicePlayer speaker;
        public void Dispose(){foreach(var t in new[]{body,seated,arm,tea,coffee})if(t)Object.Destroy(t.gameObject);}
    }
    readonly Dictionary<int,Avatar> others=new Dictionary<int,Avatar>();
    readonly List<int> contacts=new List<int>();
    AudioSource handsetSource;
    TeamCast cast;
    Handset offline;
    RoomWire link;
    CafeServer host;
    int me,skin,offer,opponent,turn,call,ring,dialing;
    string address="127.0.0.1",code="",status="";
    float sendAt,lastRing,gestureUntil;
    int gesture;
    bool Online=>link!=null && me>0;
    bool spectating;
    Vector3 spawn;
    void Outfit(int selected){
        skin=selected;cast.Apply(hero,skin);cast.Apply(world.Find("Seated"),skin,true);
        foreach(string part in new[]{"RestArm","SipTea","SipCoffee"})cast.Dress(world.Find(part),skin);
    }
    void InitParty(){
#if !WARSHA_NEIGHBORHOOD || UNITY_EDITOR
        // The standalone preview uses NeighborhoodPlayer as its sole loader.
        if(!SceneManager.GetSceneByName("Environment").isLoaded && Application.CanStreamedLevelBeLoaded("Environment")){
            SceneManager.LoadSceneAsync("Environment",LoadSceneMode.Additive).completed+=_=>{
                LightProbes.TetrahedralizeAsync();
                Debug.Log("Neighborhood loaded. Active scene "+SceneManager.GetActiveScene().name+", environment roots "+SceneManager.GetSceneByName("Environment").rootCount);
                if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-marketCheck")>=0)StartCoroutine(MarketCheck());
            };
        }
#endif
        spawn=transform.position;offline=phone;
        cast=new TeamCast(hero,world.Find("Seated"));
        if(SceneManager.GetSceneByName("Gameplay").isLoaded)Anchors();
        else if(Application.CanStreamedLevelBeLoaded("Gameplay"))
            SceneManager.LoadSceneAsync("Gameplay",LoadSceneMode.Additive).completed+=_=>Anchors();
        Application.runInBackground=true;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-partyCheck")>=0)StartCoroutine(PartyCheck());
    }
    void Anchors(){
        foreach(var a in Object.FindObjectsByType<CafeAnchor>()){
            if(a.kind==CafeAnchor.Kind.PlayerSpawnPoint&&a.stableId==0)spawn=a.transform.position;
            if(a.kind==CafeAnchor.Kind.SeatPoint&&a.stableId>=0&&a.stableId<seats.Length&&a.cup){
                var p=a.transform.position;var v=a.cup.position;
                seats[a.stableId]=new Seat{x=p.x,z=-p.z,r=-a.transform.eulerAngles.y*Mathf.Deg2Rad,cupX=v.x,cupZ=-v.z};
            }
        }
    }
    void Connect(bool create,bool probe=false){
        if(link!=null)return;
        try{
            if(create){
                if(!probe)code=System.Guid.NewGuid().ToString("N").Substring(0,8).ToUpperInvariant();
                host=new CafeServer(code,seats,prices,probe){spawn=spawn};
            }
            link=new RoomWire(create?"127.0.0.1":address.Trim());
            link.Send(new Packet("join",skin,code.Trim().ToUpperInvariant()));
            status="Connecting...";
        }catch(System.Exception){Disconnect("Check IPv4 address or port");}
    }
    void OnDestroy(){Disconnect("");}
    void Disconnect(string reason){
        link?.Dispose();link=null;host?.Dispose();host=null;
        foreach(var a in others.Values)a.Dispose();others.Clear();contacts.Clear();
        spectating=false;StopMic();me=ring=call=dialing=opponent=turn=offer=0;
        status=reason;
        if(offline!=null)phone=offline;
        if(reason.Length>0){
            Sit(-1);domino=ordering=false;playing=bill=0;
            title=true;Pause(true);panel=4;
        }
    }
    void Send(string op,int a=0,string text=null,int b=0){link?.Send(new Packet(op,a,text){b=b});}
    void PartyTick(){
        if(link==null)return;
        if(host!=null){host.hour=hour;host.Pump();}
        link.Poll(ReceiveParty);
        if(link.closed){Disconnect("Disconnected. Check address, room code and host.");return;}
        if(!Online)return;
        if(Time.realtimeSinceStartup>=sendAt){
            sendAt=Time.realtimeSinceStartup+.055f;
            int pose=phone.open?9:sipping>0?10:Time.time<gestureUntil?gesture:0;
            link.Send(new Packet("move",pose){pos=transform.position,yaw=hero.eulerAngles.y});
        }
        VoiceTick();
        foreach(var a in others.Values)AnimateGuest(a);
        if(ring!=0&&Time.time>lastRing){phone.Ring();lastRing=Time.time+1.3f;}
        if(paused||phone.open||playing!=0)return;
        if(Input.GetKeyDown(KeyCode.Y)){
            if(ring!=0)Send("answer",ring);else if(offer!=0){Send("accept",offer);offer=0;}
        }
        if(Input.GetKeyDown(KeyCode.N)){
            if(ring+dialing+call!=0)Send("hang");else {Send("decline");offer=0;}
        }
        if(!domino&&!ordering&&Input.GetKeyDown(KeyCode.O))Send("watch");
        if(Input.GetKeyDown(KeyCode.H)&&others.Count>0){
            var pair=others.FirstOrDefault(x=>x.Value.chair>=0&&seat!=null&&(seats[x.Value.chair].Cup-seat.Cup).sqrMagnitude<.9f);
            if(pair.Key!=0)Send("buy",0,null,pair.Key);
        }
    }
    void ReceiveParty(Packet p){
        switch(p.op){
        case "hello":
            Sit(-1);waypoints.Clear();server.position=counter;domino=ordering=false;playing=0;
            me=p.a;status="";contacts.Clear();if(!handsetSource)handsetSource=gameObject.AddComponent<AudioSource>();
            phone=new Handset(handsetSource,true);
            phone.Live(new string[0],(i,msg)=>Send("sms",contacts[i],msg),i=>Send("dial",contacts[i]));
            controller.enabled=false;transform.position=p.pos;follow=p.pos+Vector3.up*1.4f;controller.enabled=true;
            Outfit(skin);Pause(false);break;
        case "pose":if(p.id==me)SelfPose(p);else GuestPose(p);break;
        case "gone":
            if(others.TryGetValue(p.a,out var a)){a.Dispose();others.Remove(p.a);RefreshPeople();}
            if(offer==p.a)offer=0;
            Notice("Player left");break;
        case "note":Notice(p.text);break;
        case "bill":bill=p.a;if(host==null)hour=p.yaw;break;
        case "sms":
            int i=contacts.IndexOf(p.a);if(i>=0){phone.Receive(i,p.text);Notice("New SMS   /   P");}break;
        case "offer":offer=p.a;break;
        case "watching":spectating=true;domino=true;game.hand.Clear();game.chain=new List<int>(p.chain);game.message=p.text;game.wins=p.c;game.losses=p.d;game.done=false;reply=0;break;
        case "board":spectating=false;
            domino=true;opponent=p.a;turn=p.id;offer=0;game.hand=new List<int>(p.tiles);game.chain=new List<int>(p.chain);
            game.rival=new List<int>(new int[p.b]);game.message=p.text;game.wins=p.c;game.losses=p.d;game.done=p.yaw>0;
            game.selected=0;reply=0;audioOut.PlayOneShot(tile);break;
        case "finish":spectating=false;domino=false;opponent=0;break;
        case "ring":ring=p.a;break;
        case "dialing":dialing=p.a;break;
        case "call":ring=dialing=0;call=p.a;phone.data.calls.Insert(0,NameOf(call)+"   "+Clock);break;
        case "end":
            if(ring!=0)phone.data.calls.Insert(0,NameOf(ring)+"   "+Clock);
            if(call!=0)StopMic();
            ring=dialing=call=0;break;
        case "audio":if(others.TryGetValue(p.a,out var guest))guest.speaker.Play(p.text,p.b);break;
        }
    }
    string NameOf(int id)=>others.TryGetValue(id,out var a)?TeamCast.Names[a.skin]+" "+id:"Guest "+id;
    void RefreshPeople(){
        foreach(var id in others.Keys)if(!contacts.Contains(id))contacts.Add(id);
        phone.SetDirectory(contacts.Select(NameOf).ToArray());
    }
    void Sit(int index){
        if(seat!=null){
            foreach(var id in new[]{"Seated","Tea","Coffee","RestArm","SipTea","SipCoffee"})Pose(id,false);
        }
        serve=sipping=0;drink=null;remaining=0;seat=index<0?null:seats[index];
        if(seat==null){hero.gameObject.SetActive(true);return;}
        walker.Stop();hero.gameObject.SetActive(false);Pose("Seated",true);Pose("RestArm",true);
        heading=seat.r>0?48:-48;pitch=17;
    }
    string Beverage(int i)=>i==1||i==3||i==4?"Coffee":"Tea";
    void SelfPose(Packet p){
        if(p.b!=System.Array.IndexOf(seats,seat))Sit(p.b);
        if(seat==null)return;
        if(p.d>=0){
            item=p.d;drink=Beverage(item);serve=p.c==0?1:0;
            if(remaining==0&&p.c==3)audioOut.PlayOneShot(glass,.8f);
            remaining=p.c;
        }else{drink=null;serve=0;remaining=0;}
        foreach(string id in new[]{"Tea","Coffee"}){
            var obj=world.Find(id);obj.position=seat.Cup;obj.gameObject.SetActive(id==drink&&remaining>0&&sipping<=0);
        }
    }
    void GuestPose(Packet p){
        if(!others.TryGetValue(p.id,out var a)){
            Transform Copy(Transform t){var clone=Instantiate(t);clone.gameObject.SetActive(true);return clone;}
            a=new Avatar{skin=p.a,body=Copy(hero),seated=Copy(world.Find("Seated")),arm=Copy(world.Find("RestArm")),tea=Copy(world.Find("Tea")),coffee=Copy(world.Find("Coffee"))};
            a.body.position=p.pos;
            a.renderers=a.body.GetComponentsInChildren<Renderer>(true);
            a.limbs=new[]{a.body.Find("Ziad_thigh_l"),a.body.Find("Ziad_thigh_r"),a.body.Find("Ziad_upperarm_l"),a.body.Find("Ziad_upperarm_r")};
            cast.Apply(a.body,p.a);cast.Apply(a.seated,p.a,true);cast.Dress(a.arm,p.a);
            a.speaker=a.body.gameObject.AddComponent<VoicePlayer>();a.speaker.gain=voiceLevel;others.Add(p.id,a);RefreshPeople();
        }
        a.destination=p.pos;a.yaw=p.yaw;a.chair=p.b;int.TryParse(p.text,out a.gesture);
        bool sitting=p.b>=0;
        foreach(var rend in a.renderers)rend.enabled=!sitting;
        a.seated.gameObject.SetActive(sitting);a.arm.gameObject.SetActive(sitting);
        a.tea.gameObject.SetActive(sitting&&p.c>0&&Beverage(p.d)=="Tea");
        a.coffee.gameObject.SetActive(sitting&&p.c>0&&Beverage(p.d)=="Coffee");
        if(sitting){
            var spot=seats[p.b];a.destination=spot.Place;
            a.seated.SetPositionAndRotation(spot.Place,Quaternion.Euler(0,-spot.r*Mathf.Rad2Deg,0));
            a.arm.SetPositionAndRotation(spot.Place,a.seated.rotation);a.tea.position=a.coffee.position=spot.Cup;
        }
    }
    void AnimateGuest(Avatar a){
        float k=1-Mathf.Exp(-Time.unscaledDeltaTime*16);
        var p=a.body.position;
        a.body.position=Vector3.Lerp(p,a.destination,k);
        a.body.rotation=Quaternion.Slerp(a.body.rotation,Quaternion.Euler(0,a.yaw,0),k);
        float d=Vector3.Distance(a.body.position,p);a.phase+=d*4;
        float wave=24*Mathf.Sin(a.phase)*Mathf.Min(1,d*35);
        for(int i=0;i<4;i++)a.limbs[i].localRotation=Quaternion.Euler((i==0||i==3?1:-1)*wave,0,0);
        Gesture(a.limbs[2],a.limbs[3],a.gesture);
    }
}
