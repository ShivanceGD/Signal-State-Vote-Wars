// Banded sky (Art Bible §5 "Sky": three flat bands, no gradients, ink-outlined clouds). Drawn on a dome that follows
// the camera, always at the far plane, before anything else; colours are globals set by TimeOfDayLighting.
// Also draws a flat sun or moon disc with one halo step, flat two-tone clouds with an ink edge, and stars at night.
Shader "SignalState/Sky"
{
    Properties
    {
        _BandLow ("Horizon band top (view y)", Range(0, 1)) = 0.035
        _BandHigh ("Middle band top (view y)", Range(0, 1)) = 0.15
        _CloudScale ("Cloud Scale", Float) = 1.6
        _CloudCover ("Cloud Cover", Range(0, 1)) = 0.42
        _CloudSpeed ("Cloud Drift", Float) = 0.006
        _InkColor ("Cloud Ink", Color) = (0.12, 0.12, 0.14, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Background" "Queue" = "Background" "RenderPipeline" = "UniversalPipeline" "PreviewType" = "Skybox" }
        Pass
        {
            Name "Sky"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _BandLow; float _BandHigh; float _CloudScale; float _CloudCover; float _CloudSpeed; float4 _InkColor;
            CBUFFER_END
            float4 _SS_SkyTop, _SS_SkyMid, _SS_SkyHorizon, _SS_Cloud, _SS_SunDisc; // set by TimeOfDayLighting (linear)
            float _SS_Night;
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };
            Varyings vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS.xyz);
                #if UNITY_REVERSED_Z
                    o.positionCS.z = o.positionCS.w * 0.000001; // at the far plane, never clipped by it
                #else
                    o.positionCS.z = o.positionCS.w * 0.999999;
                #endif
                o.dir = positionOS.xyz;
                return o;
            }

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), f.x), f.y);
            }
            float Clouds(float2 p) { return Noise(p) * 0.6 + Noise(p * 2.3 + 7.1) * 0.28 + Noise(p * 5.1 + 3.7) * 0.12; }

            half4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float y = d.y;
                // Three flat bands; the edges are one pixel soft so they do not crawl.
                float aa = max(fwidth(y), 0.0005);
                float3 c = lerp(_SS_SkyHorizon.rgb, _SS_SkyMid.rgb, smoothstep(_BandLow - aa, _BandLow + aa, y));
                c = lerp(c, _SS_SkyTop.rgb, smoothstep(_BandHigh - aa, _BandHigh + aa, y));

                // Stars: single cells of a fine grid, only at night and above the horizon band.
                float2 sp = float2(atan2(d.x, d.z), asin(saturate(y))) * 90.0;
                float2 cell = floor(sp);
                float star = step(0.985, Hash(cell)) * step(length(frac(sp) - 0.5), 0.12 + 0.1 * Hash(cell + 3.0));
                c += star * smoothstep(0.7, 1.0, _SS_Night) * step(_BandLow, y) * float3(0.75, 0.8, 0.9); // only once the sky is dark

                // Sun (or moon) disc with one flat halo step.
                float sd = dot(d, _MainLightPosition.xyz);
                float aaS = max(fwidth(sd), 0.00002);
                c = lerp(c, lerp(c, _SS_SunDisc.rgb, 0.22), smoothstep(0.9925 - aaS, 0.9925 + aaS, sd));
                c = lerp(c, _SS_SunDisc.rgb, smoothstep(0.9988 - aaS, 0.9988 + aaS, sd));

                // Clouds: flat shapes on a plane above the camera, a lit body and a shaded base, with an ink edge.
                if (y > 0.015)
                {
                    float2 uv = d.xz / (y + 0.22) * _CloudScale + float2(_Time.y * _CloudSpeed, _Time.y * _CloudSpeed * 0.35);
                    float v = Clouds(uv);
                    float cut = 1.0 - _CloudCover + smoothstep(0.16, 0.02, y) * 0.25; // fewer clouds right at the horizon
                    float aaC = max(fwidth(v), 0.002);
                    float body = smoothstep(cut - aaC, cut + aaC, v);
                    float lit = smoothstep(cut + 0.07 - aaC, cut + 0.07 + aaC, Clouds(uv + float2(0.05, 0.09)));
                    float3 shade = lerp(_SS_Cloud.rgb, _SS_SkyMid.rgb, 0.45);
                    float3 cloud = lerp(shade, _SS_Cloud.rgb, lit);
                    float edge = body * (1.0 - smoothstep(cut + aaC * 1.5, cut + aaC * 3.5, v));
                    cloud = lerp(cloud, _InkColor.rgb, edge * 0.55 * (1.0 - _SS_Night * 0.7));
                    c = lerp(c, cloud, body);
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
