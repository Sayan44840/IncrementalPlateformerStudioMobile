Shader "Game/HandDrawnBoilingSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture du sprite", 2D) = "white" {}
        _Color ("Teinte", Color) = (1,1,1,1)
        _OutlineColor ("Couleur du trait", Color) = (0,0,0,1)
        _OutlineThickness ("Epaisseur (pixels source)", Float) = 1.5
        _DepthSensitivity ("Seuil alpha", Float) = 0.02
        _NormalSensitivity ("Seuil details internes", Float) = 0.18
        _JitterTime ("Pose du tremblement", Float) = 0
        _JitterStrength ("Amplitude du tremblement", Float) = 1.5
        _NoiseScale ("Echelle du bruit", Float) = 14
        _ThicknessVariation ("Variation d'epaisseur", Float) = 0.22
        _EffectActive ("Effet actif", Float) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex UnlitVertex
            #pragma fragment BoilingFragment
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _OutlineColor;
                float _OutlineThickness;
                float _DepthSensitivity;
                float _NormalSensitivity;
                float _JitterTime;
                float _JitterStrength;
                float _NoiseScale;
                float _ThicknessVariation;
                float _EffectActive;
            CBUFFER_END

            float4 _MainTex_TexelSize;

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

            Varyings UnlitVertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half4 BoilingFragment(Varyings input) : SV_Target
            {
                float4 sprite = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                if (_EffectActive < 0.5 || sprite.a <= 0.001)
                    return sprite;

                float frame = floor(_JitterTime);
                float2 frameOffset = float2(Hash21(float2(frame, 17.17)), Hash21(float2(frame, 91.73))) * 127.0;
                float2 noiseUV = input.uv * max(1.0, _NoiseScale) + frameOffset;
                float2 texel = _MainTex_TexelSize.xy;
                float noise = ValueNoise(noiseUV) * 2.0 - 1.0;
                float widthNoise = ValueNoise(noiseUV * 0.73 + 19.7) * 2.0 - 1.0;
                float radius = max(0.5, _OutlineThickness * (1.0 + widthNoise * _ThicknessVariation));
                float alphaEdge = 0.0;
                float colorEdge = 0.0;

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
                    float localNoise = ValueNoise(noiseUV + direction * 3.1) * 2.0 - 1.0;
                    float jitteredRadius = max(0.35, radius + localNoise * _JitterStrength);
                    float2 offset = (direction * jitteredRadius + tangent * (noise + localNoise) * _JitterStrength * 0.45) * texel;
                    float4 neighbor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + offset) * input.color;

                    if (sprite.a > _DepthSensitivity && neighbor.a <= _DepthSensitivity)
                        alphaEdge = 1.0;
                    if (neighbor.a > _DepthSensitivity)
                    {
                        float colorDifference = max(max(abs(sprite.r - neighbor.r), abs(sprite.g - neighbor.g)), abs(sprite.b - neighbor.b));
                        colorEdge = max(colorEdge, smoothstep(_NormalSensitivity, _NormalSensitivity + 0.12, colorDifference));
                    }
                }

                float ink = saturate(max(alphaEdge, colorEdge) * (0.94 + (noise * 0.5 + 0.5) * 0.06));
                sprite.rgb = lerp(sprite.rgb, _OutlineColor.rgb, ink * _OutlineColor.a);
                return sprite;
            }
            ENDHLSL
        }
    }
    FallBack Off
}
