using UnityEngine;
using System.Collections.Generic;

[System.Serializable] public sealed class PhoneBook {
    [System.Serializable] public class Sms {public int person;public string text,time;public bool outgoing;}
    public List<Sms> mail=new List<Sms>();
    public List<string> calls=new List<string>();
    public int best,unread;
    public void Add(int id,string text,string clock,bool outgoing=false){
        mail.Insert(0,new Sms{person=id,text=text,time=clock,outgoing=outgoing});
        if(mail.Count>32)mail.RemoveAt(32);
        if(!outgoing)unread++;
    }
}
public sealed class Handset {
    readonly string file=System.IO.Path.Combine(Application.persistentDataPath,"misr61.json");
    string[] contacts={"Karim","Mariam","Youssef","El Abtal"};
    static readonly string[] invites={"Meet at the cafe","Cyber in 5?","Garden. Just us.","Save me a seat","Dominoes?","Meet at the market","Meet on the rooftop","Meet in the west lane"};
    static readonly string[] responses={"On my way. Get us two teas.","PC 03. Loser pays next time.","By the trees. Keep it quiet.","Table by the fan is free.","Bring your lucky tiles."};
    static readonly string[] apps={"Contacts","Messages","Missed calls","Stopwatch game","Clock"};
    public PhoneBook data;
    public bool open;
    public string clock;
    string page="Home",note="",draft="";
    int row,who,index,replyTo=-1,choice;
    float replyAt,elapsed,expires,press,firstCall=38;
    string pressed="";
    bool running,testing;
    AudioSource sound;
    AudioClip beep;
    public Handset(AudioSource source,bool test){
        sound=source;testing=test;
        data=new PhoneBook();
        if(!testing && System.IO.File.Exists(file)){
            try{var old=JsonUtility.FromJson<PhoneBook>(System.IO.File.ReadAllText(file));if(old!=null&&old.mail!=null&&old.calls!=null)data=old;}
            catch(System.Exception){Debug.LogWarning("Unreadable phone profile");}
        }
        if(data.mail.Count==0){
            data.Add(3,"Friday tournament at 7. Bring your team.","14:20");
            data.Add(0,"Where are you? Meet me at the cyber.","15:12");
            data.calls.Add("Mariam   15:06");
        }
        beep=AudioClip.Create("Button",1900,1,24000,false);
        var a=new float[1900];for(int i=0;i<a.Length;i++)a[i]=.15f*Mathf.Sin(i*.23f)*Mathf.Exp(-i/420f);beep.SetData(a,0);
    }
    public System.Action<int,string> deliver;
    public System.Action<int> dial;
    public bool silent;
    public void Live(string[] labels,System.Action<int,string> send,System.Action<int> call){
        testing=true;data=new PhoneBook();contacts=labels;deliver=send;dial=call;Go("Home");
    }
    public void Receive(int sender,string msg){
        data.Add(sender,msg,clock);if(!silent)Tone();
        if(page=="Read")index=Mathf.Min(index+1,data.mail.Count-1);
    }
    public void Ring(){if(!silent)Tone();}
    readonly List<int> active=new List<int>();
    public void SetDirectory(string[] people){
        contacts=people;active.Clear();
        for(int i=0;i<people.Length;i++)if(!people[i].StartsWith("Left #"))active.Add(i);
        if(page=="Contacts")row=Mathf.Clamp(row,0,Mathf.Max(0,active.Count-1));
        if((page=="Write"||page=="Reply")&&!active.Contains(who))Go("Contacts");
    }
    int Person(int i)=>deliver==null?i:active[i];
    void Save(){
        if(testing)return;
        try{
            System.IO.File.WriteAllText(file+".tmp",JsonUtility.ToJson(data));
            if(System.IO.File.Exists(file))System.IO.File.Replace(file+".tmp",file,null);
            else System.IO.File.Move(file+".tmp",file);
        }catch(System.IO.IOException){note="Storage unavailable";expires=Time.time+3;}
    }
    void Tone(){sound.PlayOneShot(beep,NeighborhoodAudio.Level(NeighborhoodAudio.Bus.Phone));}
    void Go(string p){page=p;row=0;running=false;note="";}
    public void Toggle(){open=!open;Go("Home");Tone();}
    public string Tick(string time){
        clock=time;if(deliver!=null)return "";
        if(replyTo>=0 && Time.time>=replyAt){
            data.Add(replyTo,responses[choice],time);replyTo=-1;Save();Tone();return "New SMS    /    P";
        }
        if(Time.time>firstCall){
            firstCall+=315;data.calls.Insert(0,contacts[data.calls.Count%3]+"   "+clock);
            if(data.calls.Count>10)data.calls.RemoveAt(10);Save();Tone();return "Missed call    /    P";
        }
        return "";
    }
    void Back(){
        if(page=="Home")Toggle();
        else if(page=="Write"||page=="Read")Go("Messages");
        else if(page=="Reply")Go("Contacts");
        else if(page=="Menu")Go("Home");
        else Go("Menu");
    }
    int Count()=>page=="Menu"?5:page=="Contacts"?(deliver==null?contacts.Length:active.Count):page=="Messages"?data.mail.Count:page=="Reply"?(deliver==null?6:10):page=="Missed calls"?data.calls.Count:1;
    void Send(int i,string message){
        if(deliver!=null){deliver(who,message);data.Add(who,message,clock,true);Go("Messages");return;}
        if(replyTo>=0){note="Sending...";expires=Time.time+2;return;}
        data.Add(who,message,clock,true);
        if(i>=0){choice=i;replyTo=who;replyAt=Time.time+4;}
        Save();Go("Messages");note="Saved on this phone";expires=Time.time+1.4f;
    }
    public void Key(string k){
        pressed=k;press=Time.unscaledTime+.14f;Tone();
        if(k=="End"){Toggle();return;}
        if(k=="Back"){Back();return;}
        if(Count()==0){Back();return;}
        if(k=="Up"||k=="Down"){row=(row+(k=="Up"?Count()-1:1))%Count();return;}
        if(int.TryParse(k,out var digit)){
            if(page=="Write"){if(draft.Length<55)draft+=k;return;}
            if(page=="Home")Go("Menu");
            if(digit<1||digit>Count())return;row=digit-1;
        }
        switch(page){
            case "Home":Go("Menu");break;
            case "Menu":Go(apps[row]);break;
            case "Contacts":who=Person(row);Go("Reply");break;
            case "Reply":if(row==6){dial(who);Toggle();}else if(row==5){draft="";Go("Write");}else Send(row,invites[row>=7?row-2:row]);break;
            case "Write":if(!string.IsNullOrWhiteSpace(draft))Send(-1,draft);break;
            case "Messages":index=row;who=data.mail[row].person;data.unread=0;Save();Go("Read");break;
            case "Read":if(deliver==null||active.Contains(who))Go("Reply");else Go("Messages");break;
            case "Missed calls":who=System.Array.FindIndex(contacts,n=>data.calls[row].StartsWith(n+"   "));if(who>=0)Go("Reply");break;
            case "Clock":Go("Home");break;
            case "Stopwatch game":
                if(!running){elapsed=Time.time;running=true;}
                else{elapsed=Time.time-elapsed;running=false;int pts=Mathf.Max(0,1000-Mathf.RoundToInt(1000*Mathf.Abs(elapsed-5)));data.best=Mathf.Max(data.best,pts);Save();}
                break;
        }
    }
    public void InputKeys(){
        if(page=="Write"){
            foreach(char c in Input.inputString){
                if(c=='\b'&&draft.Length>0)draft=draft.Substring(0,draft.Length-1);
                else if(!char.IsControl(c)&&draft.Length<55)draft+=c;
            }
        }else{
            if(Input.GetKeyDown(KeyCode.P)){Toggle();return;}
            if(Input.GetKeyDown(KeyCode.Backspace))Key("Back");
            for(int i=1;i<=7;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+i)))Key(i.ToString());
        }
        if(Input.GetKeyDown(KeyCode.Escape))Key("Back");
        if(Input.GetKeyDown(KeyCode.UpArrow))Key("Up");
        if(Input.GetKeyDown(KeyCode.DownArrow))Key("Down");
        if(Input.GetKeyDown(KeyCode.Return))Key("OK");
    }
    static readonly Color lcd=new Color32(185,202,128,255), pixel=new Color32(33,54,36,255), caseColor=new Color32(35,50,71,255),silver=new Color32(185,192,194,255);

    static void Box(float x,float y,float w,float h,Color c,float radius=0){
        GUI.color=radius==0?c:Color.white;
        if(radius==0)GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        else GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        GUI.color=Color.white;
    }
    static void Text(float x,float y,float w,string str,int size,Color c,bool center=true){
        var s=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold,alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,clipping=TextClipping.Clip};
        s.normal.textColor=c;GUI.Label(new Rect(x,y,w,26),str,s);
    }
    void Button(int x,int y,int w,int h,string label,string k,Color color){
        int off=pressed==k&&Time.unscaledTime<press?3:0;
        Box(x,y+3,w,h,Color.black,11);Box(x,y+off,w,h,color,11);
        Box(x+5,y+off+2,w-10,2,new Color(1,1,1,.35f));
        Text(x,y+(h-26)/2+off,w,label,14,caseColor);
        if(GUI.Button(new Rect(x,y,w,h),"",GUIStyle.none))Key(k);
    }
    void Body(string text){
        var s=new GUIStyle(GUI.skin.label){fontSize=16,fontStyle=FontStyle.Bold,wordWrap=true};s.normal.textColor=pixel;
        GUI.Label(new Rect(38,105,194,86),text,s);
    }
    string Line(int i){
        if(page=="Menu")return apps[i];
        if(page=="Contacts")return contacts[Person(i)];
        if(page=="Messages"){var m=data.mail[i];return (m.outgoing?"To ":"From ")+contacts[m.person]+"   "+m.time;}
        if(page=="Missed calls")return data.calls[i];
        return i==6?"Call":i==5?"Write SMS":invites[i>=7?i-2:i];
    }
    public void Draw(){
        var old=GUI.matrix;float s=Mathf.Min(1.5f,Mathf.Min((Screen.height-38)/529f,Screen.width/290f));
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width-284*s,(Screen.height-529*s)/2),Quaternion.identity,Vector3.one*s);
        Box(4,6,264,523,new Color(0,0,0,.5f),45);
        Box(0,0,264,523,silver,45);Box(4,4,256,515,caseColor,42);
        for(int i=0;i<7;i++)Box(96+i*11,14,6,9,Color.black,2);
        Text(0,26,264,"M  I  S  R     •     6  1",14,silver);
        Box(16,52,232,196,Color.black,15);Box(24,60,216,180,lcd,8);
        for(int i=0;i<4;i++)Box(34+i*5,79-i*3,3,4+i*3,pixel);
        Text(60,62,145,page=="Home"?"NILE GSM":page=="Reply"?contacts[who]:page,15,pixel);
        Box(207,70,19,10,pixel);Box(226,73,3,4,pixel);Box(209,72,3,6,lcd);Box(214,72,3,6,lcd);
        Box(31,88,202,2,pixel);
        string action="Select";
        if(page=="Home"||page=="Clock"){
            Text(30,114,204,clock,32,pixel);Text(30,150,204,"THU   06 / 07 / 06",14,pixel);
            Text(30,177,204,data.unread+" new messages",14,pixel);action="Menu";
        }else if(page=="Read"){var m=data.mail[index];Body((m.outgoing?"To ":"From ")+contacts[m.person]+"\n"+m.text);action="Reply";}
        else if(page=="Write"){Body(draft+"_");action="Send";}
        else if(page=="Stopwatch game"){
            Text(28,98,208,"STOP AT 5.00",16,pixel);Text(30,137,204,(running?Time.time-elapsed:elapsed).ToString("0.00"),27,pixel);
            Text(28,174,208,"Best  "+data.best+" / 1000",15,pixel);action=running?"Stop":"Start";
        }else{
            if(Count()==0)Body("No entries");
            int top=Mathf.Max(0,row-3);
            for(int i=top;i<Mathf.Min(Count(),top+4);i++){
                int y=94+(i-top)*28;if(i==row)Box(31,y,202,27,pixel);
                Text(35,y,196,(i+1)+"  "+Line(i),14,i==row?lcd:pixel,false);
            }
        }
        if(Time.time<expires&&note!=""){Box(31,175,202,31,lcd);Text(32,175,200,note,15,pixel);}
        Box(31,208,202,2,pixel);Text(32,210,94,action,15,pixel);Text(140,210,94,page=="Home"?"Close":"Back",15,pixel);
        Button(18,262,66,32,"—","OK",silver);Button(180,262,66,32,"—","Back",silver);
        Button(18,305,66,32,"OK","OK",new Color32(132,203,148,255));Button(180,305,66,32,"END","End",new Color32(226,121,96,255));
        Button(95,258,74,36,"UP","Up",silver);Button(95,301,74,36,"DN","Down",silver);
        string[] keys={"1","2 ABC","3 DEF","4 GHI","5 JKL","6 MNO","7 PQRS","8 TUV","9 WXYZ","*","0","#"};
        for(int i=0;i<12;i++)Button(18+i%3*78,351+i/3*39,71,32,keys[i],i==9?"Up":i==11?"Down":keys[i][0].ToString(),silver);
        GUI.matrix=old;
    }
}
