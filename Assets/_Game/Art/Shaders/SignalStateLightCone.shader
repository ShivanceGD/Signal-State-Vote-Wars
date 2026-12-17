// Volumetric searchlight cone (Art Bible §6, §9, §13): additive, soft edges, fades along its length.
// Use on a cone mesh whose UV.y runs 0 at the lamp to 1 at the far end.
Shader "SignalState/LightCone"
{
    Properties
    {
        [HDR] _Color ("Colour (Searchlight White)", Color) = (1.4, 1.4, 1.3, 1)
        _Intensity ("Intensity", Range(0, 2)) = 0.35
        _EdgeSoftness ("Edge Softness", Range(0.1, 4)) = 1.5
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Cone"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _EdgeSoftness;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 viewWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                float3 posWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(posWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.viewWS = GetWorldSpaceViewDir(posWS);
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float edge = pow(abs(dot(normalize(i.normalWS), normalize(i.viewWS))), _EdgeSoftness);
                float along = pow(saturate(1.0 - i.uv.y), 1.5);
                return half4(_Color.rgb * _Intensity * edge * along, 1);
            }
            ENDHLSL
        }
    }
}
