using UnityEngine;
using System.Collections;
public partial class Cafe {
    IEnumerator MarketCheck(){
        yield return new WaitForSecondsRealtime(2);
        Physics.SyncTransforms();
        void Probe(string name,Vector3 a,Vector3 b){
            Debug.Log($"Acoustics {name} distance={Vector3.Distance(a,b):F1} blocked={VoiceFrame.Blocked(a,b)}");
        }
        Probe("cafe-cyber",new Vector3(6,1.55f,4),new Vector3(9,1.55f,4));
        Probe("oven doorway",new Vector3(5.43f,1.55f,8.75f),new Vector3(5.43f,1.55f,10.15f));
        Probe("flat",new Vector3(-25,1.55f,12),new Vector3(-25,1.55f,14));
        Probe("tyre",new Vector3(-29.9f,1.55f,10.8f),new Vector3(-29.9f,1.55f,13.6f));
        Probe("roof",new Vector3(18,1.55f,3),new Vector3(18,13.79f,3));
        var tone=new float[480];
        for(int i=0;i<tone.Length;i++)tone[i]=Mathf.Sin(i*.09f)*.5f;
        var audio=VoiceFrame.Encode(tone);
        var decoded=VoiceFrame.Decode(audio);
        float error=0;
        for(int i=0;i<tone.Length;i++)error=Mathf.Max(error,Mathf.Abs(decoded[i]-tone[i]));
        Debug.Log($"Synthetic voice max error {error:F4} relay {CloudRoom.Encode(new Packet("voice",3,audio)).Length} bytes {System.Text.Encoding.UTF8.GetByteCount(JsonUtility.ToJson(new Packet("voice",3,audio){seq=99999,b=614}))}");
        var rt=RenderTexture.GetTemporary(960,540,24);
        var image=new Texture2D(960,540,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        var oldTarget=view.targetTexture;
        view.targetTexture=rt;
        void Shot(string name,Vector3 pos,Vector3 target){
            view.transform.position=pos;
            view.transform.LookAt(target);
            view.Render();
            RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,960,540),0,0);
            System.IO.File.WriteAllBytes(name+".png",image.EncodeToPNG());
        }
        Shot("Market",new Vector3(8,1.7f,15.7f),new Vector3(10,1.5f,11));
        Shot("Roof",new Vector3(17,13.85f,1.1f),new Vector3(11,4,-11));
        view.targetTexture=oldTarget;
        RenderTexture.active=previous;
        RenderTexture.ReleaseTemporary(rt);
        Destroy(image);
        Application.Quit();
    }
    IEnumerator CheckVisit(){
        yield return new WaitForSeconds(1);
        Application.targetFrameRate=60;
        bool ok=true;
        void Assert(bool result,string name){Debug.Log("CHECK "+name+" "+result);ok&=result;}
        void Photo(string name)=>ScreenCapture.CaptureScreenshot(name+".png");
        void At(float x,float z){
            controller.enabled=false;transform.position=new Vector3(x,.075f,z);controller.enabled=true;
            follow=transform.position+Vector3.up*1.4f;
        }
        var probe=view.gameObject.AddComponent<MixProbe>();
        title=true;Pause(true);Photo("Welcome");yield return new WaitForSecondsRealtime(.55f);Pause(false);
        Photo("Arrival");yield return new WaitForSeconds(.3f);
        float start=Time.realtimeSinceStartup;
        var times=new System.Collections.Generic.List<float>();
        while(Time.realtimeSinceStartup-start<5){yield return null;times.Add(Time.unscaledDeltaTime);}
        times.Sort();Debug.Log("FRAME "+Screen.width+"x"+Screen.height+" "+times.Count/(Time.realtimeSinceStartup-start)+" fps p95 "+times[(int)(times.Count*.95f)]*1000+"ms");
        int count=0;
        foreach(var sound in Object.FindObjectsByType<AudioSource>())if(sound.isPlaying&&sound.loop)count++;
        Assert(count>=19&&seats.Length==12,"ambient "+count);
        phone.Toggle();Photo("Phone");yield return new WaitForSeconds(.4f);
        phone.Key("1");phone.Key("1");phone.Key("2");yield return new WaitForSeconds(.3f);
        Assert(phone.data.mail[0].outgoing,"outgoing invite");
        yield return new WaitForSeconds(4.1f);phone.Key("OK");Photo("Reply");
        Assert(!phone.data.mail[0].outgoing && phone.data.mail[0].text.Contains("PC 03"),"NPC reply");
        yield return new WaitForSeconds(.4f);phone.Toggle();
        bool all=true;for(int i=0;i<10;i++)all &= Station(new Vector3(i<5?10.5f:11.5f,0,7.5f-1.4f*(i%5)))==i+1;
        Assert(all,"stations");
        hour=21;yield return new WaitForSeconds(.3f);Photo("Night");yield return new WaitForSeconds(.5f);hour=15.5f;
        first=true;
        int j=0;
        foreach(var pos in new[]{new Vector2(1,3),new Vector2(11,4),new Vector2(-14,4),new Vector2(0,-9)}){
            At(pos.x,pos.y);yield return new WaitForSeconds(.78f);Photo("Area"+j++);
            probe.recording=true;yield return new WaitForSeconds(2);probe.recording=false;
            float peak=0;string loud="";
            foreach(var sound in Object.FindObjectsByType<AudioSource>())if(sound.loop&&sound.isPlaying&&sound.volume>peak){peak=sound.volume;loud=sound.clip.name;}
            Debug.Log("ZONE "+pos+" "+loud+" "+peak);
        }
        Assert(probe.Finish()>100000,"live audio");
        first=false;At(0,-5.44f);yield return new WaitForSeconds(.3f);
        heading=0;pitch=9;autoWalk=true;
        Vector3 initial=transform.position;
        for(int i=0;i<5;i++){yield return new WaitForSeconds(.22f);Photo("Walk"+i);}
        autoWalk=false;yield return new WaitForSeconds(.3f);
        Assert((transform.position-initial).magnitude>1.25f,"walk");
        Assert(near!=null,"reachable table");
        phone.Toggle();phone.Key("4");phone.Key("OK");yield return new WaitForSeconds(.4f);phone.Key("OK");phone.Toggle();
        seat=seats[5];hero.gameObject.SetActive(false);Pose("Seated",true);Pose("RestArm",true);
        heading=48;pitch=17;ordering=true;yield return new WaitForSeconds(.6f);Photo("Menu");yield return new WaitForSeconds(.4f);Buy(0);
        for(float t=0;t<12 && serve>0;t+=Time.deltaTime)yield return null;
        Assert(serve==0 && world.Find("Tea").gameObject.activeSelf&&bill==1,"tea bill");
        yield return new WaitForSeconds(1.6f);Photo("Tea");yield return new WaitForSeconds(.4f);
        domino=true;game.Deal();game.Move(0,true,true);game.Move(game.Find(game.rival),false,false);
        Photo("Dominoes");yield return new WaitForSeconds(.4f);domino=false;
        bool rules=true;
        for(int r=0;r<100;r++){
            game.Deal();
            for(int n=0;n<40&&!game.done;n++){
                bool turn=n%2==0;rules&=game.Move(game.Find(turn?game.hand:game.rival),turn,turn);
            }
            rules&=game.done;
            for(int k=1;k<game.chain.Count;k++)rules&=game.chain[k-1]%10==game.chain[k]/10;
        }
        Assert(rules,"100 rounds");
        playing=3;Boot(1);for(int i=0;i<4;i++)Advance();
        Assert(score==1,"Snake");Photo("Snake");yield return new WaitForSeconds(.3f);
        for(int i=0;i<20 && !lost;i++)Advance();
        Assert(lost,"Snake loss");Boot(2);
        for(int i=0;i<13;i++)Advance();
        Assert(score==1 && !lost,"Ring Road");lane=truck;for(int i=0;i<10;i++)Advance();
        Assert(lost,"Ring Road loss");
        Debug.Log("WARSHA CHECK "+(ok?"PASS":"FAIL"));Application.Quit(ok?0:1);
    }
}


