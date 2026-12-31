using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public partial class Cafe {
    static bool ArtFlag(string s)=>System.Array.IndexOf(System.Environment.GetCommandLineArgs(),s)>=0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BeginProof(){
        if(!ArtFlag("-artProof"))return;
        var c=Object.FindAnyObjectByType<Cafe>();
        if(c)c.StartCoroutine(c.ArtProofRun());
    }
    IEnumerator ArtProofRun(){
        yield return new WaitForSecondsRealtime(2);
        Debug.Log("ART cameras "+Camera.allCamerasCount+" listeners "+Object.FindObjectsByType<AudioListener>().Length+" active "+SceneManager.GetActiveScene().name);
        foreach(var f in hero.GetComponentsInChildren<MeshFilter>(true)){
            var bb=f.sharedMesh.bounds;
            Debug.Log("RIG "+f.name+" "+f.transform.localPosition+" "+bb.min+" "+bb.max+" "+f.sharedMesh.vertexCount);
        }
        Pause(false);enabled=false;Capture(false);hero.gameObject.SetActive(false);
        view.fieldOfView=62;
        hour=15.5f;Sky();
        if(ArtFlag("-route")){bool ok=ArtWalk();Application.Quit(ok?0:3);yield break;}
        if(ArtFlag("-poses")){yield return ProofCast();yield break;}
        var cam=view.transform;
        void Shot(string id,Vector3 pos,Vector3 target){
            cam.position=pos;cam.LookAt(target);ArtFrame(id);
        }
        cam.position=new Vector3(.32f,1.6f,-7);cam.LookAt(new Vector3(1,1.6f,3));
        yield return new WaitForSecondsRealtime(1);
        var times=new List<float>();
        for(int i=0;i<180;i++){yield return null;times.Add(Time.unscaledDeltaTime*1000);}
        times.Sort();Debug.Log("ART 1280x720 cap "+Application.targetFrameRate+" median ms "+times[90]+" p95 "+times[170]);
        for(int night=0;night<2;night++){
            hour=night==0?15.5f:21;Sky();
            yield return new WaitForSecondsRealtime(.25f);
            string key=night==0?"Day":"Evening";
            Shot(key+"Entrance",new(.32f,1.6f,-7),new(1,1.6f,3));
            Shot(key+"Table",new(-1.42f,1.46f,3.93f),new(-1.04f,1.04f,2.4f));
            Shot(key+"StreetTea",new(3.62f,1.34f,2.88f),new(3.88f,1.04f,1.85f));
            Shot(key+"Workshop",new(-29.82f,1.51f,13.64f),new(-29.88f,1.21f,10));
            Shot(key+"Cyber",new(11,1.55f,.7f),new(11,1.32f,6));
            Shot(key+"Bakery",new(5.25f,1.58f,6.05f),new(5.38f,1.36f,10));
            Shot(key+"Market",new(8,1.7f,15.7f),new(10,1.5f,11));
            Shot(key+"West",new(-27.6f,1.58f,15.75f),new(-27.8f,1.35f,11));
            Shot(key+"Flat",new(-27,1.52f,12.6f),new(-25.4f,.84f,10.45f));
            Shot(key+"Roof",new(17,14.15f,1.1f),new(11,4,-11));
        }
        bool pass=ArtWalk();Debug.Log("ART complete "+pass);Application.Quit(pass?0:3);
    }
    IEnumerator ProofCast(){
        int count=ArtFlag("-prototype")?1:7;
        var rigs=new PortraitRig[count];
        var poses=new JulyPose[count];
        for(int i=0;i<count;i++){
            var body=Instantiate(hero);body.gameObject.SetActive(true);
            cast.Apply(body,i);
            rigs[i]=new PortraitRig(body);
            body.gameObject.SetActive(false);Destroy(body.gameObject);
            poses[i]=new JulyPose{actorId=i,seatId=-1,grounded=true,position=new Vector3((i-(count-1)*.5f)*.82f,65,0),rotation=Quaternion.identity};
        }
        var camera=view.transform;
        view.orthographic=true;view.orthographicSize=count==1?1.1f:1.7f;view.farClipPlane=12;
        camera.SetPositionAndRotation(new Vector3(0,65.91f,-6),Quaternion.identity);
        RenderSettings.sun.transform.rotation=Quaternion.Euler(35,20,0);
        foreach(string shot in new[]{"Front","Side","Back","Walk","Run","Wave","Point","Laugh","Greet","Domino","Phone","Interrupted","Seated","Sip","Stand"}){
            for(int j=0;j<30;j++){
                for(int i=0;i<count;i++){
                    refPose(i,j,shot);
                }
                if(j==14&&(shot=="Seated"||shot=="Stand"))ArtFrame(shot+"Half");
            }
            yield return null;ArtFrame(shot);
        }
        if(count>5){
            view.orthographicSize=.24f;
            foreach(int id in new[]{3,5}){
                camera.position=poses[id].position+new Vector3(0,1.6f,-3);
                ArtFrame(TeamCast.Names[id]);
            }
        }
        foreach(var rig in rigs)rig.Dispose();
        Debug.Log("ART verified poses "+count);Application.Quit();
        void refPose(int i,int j,string shot){
            ref var p=ref poses[i];
            p.seatId=shot=="Seated"||shot=="Sip"||shot=="Domino"?i:-1;
            p.rotation=Quaternion.Euler(0,shot=="Side"?90:shot=="Back"?180:shot=="Walk"||shot=="Run"?65:shot=="Sip"||shot=="Phone"?34:0,0);
            p.localVelocity=Vector3.back*(shot=="Walk"?2.12f:shot=="Run"?4.45f:0);
            p.phoneOpen=shot=="Phone";
            if(j==0){p.sequence++;p.action=shot=="Interrupted"?JulyAction.Point:System.Enum.TryParse<JulyAction>(shot,out var a)?a:JulyAction.None;}
            if(j==10&&shot=="Interrupted"){p.sequence++;p.action=JulyAction.Handoff;}
            rigs[i].Apply(p,1f/60);
        }
    }
    void ArtFrame(string id){
        var rt=RenderTexture.GetTemporary(1280,720,24);
        var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;var oldTarget=view.targetTexture;
        view.targetTexture=rt;view.Render();RenderTexture.active=rt;
        image.ReadPixels(new Rect(0,0,1280,720),0,0);
        File.WriteAllBytes(id+".png",image.EncodeToPNG());
        view.targetTexture=oldTarget;RenderTexture.active=previous;
        RenderTexture.ReleaseTemporary(rt);Destroy(image);
    }
}
