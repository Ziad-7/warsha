using UnityEngine;
using System.IO;
public sealed class MixProbe:MonoBehaviour {
    readonly float[] audioBuffer=new float[48000*45];
    volatile int end;
    public volatile bool recording;
    void OnAudioFilterRead(float[] data,int channels){
        if(!recording)return;
        int offset=end;
        for(int i=0;i<data.Length&&offset<audioBuffer.Length;i+=channels)audioBuffer[offset++]=data[i];
        end=offset;
    }
    public int Finish(){
        recording=false;
        int n=end;
        using(var f=new BinaryWriter(File.Create(Path.Combine(Application.dataPath,"Tour.wav")))){
            int rate=AudioSettings.outputSampleRate;
            f.Write("RIFF".ToCharArray());f.Write(36+2*n);f.Write("WAVEfmt ".ToCharArray());f.Write(16);
            f.Write((short)1);f.Write((short)1);f.Write(rate);f.Write(rate*2);f.Write((short)2);f.Write((short)16);
            f.Write("data".ToCharArray());f.Write(2*n);
            for(int i=0;i<n;i++)f.Write((short)(Mathf.Clamp(audioBuffer[i],-1,1)*32767));
        }
        return n;
    }
}
