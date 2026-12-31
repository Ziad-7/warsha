using System;
using UnityEngine;
public class VoicePlayer:MonoBehaviour {
    public bool muted;
    public float speaking;
    AudioSource output;
    AudioLowPassFilter filter;
    readonly float[] buffer=new float[16000];
    int start,used,last;
    public float gain=1;
    public Cafe listener;
    int mode;
    bool buffering=true;
    void Awake(){
        output=gameObject.AddComponent<AudioSource>();
        output.playOnAwake=false;output.loop=true;output.dopplerLevel=0;
        filter=gameObject.AddComponent<AudioLowPassFilter>();
        output.clip=AudioClip.Create("Voice",16000,1,16000,true,Read);output.Play();
    }
    void Read(float[] samples){
        lock(buffer){
            if(buffering&&used<960){Array.Clear(samples,0,samples.Length);return;}
            buffering=false;
            for(int i=0;i<samples.Length;i++){
                if(used<=0){samples[i]=0;buffering=true;continue;}
                samples[i]=buffer[start];start=(start+1)%buffer.Length;used--;
            }
        }
    }
    public void Flush(){lock(buffer){start=used=0;buffering=true;}speaking=0;}
    public void Play(string text,int kind,int seq){
        if(muted||seq<=last)return;
        var pcm=VoiceFrame.Decode(text);
        if(pcm==null)return;
        if(mode!=kind||speaking<Time.unscaledTime)Flush();
        mode=kind;speaking=Time.unscaledTime+.24f;
        lock(buffer){
            if(used>3840){start=0;used=0;}
            if(last!=0&&seq==last+2&&used>0)
                for(int i=0;i<480;i++)buffer[(start+used++)%buffer.Length]=0;
            foreach(float sample in pcm)buffer[(start+used++)%buffer.Length]=sample;
            last=seq;
        }
    }
    void Update(){
        if(!listener||muted){output.volume=0;return;}
        Vector3 head=listener.Ear,source=transform.position+Vector3.up*headHeight;
        var d=source-head;
        float distance=d.magnitude;
        bool phone=mode==2;
        bool wall=!phone&&speaking>Time.unscaledTime&&VoiceFrame.Blocked(head,source);
        float scale=phone?1:1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.65f,VoiceFrame.Range(mode),distance));
        output.volume=Mathf.MoveTowards(output.volume,listener.Master*gain*scale*(wall?.36f:1),Time.unscaledDeltaTime*12);
        output.panStereo=phone?0:Vector3.Dot(listener.EarRight,d.normalized)*.9f;
        filter.cutoffFrequency=phone?3600:wall?1250:7800;
    }
    public float headHeight=1.55f;
    void OnDestroy(){if(output&&output.clip)Destroy(output.clip);}
}
public partial class Cafe {
    public Vector3 Ear=>seat==null?transform.position+Vector3.up*1.55f:seat.Place+Vector3.up*1.13f;
    public Vector3 EarRight=>Quaternion.Euler(0,heading,0)*Vector3.right;
    public float Master=>voiceLevel;
    float voiceLevel=1,peak;
    AudioClip mic;
    string device;
    int deviceIndex,micIndex;
    bool automatic;
    float sending;
    KeyCode shout=KeyCode.L;
    void OnApplicationFocus(bool focus){if(!focus)StopMic();}
    void StopMic(){
        if(mic){Microphone.End(device);Destroy(mic);mic=null;}
        automatic=false;sending=peak=0;
    }
    void StartMic(){
        if(Microphone.devices.Length==0){Notice("No microphone found");return;}
        device=Microphone.devices[deviceIndex%Microphone.devices.Length];
        mic=Microphone.Start(device,true,1,16000);micIndex=0;
    }
    void VoiceTick(){
        if(!mic)return;
        int end=Microphone.GetPosition(device);if(end<0)return;
        int available=(end-micIndex+mic.samples)%mic.samples;
        if(available>4800){micIndex=end;return;}
        for(;available>=480;available-=480){
            int offset=micIndex;micIndex=(micIndex+480)%mic.samples;
            var a=new float[480];mic.GetData(a,offset);peak=0;
            foreach(var v in a)peak=Mathf.Max(peak,Mathf.Abs(v));
            bool whisper=Input.GetKey(KeyCode.LeftAlt),loud=Input.GetKey(shout);
            if(paused||phone.open||ring!=0||dialing!=0||!Application.isFocused)continue;
            if(!Input.GetKey(KeyCode.K)&&!whisper&&!loud&&(!automatic||peak<.045f))continue;
            sending=Time.unscaledTime+.2f;Send("voice",whisper?1:loud?3:0,VoiceFrame.Encode(a),call);
        }
    }
}
