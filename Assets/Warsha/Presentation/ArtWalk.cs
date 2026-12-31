using UnityEngine;
using System.Collections.Generic;

public partial class Cafe {
    // Test-only walk. Plan at floor level, then use the live CharacterController for every step.
    bool ArtWalk(){
        var start=transform.position;
        var free=new Dictionary<Vector2Int,bool>();
        const float step=.2f;
        Vector2Int Grid(Vector3 p)=>new(Mathf.RoundToInt(p.x/step),Mathf.RoundToInt(p.z/step));
        Vector3 Point(Vector2Int k)=>new(k.x*step,0,k.y*step);
        bool Clear(Vector2Int k){
            if(free.TryGetValue(k,out bool ok))return ok;
            var p=Point(k);
            return free[k]=Mathf.Abs(p.x)<30.86f&&p.z<=15.96f&&p.z>=-6.2f&&
                !Physics.CheckCapsule(p+Vector3.up*.46f,p+Vector3.up*1.61f,.266f,~0,QueryTriggerInteraction.Ignore);
        }
        bool Move(float x,float z,float tolerance=.075f){
            Vector3 end=new(x,0,z);
            for(int i=0;i<450;i++){
                var delta=end-transform.position;delta.y=0;
                if(delta.magnitude<=tolerance)return true;
                var before=transform.position;
                controller.Move(Vector3.ClampMagnitude(delta,.056f)+Vector3.down*.055f);
                if((transform.position-before).sqrMagnitude<.0000004f)break;
            }
            Debug.LogError("ART blocked "+transform.position+" toward "+end);return false;
        }
        bool Go(string name,float x,float z){
            var goal=Grid(new(x,0,z));var origin=Grid(transform.position);
            controller.enabled=false;Physics.SyncTransforms();
            var frontier=new Queue<Vector2Int>();var parent=new Dictionary<Vector2Int,Vector2Int>();
            frontier.Enqueue(origin);parent.Add(origin,origin);
            var dirs=new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
            while(frontier.Count>0&&!parent.ContainsKey(goal)){
                var pos=frontier.Dequeue();
                foreach(var dir in dirs){
                    var n=pos+dir;
                    if(!parent.ContainsKey(n)&&Clear(n)){parent.Add(n,pos);frontier.Enqueue(n);}
                }
            }
            controller.enabled=true;
            if(!parent.ContainsKey(goal)){Debug.LogError("ART no route "+name+" cells "+parent.Count);return false;}
            var path=new Stack<Vector3>();
            for(var k=goal;k!=origin;k=parent[k])path.Push(Point(k));
            foreach(var p in path)if(!Move(p.x,p.z))return false;
            Debug.Log("ART walked "+name+" "+transform.position);
            return true;
        }
        bool west=Go("garden",-15,7)&&Go("west flat",-27,11.6f)&&Go("workshop",-29.8f,11.6f);
        controller.enabled=false;transform.position=start;controller.enabled=true;
        bool market=Go("counter",5.4f,6.4f)&&Go("bakery",5.4f,10.4f)&&Go("market",5.4f,14)&&Go("stairs",17.2f,14.4f);
        bool up=market&&Move(17.25f,11.95f)&&Move(29.14f,11.95f)&&Move(29.14f,10.22f)&&Move(16.74f,10.22f)&&Move(16.74f,6)&&transform.position.y>12;
        Debug.Log("ART roof "+up+" "+transform.position);
        bool down=up&&Move(16.74f,10.22f)&&Move(29.14f,10.22f)&&Move(29.14f,11.95f)&&Move(17.25f,11.95f)&&Move(17.25f,14.4f)&&transform.position.y<.2f;
        Debug.Log("ART return "+down+" "+transform.position);
        return west&&down;
    }
}
