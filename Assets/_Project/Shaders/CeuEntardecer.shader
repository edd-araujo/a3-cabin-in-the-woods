// Dusk sky: cool zenith, orange horizon (warmer toward the sun), sun disc with
// glow and a few faint stars high up. The sun position comes from the scene's
// main directional light, so rotating "Luz do sol" also moves the sun in the sky.
Shader "CabinInTheWoods/Ceu Entardecer"
{
    Properties
    {
        [Header(Cores)]
        _ZenithColor ("Zênite", Color) = (0.17, 0.21, 0.40, 1)
        _MidColor ("Meio do céu", Color) = (0.50, 0.44, 0.62, 1)
        _HorizonColor ("Horizonte", Color) = (1.0, 0.56, 0.28, 1)
        _HorizonFarColor ("Horizonte longe do sol", Color) = (0.88, 0.60, 0.52, 1)
        _GroundColor ("Abaixo do horizonte", Color) = (0.16, 0.15, 0.2, 1)
        _HorizonHeight ("Altura da faixa do horizonte", Range(0.02, 1)) = 0.28
        _ZenithBlend ("Transição até o zênite", Range(0.05, 1)) = 0.55

        [Header(Sol)]
        _SunColor ("Cor do sol", Color) = (1.0, 0.72, 0.42, 1)
        _SunSize ("Tamanho do sol", Range(0.0001, 0.01)) = 0.0012
        _SunIntensity ("Intensidade do sol", Range(0, 10)) = 4
        _SunGlow ("Brilho ao redor do sol", Range(0, 2)) = 0.6

        [Header(Estrelas)]
        _StarDensity ("Densidade da grade", Range(10, 200)) = 70
        _StarAmount ("Quantidade de estrelas", Range(0, 0.1)) = 0.015
        _StarBrightness ("Brilho das estrelas", Range(0, 3)) = 0.9
        _StarMinHeight ("Altura mínima das estrelas", Range(0, 1)) = 0.35

        _Exposure ("Exposição", Range(0, 4)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _MidColor;
                half4 _HorizonColor;
                half4 _HorizonFarColor;
                half4 _GroundColor;
                half _HorizonHeight;
                half _ZenithBlend;
                half4 _SunColor;
                float _SunSize;
                half _SunIntensity;
                half _SunGlow;
                half _StarDensity;
                half _StarAmount;
                half _StarBrightness;
                half _StarMinHeight;
                half _Exposure;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float3 Hash3(float3 p)
            {
                return float3(Hash(p), Hash(p + 19.19), Hash(p + 47.47));
            }

            half Stars(float3 dir)
            {
                float3 p = dir * _StarDensity;
                float3 cell = floor(p);
                if (Hash(cell + 3.7) > _StarAmount)
                    return 0;
                float3 center = cell + 0.25 + 0.5 * Hash3(cell);
                float d = length(p - center);
                half twinkle = 0.75 + 0.25 * sin(_Time.y * (1.5 + 2.0 * Hash(cell + 11.0)) + 6.2831 * Hash(cell));
                return smoothstep(0.12, 0.0, d) * twinkle;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.direction);
                float3 sunDir = normalize(_MainLightPosition.xyz);
                float height = dir.y;

                // Toward the sun the horizon is orange; away from it, lilac.
                float2 flatDir = normalize(dir.xz + 1e-5);
                float2 flatSun = normalize(sunDir.xz + 1e-5);
                half towardSun = saturate(dot(flatDir, flatSun) * 0.5 + 0.5);
                half3 horizon = lerp(_HorizonFarColor.rgb, _HorizonColor.rgb, towardSun * towardSun);

                half3 sky;
                if (height < 0)
                {
                    sky = lerp(horizon, _GroundColor.rgb, saturate(-height * 6.0));
                }
                else
                {
                    half toMid = saturate(height / _HorizonHeight);
                    half toZenith = saturate((height - _HorizonHeight) / _ZenithBlend);
                    sky = lerp(horizon, _MidColor.rgb, smoothstep(0, 1, toMid));
                    sky = lerp(sky, _ZenithColor.rgb, smoothstep(0, 1, toZenith));
                }

                float sunDot = dot(dir, sunDir);
                // float, not half: the disc edges sit within ~0.001 of 1.0.
                float glow = pow(saturate(sunDot), 12.0) * _SunGlow;
                float disc = smoothstep(1.0 - _SunSize, 1.0 - _SunSize * 0.7, sunDot);
                sky += _SunColor.rgb * (glow + disc * _SunIntensity);

                half starFade = smoothstep(_StarMinHeight, _StarMinHeight + 0.35, height) * (1.0 - saturate(glow * 4.0));
                sky += Stars(dir) * _StarBrightness * starFade;

                return half4(sky * _Exposure, 1);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
