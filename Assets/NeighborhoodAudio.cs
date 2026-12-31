using UnityEngine;
using System.Collections.Generic;

public sealed class NeighborhoodAudio : MonoBehaviour {
    public enum Bus { Environment,Characters,Vehicles,Television,Computers,Effects,Phone }
    class Voice {
        public AudioSource source; public AudioLowPassFilter filter;
        public float inner,outer,gain;public Bus bus;public bool blocked;
    }
    readonly List<Voice> voices=new List<Voice>();
    public static float Level(Bus bus)=>PlayerPrefs.GetFloat("volume."+bus,1);
    float nextProbe;
    public Vector3 listener;
    public void Place(AudioClip clip,Vector3 pos,float inner,float outer,float gain,Bus bus,Transform parent=null,float spread=.65f){
        if(!clip)return;
        var go=new GameObject(clip.name+" emitter");
        if(parent)go.transform.SetParent(parent,false);
        go.transform.localPosition=pos;
        var s=go.AddComponent<AudioSource>();
        s.clip=clip;s.spatialBlend=spread;s.loop=true;s.playOnAwake=false;
        s.rolloffMode=AudioRolloffMode.Custom;
        s.SetCustomCurve(AudioSourceCurveType.CustomRolloff,AnimationCurve.Constant(0,1,1));
        s.dopplerLevel=bus==Bus.Vehicles?.2f:0;
        s.volume=0;s.time=Random.value*clip.length*.91f;s.Play();
        voices.Add(new Voice{source=s,filter=go.AddComponent<AudioLowPassFilter>(),inner=inner,outer=outer,gain=gain,bus=bus});
    }
    public void Setup(Transform world,AudioSource old){
        old.Stop();old.playOnAwake=false;
        Place(old.clip,new Vector3(-.5f,1.4f,2),3,12,.72f,Bus.Characters,null,.32f);
        Place(old.clip,new Vector3(-8.5f,1.5f,0),1,6,.27f,Bus.Characters);
        var street=Resources.Load<AudioClip>("Street");
        for(int i=-1;i<=1;i++)Place(street,new Vector3(i*18,1,-10.4f),4,18,.44f,Bus.Environment,null,.3f);
        Place(Resources.Load<AudioClip>("Garden"),new Vector3(-14,3,4),4,14,.5f,Bus.Environment);
        var pc=Resources.Load<AudioClip>("Cyber");
        for(int i=0;i<10;i++)Place(pc,new Vector3(i<5?9:13,1,1.9f+i%5*1.4f),.7f,4.8f,.25f,Bus.Computers);
        Place(Resources.Load<AudioClip>("Stadium"),new Vector3(1,2.6f,8.3f),1,9,.35f,Bus.Television,null,.9f);
        for(int i=1;i<=2;i++)Place(Resources.Load<AudioClip>("Motor"),Vector3.up*.58f,1,14,.34f,Bus.Vehicles,world.Find("Car_0"+i),1);
        AudioListener.volume=PlayerPrefs.GetFloat("master",.85f);
    }
    public static float Weight(float d,float near,float far)=>Mathf.SmoothStep(1,0,Mathf.InverseLerp(near,far,d));
    void LateUpdate(){
        bool probe=Time.unscaledTime>=nextProbe;
        if(probe)nextProbe=Time.unscaledTime+.18f;
        foreach(var v in voices){
            var src=v.source;
            float d=Vector3.Distance(src.transform.position,listener);
            if(probe){
                v.blocked=d<v.outer && Physics.Linecast(listener,src.transform.position,out var hit,~0,QueryTriggerInteraction.Ignore)
                    && hit.distance<d-.45f && hit.collider.transform.parent!=null;
            }
            float k=1-Mathf.Exp(-Time.unscaledDeltaTime*6);
            float volume=v.gain*Level(v.bus)*Weight(d,v.inner,v.outer)*(v.blocked?.42f:1);
            src.volume=Mathf.Lerp(src.volume,volume,k);
            v.filter.cutoffFrequency=Mathf.Lerp(v.filter.cutoffFrequency,v.blocked?1250:17000,k);
        }
    }
}
