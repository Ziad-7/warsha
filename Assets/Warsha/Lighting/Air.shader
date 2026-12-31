Shader "Warsha/LocalAir"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _AhwaNight;
            struct In { float4 vertex:POSITION; float2 corner:TEXCOORD0; float2 seed:TEXCOORD1; };
            struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half alpha:TEXCOORD1; };
            Out vert(In v){
                Out o;
                float mote=v.seed.y;
                float a=frac(_Time.y*lerp(.42,.125,mote)+v.seed.x);
                float3 p=TransformObjectToWorld(v.vertex.xyz);
                float radius=lerp(.019+.106*a,.005,mote);
                p.y+=a*lerp(.86,1.86,mote);
                p.x+=a*.17*sin(7*a+v.seed.x*2);
                p.z+=a*.088*cos(15*a+v.seed.x*4);
                float3 eye=TransformWorldToView(p);
                eye.xy+=radius*v.corner;
                o.uv=v.corner;
                o.pos=mul(UNITY_MATRIX_P,float4(eye,1));
                o.alpha=sin(a*PI)*lerp(.093,.39,mote)*saturate(-eye.z*1.8-.45)*saturate(1.4+eye.z*.095);
                return o;
            }
            half4 frag(Out i):SV_Target{
                half a=saturate(1-dot(i.uv,i.uv));
                return half4(lerp(half3(.94,.87,.73),half3(.59,.56,.48),_AhwaNight),a*a*i.alpha);
            }
            ENDHLSL
        }
    }
}
