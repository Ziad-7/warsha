using UnityEngine;
using System.Collections.Generic;
public partial class Cafe {
    readonly Queue<Vector3> waypoints=new Queue<Vector3>();
    float hold;
    void Route(bool deliver){
        waypoints.Clear();
        var p=server.position;
        void Point(float x,float z)=>waypoints.Enqueue(new Vector3(x,0,z));
        if(p.x< -5){Point(-5.08f,p.z);Point(-5.08f,-3.55f);Point(1.5f,-3.55f);}
        else Point(1.5f,p.z);
        if(!deliver){waypoints.Enqueue(counter);return;}
        float tx=seat.cupX,tz=-seat.cupZ;
        if(tx< -5){
            Point(1.5f,-3.55f);Point(-5.08f,-3.55f);Point(-5.08f,.05f);
            Point(tx,.05f);
        } else {
            float lane=tz>3?3.25f:tz>0?.04f:-.74f;
            Point(1.5f,lane);Point(tx,lane);
        }
    }
    void MoveServer(){
        float swing=0;
        if(hold>0)hold-=Time.deltaTime;
        else if(waypoints.Count>0){
            var p=server.position;var target=waypoints.Peek();
            if((target-p).sqrMagnitude<.002f)waypoints.Dequeue();
            else{
                server.rotation=Quaternion.RotateTowards(server.rotation,Quaternion.LookRotation(p-target),420*Time.deltaTime);
                var forward=(target-p).normalized;
                var delta=transform.position-p;
                bool avoid=seat==null && delta.magnitude<.81f && Vector3.Dot(delta,forward)>0;
                if(avoid)forward=(forward+Vector3.Cross(forward,Vector3.up)*1.5f).normalized;
                server.position+=forward*Mathf.Min((p-target).magnitude,1.94f*Time.deltaTime);
                swing=24*Mathf.Sin(Time.time*8);
            }
        }else if(serve>0 && seat!=null){
            serve=0;hold=1;bill+=prices[item];
            server.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(server.position-seat.Cup,Vector3.up));
            var cup=world.Find(drink);cup.position=seat.Cup;cup.gameObject.SetActive(true);
            audioOut.PlayOneShot(glass,.9f);Route(false);
        }
        left.localRotation=Quaternion.Euler(swing,0,0);right.localRotation=Quaternion.Euler(-swing,0,0);
    }
}
