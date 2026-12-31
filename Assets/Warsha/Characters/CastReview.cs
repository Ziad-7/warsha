using UnityEngine;
using System.Collections;
public partial class Cafe {
    IEnumerator ReviewCast(){
        Application.runInBackground=true;
        yield return new WaitForSecondsRealtime(.8f);
        var camera=view;
        var row=new GameObject("Cast review").transform;
        row.position=Vector3.up*65;
        var roots=new Transform[7];
        for(int i=0;i<7;i++){
            var root=new GameObject(TeamCast.Names[i]).transform;
            roots[i]=root;root.SetParent(row,false);root.localPosition=Vector3.right*(i-3)*.68f;
            var body=Instantiate(hero,root,false);body.localRotation=Quaternion.identity;body.gameObject.SetActive(true);
            cast.Apply(body,i);
            var sitter=Instantiate(world.Find("Seated"),root,false);sitter.localPosition=Vector3.down*1.62f;
            sitter.localRotation=Quaternion.identity;sitter.gameObject.SetActive(true);cast.Apply(sitter,i,true);
            var arm=Instantiate(world.Find("RestArm"),root,false);arm.localPosition=sitter.localPosition;arm.localRotation=Quaternion.identity;arm.gameObject.SetActive(true);cast.Dress(arm,i);
        }
        camera.orthographic=true;camera.orthographicSize=1.82f;
        camera.farClipPlane=10;
        camera.transform.SetPositionAndRotation(row.position+new Vector3(0,.1f,-6),Quaternion.identity);
        RenderSettings.sun.transform.rotation=Quaternion.Euler(35,20,0);
        for(int i=0;i<3;i++){
            foreach(var root in roots)root.localRotation=Quaternion.Euler(0,i==0?0:i==1?60:180,0);
            yield return new WaitForSecondsRealtime(.45f);
            ScreenCapture.CaptureScreenshot("Cast"+i+".png");
            yield return new WaitForSecondsRealtime(.4f);
        }
        foreach(var root in roots)root.localRotation=Quaternion.identity;
        camera.orthographicSize=.27f;
        foreach(int i in new[]{3,5}){
            camera.transform.position=roots[i].position+new Vector3(0,1.61f,-2);
            yield return new WaitForSecondsRealtime(.25f);
            ScreenCapture.CaptureScreenshot(TeamCast.Names[i]+"Face.png");
            yield return new WaitForSecondsRealtime(.35f);
        }
        Application.Quit();
    }
}
