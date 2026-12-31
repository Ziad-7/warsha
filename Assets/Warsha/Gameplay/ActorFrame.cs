using UnityEngine;
using System.Collections.Generic;

// Public presentation surface. Consumers never receive network messages or private phone data.
public struct ActorFrame {
    public int actor,seat,actionId;
    public string anchor,held,action;
    public Vector3 position,localVelocity,lookTarget;
    public Quaternion rotation;
    public bool grounded,phone;
}
public partial class Cafe {
    readonly Dictionary<int,ActorFrame> frames=new Dictionary<int,ActorFrame>();
    public IReadOnlyDictionary<int,ActorFrame> Actors=>frames;
    public event System.Action<ActorFrame> Presented;
    void Present(Packet p){
        var pos=p.b<0?p.pos:seats[p.b].Place;
        var rot=Quaternion.Euler(0,p.b<0?p.yaw:-seats[p.b].r*Mathf.Rad2Deg,0);
        var frame=new ActorFrame{actor=p.id,position=pos,rotation=rot,localVelocity=p.b<0?Quaternion.Inverse(rot)*p.velocity:Vector3.zero,
            grounded=p.b>=0||p.grounded,seat=p.b,anchor=p.b>=0?"seat/"+p.b:p.label,
            lookTarget=pos+Vector3.up*(p.b<0?1.55f:1.13f)+p.look*2,
            held=p.c>0&&!p.placed?Beverage(p.d):"",phone=p.text=="9",actionId=p.seq,action=p.action};
        frames[p.id]=frame;
        Presented?.Invoke(frame);
    }
}
