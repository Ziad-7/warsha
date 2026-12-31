using UnityEngine;

namespace Warsha.EnvironmentArt
{
    // Angles are applied to independent decorative figures only.
    public sealed class MarketPose : MonoBehaviour
    {
        public enum Role { Shopper, Seller, Rider, Reader }
        public Role role;
        public Transform head, torso;
        public Transform[] hips, knees, shoulders, elbows, shoes;
        Vector3 previous;
        float phase, stride;

        void OnEnable() => previous=transform.position;

        void LateUpdate()
        {
            float dt=Time.deltaTime;
            if(dt<=0)return;
            var travel=transform.position-previous;
            previous=transform.position;
            travel.y=0;
            float d=travel.magnitude;
            stride=Mathf.MoveTowards(stride,Mathf.Clamp01(d/(dt*.8f)),dt*6);
            phase=Mathf.Repeat(phase+d*5.7f,Mathf.PI*2);
            float t=Time.time;
            float reach=Mathf.SmoothStep(0,1,.5f+.5f*Mathf.Sin(t*1.85f));
            bool ride=role==Role.Rider, read=role==Role.Reader, sell=role==Role.Seller;
            head.localRotation=Quaternion.Euler(read?18:sell?reach*16:ride?-9:0,Mathf.Sin(t*1.2f)*9,0);
            torso.localRotation=Quaternion.Euler(ride?12:sell?reach*10:read?6:2,Mathf.Sin(phase)*stride*6,0);
            for(int i=0;i<2;i++){
                float s=i==0?-1:1;
                float swing=s*Mathf.Sin(phase)*stride;
                float lift=Mathf.Max(0,s*Mathf.Cos(phase))*stride;
                float thigh=ride?-68:read?-85:-23*swing-12*lift;
                float knee=ride?89:read?86:4+32*lift;
                hips[i].localRotation=Quaternion.Euler(thigh,0,0);
                knees[i].localRotation=Quaternion.Euler(knee,0,0);
                shoes[i].localRotation=Quaternion.Euler(-thigh-knee+lift*14,0,0);
                float arm=ride?-44:read?-30:sell?-(i==0?1-reach:reach)*50:21*swing;
                shoulders[i].localRotation=Quaternion.Euler(arm,0,s*(ride?14:6));
                elbows[i].localRotation=Quaternion.Euler(ride?-20:read?-63:sell?-28:-12-8*stride,0,0);
            }
        }
    }
}
