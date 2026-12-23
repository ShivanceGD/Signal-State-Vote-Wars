// Clear-Line Noir toon shader (Art Bible §5, §13): 3-step ramp (2 light steps + 1 shadow), cool tinted shadows,
// rim light, _Saturation for Returning Colour (§4) and emission. Ink lines are drawn by the full-screen
// SignalState/InkEdges pass, not here. Vertex colours are authored in sRGB and converted to linear in the vertex stage.
Shader "SignalState/Toon"
{
    Properties
    {
        _BaseColor ("Base Colour", Color) = (1, 1, 1, 1)
        _BaseMap ("Base Map", 2D) = "white" {}
        _Saturation ("Saturation (Returning Colour)", Range(0, 1)) = 1
        _ShadowTint ("Shadow Tint (cools the ambient light in shadow)", Color) = (0.32, 0.36, 0.5, 1)
        _RampMid ("Ramp Mid", Range(0, 1)) = 0.2
        _RampHigh ("Ramp High", Range(0, 1)) = 0.55
        _RimColor ("Rim Colour", Color) = (1, 0.9, 0.75, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.2
        [HDR] _EmissionColor ("Emission", Color) = (0, 0, 0, 1)
        [HideInInspector] _OutlineColor ("Unused (kept so old materials load)", Color) = (0.1, 0.094, 0.11, 1)
        [HideInInspector] _OutlineWidth ("Unused", Range(0, 0.2)) = 0.04
        [HideInInspector] _OutlineFadeStart ("Unused", Float) = 60
        [HideInInspector] _OutlineFadeEnd ("Unused", Float) = 110
        [Toggle] _UseVertexColour ("Vertex Colour (rgb = colour, a = how much Base Colour tints it)", Float) = 0
        [Toggle] _NightEmission ("Emission only at night (windows, lamps)", Float) = 0
        [Toggle] _TerrainMode ("Island ground (vertex colour holds masks: r = distance to the coast, g = wear near houses)", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor;
            float4 _BaseMap_ST;
            float _Saturation;
            float4 _ShadowTint;
            float _RampMid;
            float _RampHigh;
            float4 _RimColor;
            float _RimPower;
            float _RimStrength;
            float4 _EmissionColor;
            float4 _OutlineColor;
            float _OutlineWidth;
            float _OutlineFadeStart;
            float _OutlineFadeEnd;
            float _UseVertexColour;
            float _NightEmission;
            float _TerrainMode;
        CBUFFER_END
        // Global, set by TimeOfDayLighting: 0 = day, 1 = full night (Art Bible §6: windows and lamps glow at dusk and night).
        float _SS_Night;
        // Global, set by InteriorDirector: 1 while an interior is on screen. Rooms then ignore the sun and the outdoor
        // ambient light and are lit by their own lamps over a low fixed ambient (Art Bible §6 "Interiors").
        float _SS_Indoor;
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float fogFactor : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.color = _UseVertexColour > 0.5 ? float4(SRGBToLinear(v.color.rgb), v.color.a) : float4(1, 1, 1, 1); // the palette is authored in sRGB
                if (_TerrainMode > 0.5) o.color = v.color; // masks, not colours
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            // Two light steps and one shadow step (Art Bible §5); the step edges are a few hundredths wide so they do not alias.
            float Ramp(float x)
            {
                float mid = smoothstep(_RampMid - 0.015, _RampMid + 0.015, x);
                float high = smoothstep(_RampHigh - 0.015, _RampHigh + 0.015, x);
                return mid * 0.55 + high * 0.45;
            }

            float Hash21(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            float ValueNoise(float2 p)
            {
                float2 c = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash21(c), Hash21(c + float2(1, 0)), f.x), lerp(Hash21(c + float2(0, 1)), Hash21(c + float2(1, 1)), f.x), f.y);
            }
            // A crisp, anti-aliased threshold: flat colour areas with clean borders at any mesh density (Art Bible §5: no gradients).
            float Edge(float x, float at) { float w = max(fwidth(x), 1e-4); return smoothstep(at - w, at + w, x); }

            // Island ground painted per pixel from the mesh's masks: wet sand, sand, three grass tones, trodden earth round
            // the houses and along the lanes, rock on the hills and on the arms' shores. Colours are the Art Bible §3 palette (sRGB values, converted here).
            float3 TerrainAlbedo(float4 mask, float3 pw, float3 n)
            {
                float toCoast = mask.r * 24.0 - 8.0;                 // metres inland from the waterline (ArtKit.TerrainMask)
                float big = ValueNoise(pw.xz * 0.045 + 3.7);
                float mid = ValueNoise(pw.xz * 0.16 + 11.3);
                float fine = ValueNoise(pw.xz * 0.9);
                float wobble = (mid - 0.5) * 2.0 + (fine - 0.5) * 0.35;
                float3 col = SRGBToLinear(float3(0.72, 0.65, 0.49));                                                   // wet sand
                col = lerp(col, SRGBToLinear(float3(0.87, 0.80, 0.62)), Edge(toCoast + wobble * 0.25, 1.0));            // sand
                col = lerp(col, SRGBToLinear(float3(0.93, 0.87, 0.71)), Edge(toCoast + wobble * 0.5, 2.6) * Edge(big + mid * 0.3, 0.62)); // dry sand drifts
                float3 grass = SRGBToLinear(float3(0.47, 0.56, 0.28));
                grass = lerp(grass, SRGBToLinear(float3(0.38, 0.48, 0.25)), Edge(big + (mid - 0.5) * 0.22, 0.56));      // darker meadow
                grass = lerp(grass, SRGBToLinear(float3(0.58, 0.65, 0.32)), Edge(1.0 - big + (mid - 0.5) * 0.22, 0.66)); // sunlit meadow
                float worn = max(Edge(mask.g + (mid - 0.5) * 0.3 + (fine - 0.5) * 0.06, 0.52), Edge(mask.a + (mid - 0.5) * 0.16 + (fine - 0.5) * 0.05, 0.6));
                grass = lerp(grass, SRGBToLinear(float3(0.71, 0.66, 0.44)), worn);                                     // trodden earth: house plots and lanes
                grass = lerp(grass, SRGBToLinear(float3(0.55, 0.53, 0.50)), Edge(pw.y + wobble * 1.3, 7.0));            // rock
                grass = lerp(grass, SRGBToLinear(float3(0.66, 0.64, 0.60)), Edge(pw.y + wobble * 1.3, 10.5));
                float3 ground = lerp(col, grass, Edge(toCoast + wobble * 0.9, 3.6));
                // Rocky shore (mask.b): the arms and spits have no beach.
                // Rock is drawn as strata: flat bands of three greys that tilt and break up, a dark line under each ledge,
                // lighter flat tops, a weed-dark band at the waterline, and turf where the top is level.
                float tilt = pw.y + (pw.x * 0.11 + pw.z * 0.07) + (mid - 0.5) * 1.1;
                float layer = floor(tilt / 0.8);
                float inLayer = frac(tilt / 0.8);
                float tone = Hash21(float2(layer, 7.0));
                float3 rock = SRGBToLinear(float3(0.50, 0.49, 0.47));
                rock = lerp(rock, SRGBToLinear(float3(0.60, 0.58, 0.54)), step(0.4, tone));
                rock = lerp(rock, SRGBToLinear(float3(0.43, 0.43, 0.44)), step(0.78, tone));
                rock = lerp(rock, SRGBToLinear(float3(0.30, 0.30, 0.33)), (1.0 - Edge(inLayer, 0.09)) * (1.0 - Edge(n.y, 0.8)));   // ledge shadow line on the faces
                float crack = ValueNoise(float2(pw.x * 0.9 + pw.z * 0.6, pw.y * 0.12 + layer * 3.1));
                rock = lerp(rock, SRGBToLinear(float3(0.30, 0.30, 0.33)), (1.0 - Edge(abs(crack - 0.5), 0.025)) * (1.0 - Edge(n.y, 0.8)));
                rock = lerp(rock, SRGBToLinear(float3(0.68, 0.66, 0.61)), Edge(n.y, 0.9));                                         // sunlit flat tops
                rock = lerp(SRGBToLinear(float3(0.27, 0.31, 0.30)), rock, Edge(pw.y + (fine - 0.5) * 0.25, 0.55));                  // wet, weedy foot
                float turf = Edge(n.y + (mid - 0.5) * 0.06, 0.93) * Edge(pw.y + wobble * 0.5, 2.3);
                rock = lerp(rock, grass, turf);
                return lerp(ground, rock, Edge(mask.b + (mid - 0.5) * 0.3, 0.45));
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                // A mesh can carry a zero normal (a collapsed triangle); normalising it gives NaN, which bloom then smears into a white blob.
                float nLen = length(i.normalWS);
                float3 n = nLen > 1e-4 ? i.normalWS / nLen : float3(0, 1, 0);
                float3 viewDir = normalize(GetWorldSpaceViewDir(i.positionWS));
                // Vertex colour: rgb is the painted colour; alpha says how much _BaseColor (the household's colour) tints it.
                float3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * i.color.rgb * lerp(float3(1, 1, 1), _BaseColor.rgb, i.color.a);
                if (_TerrainMode > 0.5) albedo = TerrainAlbedo(i.color, i.positionWS, n);
                float lum = dot(albedo, float3(0.2126, 0.7152, 0.0722));
                albedo = lerp(lum.xxx, albedo, _Saturation);

                Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float ndl = saturate(dot(n, mainLight.direction)) * mainLight.shadowAttenuation;
                float ramp = Ramp(ndl);
                // Sun on the lit steps; the ambient (sky) light everywhere, cooler and a little darker on downward faces in shadow.
                float3 ambient = SampleSH(n) * lerp(0.8, 1.0, n.y * 0.5 + 0.5);
                ambient *= lerp(lerp(float3(1, 1, 1), saturate(_ShadowTint.rgb * 2.0), 0.35), float3(1, 1, 1), ramp);
                ambient = lerp(ambient, float3(0.075, 0.085, 0.125) * lerp(0.75, 1.0, n.y * 0.5 + 0.5), _SS_Indoor);
                ramp *= 1.0 - _SS_Indoor;
                float3 color = albedo * (mainLight.color * ramp + ambient);

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalWS = n;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l = GetAdditionalLight(lightIndex, i.positionWS, half4(1, 1, 1, 1));
                    float a = l.distanceAttenuation * l.shadowAttenuation;
                    // Toon terminator (two soft bands) times a smooth distance falloff: pools of lamplight, not hard discs.
                    float ndlA = saturate(dot(n, l.direction));
                    float band = smoothstep(0.0, 0.08, ndlA) * lerp(0.45, 1.0, smoothstep(0.3, 0.4, ndlA));
                    color += albedo * l.color * band * saturate(a);
                LIGHT_LOOP_END
                #endif

                float rim = pow(1.0 - saturate(dot(n, viewDir)), _RimPower) * _RimStrength * ramp;
                color += _RimColor.rgb * rim * mainLight.color; // rim follows the sun, so night stays dark
                color += _EmissionColor.rgb * (_NightEmission > 0.5 ? _SS_Night : 1.0);
                color = MixFog(color, i.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }

        // Own shadow / depth passes (not UsePass from Lit): every pass must share this shader's UnityPerMaterial
        // buffer, or the SRP Batcher can't batch it (P0 lantern stress test: ~2,700 batches with UsePass).
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                float3 posWS = TransformObjectToWorld(v.positionOS.xyz);
                float3 nWS = TransformObjectToWorldNormal(v.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDir = normalize(_LightPosition - posWS);
                #else
                    float3 lightDir = _LightDirection;
                #endif
                float4 cs = TransformWorldToHClip(ApplyShadowBias(posWS, nWS, lightDir));
                #if UNITY_REVERSED_Z
                    cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                o.positionCS = cs;
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings vert(Attributes v) { Varyings o; UNITY_SETUP_INSTANCE_ID(v); o.positionCS = TransformObjectToHClip(v.positionOS.xyz); return o; }
            half frag(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o; UNITY_SETUP_INSTANCE_ID(v);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(i.normalWS), 0.0); }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
