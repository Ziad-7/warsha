Shader "Warsha/Limestone" {
Properties {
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
        #pragma fragment frag
        #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
        #pragma multi_compile_fragment _ _SHADOWS_SOFT
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
        float _Lit;
        CBUFFER_END
        float _AhwaNight;
        float4 _AhwaCars;
        half pool(float3 p,float3 lamp,float fall){
            float3 delta=p-lamp;
            return saturate(1-dot(delta,delta)*fall);
        }
        struct Input {float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float4 col:COLOR;};
        struct Output {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;half3 tint:COLOR;};
        Output vert(Input i){
            Output o;
            o.p=TransformObjectToWorld(i.pos.xyz);
            o.pos=TransformWorldToHClip(o.p);
            o.n=TransformObjectToWorldNormal(i.normal);
            o.tint=i.col.rgb;
            o.uv=i.uv;
            return o;
        }
        half4 frag(Output i):SV_Target{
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
            light=lerp(light,night,_AhwaNight);
            half3 color=paint.rgb*i.tint*lerp(half3(1.12,1.12,1.12),light,_Lit);
            float haze=smoothstep(10,115,distance(i.p,_WorldSpaceCameraPos));
            return half4(lerp(color,lerp(half3(.74,.68,.54),half3(.02,.03,.06),_AhwaNight),.78*haze),1);
        }
        ENDHLSL
    }
    UsePass "Universal Render Pipeline/Lit/ShadowCaster"
}
}


