Shader "Warsha/LaneLight" {
Properties {
    _LaneProbes("Baked sky and bounce",3D)="white" {}
    _Motion("Motion", Float)=0
    _BaseMap("Paint", 2D)="white" {}
    _Lit("Sunlight",Float)=1
    _Cull("Cull",Float)=0
    _Cutoff("Cutout",Float)=0.45
}
SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
    Pass {
        Tags { "LightMode"="UniversalForward" }
        Cull Off
        HLSLPROGRAM
        #pragma vertex vert
        #pragma multi_compile_instancing
        #pragma fragment frag
        #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
        #pragma multi_compile_fragment _ _SHADOWS_SOFT
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE3D(_LaneProbes); SAMPLER(sampler_LaneProbes);
        CBUFFER_START(UnityPerMaterial)
        float _Lit, _Motion;
        CBUFFER_END
        float _AhwaNight;
        float4 _AhwaCars;
        half pool(float3 p,float3 lamp,float fall){
            float3 delta=p-lamp;
            return saturate(1-dot(delta,delta)*fall);
        }
        struct Input {float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct Output {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;half3 tint:COLOR;};
        Output vert(Input i){
            UNITY_SETUP_INSTANCE_ID(i);
            Output o;
            o.p=TransformObjectToWorld(i.pos.xyz);
            float t=_Time.y;
            if(_Motion==1) o.p.x+=.062*sin(o.p.y*2+t*1.7+o.p.z)*saturate((o.p.y-1.9)*.6);
            if(_Motion==2) o.p.z+=.095*sin(t*1.37+o.p.z)*saturate(6.6-o.p.y)*step(5.3,o.p.y)*sin(i.pos.x*.19635);
            if(_Motion==3) o.p.y+=.13*sin(t*13)*saturate((abs(i.pos.x)-.09)*4);
            if(_Motion==4 && i.pos.y<.175) o.p.z+=.045*sin(t*8)*sign(i.pos.z*i.pos.x)*saturate((.18-i.pos.y)*7);
            o.pos=TransformWorldToHClip(o.p);
            o.n=TransformObjectToWorldNormal(i.normal);
            o.tint=i.col.rgb;
            o.uv=i.uv;
            return o;
        }
        half4 frag(Output i):SV_Target{
            if(_Motion==1 && i.p.x>15 && i.p.z>8.95 && i.p.z<11 && i.p.y<9) discard;
            half4 paint=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
            clip(paint.a-.44);
            Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
            half3 n=normalize(i.n);
            half3 sky=lerp(half3(.27,.20,.15),half3(.53,.58,.62),n.y*.5+.5);
            half3 light=sky+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation;
            float3 p=i.p;
            float3 lantern=float3(round(p.x/5)*5,2.85,round(p.z/4)*4);
            half indoor=step(-11,p.x)*step(p.x,6)*step(-2.9,p.z)*step(p.z,9)*step(p.y,3.7);
            half street=pool(p,float3(round(p.x/12)*12,3.2,-6),.028);
            half pc=pool(p,float3(11,2,4),.028);
            half lamps=pool(p,lantern,.061)*indoor+.65*street;
            half head=pool(p,float3(_AhwaCars.x,.65,_AhwaCars.y),.15)+pool(p,float3(_AhwaCars.z,.65,_AhwaCars.w),.15);
            half3 night=half3(.105,.14,.23)+half3(1,.6,.24)*(lamps+head)+half3(.17,.43,.66)*pc;
            // Local pools follow the shared day factor. No extra shadow maps.
            float shopX = clamp(round(p.x/5),1,3)*5;
            float counter = pool(p,float3(shopX,2.42,12.1),.077);
            float service = pool(p,float3(-1,2.1,11),.06);
            float garden = pool(p,float3(-14.9,1,8.5),.082);
            float roof = pool(p,float3(17,14,4),.033);
            float stair = pool(p,float3(29,8,11),.04);
            float flicker = 1-.12*step(.985,sin(_Time.y*7))*step(.8,sin(_Time.y*43));
            night += half3(1,.66,.34)*(counter*flicker+service+garden*.78+roof*.55+stair*.45);
            float3 coord=(p+float3(32,0,18))/float3(64,16,36);
            half4 probes=SAMPLE_TEXTURE3D(_LaneProbes,sampler_LaneProbes,coord);
            half weight=saturate(min(min(coord.x,1-coord.x),min(coord.z,1-coord.z))*20);
            light*=lerp(1,.69+.31*probes.r,weight);
            night+=weight*(probes.g*half3(.4,.22,.09)+probes.b*half3(.055,.17,.30));
            light=lerp(light,night,_AhwaNight);
            half3 color=paint.rgb*i.tint*lerp(half3(1.12,1.12,1.12),light,_Lit);
            if(_Motion==5) color*=1+_AhwaNight*(.14+.1*sin(_Time.y*3+i.uv.x*5));
            if(_Motion==6) {
                float2 q=i.uv-.5;
                float2 ball=float2(.34*sin(_Time.y*1.13),.2*sin(_Time.y*2.87));
                half3 pitch=half3(.06,.31+.06*step(.5,frac(q.x*8)),.07);
                pitch+=.48*step(min(abs(q.x),abs(length(q*float2(1,.83))-.148)),.007);
                [unroll] for(uint j=0u;j<8u;j++){
                    float2 p0=float2(((j&3u)-1.5)*.19+.075*sin(_Time.y*1.6+j), ((j>>2u)-.5)*.39+.105*cos(_Time.y*2+j));
                    pitch=lerp(pitch,(j&1u)==0u?half3(.92,.17,.08):half3(.94,.93,.8),step(length(q-p0),.032));
                }
                color=lerp(pitch,1,step(length(q-ball),.023))*(.90+.09*sin(q.y*169+_Time.y*9));
            }
            if(_Motion==7)color*=1-.25*step(.965,sin(_Time.y*11))*step(.8,sin(_Time.y*51));
            float haze=smoothstep(10,115,distance(i.p,_WorldSpaceCameraPos));
            return half4(lerp(color,lerp(half3(.74,.68,.54),half3(.02,.03,.06),_AhwaNight),.78*haze),1);
        }
        ENDHLSL
    }
    UsePass "Universal Render Pipeline/Lit/ShadowCaster"
}
}
