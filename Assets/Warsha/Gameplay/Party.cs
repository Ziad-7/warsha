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
    public int sessionCash=20;
    int wallet,drinkOffer,requester;
    float drinkDeadline;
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
        SceneGate.Ensure("Environment",()=>{
                RoomAnchors.Scan();
                LightProbes.TetrahedralizeAsync();
                Debug.Log("Neighborhood loaded. Active scene "+SceneManager.GetActiveScene().name+", environment roots "+SceneManager.GetSceneByName("Environment").rootCount);
                if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-marketCheck")>=0)StartCoroutine(MarketCheck());
        });
        spawn=transform.position;offline=phone;
        cast=new TeamCast(hero,world.Find("Seated"));
        SceneGate.Ensure("Gameplay",Anchors);
        Application.runInBackground=true;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-partyCheck")>=0)StartCoroutine(PartyCheck());
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-authorityCheck")>=0)StartCoroutine(AuthorityCheck());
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
    CloudRoom cloud;
    string nickname="Friend";
    bool internet=true,connecting,resuming;
    int sequence,ping;
    float pingAt;
    readonly Dictionary<int,Packet> roster=new Dictionary<int,Packet>();
    Packet Login(string secret)=>new Packet("join",skin,secret){label=nickname,c=Packet.Version};
    async void ConnectCloud(bool create,bool resume=false){
        resuming=resume;connecting=true;status=resume?"Reconnecting…":"Connecting to Unity…";
        var room=resume?cloud:(cloud=new CloudRoom());
        try{
            if(resume)await room.Resume(Login(""));
            else{
                if(create){
                    host=new CafeServer("",seats,prices,true,true){startingCash=sessionCash,spawn=spawn,remove=room.Remove};
                }
                await room.Open(host,code.Trim().ToUpperInvariant(),Login(""),System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-cloudGuest")>=0?"testguest":"default");
            }
            if(room.disposed)return;
            link=room.local;code=room.Code;status="Waiting for host…";
        }catch(System.Exception ex){
            if(room.disposed)return;
            var reason=ex is Unity.Services.Lobbies.LobbyServiceException le?le.Reason.ToString():
                ex is Unity.Services.Relay.RelayServiceException re?re.Reason.ToString():
                ex is System.InvalidOperationException?ex.Message:ex.GetType().Name;
            Debug.LogWarning("Online room: "+reason);
            Disconnect("Online failed • "+reason);
        }finally{if(cloud==room&&!resume)connecting=false;}
    }
    void Connect(bool create,bool probe=false){
        if(link!=null||connecting)return;
        if(!probe&&internet){ConnectCloud(create);return;}
        if(!create&&(!System.Net.IPAddress.TryParse(address.Trim(),out var ip)||!CafeServer.Private(ip))){status="Use a private IPv4 address";return;}
        try{
            if(create){
                if(!probe)code=System.Guid.NewGuid().ToString("N").Substring(0,8).ToUpperInvariant();
                host=new CafeServer(code,seats,prices,probe){startingCash=sessionCash,spawn=spawn};
            }
            link=new RoomWire(create?"127.0.0.1":address.Trim());
            var login=Login(code.Trim().ToUpperInvariant());
            if(create)login.proof=host.ownerTicket;
            link.Send(login);
            status="Connecting...";
        }catch(System.Exception){Disconnect("Check IPv4 address or port");}
    }
    void OnDestroy(){Disconnect("");}
    void Disconnect(string reason){
        cloud?.Dispose();cloud=null;connecting=resuming=false;sequence=drinkOffer=requester=0;frames.Clear();roster.Clear();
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
    void Send(string op,int a=0,string text=null,int b=0){link?.Send(new Packet(op,a,text){b=b,seq=++sequence});}
    void PartyTick(){
        cloud?.Tick();
        if(link==null)return;
        if(host!=null){host.hour=hour;host.Pump();}
        link.Poll(ReceiveParty);
        if(link.closed){
            if(cloud!=null&&host==null&&Online&&!resuming){
                StopMic();ring=call=dialing=0;link=null;Pause(true);panel=4;
                ConnectCloud(false,true);return;
            }
            Disconnect("Room closed • check code, host or game version");return;
        }
        if(!Online||resuming)return;
        if(Time.realtimeSinceStartup>=pingAt){
            pingAt=Time.realtimeSinceStartup+2;
            link.Send(new Packet("ping"){yaw=Time.realtimeSinceStartup,seq=++sequence});
        }
        if(Time.realtimeSinceStartup>=sendAt){
            sendAt=Time.realtimeSinceStartup+.055f;
            int pose=phone.open||call!=0||dialing!=0?9:Time.time<gestureUntil?gesture:0;
            link.Send(new Packet("move",pose){pos=transform.position,yaw=hero.eulerAngles.y,velocity=controller.velocity,grounded=controller.isGrounded,look=view.transform.forward});
        }
        VoiceTick();
        foreach(var a in others.Values)AnimateGuest(a);
        if(ring!=0&&Time.time>lastRing){phone.Ring();lastRing=Time.time+1.3f;}
        if(paused||phone.open||playing!=0)return;
        if(Time.unscaledTime>drinkDeadline)drinkOffer=0;
        if(!domino&&!ordering){
            if(Input.GetKeyDown(KeyCode.R))Send("pass");
            if(Input.GetKeyDown(KeyCode.X))Send("place");
            if(Input.GetKeyDown(KeyCode.I))Send("interact",0,RoomAnchors.Near(transform.position));
            if(Input.GetKeyDown(KeyCode.B)&&seat==null)Send("pay");
        }
        if(Input.GetKeyDown(KeyCode.Y)){
            if(ring!=0)Send("answer",ring);else if(drinkOffer!=0){Send("receive",drinkOffer,null,1);drinkOffer=0;}else if(offer!=0){Send("accept",offer);offer=0;}
        }
        if(Input.GetKeyDown(KeyCode.N)){
            if(ring+dialing+call!=0)Send("hang");else if(drinkOffer!=0){Send("receive",drinkOffer);drinkOffer=0;}else {Send("decline");offer=0;}
        }
        if(!domino&&!ordering&&Input.GetKeyDown(KeyCode.O))Send("watch");
        if(Input.GetKeyDown(KeyCode.H)&&others.Count>0){
            var pair=others.FirstOrDefault(x=>x.Value.chair>=0&&seat!=null&&(seats[x.Value.chair].Cup-seat.Cup).sqrMagnitude<.9f);
            if(pair.Key!=0)Send("buy",0,null,pair.Key);
        }
    }
    public event System.Action<string> PrivateMission;
    void ReceiveParty(Packet p){
        switch(p.op){
        case "mission":PrivateMission?.Invoke(p.text);break;
        case "member":roster[p.a]=p;RefreshPeople();break;
        case "pong":ping=Mathf.RoundToInt((Time.realtimeSinceStartup-p.yaw)*1000);break;
        case "hello":
            if(me==p.a){
                resuming=connecting=false;frames.Clear();
                foreach(var avatar in others.Values)avatar.Dispose();
                others.Clear();roster.Clear();RefreshPeople();
                controller.enabled=false;transform.position=p.pos;controller.enabled=true;
                status="";Pause(false);break;
            }
            Sit(-1);waypoints.Clear();server.position=counter;domino=ordering=false;playing=0;
            me=p.a;status="";contacts.Clear();if(!handsetSource)handsetSource=gameObject.AddComponent<AudioSource>();
            phone=new Handset(handsetSource,true);
            phone.Live(new string[0],(i,msg)=>Send("sms",contacts[i],msg),i=>Send("dial",contacts[i]));
            controller.enabled=false;transform.position=p.pos;follow=p.pos+Vector3.up*1.4f;controller.enabled=true;
            Outfit(skin);Pause(false);break;
        case "request":requester=p.a;Notice(NameOf(p.a)+" asks for 1 LE • Esc / Friends");break;
        case "pc":playing=p.a;walker.Stop();Boot(0);break;
        case "drinkOffer":drinkOffer=p.a;drinkDeadline=Time.unscaledTime+12;break;
        case "pose":if(me==0)return;Present(p);if(p.id==me)SelfPose(p);else GuestPose(p);break;
        case "gone":
            roster.Remove(p.a);frames.Remove(p.a);if(drinkOffer==p.a)drinkOffer=0;
            if(others.TryGetValue(p.a,out var a)){a.Dispose();others.Remove(p.a);RefreshPeople();}
            if(offer==p.a)offer=0;
            Notice("Player left");break;
        case "note":Notice(p.text);break;
        case "bill":bill=p.a;wallet=p.b;if(host==null)hour=p.yaw;break;
        case "sms":
            if(!contacts.Contains(p.a)){contacts.Add(p.a);RefreshPeople();}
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
        case "call":foreach(var av in others.Values)av.speaker.Flush();ring=dialing=0;call=p.a;phone.data.calls.Insert(0,NameOf(call)+"   "+Clock);break;
        case "end":
            if(ring!=0)phone.data.calls.Insert(0,NameOf(ring)+"   "+Clock+" • Missed");
            if(call!=0){StopMic();foreach(var av in others.Values)av.speaker.Flush();}
            ring=dialing=call=0;break;
        case "audio":if(others.TryGetValue(p.a,out var guest))if(p.b==2?call==p.a:call==0)guest.speaker.Play(p.text,p.b,p.seq);break;
        }
    }
    string NameOf(int id)=>roster.TryGetValue(id,out var member)?member.text+" "+id:others.TryGetValue(id,out var a)?TeamCast.Names[a.skin]+" "+id:"Guest "+id;
    void RefreshPeople(){
        foreach(var id in others.Keys)if(!contacts.Contains(id))contacts.Add(id);
        phone.SetDirectory(contacts.Select(id=>others.ContainsKey(id)?NameOf(id):"Left #"+id).ToArray());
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
            var obj=world.Find(id);obj.position=p.placed?seat.Cup:seat.Place+Vector3.up*.82f+world.Find("Seated").forward*.3f;obj.gameObject.SetActive(id==drink&&remaining>0&&sipping<=0);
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
            a.speaker=a.body.gameObject.AddComponent<VoicePlayer>();a.speaker.listener=this;others.Add(p.id,a);RefreshPeople();
        }
        a.destination=p.pos;a.yaw=p.yaw;a.chair=p.b;int.TryParse(p.text,out a.gesture);
        bool sitting=p.b>=0;a.speaker.headHeight=sitting?1.13f:1.55f;
        foreach(var rend in a.renderers)rend.enabled=!sitting;
        a.seated.gameObject.SetActive(sitting);a.arm.gameObject.SetActive(sitting);
        a.tea.gameObject.SetActive(sitting&&p.c>0&&Beverage(p.d)=="Tea");
        a.coffee.gameObject.SetActive(sitting&&p.c>0&&Beverage(p.d)=="Coffee");
        if(sitting){
            var spot=seats[p.b];a.destination=spot.Place;
            a.seated.SetPositionAndRotation(spot.Place,Quaternion.Euler(0,-spot.r*Mathf.Rad2Deg,0));
            a.arm.SetPositionAndRotation(spot.Place,a.seated.rotation);var hand=spot.Place+a.seated.forward*.28f+a.seated.right*.15f+Vector3.up*(p.sip?1.1f:.8f);
            a.tea.position=a.coffee.position=p.placed&&!p.sip?spot.Cup:hand;
            a.arm.localRotation*=Quaternion.Euler(p.sip?42:p.text=="9"?62:0,0,0);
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
