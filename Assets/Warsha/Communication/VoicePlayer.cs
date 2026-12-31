using System;
using UnityEngine;
public class VoicePlayer:MonoBehaviour {
    public bool muted;
    public float speaking;
    AudioSource output;
    AudioLowPassFilter filter;
    readonly float[] buffer=new float[16000];
    int start,used;
    public float gain=1;
    int mode;
    void Awake(){
        output=gameObject.AddComponent<AudioSource>();
        output.playOnAwake=false;output.loop=true;output.dopplerLevel=0;
        output.rolloffMode=AudioRolloffMode.Linear;output.minDistance=1.9f;
        filter=gameObject.AddComponent<AudioLowPassFilter>();
        output.clip=AudioClip.Create("Voice",16000,1,16000,true,Read);output.Play();
    }
    void Read(float[] samples){
        lock(buffer){
            for(int i=0;i<samples.Length;i++){
                if(used<=0){samples[i]=0;continue;}
                samples[i]=buffer[start];start=(start+1)%buffer.Length;used--;
            }
        }
    }
    public void Play(string text,int kind){
        if(muted||text.Length!=1280)return;
        byte[] pcm;
        try{pcm=Convert.FromBase64String(text);}catch(FormatException){return;}
        if(pcm.Length!=960)return;
        mode=kind;speaking=Time.unscaledTime+.24f;
        lock(buffer){
            if(used>4800){start=0;used=0;}
            for(int i=0;i<960;i+=2)buffer[(start+used++)%buffer.Length]=BitConverter.ToInt16(pcm,i)/32768f;
        }
    }
    void Update(){
        output.volume=muted?0:gain;output.spatialBlend=mode==2?0:1;
        output.maxDistance=mode==1?3:14;
        var camera=Camera.main;
        bool wall=camera&&Physics.Linecast(camera.transform.position,transform.position+Vector3.up*1.45f);
        filter.cutoffFrequency=mode==2?3600:wall?1300:13000;
    }
    void OnDestroy(){if(output&&output.clip)Destroy(output.clip);}
}
public partial class Cafe {
    float voiceLevel=1;
    AudioClip mic;
    string device;
    int deviceIndex,micIndex;
    bool automatic;
    float sending;
    void StopMic(){
        if(mic){Microphone.End(device);Destroy(mic);mic=null;}
        automatic=false;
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
            bool whisper=Input.GetKey(KeyCode.LeftAlt);
            if(paused||phone.open||!Application.isFocused||(!automatic&&!Input.GetKey(KeyCode.K)&&!whisper))continue;
            var a=new float[480];mic.GetData(a,offset);var bytes=new byte[960];float peak=0;
            for(int i=0;i<480;i++){
                peak=Mathf.Max(peak,Mathf.Abs(a[i]));short v=(short)(Mathf.Clamp(a[i],-1,1)*32767);
                bytes[i*2]=(byte)v;bytes[i*2+1]=(byte)(v>>8);
            }
            if(automatic&&peak<.045f)continue;
            sending=Time.unscaledTime+.2f;Send("voice",whisper?1:0,Convert.ToBase64String(bytes),call);
        }
    }
}
