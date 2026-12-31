using System.Collections;
using UnityEngine;
public partial class Cafe {
    IEnumerator PartyCheck(){
        bool leader=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-leader")>=0;
        string role=leader?"Host":"Client";
        void Check(bool value,string what){
            Debug.Log(role+" TEST "+what+" "+value);
            if(!value){Application.Quit(3);throw new System.InvalidOperationException("Failed check "+what);}
        }
        float limit=Time.realtimeSinceStartup+145;
        IEnumerator Until(System.Func<bool> ok,string label){
            while(!ok()&&Time.realtimeSinceStartup<limit)yield return null;
            Check(ok(),label);
        }
        IEnumerator Delay(float sec){yield return new WaitForSecondsRealtime(sec);}
        void At(int seatIndex){
            controller.enabled=false;transform.position=seats[seatIndex].Place+Vector3.back*.7f;controller.enabled=true;
        }
        yield return Delay(.7f);
        panel=4;skin=leader?0:6;
        Outfit(skin);
        yield return Delay(.4f);ScreenCapture.CaptureScreenshot(role+"Picker.png");yield return Delay(.4f);
        bool relay=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-relayCheck")>=0;
        if(relay){
            string path=System.Environment.GetEnvironmentVariable("WARSHA_CHECK_FILE");
            if(!leader){
                yield return Until(()=>System.IO.File.Exists(path),"code available");
                code=System.IO.File.ReadAllText(path);
            }
            Connect(leader);
            yield return Until(()=>Online||!connecting&&link==null,"cloud response");
            if(!Online){Debug.LogError("Cloud check stopped "+status);Application.Quit(4);yield break;}
            if(leader)System.IO.File.WriteAllText(path,code);
        }else{
        code="TESTONLY";
        if(!leader){
            code="NO";Connect(false,true);yield return Until(()=>link==null,"wrong code rejected");code="TESTONLY";
        }
        Connect(leader,true);
        }
        yield return Until(()=>Online&&others.Count==1,"joined");
        if(contacts.Count==0)yield break;
        var other=contacts[0];
        yield return Delay(.7f);
        ScreenCapture.CaptureScreenshot(role+"Room.png");
        At(5);yield return Delay(.6f);
        if(leader)Send("seat",5);
        yield return Until(()=>leader?seat==seats[5]:others[other].chair==5,"seat claimed");
        if(!leader){
            Send("seat",5);yield return Delay(.4f);
            Check(seat==null,"conflict");
            At(4);yield return Delay(.6f);Send("seat",4);
            Send("sms",other,"test");
        }
        yield return Until(()=>seat!=null&&others[other].chair>=0,"both seated");
        if(leader){
            yield return Until(()=>phone.data.mail.Count>0,"sms");
            Send("dial",other);
        }else{
            yield return Until(()=>ring==other,"incoming");Send("answer",other);
        }
        yield return Until(()=>call==other,"call accepted");
        for(int n=0;n<4;n++){Send("voice",0,VoiceFrame.Encode(new float[480]),call);yield return Delay(.03f);}
        yield return Until(()=>others[other].speaker.speaking>Time.unscaledTime,"voice path");
        if(leader){Send("hang");Send("buy",0,null,other);}
        yield return Until(()=>leader?bill==1:remaining==3,"drink for friend");
        yield return Delay(.6f);
        if(relay&&!leader){
            int previous=me;link.Dispose();
            yield return Delay(.3f);
            yield return Until(()=>Online&&!connecting&&Actors.ContainsKey(previous)&&me==previous&&remaining==3&&seat==seats[4],"authenticated resume");
        }
        if(leader)yield return Until(()=>Actors.TryGetValue(other,out var person)&&person.seat==4,"actor consumer");
        if(!leader)Send("pass");
        else{
            yield return Until(()=>drinkOffer==other,"handoff requested");Send("receive",other,null,1);
        }
        yield return Until(()=>leader?remaining==3:remaining==0,"handoff");
        if(leader){Send("sip");yield return Until(()=>remaining==2,"sip");}
        ScreenCapture.CaptureScreenshot(role+"Table.png");
        if(leader)Send("challenge");
        else{yield return Until(()=>offer==other,"invite");Send("accept",other);}
        yield return Until(()=>domino,"deal");Check(game.hand.Count==7&&game.rival.TrueForAll(t=>t==0),"private view");
        yield return Delay(.5f);ScreenCapture.CaptureScreenshot(role+"Tiles.png");
        while(!game.done&&Time.realtimeSinceStartup<limit){
            if(turn==me){int i=game.Find(game.hand);Send("play",i);turn=-1;}
            yield return null;
        }
        Check(game.done,"round complete");Send("rematch");
        yield return Until(()=>!game.done,"rematch");
        if(!leader){yield return Delay(.7f);Disconnect("");}
        else yield return Until(()=>others.Count==0,"disconnect");
        Debug.Log(role+" SESSION PASS ping "+ping);Application.Quit(0);
    }
}
