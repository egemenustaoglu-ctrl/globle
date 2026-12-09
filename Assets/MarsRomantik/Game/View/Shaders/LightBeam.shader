// Karolar arasından yükselen ışık hüzmesi (Ege, 2026-12-08). Yarı saydam, ışıksız; renk ve saydamlık köşe renginden.
// Hüzme yukarı doğru ve bakış yataylaştıkça söner; parıltı açıksa (_GlobeShimmer) yavaşça dalgalanır.
Shader "MarsRomantik/LightBeam"
{
    Properties
    {
        _Strength ("Güç", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Beam"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Strength;
            CBUFFER_END

            float _GlobeShimmer;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                half4 color : COLOR;
                float3 positionWS : TEXCOORD0;
                float3 upWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                output.color = input.color;
                output.upWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half alpha = input.color.a * _Strength;
                // Perde yukarıdan bakınca ince bir çizgi; bakış yüzeye yataylaştıkça (eğik kamera, gezegenin kenarı) perdenin
                // yüzü görünür ve komşu karoyu pusla örter. Bu yüzden yatay bakışta söner (Ege, 2026-12-09).
                float facing = abs(dot(normalize(GetWorldSpaceViewDir(input.positionWS)), normalize(input.upWS)));
                alpha *= smoothstep(0.45, 0.9, facing);
                float wave = 0.5 + 0.5 * sin(dot(input.positionWS, float3(1.7, 2.3, 1.1)) - _Time.y * 0.8);
                alpha *= lerp(1.0, 0.65 + 0.35 * wave, saturate(_GlobeShimmer));
                return half4(input.color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
