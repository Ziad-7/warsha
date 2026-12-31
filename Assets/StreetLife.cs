using UnityEngine;
public class StreetLife:MonoBehaviour {
    Transform[] cars=new Transform[2], neighbors=new Transform[13];
    Vector3[] origins=new Vector3[13];
    float[] speed=new float[2];
    Transform player;
    public void Init(Transform world,Transform person){
        player=person;
        for(int i=0;i<2;i++){
            cars[i]=world.Find("Car_0"+(i+1));
            cars[i].position+=Vector3.forward*(i==0?-1:1);
        }
        for(int i=0;i<13;i++){
            neighbors[i]=world.Find("Neighbour_"+(i+1).ToString("00"));
            if(neighbors[i])origins[i]=neighbors[i].position;
        }
    }
    void Update(){
        float t=Time.time;
        for(int i=0;i<2;i++){
            int dir=i==0?1:-1;
            var p=cars[i].position;
            var d=player.position-p;
            bool yield=Mathf.Abs(d.z)<1.65f && d.x*dir> -1 && d.x*dir<5;
            speed[i]=Mathf.MoveTowards(speed[i],yield?0:i==0?3.5f:4.3f,Time.deltaTime*(yield?7:1.9f));
            p.x+=speed[i]*dir*Time.deltaTime;
            if(p.x*dir>41)p.x=-41*dir;
            cars[i].position=p;
        }
        for(int i=0;i<neighbors.Length;i++){
            var person=neighbors[i];if(!person)continue;
            if(i<2){
                float u=Mathf.Repeat(t*(i==0?1.02f:1.21f)+i*23,62);
                var p=origins[i];p.x=-15+Mathf.PingPong(u,31);
                p.y+=.018f*Mathf.Abs(Mathf.Sin(t*5));person.position=p;
                person.rotation=Quaternion.Slerp(person.rotation,Quaternion.Euler(0,(u>31?180:0)+i*180,0),Time.deltaTime*6);
            }else person.rotation=Quaternion.Euler(0,Mathf.Sin(.65f*t+i)*3,Mathf.Sin(.94f*t+i)*.8f);
        }
    }
}
