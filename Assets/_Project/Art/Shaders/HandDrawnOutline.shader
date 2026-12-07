Shader "Hidden/Game/HandDrawnOutline"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Contours dessines"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float4 _OutlineColor;
            float _OutlineThickness;
            float _DepthSensitivity;
            float _NormalSensitivity;
            float _JitterTime;
            float _JitterStrength;
            float _NoiseScale;
            float _ThicknessVariation;

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(cell);
                float b = Hash21(cell + float2(1, 0));
                float c = Hash21(cell + float2(0, 1));
                float d = Hash21(cell + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float EyeDepth(float2 uv)
            {
                return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float4 sceneColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // Change complètement de motif à chaque pose, au lieu de faire glisser le bruit.
                // Cela donne un vrai changement de dessin à 8-12 images par seconde.
                float frame = floor(_JitterTime);
                float2 frameOffset = float2(
                    Hash21(float2(frame, 17.17)),
                    Hash21(float2(frame, 91.73))) * 127.0;
                float2 noiseUV = uv * _NoiseScale + frameOffset;
                float noise = ValueNoise(noiseUV);
                float wobble = (noise * 2.0 - 1.0) * _JitterStrength;
                float widthNoise = ValueNoise(noiseUV * 0.73 + 19.7) * 2.0 - 1.0;
                float radius = max(0.5, _OutlineThickness * (1.0 + widthNoise * _ThicknessVariation));
                float2 texel = 1.0 / _ScreenParams.xy;

                float centerDepth = EyeDepth(uv);
                float3 centerNormal = SampleSceneNormals(uv);
                float maxDepthDelta = 0.0;
                float maxNormalDelta = 0.0;

                // Huit voisins détectent silhouettes et angles intérieurs.
                const float2 directions[8] = {
                    float2(1, 0), float2(-1, 0), float2(0, 1), float2(0, -1),
                    float2(0.7071, 0.7071), float2(-0.7071, 0.7071),
                    float2(0.7071, -0.7071), float2(-0.7071, -0.7071)
                };

                [unroll]
                for (int i = 0; i < 8; i++)
                {
                    float2 direction = directions[i];
                    float2 tangent = float2(-direction.y, direction.x);
                    float localJitter = ValueNoise(noiseUV + direction * 3.1) * 2.0 - 1.0;
                    // Déplacement radial visible, avec une composante tangentielle plus discrète.
                    float jitteredRadius = max(0.35, radius + localJitter * _JitterStrength);
                    float2 offset = (direction * jitteredRadius + tangent * (wobble + localJitter * _JitterStrength) * 0.45) * texel;
                    float2 sampleUV = uv + offset;

                    float sampleDepth = EyeDepth(sampleUV);
                    float3 sampleNormal = SampleSceneNormals(sampleUV);
                    maxDepthDelta = max(maxDepthDelta, abs(centerDepth - sampleDepth));
                    maxNormalDelta = max(maxNormalDelta, 1.0 - saturate(dot(centerNormal, sampleNormal)));
                }

                float depthEdge = smoothstep(_DepthSensitivity, _DepthSensitivity * 1.5 + 0.00001, maxDepthDelta);
                float normalEdge = smoothstep(_NormalSensitivity, _NormalSensitivity * 1.5 + 0.00001, maxNormalDelta);
                float edge = max(depthEdge, normalEdge);

                // Léger grain d'opacité : il casse l'aspect parfaitement numérique sans trouer le trait.
                float ink = saturate(edge * (0.94 + noise * 0.06));
                return lerp(sceneColor, _OutlineColor, ink);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
