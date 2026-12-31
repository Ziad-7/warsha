using UnityEngine;
public partial class Cafe {
    readonly string[] actions={"Wave","Point","Laugh","Clap","Greet","Call over","Celebrate","Frustrated"};
    int roster;
    bool wheel;
    void Gesture(Transform a,Transform b,int pose){
        float t=Mathf.Sin(Time.time*12);
        if(pose==0)return;
        a.localRotation=Quaternion.Euler(pose==1?150+t*18:pose==2?90:pose==6?110+t*26:pose==7?156:pose==9?72:pose==4?72:pose==3?36+t*12:55,0,pose==4?-16+t*6:10);
        if(pose==7||pose==4||pose==8)b.localRotation=Quaternion.Euler(pose==7?150:pose==8?132:72,0,pose==4?16-t*6:-10);
    }
    void Social(){
        if(Input.GetKeyDown(KeyCode.J)){wheel=true;Capture(false);}
        if(wheel&&Input.GetKeyUp(KeyCode.J)){wheel=false;Capture(true);}
        if(!wheel||!Input.GetMouseButtonDown(0))return;
        Vector2 d=(Vector2)Input.mousePosition-new Vector2(Screen.width,Screen.height)/2;
        gesture=(Mathf.RoundToInt(Mathf.Atan2(d.x,d.y)*4/Mathf.PI)+8)%8+1;
        gestureUntil=Time.time+2;wheel=false;Capture(true);
    }
    void PartyPanel(){
        if(!Online){
            Label(30,60,540,46,"FRIENDS    /    PRIVATE LAN",25,paper);
            Label(35,116,150,25,"Character",16,brass);
            if(GUI.Button(new Rect(195,110,350,36),TeamCast.Names[skin]+"   >")){
                skin=(skin+1)%7;cast.Apply(hero,skin);cast.Apply(world.Find("Seated"),skin,true);
            }
            Label(35,169,150,30,"Host IPv4",16,paper);
            address=GUI.TextField(new Rect(195,169,350,32),address,15);
            Label(35,214,150,30,"Room code",16,paper);
            code=GUI.TextField(new Rect(195,214,350,32),code,8);
            GUI.enabled=link==null;
            if(GUI.Button(new Rect(35,273,245,47),"HOST ROOM"))Connect(true);
            if(GUI.Button(new Rect(299,273,246,47),"JOIN ROOM"))Connect(false);
            GUI.enabled=true;
            Label(35,335,520,34,status,15,brass);
            Label(35,377,520,37,"Use only with trusted friends on LAN or private VPN.",15,paper);
            if(GUI.Button(new Rect(35,444,510,40),"Back")){if(link!=null)Disconnect("");panel=0;}
        }else{
            Label(36,59,530,38,"Room "+code+"     /     #"+me+"      "+(others.Count+1)+" connected",20,brass);
            var devices=Microphone.devices;
            if(!mic&&GUI.Button(new Rect(32,111,520,30),devices.Length==0?"No microphone detected":devices[deviceIndex%devices.Length]+"   >"))deviceIndex++;
            if(GUI.Button(new Rect(32,151,245,34),mic?"Disable microphone":"Enable microphone")){if(mic)StopMic();else StartMic();}
            if(mic&&GUI.Button(new Rect(289,151,263,34),automatic?"Auto voice ON":"Push K / Alt whisper"))automatic=!automatic;
            Label(32,193,170,34,"Voice volume",15,paper);VoicePlayer.gain=GUI.HorizontalSlider(new Rect(184,207,360,25),VoicePlayer.gain,0,1);
            int i=0;
            foreach(var pair in others){
                var voice=pair.Value.speaker;
                if(GUI.Button(new Rect(32+i%2*262,234+i/2*28,254,26),NameOf(pair.Key)+(voice.muted?"   Unmute":"   Mute")))voice.muted=!voice.muted;
                i++;
            }
            if(GUI.Button(new Rect(32,410,250,34),phone.silent?"SMS sound off":"SMS sound on"))phone.silent=!phone.silent;
            if(GUI.Button(new Rect(295,410,250,34),"Leave room"))Disconnect("You left the room");
            if(GUI.Button(new Rect(32,456,513,37),"Back"))panel=0;
        }
    }
    void PartyHUD(){
        if(Online){
            RectFill(12,12,310,58,ink);
            Label(23,13,290,26,"#"+me+"    ROOM "+code+"    "+(others.Count+1)+"/12",15,brass);
            string hint=ring!=0?"Call "+NameOf(ring)+"  Y answer / N decline":dialing!=0?"Dialing    N cancel":call!=0?"Call "+NameOf(call)+"    N hang up":offer!=0?"Dominoes #"+offer+"    Y accept / N decline":sending>Time.unscaledTime?"Speaking":"J gestures    Esc room    P phone";
            Label(23,37,290,29,hint,14,paper);
            foreach(var pair in others){
                var a=pair.Value;var p=view.WorldToScreenPoint(a.body.position+Vector3.up*2);
                if(p.z>0 && p.z<8 && (Mathf.Abs(p.x-Screen.width*.5f)<Screen.width*.3f||a.speaker.speaking>Time.unscaledTime)){
                    RectFill(p.x-72,Screen.height-p.y,144,25,ink);
                    Label(p.x-72,Screen.height-p.y,144,25,NameOf(pair.Key)+(a.speaker.speaking>Time.unscaledTime?"  )))":""),13,paper,true);
                }
            }
        }
        if(wheel)for(int i=0;i<8;i++){
            float angle=i*Mathf.PI/4;float x=Screen.width/2+Mathf.Sin(angle)*158-54,y=Screen.height/2-Mathf.Cos(angle)*137-19;
            RectFill(x,y,108,38,ink);Label(x,y,108,38,actions[i],15,brass,true);
        }
    }
}
