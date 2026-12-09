// Karo ve arayüz shader'ı. Adı tarihsel (1-bit dönemi); 2026-11-20'den beri yumuşak Bauhaus paletiyle düz renk çizer
// (Ege'nin kararı; araştırma: claude/Arastirma/2026-11-20-bauhaus.md). Işık, desen ve degrade yoktur: her üçgen tek renk.
// Yüzey türü köşe renginin kırmızı kanalında sayı olarak gelir (MeshBuffer.Encode, InkSurface) ve rengi seçer:
//   0 kâğıt (kırık beyaz), 1 mürekkep (kömür),
//   2–5 eski 1-bit desenleri (kâğıt), 6 dama (soluk), 7 mürekkepte nokta (mürekkep), 8 regolit (kâğıt), 9 yan yüz (mürekkep),
//   10 Daire (kobalt), 11 Üçgen (hardal), 12 Kare (kırmızı), 13 Artı (yeşil), 14 gezegen gövdesi, 15 ızgara çizgisi,
//   16 soluk, 17 vurgu, 18–22 yumuşak yan yüzler (Daire, Üçgen, Kare, Artı, Nötr: rengin mürekkeple koyu tonu),
//   23–24 karolar arası ışık (çekirdek, yumuşak yan), 25 arayüzde soluk yazı, 26 nötr dilim (soluk noktalı kâğıt).
// Renkler malzemeden gelir (BauhausPalette.Apply / ApplyUi). Arayüz malzemesinde mürekkep ve kâğıt yer değiştirir.
// Tanımsız bir değer eflatun çizilir (hata görünür olsun).
Shader "MarsRomantik/OneBit"
{
    Properties
    {
        _Ink ("Mürekkep (kömür)", Color) = (0.169, 0.161, 0.149, 1)
        _Paper ("Kâğıt (kırık beyaz)", Color) = (0.973, 0.957, 0.918, 1)
        _Circle ("Daire", Color) = (0.247, 0.435, 0.627, 1)
        _Triangle ("Üçgen", Color) = (0.886, 0.698, 0.247, 1)
        _Square ("Kare", Color) = (0.812, 0.353, 0.247, 1)
        _Plus ("Artı", Color) = (0.365, 0.580, 0.475, 1)
        _Planet ("Gezegen gövdesi", Color) = (0.212, 0.251, 0.298, 1)
        _Grid ("Izgara çizgisi", Color) = (0.337, 0.380, 0.431, 1)
        _Muted ("Soluk", Color) = (0.812, 0.769, 0.682, 1)
        _Accent ("Vurgu", Color) = (0.722, 0.275, 0.180, 1)
        _Glow ("Karolar arası ışık", Color) = (1.0, 0.945, 0.788, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "Flat"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Ink;
                half4 _Paper;
                half4 _Circle;
                half4 _Triangle;
                half4 _Square;
                half4 _Plus;
                half4 _Planet;
                half4 _Grid;
                half4 _Muted;
                half4 _Accent;
                half4 _Glow;
            CBUFFER_END

            // Işığın içinde gezinen parıltı: 1 açık, 0 durağan (Reduce motion; PlacementController yazar).
            float _GlobeShimmer;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                nointerpolation float surface : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.surface = round(input.color.r * 255.0);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            // Yüzey kimliğinden renk (malzeme renkleri Unity tarafından çalışma renk uzayına çevrilmiş gelir).
            half3 SurfaceColor(float surface)
            {
                if (surface < 0.5) return _Paper.rgb;     // kâğıt
                if (surface < 1.5) return _Ink.rgb;       // mürekkep
                if (surface < 2.5) return _Paper.rgb;     // eski: seyrek nokta
                if (surface < 3.5) return _Paper.rgb;     // eski: minik üçgenler
                if (surface < 4.5) return _Paper.rgb;     // eski: minik kareler
                if (surface < 5.5) return _Paper.rgb;     // eski: minik artılar
                if (surface < 6.5) return _Muted.rgb;     // dama → soluk
                if (surface < 7.5) return _Ink.rgb;       // mürekkepte nokta → mürekkep
                if (surface < 8.5) return _Paper.rgb;     // regolit → kâğıt
                if (surface < 9.5) return _Ink.rgb;       // yan yüz → mürekkep
                if (surface < 10.5) return _Circle.rgb;   // Daire
                if (surface < 11.5) return _Triangle.rgb; // Üçgen
                if (surface < 12.5) return _Square.rgb;   // Kare
                if (surface < 13.5) return _Plus.rgb;     // Artı
                if (surface < 14.5) return _Planet.rgb;   // gezegen gövdesi
                if (surface < 15.5) return _Grid.rgb;     // ızgara çizgisi
                if (surface < 16.5) return _Muted.rgb;    // soluk
                if (surface < 17.5) return _Accent.rgb;   // vurgu
                // Yumuşak yan yüzler (görsel tur, 2026-11-29; 2026-12-08 daha açık): dilim renginin hafif koyu tonu.
                if (surface < 18.5) return lerp(_Circle.rgb, _Ink.rgb, 0.25);
                if (surface < 19.5) return lerp(_Triangle.rgb, _Ink.rgb, 0.25);
                if (surface < 20.5) return lerp(_Square.rgb, _Ink.rgb, 0.25);
                if (surface < 21.5) return lerp(_Plus.rgb, _Ink.rgb, 0.25);
                if (surface < 22.5) return lerp(_Paper.rgb, _Planet.rgb, 0.6); // beyaz karonun yanı gövdeye karışır (2026-12-08)
                if (surface < 23.5) return lerp(_Glow.rgb, half3(1.0, 1.0, 1.0), 0.75); // karolar arası ışık: çekirdek
                if (surface < 24.5) return _Glow.rgb;                                  // ışığın yumuşak yanı
                // Arayüzde soluk yazı (2026-12-09 okunurluk): yazı renginin (arayüzde Paper koyu çizer) panele doğru az
                // açılmışı; beyaz panelde ~4.6:1 kontrast. Eski ızgara rengi ~2.5:1 idi.
                if (surface < 25.5) return lerp(_Paper.rgb, _Ink.rgb, 0.12);
                if (surface < 26.5) return _Paper.rgb;    // nötr dilim: kâğıt; noktalar frag içinde
                return half3(1.0, 0.0, 1.0);              // hata
            }

            // Nötr dilimin soluk nokta deseni (2026-12-09, Ege: "nötr karolar boşluk gibi okunuyor"). Karonun yerel
            // düzleminde (nesne uzayı XZ, karo yarıçapı ~1) kaydırmalı sıralar; karo dönünce desen de döner. Kenarı
            // ekran türeviyle yumuşatılır; uzakta noktalar küçülmek yerine kâğıda karışır (titreşmesin).
            static const float NeutralDotSpacing = 0.15;
            static const float NeutralDotRadius = 0.026;

            half3 NeutralDotColor()
            {
                return lerp(_Paper.rgb, _Ink.rgb, 0.16);
            }

            float NeutralDotMask(float2 p)
            {
                float2 cell = p / float2(NeutralDotSpacing, NeutralDotSpacing * 0.866);
                float row = floor(cell.y);
                cell.x += fmod(abs(row), 2.0) * 0.5;
                float2 local = (frac(cell) - 0.5) * float2(NeutralDotSpacing, NeutralDotSpacing * 0.866);
                float d = length(local);
                float aa = max(fwidth(d), 1e-5);
                float mask = 1.0 - smoothstep(NeutralDotRadius - aa, NeutralDotRadius + aa, d);
                // Nokta pikselden küçükse desen gürültüye döner: o uzaklıkta söner.
                return mask * saturate(NeutralDotRadius / (aa * 1.5) - 0.5);
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 color = SurfaceColor(input.surface);
                if (input.surface > 22.5 && input.surface < 24.5)
                {
                    // Aralıklarda ağır ağır gezinen ışık hüzmesi (yaklaşık 6 saniyede bir).
                    float wave = 0.5 + 0.5 * sin(dot(input.positionWS, float3(0.9, 1.2, 0.7)) - _Time.y * 1.05);
                    color = lerp(color, half3(1.0, 1.0, 1.0), _GlobeShimmer * 0.75 * pow(wave, 6.0));
                }
                if (input.surface > 25.5 && input.surface < 26.5)
                {
                    color = lerp(color, NeutralDotColor(), NeutralDotMask(input.positionOS.xz));
                }
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        // Derinlik ön geçişi (Depth Priming, derinlik dokusu) için.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex depthVert
            #pragma fragment depthFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct DepthAttributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct DepthVaryings
            {
                float4 positionHCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            DepthVaryings depthVert(DepthAttributes input)
            {
                DepthVaryings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 depthFrag(DepthVaryings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        // Derinlik ve normal ön geçişi (SSAO gibi özellikler) için.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On

            HLSLPROGRAM
            #pragma vertex normalsVert
            #pragma fragment normalsFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct NormalsAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct NormalsVaryings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            NormalsVaryings normalsVert(NormalsAttributes input)
            {
                NormalsVaryings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 normalsFrag(NormalsVaryings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
