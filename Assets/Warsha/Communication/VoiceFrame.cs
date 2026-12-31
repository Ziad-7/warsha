using System;
using UnityEngine;

// Independently decodable 30 ms mono blocks. Logarithmic quantization keeps quiet speech usable.
public static class VoiceFrame {
    public const int Samples=480;
    public static string Encode(float[] samples){
        byte[] bytes=new byte[Samples];
        for(int i=0;i<Samples;i++){
            float value=Mathf.Clamp(samples[i],-1,1);
            int magnitude=Mathf.RoundToInt(127*Mathf.Log(1+255*Mathf.Abs(value))/Mathf.Log(256));
            bytes[i]=(byte)(magnitude|(value<0?128:0));
        }
        return Convert.ToBase64String(bytes);
    }
    public static float[] Decode(string text){
        if(text==null||text.Length!=640)return null;
        byte[] bytes;
        try{bytes=Convert.FromBase64String(text);}catch(FormatException){return null;}
        if(bytes.Length!=Samples)return null;
        float[] samples=new float[Samples];
        for(int i=0;i<Samples;i++){
            var b=bytes[i];
            samples[i]=(Mathf.Pow(256,(b&127)/127f)-1)/(b>=128?-255:255);
        }
        return samples;
    }
    public static float Range(int kind)=>kind==1?2.8f:kind==3?30:14;
    public static bool Blocked(Vector3 head,Vector3 source){
        Vector3 d=source-head;
        foreach(var hit in Physics.RaycastAll(head,d.normalized,d.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
            if(hit.collider is CharacterController||hit.collider.GetComponentInParent<Cafe>())continue;
            if(hit.distance>.08f&&hit.distance<d.magnitude-.08f)return true;
        }
        return false;
    }
}
