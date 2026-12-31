#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections;
using System.IO;
using UnityEngine.Profiling;

namespace Warsha.EnvironmentArt
{
    // Play Mode only. The reference camera resumes its normal output on completion.
    [DefaultExecutionOrder(20000)]
    public sealed class LaneProfile : MonoBehaviour
    {
        readonly Vector3[] positions = {
            new(.32f,1.6f,-7),new(-13,1.6f,5),new(11,1.5f,.55f),
            new(8,1.7f,15.7f),new(17,13.85f,1.1f)
        };
        readonly Vector3[] targets = {
            new(1,1.6f,3),new(-14,1.4f,10),new(11,1.6f,7),
            new(10,1.5f,11),new(11,4,-11)
        };
        int view;
        Camera cameraToTest;
        RenderTexture target;
        int originalCap;
        const int Samples=150;

        [MenuItem("Warsha/Profile environment in Play Mode")]
        public static void Run()
        {
            if(!Application.isPlaying || !Camera.main || Camera.main.targetTexture ||
                Object.FindAnyObjectByType<LaneProfile>())return;
            new GameObject("Temporary environment profile").AddComponent<LaneProfile>();
        }

        void LateUpdate()
        {
            if (view >= positions.Length || !cameraToTest) return;
            cameraToTest.transform.position=positions[view];
            cameraToTest.transform.LookAt(targets[view]);
        }

        IEnumerator Start()
        {
            cameraToTest=Camera.main;
            originalCap=Application.targetFrameRate;
            Application.targetFrameRate=-1;
            target=RenderTexture.GetTemporary(1920,1080,24);
            cameraToTest.targetTexture=target;
            Directory.CreateDirectory("Logs");
            const string path="Logs/LaneProfile.csv";
            File.WriteAllText(path,SystemInfo.processorType+","+SystemInfo.graphicsDeviceName+","+SystemInfo.systemMemorySize+" MB RAM\nview,fps,p95_ms,setPassCalls,draws,triangles,texture_MB,process_cpu_percent,GC0,managed_delta_KB,gpu_ms\n");
            using var process=System.Diagnostics.Process.GetCurrentProcess();
            var times=new double[Samples];
            var timing=new FrameTiming[1];
            for(view=0;view<positions.Length;view++){
                for(int i=0;i<60;i++)yield return null;
                int gc=System.GC.CollectionCount(0);
                long before=Profiler.GetMonoUsedSizeLong();
                double cpu=process.TotalProcessorTime.TotalSeconds;
                double start=Time.realtimeSinceStartupAsDouble,last=start;
                long draws=0,setPassCalls=0,triangles=0;
                for(int i=0;i<Samples;i++){
                    FrameTimingManager.CaptureFrameTimings();
                    yield return null;
                    double now=Time.realtimeSinceStartupAsDouble;
                    times[i]=(now-last)*1000;
                    last=now;
                    draws+=UnityStats.drawCalls;
                    setPassCalls+=UnityStats.setPassCalls;
                    triangles+=UnityStats.triangles;
                }
                double elapsed=last-start;
                long delta=(Profiler.GetMonoUsedSizeLong()-before)/1024;
                int collected=System.GC.CollectionCount(0)-gc;
                cpu=(process.TotalProcessorTime.TotalSeconds-cpu)*100/elapsed/SystemInfo.processorCount;
                System.Array.Sort(times);
                double gpu=FrameTimingManager.GetLatestTimings(1,timing)>0?timing[0].gpuFrameTime:0;
                File.AppendAllText(path,System.FormattableString.Invariant($"{view},{Samples/elapsed:F1},{times[142]:F2},{setPassCalls/Samples},{draws/Samples},{triangles/Samples},{Texture.currentTextureMemory/1048576},{cpu:F1},{collected},{delta},{gpu:F2}\n"));
                var old=RenderTexture.active;
                RenderTexture.active=target;
                var texture=new Texture2D(1920,1080,TextureFormat.RGB24,false);
                texture.ReadPixels(new Rect(0,0,1920,1080),0,0);
                texture.Apply();
                File.WriteAllBytes("Logs/Lane"+view+".png",texture.EncodeToPNG());
                RenderTexture.active=old;
                Destroy(texture);
            }
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if(!target)return;
            if(cameraToTest)cameraToTest.targetTexture=null;
            RenderTexture.ReleaseTemporary(target);
            Application.targetFrameRate=originalCap;
        }
    }
}


#endif
