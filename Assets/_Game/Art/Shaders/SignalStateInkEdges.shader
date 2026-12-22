// Screen-space ink lines (Art Bible §5 "Outlines", §13): one full-screen pass that draws an ink line wherever the
// scene depth or the surface normal jumps. Replaces the old inverted-hull outline, which broke on hard-edged meshes.
// Used by a Full Screen Pass Renderer Feature on PC_Renderer (before transparents, so light cones stay on top).
// Lines thin with distance, fade into the fog, and follow the accessibility outline slider (_SS_OutlineReduce).
Shader "Hidden/SignalState/InkEdges"
{
    Properties
    {
        _InkColor ("Ink", Color) = (0.118, 0.118, 0.141, 1)
        _Thickness ("Line Thickness (px at 1080p)", Range(0.5, 4)) = 2
        _DepthThreshold ("Depth Step (fraction of distance)", Range(0.001, 0.2)) = 0.035
        _NormalThreshold ("Normal Step", Range(0.05, 1.5)) = 0.45
        _NormalFadeStart ("Crease Lines Fade Start (m)", Float) = 45
        _NormalFadeEnd ("Crease Lines Fade End (m)", Float) = 110
        _Strength ("Strength", Range(0, 1)) = 0.92
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass
        {
            Name "InkEdges"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float4 _InkColor;
            float _Thickness, _DepthThreshold, _NormalThreshold, _NormalFadeStart, _NormalFadeEnd, _Strength;
            // Global, set from the accessibility outline slider (GDD §15): 0 = normal, 1 = no outlines, negative = thicker.
            float _SS_OutlineReduce;

            float EyeDepth(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
                return unity_OrthoParams.w > 0.5
                    ? lerp(_ProjectionParams.y, _ProjectionParams.z, UNITY_REVERSED_Z ? 1.0 - raw : raw)
                    : LinearEyeDepth(raw, _ZBufferParams);
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv = i.texcoord;
                half4 scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float weight = saturate(1.0 - _SS_OutlineReduce);
                if (weight <= 0.001) return scene;

                // Half the line width in pixels, never under 0.75 so the four taps always land on different pixels.
                float2 px = max(_Thickness * max(1.0 - _SS_OutlineReduce, 0.0) * _ScreenParams.y / 1080.0 * 0.5, 0.75) / _ScreenParams.xy;
                float2 uvA = uv + float2(-px.x, -px.y), uvB = uv + float2(px.x, px.y);
                float2 uvC = uv + float2(px.x, -px.y), uvD = uv + float2(-px.x, px.y);

                // Roberts cross on depth: a jump bigger than a fraction of the distance is a silhouette.
                float dA = EyeDepth(uvA), dB = EyeDepth(uvB), dC = EyeDepth(uvC), dD = EyeDepth(uvD);
                float dMin = min(min(dA, dB), min(dC, dD));
                float3 n0 = SampleSceneNormals(uv);
                // Surfaces seen edge-on (the sea towards the horizon, the ground) change depth quickly: raise the threshold there.
                float raw0 = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                    raw0 = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, raw0);
                #endif
                float3 viewDir = normalize(ComputeWorldSpacePosition(uv, raw0, UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos);
                float grazing = 1.0 - saturate(dot(n0, -viewDir));
                float dEdge = length(float2(dA - dB, dC - dD)) / max(dMin, 0.05);
                float depthLine = smoothstep(_DepthThreshold, _DepthThreshold * 1.6, dEdge / (1.0 + grazing * grazing * 14.0));

                // Roberts cross on normals: creases and corners. Fades with distance so far towns do not turn to scribble.
                float3 nA = SampleSceneNormals(uvA), nB = SampleSceneNormals(uvB), nC = SampleSceneNormals(uvC), nD = SampleSceneNormals(uvD);
                float nEdge = length(nA - nB) + length(nC - nD);
                float normalLine = smoothstep(_NormalThreshold, _NormalThreshold * 1.5, nEdge);
                normalLine *= 1.0 - smoothstep(_NormalFadeStart, _NormalFadeEnd, dMin);

                float ink = saturate(max(depthLine, normalLine)) * _Strength * weight;
                // Lines fade into the (linear) fog with the surfaces they sit on, and never draw on the far plane (the sky).
                float fog = unity_FogParams.z == 0.0 ? 1.0 : saturate(dMin * unity_FogParams.z + unity_FogParams.w);
                ink *= lerp(0.15, 1.0, fog) * step(dMin, _ProjectionParams.z * 0.95);
                return half4(lerp(scene.rgb, _InkColor.rgb, ink), scene.a);
            }
            ENDHLSL
        }
    }
}
