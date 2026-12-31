using UnityEngine;
public sealed class Walker {
    readonly Transform body;
    readonly CharacterController motor;
    readonly Transform[] arms=new Transform[2],legs=new Transform[2],knees=new Transform[2],elbows=new Transform[2];
    Vector3 speed;
    float cycle,pace,fall,foot,landing;
    public float height=1.54f;
    public Walker(Transform t,CharacterController cc){
        body=t;motor=cc;
        for(int i=0;i<2;i++){
            string suffix=i==0?"_l":"_r";
            Transform Find(string n)=>t.Find("Ziad_"+n+suffix);
            Transform Joint(Transform upper,Transform lower,float offset){
                var j=new GameObject("Bend").transform;j.SetParent(upper,false);
                j.localPosition=Vector3.down*offset;lower.SetParent(j,true);return j;
            }
            legs[i]=Find("thigh");arms[i]=Find("upperarm");
            knees[i]=Joint(legs[i],Find("calf"),.40f);
            elbows[i]=Joint(arms[i],Find("lowerarm"),.30f);
        }
    }
    public void Stop(){speed=Vector3.zero;pace=0;Animate();}
    public void Drive(Vector3 dir,bool run,bool slow,bool jump,float dt,AudioSource output,AudioClip step){
        float max=slow?1.15f:run?4.45f:2.12f;
        speed=Vector3.MoveTowards(speed,dir*max,dt*(dir.sqrMagnitude>0?13:18));
        if(motor.isGrounded) fall=jump?4.3f:-2;
        fall=Mathf.Max(-16,fall-13*dt);
        Vector3 start=motor.transform.position;
        var flags=motor.Move((speed+Vector3.up*fall)*dt);
        if((flags&CollisionFlags.Above)!=0)fall=Mathf.Min(0,fall);
        Vector3 travel=motor.transform.position-start;travel.y=0;
        if(speed.sqrMagnitude>.03f)body.rotation=Quaternion.RotateTowards(body.rotation,Quaternion.LookRotation(-speed),dt*530);
        float d=travel.magnitude;
        pace=Mathf.MoveTowards(pace,motor.isGrounded?Mathf.Clamp01(d/Mathf.Max(.001f,dt)/1.9f):0,dt*6);
        float stepSize=Mathf.Lerp(.60f,1.05f,speed.magnitude/4.45f);
        if(motor.isGrounded){
            foot+=d/stepSize;cycle+=d*Mathf.PI/stepSize;
            if(foot>=1){
                foot-=1;
                var pos=motor.transform.position;
                output.pitch=Random.Range(.93f,1.07f)*(pos.x< -12?.77f:pos.z<0?.94f:1.08f);
                output.PlayOneShot(step,pos.x< -12?.16f:run?.53f:.31f);
            }
        }
        Animate();
    }
    void Animate(){
        float swing=Mathf.Sin(cycle)*pace;
        body.localPosition=Vector3.up*(.009f+.019f*pace*Mathf.Abs(Mathf.Cos(cycle))+.002f*Mathf.Sin(Time.time*2));
        for(int i=0;i<2;i++){
            float phase=cycle+i*Mathf.PI;
            float bend=Mathf.Max(0,Mathf.Cos(phase))*pace;
            float k=i==0?1:-1;
            legs[i].localRotation=Quaternion.Euler(swing*k*27+10*bend,0,0);
            knees[i].localRotation=Quaternion.Euler(-37*bend,0,0);
            arms[i].localRotation=Quaternion.Euler(-swing*k*17+Mathf.Sin(Time.time*1.7f)*1.4f,0,k*2);
            elbows[i].localRotation=Quaternion.Euler(6+pace*10,0,0);
        }
    }
}
