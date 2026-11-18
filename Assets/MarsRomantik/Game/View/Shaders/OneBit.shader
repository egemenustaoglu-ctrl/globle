// 1-bit karo shader'ı (Backlog M0-7). Ekrana yalnızca iki renk çıkar: mürekkep ve kâğıt.
// Yüzey türü köşe renginin kırmızı kanalında sayı olarak gelir (MeshBuffer.Encode, InkSurface):
//   0 kâğıt, 1 mürekkep, 2 seyrek nokta (Daire), 3 minik üçgenler (Üçgen), 4 minik kareler (Kare),
//   5 minik artılar (Artı), 6 dama, 7 mürekkepte nokta (Şimşek), 8 regolit (Nötr: seyrek düzensiz benek),
//   9 yan yüz (dama, alt bant koyu). Dört ihtiyacın deseni kendi sembolünün minik
//   tekrarıdır (Ege'nin kararı, 2026-11-15): desenler açıyla değil cinsle ayrılır.
// Tanımsız bir değer 1 piksellik dikey çizgilerle (hata deseni) çizilir.
// Desenin bir birimi, düşük çözünürlüklü hedefin bir pikselidir (PixelDisplay). Desen ekrana değil dünyaya
// kilitlidir: her parçada noktanın kameranın sağ ve yukarı eksenlerindeki konumu piksel boyuna bölünür. Kamera
// piksel adımına oturduğu için desen kamera kayarken yüzmez, eldeki karoyla birlikte hareket eder. Işık yoktur.
Shader "MarsRomantik/OneBit"
{
    Properties
    {
        _Ink ("Mürekkep", Color) = (0, 0, 0, 1)
        _Paper ("Kâğıt", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "OneBit"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Ink;
                half4 _Paper;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 triangleA : TEXCOORD2; // üçgenin köşeleri (yerel) ve desen sınırı maskesi (w); yoksa 0
                float4 triangleB : TEXCOORD3;
                float4 triangleC : TEXCOORD4;
                float4 neighborPrevious : TEXCOORD5; // önceki sınır parçasının ucu + bayraklar (w)
                float4 neighborNext : TEXCOORD6;     // sonraki sınır parçasının ucu
                float4 clearing : TEXCOORD7;         // sembol açıklığı: merkez (yerel) ve yarıçap (w; 0 yok)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD1;
                nointerpolation float surface : TEXCOORD0;
                nointerpolation float4 triangleA : TEXCOORD2; // dünya uzayında köşe + maske
                nointerpolation float3 triangleB : TEXCOORD3;
                nointerpolation float3 triangleC : TEXCOORD4;
                float heightOS : TEXCOORD5; // nesne uzayında yükseklik (yan yüzün alt bandı için)
                nointerpolation float4 neighborPrevious : TEXCOORD6;
                nointerpolation float3 neighborNext : TEXCOORD7;
                nointerpolation float4 clearing : TEXCOORD8; // dünya uzayında merkez ve yarıçap
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                output.surface = round(input.color.r * 255.0);
                output.triangleA = float4(TransformObjectToWorld(input.triangleA.xyz), round(input.triangleA.w));
                output.triangleB = TransformObjectToWorld(input.triangleB.xyz);
                output.triangleC = TransformObjectToWorld(input.triangleC.xyz);
                output.heightOS = input.positionOS.y;
                output.neighborPrevious = float4(TransformObjectToWorld(input.neighborPrevious.xyz), round(input.neighborPrevious.w));
                output.neighborNext = TransformObjectToWorld(input.neighborNext.xyz);
                // Yarıçap nesnenin ölçeğiyle büyür (karo hücre boyutuyla ölçeklenir; eksenler eşit).
                float scale = length(TransformObjectToWorldDir(float3(1, 0, 0), false));
                output.clearing = float4(TransformObjectToWorld(input.clearing.xyz), input.clearing.w * scale);
                return output;
            }

            // Negatif sayılarda da 0..n−1 veren kalan.
            int Wrap(int a, int n)
            {
                return ((a % n) + n) % n;
            }

            // Minik üçgenler: 5 piksel geniş, 3 piksel yüksek, sivri ucu yukarıda; 10×7'lik hücrelerde (seyrek: büyük sembol
            // desenden ayrışsın, Ege 2026-11-18), satırlar yarım hücre kaydırılmış. y yukarı doğru artar.
            float MicroTriangle(int2 p)
            {
                int row = (p.y - Wrap(p.y, 7)) / 7;
                int a = Wrap(p.x + Wrap(row, 2) * 5, 10);
                int b = 4 - Wrap(p.y, 7); // 1 = tepe, 3 = taban
                return ((b == 1 && a == 2) || (b == 2 && a >= 1 && a <= 3) || (b == 3 && a <= 4)) ? 1.0 : 0.0;
            }

            // Minik artılar: 3×3; 8×8'lik hücrelerde (seyrek), satırlar yarım hücre kaydırılmış.
            float MicroPlus(int2 p)
            {
                int row = (p.y - Wrap(p.y, 8)) / 8;
                int a = Wrap(p.x + Wrap(row, 2) * 4, 8);
                int b = Wrap(p.y, 8);
                return ((a == 2 && b >= 1 && b <= 3) || (b == 2 && a >= 1 && a <= 3)) ? 1.0 : 0.0;
            }

            // Tam sayı karıştırma (desen pikseli → sözde rastgele); platformdan bağımsız, dünyaya kilitli.
            uint Hash2(int2 p)
            {
                uint h = (uint)p.x * 0x8DA6B343u ^ (uint)p.y * 0xD8163841u;
                h ^= h >> 13;
                h *= 0x5BD1E995u;
                h ^= h >> 15;
                return h;
            }

            // Regolit: binde 8 tek benek, ayrıca 2×2 hücrelerin binde 3'ünde küçük taş.
            float Regolith(int2 p)
            {
                if (Hash2(p) % 1000u < 8u) return 1.0;
                int2 cell = int2((p.x - Wrap(p.x, 2)) / 2, (p.y - Wrap(p.y, 2)) / 2);
                return (Hash2(cell + int2(7919, 104729)) % 1000u < 3u) ? 1.0 : 0.0;
            }

            // 1 = mürekkep, 0 = kâğıt. height: nesne uzayında yükseklik (yan yüz).
            float InkAt(float surface, int2 p, float height)
            {
                if (surface < 0.5) return 0.0;                                                  // kâğıt
                if (surface < 1.5) return 1.0;                                                  // mürekkep
                if (surface < 2.5) return (Wrap(p.x, 6) == 1 && Wrap(p.y, 6) == 1) ? 1.0 : 0.0; // seyrek nokta
                if (surface < 3.5) return MicroTriangle(p);                                     // minik üçgenler
                if (surface < 4.5) return (Wrap(p.x, 9) >= 1 && Wrap(p.x, 9) <= 3
                                       && Wrap(p.y, 9) >= 1 && Wrap(p.y, 9) <= 3) ? 1.0 : 0.0; // minik kareler (3×3, 9'luk hücre)
                if (surface < 5.5) return MicroPlus(p);                                         // minik artılar
                if (surface < 6.5) return (Wrap(p.x + p.y, 2) == 0) ? 1.0 : 0.0;               // dama
                if (surface < 7.5) return (Wrap(p.x, 3) == 1 && Wrap(p.y, 3) == 1) ? 0.0 : 1.0; // mürekkepte nokta
                if (surface < 8.5) return Regolith(p);                                          // regolit
                if (surface < 9.5) return height < 0.075                                        // yan yüz: alt bant %75
                                       ? ((Wrap(p.x, 2) == 0 && Wrap(p.y, 2) == 0) ? 0.0 : 1.0)
                                       : ((Wrap(p.x + p.y, 2) == 0) ? 1.0 : 0.0);
                return (Wrap(p.x, 2) == 0) ? 1.0 : 0.0;                                         // hata deseni
            }

            // Noktanın dünyaya kilitli sürekli piksel koordinatı (ortografik kamera).
            float2 PatternPoint(float3 positionWS)
            {
                float texel = 2.0 * unity_OrthoParams.y / max(_ScreenParams.y, 1.0);
                float3 right = UNITY_MATRIX_V[0].xyz;
                float3 up = UNITY_MATRIX_V[1].xyz;
                return float2(dot(positionWS, right), dot(positionWS, up)) / max(texel, 1e-6);
            }

            // Noktanın dünyaya kilitli piksel koordinatı.
            int2 PatternPixel(float3 positionWS)
            {
                return int2(floor(PatternPoint(positionWS)));
            }

            // p pikselini içeren motifin kutusu (piksel, uçlar dahil); motifi olmayan desende false.
            bool MotifBox(float surface, int2 p, out int2 lo, out int2 hi)
            {
                lo = p;
                hi = p;
                if (surface > 2.5 && surface < 3.5) // minik üçgenler: 10×7 hücre, motif 5×3, satırlar 5 kaydırılmış
                {
                    int y0 = p.y - Wrap(p.y, 7);
                    int row = y0 / 7;
                    int x0 = p.x - Wrap(p.x + Wrap(row, 2) * 5, 10);
                    lo = int2(x0, y0 + 1);
                    hi = int2(x0 + 4, y0 + 3);
                    return true;
                }
                if (surface > 3.5 && surface < 4.5) // minik kareler: 9×9 hücre, motif 3×3
                {
                    int2 c0 = int2(p.x - Wrap(p.x, 9), p.y - Wrap(p.y, 9));
                    lo = c0 + 1;
                    hi = c0 + 3;
                    return true;
                }
                if (surface > 4.5 && surface < 5.5) // minik artılar: 8×8 hücre, motif 3×3, satırlar 4 kaydırılmış
                {
                    int y0 = p.y - Wrap(p.y, 8);
                    int row = y0 / 8;
                    int x0 = p.x - Wrap(p.x + Wrap(row, 2) * 4, 8);
                    lo = int2(x0 + 1, y0 + 1);
                    hi = int2(x0 + 3, y0 + 3);
                    return true;
                }
                return false;
            }

            // Nokta, kenarın (p→q) üçüncü köşe (r) ile aynı yanında mı (kenar üstü içeride sayılır).
            bool SameSide(float2 p, float2 q, float2 r, float2 x)
            {
                float2 e = q - p;
                float side = e.x * (r.y - p.y) - e.y * (r.x - p.x);
                float test = e.x * (x.y - p.y) - e.y * (x.x - p.x);
                return side * test >= 0.0;
            }

            // Motif (kutusunun dört köşesi, piksel merkezlerine yakın) desen sınırı olan bütün kenarların içinde mi; komşu
            // parçalar (organik dilim yelpazesi) yelpaze merkezine (a) göre denetlenir.
            bool MotifInside(int2 lo, int2 hi, float mask, float2 a, float2 b, float2 c, float flags, float2 previous, float2 next)
            {
                int m = (int)mask;
                int f = (int)flags;
                float2 previousEnd = (f & 4) != 0 ? c : b; // b ve c yer değiştirdiyse önceki parça c'ye bağlanır
                float2 nextStart = (f & 4) != 0 ? b : c;
                float2 corners[4] = { float2(lo) + 0.2, float2(hi.x + 0.8, lo.y + 0.2), float2(lo.x + 0.2, hi.y + 0.8), float2(hi) + 0.8 };
                [unroll] for (int k = 0; k < 4; k++)
                {
                    float2 x = corners[k];
                    if ((m & 1) != 0 && !SameSide(a, b, c, x)) return false;
                    if ((m & 2) != 0 && !SameSide(b, c, a, x)) return false;
                    if ((m & 4) != 0 && !SameSide(c, a, b, x)) return false;
                    if ((f & 1) != 0 && !SameSide(previous, previousEnd, a, x)) return false;
                    if ((f & 2) != 0 && !SameSide(nextStart, next, a, x)) return false;
                }
                return true;
            }

            // Desen uzayındaki nokta (sürekli piksel), y = clearing.y düzleminde dünya noktasına; oradan açıklık merkezine
            // uzaklık yarıçaptan küçük mü. Kutu köşeleri ve merkezi denetlenir.
            bool MotifTouchesClearing(int2 lo, int2 hi, float4 clearing)
            {
                float texel = 2.0 * unity_OrthoParams.y / max(_ScreenParams.y, 1.0);
                float3 r = UNITY_MATRIX_V[0].xyz;
                float3 u = UNITY_MATRIX_V[1].xyz;
                float h = clearing.y;
                // u·t = Rx x + Rz z + Ry h, v·t = Ux x + Uz z + Uy h  →  (x, z) çözülür.
                float det = r.x * u.z - r.z * u.x;
                if (abs(det) < 1e-5) return false;
                float2 samples[5] = { float2(lo) + 0.5, float2(hi.x + 0.5, lo.y + 0.5), float2(lo.x + 0.5, hi.y + 0.5),
                                      float2(hi) + 0.5, (float2(lo) + float2(hi)) * 0.5 + 0.5 };
                [unroll] for (int k = 0; k < 5; k++)
                {
                    float a = samples[k].x * texel - r.y * h;
                    float b = samples[k].y * texel - u.y * h;
                    float x = (a * u.z - r.z * b) / det;
                    float z = (r.x * b - a * u.x) / det;
                    float2 d = float2(x - clearing.x, z - clearing.z);
                    if (dot(d, d) < clearing.w * clearing.w) return true;
                }
                return false;
            }

            half4 frag(Varyings input) : SV_Target
            {
                int2 p = PatternPixel(input.positionWS);
                float ink = InkAt(input.surface, p, input.heightOS);
                // Desen kırıntısı yok (görsel tur 2): motif dilim/karo sınırını aşıyorsa hiç çizilmez.
                int2 lo, hi;
                bool hasBoundary = input.triangleA.w > 0.5 || ((int)input.neighborPrevious.w & 3) != 0;
                if (ink > 0.5 && hasBoundary && MotifBox(input.surface, p, lo, hi)
                    && !MotifInside(lo, hi, input.triangleA.w, PatternPoint(input.triangleA.xyz),
                        PatternPoint(input.triangleB), PatternPoint(input.triangleC), input.neighborPrevious.w,
                        PatternPoint(input.neighborPrevious.xyz), PatternPoint(input.neighborNext)))
                {
                    ink = 0.0;
                }
                // Sembol açıklığı: motifin kutusu sembolün halesine değiyorsa çizilmez. Kutu köşeleri desen uzayından üst
                // yüzün düzlemine (açıklık merkezinin yüksekliği) geri çevrilir, uzaklık dünyada ölçülür.
                if (ink > 0.5 && input.clearing.w > 0.0 && MotifBox(input.surface, p, lo, hi)
                    && MotifTouchesClearing(lo, hi, input.clearing))
                {
                    ink = 0.0;
                }
                // Malzeme renkleri Unity tarafından çalışma renk uzayına çevrilmiş gelir; ek dönüşüm gerekmez.
                half3 color = ink > 0.5 ? _Ink.rgb : _Paper.rgb;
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
