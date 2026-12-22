// Toon sea (Art Bible §5 "Water", §6): two flat tones, ink-line wave crests drifting with time,
// day/night colour from TimeOfDayLighting's globals, lit by the sun colour, fogged like everything else.
Shader "SignalState/Water"
{
    Properties
    {
        _CrestScale ("Crest Scale (1/m)", Float) = 0.045
        _CrestWidth ("Crest Line Width", Range(0.005, 0.2)) = 0.02
        _CrestSpeed ("Crest Drift (m/s)", Float) = 0.6
        _InkColor ("Crest Ink", Color) = (0.12, 0.12, 0.15, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _CrestScale; float _CrestWidth; float _CrestSpeed; float4 _InkColor;
            CBUFFER_END
            float4 _SS_SeaDay, _SS_SeaDeep, _SS_SeaNight; // set by TimeOfDayLighting
            float _SS_Night;
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float fogFactor : TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS; o.positionWS = p.positionWS;
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            half4 frag(Varyings i) : SV_Target
            {
                float2 w = i.positionWS.xz * _CrestScale;
                float t = _Time.y * _CrestSpeed * _CrestScale;
                // Two flat tones in broad patches.
                float patch = sin(w.x * 0.35 + w.y * 0.22 + t * 0.4) * sin(w.y * 0.31 - w.x * 0.17);
                float3 day = lerp(_SS_SeaDay.rgb, _SS_SeaDeep.rgb, smoothstep(0.2, 0.3, patch));
                float3 sea = lerp(day, _SS_SeaNight.rgb, _SS_Night);
                // Short ink dashes: crest lines on a staggered grid that drift with the wind.
                float2 g = float2(w.x + t, w.y * 2.2);
                float2 cell = floor(g);
                float2 f = frac(g);
                float on = step(0.55, Hash(cell));
                float aa = max(fwidth(f.y), 0.001);
                float dash = 1.0 - smoothstep(_CrestWidth, _CrestWidth + aa * 1.5, abs(f.y - 0.5 - 0.15 * sin(f.x * 3.14159)));
                dash *= smoothstep(0.1, 0.25, f.x) * smoothstep(0.9, 0.75, f.x) * on;
                dash *= saturate(1.0 - aa * 6.0); // fade dashes out where they get smaller than a pixel (no moire at distance)
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                // Cast shadows darken and cool the sea; the sun colour tints it (amber at dusk, blue under the moon).
                float3 lit = sea * lerp(float3(0.62, 0.68, 0.8), float3(1, 1, 1), sun.shadowAttenuation) * saturate(sun.color * 0.7 + 0.4);
                float3 color = lerp(lit, lit * 0.55 + _InkColor.rgb * 0.2, dash * 0.35);
                color = MixFog(color, i.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _CrestScale; float _CrestWidth; float _CrestSpeed; float4 _InkColor;
            CBUFFER_END
            float4 vert(float4 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        // The ink-line pass (SignalState/InkEdges) needs depth and normals for every opaque surface, the sea included.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _CrestScale; float _CrestWidth; float _CrestSpeed; float4 _InkColor;
            CBUFFER_END
            float4 vert(float4 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS.xyz); }
            half4 frag() : SV_Target { return half4(0, 1, 0, 0); }
            ENDHLSL
        }
    }
}
