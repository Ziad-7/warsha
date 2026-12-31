using UnityEngine;
using System.Collections.Generic;

public partial class Cafe : MonoBehaviour {
    [System.Serializable] public class Seat {
        public float x,z,r,cupX,cupZ;
        public Vector3 Place=>new Vector3(x,.01f,-z);
        public Vector3 Cup=>new Vector3(cupX,.76f,-cupZ);
    }
    [System.Serializable] public class Layout { public Seat[] seats; }
    public TextAsset layout;
    public Camera view;
    public Transform hero,world,server;
    public AudioClip steps,glass,sip;
    CharacterController controller;
    AudioSource audioOut;
    NeighborhoodAudio soundscape;
    Handset phone;
    float hour=15.5f;
    string Clock=>((int)hour).ToString("00")+":"+((int)(hour*60)%60).ToString("00");
    bool testing,autoWalk;
    Seat[] seats;
    Seat seat,near;
    string drink;
    float heading,pitch=9,serve,sipping;
    Walker walker;
    bool first;
    float zoom=2.68f,sensitivity=2,camLength=2.68f;
    Vector3 follow;
    AudioSource shoes;
    int remaining;
    Vector3 counter;
    readonly List<Transform> fans=new List<Transform>();
    Transform left,right;
    void Start() {
        QualitySettings.vSyncCount=0;Application.targetFrameRate=PlayerPrefs.GetInt("cap",60);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-checkVisit")>=0){Application.runInBackground=true;StartCoroutine(CheckVisit());}
        tile=Resources.Load<AudioClip>("Tile");
        arabic=Resources.Load<Texture2D>("MenuArabic");
        seats=JsonUtility.FromJson<Layout>(layout.text).seats;
        controller=GetComponent<CharacterController>();
        audioOut=GetComponent<AudioSource>();
        walker=new Walker(hero,controller);shoes=gameObject.AddComponent<AudioSource>();
        follow=transform.position+Vector3.up*1.4f;
        soundscape=gameObject.AddComponent<NeighborhoodAudio>();soundscape.Setup(world,audioOut);
        gameObject.AddComponent<StreetLife>().Init(world,transform);
        counter=server.position;
        left=server.Find("LegLeft");right=server.Find("LegRight");
        foreach(Transform child in world) if(child.name.StartsWith("Fan_")) fans.Add(child);
        testing=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-checkVisit")>=0;
        phone=new Handset(gameObject.AddComponent<AudioSource>(),testing);
        sensitivity=PlayerPrefs.GetFloat("mouse",2);zoom=PlayerPrefs.GetFloat("zoom",2.68f);view.fieldOfView=PlayerPrefs.GetFloat("fov",62);
        title=!testing&&!Application.isEditor;
        Pause(title);InitParty();
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-castReview")>=0){
            StartCoroutine(ReviewCast());enabled=false;
        }
    }
    void Capture(bool on) {
        Cursor.lockState=on?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!on;
    }
    void Update() {
        if(Input.GetKeyDown(KeyCode.F10))Application.Quit();
        PartyTick();
        if(paused){if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Return)){if(panel!=0){if(link!=null&&!Online)Disconnect("");panel=0;}else Pause(false);}return;}
        Sky();if(!Online)MoveServer();
        string alert=phone.Tick(Clock);
        if(alert!="")Notice(alert);
        if(domino){TableTurn();return;}
        if(seat!=null&&!ordering&&!phone.open&&sipping<=0&&Input.GetKeyDown(KeyCode.G)){if(Online){Send("challenge");return;}domino=true;game.Deal();reply=0;return;}
        if(phone.open){phone.InputKeys();if(!phone.open)Capture(true);return;}
        if(playing==0 && !ordering && Input.GetKeyDown(KeyCode.P)){walker.Stop();phone.Toggle();Capture(false);return;}
        if(playing>0){Computer();return;}
        if(ordering){MenuInput();return;}
        if(Input.GetKeyDown(KeyCode.Escape)){Pause(true);return;}
        Social();if(wheel)return;
        if(Input.GetMouseButtonDown(0)) Capture(true);
        if(Input.GetKeyDown(KeyCode.V)){first=!first;pitch=first?0:10;}
        zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.24f,1.35f,4.7f);
        if(!testing && Cursor.lockState==CursorLockMode.Locked) {
            heading+=Input.GetAxisRaw("Mouse X")*sensitivity;
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sensitivity,-10,52);
        }
        foreach(var fan in fans) fan.Rotate(0,175*Time.deltaTime,0);
        if(seat==null) Walk();
        else Visit();
        
    }
    void Walk() {
        var move=new Vector3((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,
                             (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0)).normalized;
        if(testing)move=autoWalk?Vector3.forward:Vector3.zero;
        move=Quaternion.Euler(0,heading,0)*move;
        shoes.volume=NeighborhoodAudio.Level(NeighborhoodAudio.Bus.Effects);
        walker.Drive(move,!testing && Input.GetKey(KeyCode.LeftShift),!testing && Input.GetKey(KeyCode.LeftControl),!testing && Input.GetKeyDown(KeyCode.Space),Time.deltaTime,shoes,steps);
        var p=transform.position;
        if(p.y< -2 || Mathf.Abs(p.x)>31 || p.z>16 || p.z< -17) {
            controller.enabled=false;transform.position=new Vector3(.32f,.05f,-5.44f);controller.enabled=true;
        }
        terminal=Station(p);
        if(terminal>0 && Input.GetKeyDown(KeyCode.E)){if(Online){Send("pc",terminal);return;}walker.Stop();playing=terminal;Boot(0);return;}
        near=null;float best=1.6f;
        foreach(var s in seats) {
            float d=Vector3.Distance(p,s.Place);
            if(d<best && (p.x-s.cupX)*(s.x-s.cupX)>0) {best=d;near=s;}
        }
        if(near!=null && Input.GetKeyDown(KeyCode.E)) {
            if(Online){Send("seat",System.Array.IndexOf(seats,near));return;}
            walker.Stop();seat=near;hero.gameObject.SetActive(false);
            Pose("Seated",true);Pose("RestArm",true);
            heading=seat.r>0?48:-48;pitch=17;
        }
    }
    void Pose(string id,bool show) {
        var t=world.Find(id);
        t.SetPositionAndRotation(seat.Place,Quaternion.Euler(0,-seat.r*Mathf.Rad2Deg,0));
        t.gameObject.SetActive(show);
    }
    void Visit() {
        if(Online){
            if(Input.GetKeyDown(KeyCode.E)){Send("stand");return;}
            if(Input.GetKeyDown(KeyCode.B)){Send("pay");return;}
            if(drink==null){
                if(Input.GetKeyDown(KeyCode.M))ordering=true;
                if(Input.GetKeyDown(KeyCode.Alpha1))Buy(0);
                if(Input.GetKeyDown(KeyCode.Alpha2))Buy(1);
            }
            if(sipping>0){
                sipping-=Time.deltaTime;
                if(sipping<=0){Pose("SipTea",false);Pose("SipCoffee",false);Pose("RestArm",true);}
            }else if(drink!=null&&remaining>0&&Input.GetKeyDown(KeyCode.F)){
                Send("sip");sipping=.85f;audioOut.PlayOneShot(sip,.8f);Pose("RestArm",false);Pose("Sip"+drink,true);
            }
            return;
        }
        if(Input.GetKeyDown(KeyCode.E)) {
            foreach(var id in new[]{"Seated","Tea","Coffee","RestArm","SipTea","SipCoffee"}) Pose(id,false);
            if(bill>0)Pay();Route(false);seat=null;drink=null;serve=sipping=0;hero.gameObject.SetActive(true);return;
        }
        if(Input.GetKeyDown(KeyCode.B)){Pay();return;}
        if(drink==null) {
            if(Input.GetKeyDown(KeyCode.M))ordering=true;
            if(Input.GetKeyDown(KeyCode.Alpha1))Buy(0);
            if(Input.GetKeyDown(KeyCode.Alpha2))Buy(1);
        } else if(serve<=0) {
            if(sipping>0) {
                sipping-=Time.deltaTime;
                if(sipping<=0) {
                    Pose("Sip"+drink,false);Pose("RestArm",true);
                    if(--remaining==0) drink=null;
                    else world.Find(drink).gameObject.SetActive(true);
                }
            } else if(Input.GetKeyDown(KeyCode.F)) {
                sipping=.94f;audioOut.PlayOneShot(sip,.85f);
                Pose("RestArm",false);Pose("Sip"+drink,true);world.Find(drink).gameObject.SetActive(false);
            }
        }
    }
    void LateUpdate() {
        if(paused&&panel==4&&!Online&&seat==null){
            hero.gameObject.SetActive(true);
            hero.rotation=Quaternion.Euler(0,Mathf.Sin(Time.unscaledTime*.75f)*55,0);
            var anglePreview=Quaternion.Euler(3,0,0);
            var pivot=hero.position+Vector3.up*1.26f;
            view.transform.SetPositionAndRotation(pivot+Vector3.back*1.6f+Vector3.right*.96f,anglePreview);
            return;
        }
        if(gestureUntil>Time.time||phone.open)Gesture(hero.Find("Ziad_upperarm_l"),hero.Find("Ziad_upperarm_r"),phone.open?9:gesture);
        Vector3 focus=seat==null?transform.position+Vector3.up*1.4f:seat.Place+Vector3.up*1.03f;
        soundscape.listener=focus;
        audioOut.volume=.65f*NeighborhoodAudio.Level(NeighborhoodAudio.Bus.Effects);
        var angle=Quaternion.Euler(pitch,heading,0);
        float length=seat==null?zoom:1.85f;
        Vector3 direction=angle*Vector3.back;
        follow=Vector3.Lerp(follow,focus,1-Mathf.Exp(-Time.deltaTime*19));
        if(Physics.SphereCast(follow,.105f,direction,out var hit,length))length=Mathf.Max(.09f,hit.distance-.08f);
        camLength=Mathf.Min(length,Mathf.MoveTowards(camLength,length,Time.deltaTime*5));
        bool eyes=first||camLength<.48f;
        hero.gameObject.SetActive(!eyes && seat==null);
        if(seat!=null)world.Find("Seated").gameObject.SetActive(!eyes);
        view.transform.SetPositionAndRotation(eyes?focus+Vector3.up*.16f:follow+direction*camLength,angle);
    }
    void OnGUI() {
        DrawCafeControls();
        if(julyOverlay)JulyInk();
    }
    void DrawCafeControls() {
        if(paused){Options();return;}
        PartyHUD();if(domino){TableDraw();return;}
        if(phone.open){phone.Draw();return;}
        if(playing>0){CRT();return;}
        if(ordering){DrawMenu();return;}
        if(Time.time<toastUntil)Label(0,26,Screen.width,34,toast,18,brass,true);
        string hint=terminal>0?"E   Use PC "+terminal.ToString("00"):seat==null?(near==null?"WASD Walk    P Phone    V View    Esc Menu":"E   Take a seat"):
            (drink==null?"1 Tea   2 Coffee   M Menu":serve>0?choices[item]+" on the way":sipping>0?"Bil hana":"F   Sip   ·   "+remaining)+"    G Play   B Bill "+bill+" LE    E Stand";
        var rect=new Rect(Screen.width*.5f-255,Screen.height-64,510,36);
        GUI.color=new Color(.05f,.15f,.13f,.92f);GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color=new Color(1,.87f,.61f);
        
        Label(rect.x,rect.y,rect.width,rect.height,hint,14,paper,true);
    }
}
