using System;
using System.IO;

namespace MarsRomantik.Tools.BauhausMusic
{
    /// <summary>
    /// Globle'ın iki müziği (Ege'nin isteği, 2026-11-20: müzikler Bauhaus stiline uygun olsun). Özgün bestedir, kodla
    /// sentezlenir; dış kaynak yoktur.
    /// <para>
    /// Fikir: Kandinsky'nin biçim-renk eşlemesi sese taşınır. Daire yumuşak sinüs (bas ve dolgu), üçgen parlak üçgen dalga
    /// (çekiç sesli arpej), kare yumuşatılmış kare dalga (nabız). Bauhaus döneminin mekanik, geometrik ostinatoları
    /// (Schlemmer'in Triadik Bale'si, Hindemith) ve minimalist kayan desenler: 5'e karşı 8, 3'e karşı 4. Sakin, oyunun
    /// huzurlu temposunda.
    /// </para>
    /// <para>Her parça kesintisiz döngüdür: kuyruk (yankı ve sönüm) döngünün başına eklenir.</para>
    /// </summary>
    public static class Program
    {
        private const int Rate = 32000;

        public static int Main(string[] args)
        {
            bool sfx = args.Length > 0 && args[args.Length - 1] == "--sfx";
            bool ambient = args.Length > 0 && args[args.Length - 1] == "--ambient";
            string outDir = args.Length > 0 && !args[0].StartsWith("--") ? args[0] : Path.Combine("Assets", "MarsRomantik", "Resources", "Audio");
            Directory.CreateDirectory(outDir);
            if (ambient)
            {
                // Gezegen zinciri ve günlük gezegen için sakin döngü (2026-12-07).
                WriteWav(Path.Combine(outDir, "music_ambient.wav"), Ambient());
                Console.WriteLine("Ambiyans yazıldı: " + Path.GetFullPath(outDir));
                return 0;
            }
            if (sfx)
            {
                // Menü açma/kapama (Ege, 2026-11-24: "çok tiz; daha tatlı, blobby"): alçak, yuvarlak "blop" sesleri.
                WriteWav(Path.Combine(outDir, "menu_open.wav"), Blob(260, 430, 0.24));
                WriteWav(Path.Combine(outDir, "menu_close.wav"), Blob(430, 250, 0.24));
                WriteWav(Path.Combine(outDir, "celebrate.wav"), Celebrate());
                WriteWav(Path.Combine(outDir, "milestone.wav"), Milestone());
                WriteWav(Path.Combine(outDir, "new_best.wav"), NewBest());
                WriteWav(Path.Combine(outDir, "streak.wav"), Streak());
                WriteWav(Path.Combine(outDir, "star.wav"), Star());
                WriteWav(Path.Combine(outDir, "seal.wav"), Seal());
                Console.WriteLine("Menü sesleri yazıldı: " + Path.GetFullPath(outDir));
                return 0;
            }
            WriteWav(Path.Combine(outDir, "music_menu.wav"), Menu());
            WriteWav(Path.Combine(outDir, "music_game.wav"), Game());
            Console.WriteLine("Müzikler yazıldı: " + Path.GetFullPath(outDir));
            return 0;
        }

        // ---------- Parça 1: Komposition I (ana menü) — 72 BPM, D dorian, 16 ölçü ----------

        private static float[] Menu()
        {
            const double bpm = 72;
            double beat = 60.0 / bpm;
            const int bars = 16;
            var song = new Song(bars * 4 * beat);
            // Akorlar (iki ölçüde bir): Dm9, G6, Fmaj7, C6/E, Dm9, Am7, G6, Asus4.
            int[][] chords =
            {
                new[] { 50, 57, 60, 64, 65 }, new[] { 43, 55, 59, 62, 64 }, new[] { 41, 57, 60, 64, 65 }, new[] { 40, 55, 60, 64, 67 },
                new[] { 50, 57, 60, 64, 65 }, new[] { 45, 55, 60, 64, 67 }, new[] { 43, 55, 59, 62, 64 }, new[] { 45, 57, 62, 64, 69 },
            };
            for (int c = 0; c < chords.Length; c++)
            {
                double t0 = c * 8 * beat;
                int[] ch = chords[c];
                // Daire: kök ve dolgu sinüsleri, uzun ve yumuşak.
                song.Pad(t0, 8 * beat, Midi(ch[0] - 12), 0.32);
                for (int k = 1; k < 4; k++)
                {
                    song.Pad(t0, 8 * beat, Midi(ch[k]), 0.07);
                }
                // Kare: dörtlüklerde yumuşak nabız (kök ve beşli sırayla).
                for (int q = 0; q < 8; q++)
                {
                    int note = q % 2 == 0 ? ch[0] : ch[0] + 7;
                    song.Pulse(t0 + q * beat, beat * 0.55, Midi(note), 0.05);
                }
            }
            // Üçgen: sekizliklerde 5 notalık desen 8'lik ızgarada (5'e karşı 8: desen her ölçüde kayar).
            int step = 0;
            for (int bar = 2; bar < bars; bar++)
            {
                int[] ch = chords[bar / 2];
                int[] arp = { ch[2] + 12, ch[3] + 12, ch[4] + 12, ch[3] + 12, ch[1] + 12 };
                for (int e = 0; e < 8; e++)
                {
                    if ((e + bar) % 3 == 2)
                    {
                        continue; // seyreltme: geometrik boşluklar
                    }
                    double t = (bar * 4 + e * 0.5) * beat;
                    song.Mallet(t, 0.9, Midi(arp[step % arp.Length]), 0.11);
                    step++;
                }
            }
            return song.Render(0.24);
        }

        // ---------- Parça 2: Komposition II (oyun) — 84 BPM, F lydian, 24 ölçü ----------

        private static float[] Game()
        {
            const double bpm = 84;
            double beat = 60.0 / bpm;
            const int bars = 24;
            var song = new Song(bars * 4 * beat);
            // Akorlar (iki ölçüde bir): Fmaj9, G/F, Em7, Am7, Fmaj7#11, Cmaj7/G, Dm9, G6, Fmaj9, Em7, Dm7, Gsus4.
            int[][] chords =
            {
                new[] { 41, 57, 60, 64, 67 }, new[] { 41, 55, 59, 62, 67 }, new[] { 40, 55, 59, 62, 64 }, new[] { 45, 55, 60, 64, 67 },
                new[] { 41, 57, 59, 64, 65 }, new[] { 43, 55, 59, 64, 67 }, new[] { 38, 57, 60, 64, 65 }, new[] { 43, 55, 59, 62, 64 },
                new[] { 41, 57, 60, 64, 67 }, new[] { 40, 55, 59, 62, 64 }, new[] { 38, 57, 60, 62, 65 }, new[] { 43, 55, 60, 62, 67 },
            };
            for (int c = 0; c < chords.Length; c++)
            {
                double t0 = c * 8 * beat;
                int[] ch = chords[c];
                song.Pad(t0, 8 * beat, Midi(ch[0] - 12), 0.3);
                for (int k = 1; k < 4; k++)
                {
                    song.Pad(t0, 8 * beat, Midi(ch[k]), 0.06);
                }
                // Kare: üçlemelerde nabız (3'e karşı üçgenin 4'ü), ilk ölçülerden itibaren.
                for (int q = 0; q < 8 * 3 / 2; q++)
                {
                    double t = t0 + q * beat * 2.0 / 3.0;
                    int note = q % 3 == 0 ? ch[0] : q % 3 == 1 ? ch[0] + 7 : ch[0] + 12;
                    song.Pulse(t, beat * 0.4, Midi(note), 0.04);
                }
            }
            // Üçgen: dördüncü ölçüden sonra onaltılıklarda 4'lü arpej (ana çizgi).
            for (int bar = 4; bar < bars; bar++)
            {
                int[] ch = chords[bar / 2];
                int[] arp = { ch[1] + 12, ch[2] + 12, ch[3] + 12, ch[4] + 12 };
                for (int s = 0; s < 8; s++)
                {
                    if (s % 4 == 3 && bar % 2 == 1)
                    {
                        continue;
                    }
                    double t = (bar * 4 + s * 0.5) * beat;
                    song.Mallet(t, 0.8, Midi(arp[(s + bar) % arp.Length]), 0.1);
                }
            }
            // Daire çanı: on ikinci ölçüden sonra seyrek, yüksek sinüs ezgisi (karşı çizgi).
            int[] bell = { 76, 74, 72, 79, 77, 76, 72, 74 };
            for (int bar = 12; bar < bars; bar += 1)
            {
                if (bar % 2 == 1)
                {
                    continue;
                }
                double t = (bar * 4 + 1) * beat;
                song.Bell(t, 3.0, Midi(bell[(bar / 2) % bell.Length]), 0.07);
            }
            return song.Render(0.24);
        }

        // ---------- Parça 3: Komposition III (ambiyans) — 60 BPM, D lydian, 16 ölçü (2026-12-07) ----------
        // Gezegen zinciri ve günlük gezegen için: nabız yok, uzun dolgular ve seyrek çanlar; döngü yumuşak döner.

        private static float[] Ambient()
        {
            const double bpm = 60;
            double beat = 60.0 / bpm;
            const int bars = 16;
            var song = new Song(bars * 4 * beat);
            // Dmaj9, E/D, Bm9, Gmaj7#11 (iki ölçüde bir, iki tur).
            int[][] chords =
            {
                new[] { 38, 57, 61, 64, 66 }, new[] { 38, 56, 59, 64, 66 }, new[] { 35, 54, 57, 61, 62 }, new[] { 43, 54, 57, 61, 62 },
            };
            for (int c = 0; c < bars / 2; c++)
            {
                double t0 = c * 8 * beat;
                int[] ch = chords[c % chords.Length];
                song.Pad(t0, 8 * beat, Midi(ch[0] - 12), 0.26);
                for (int k = 1; k < 5; k++)
                {
                    song.Pad(t0 + 0.15 * k, 8 * beat, Midi(ch[k]), 0.05);
                }
            }
            // Seyrek çanlar: her ölçünün üçüncü vuruşunda akorun bir notası, iki oktav yukarıda; bazı ölçüler boş.
            for (int bar = 0; bar < bars; bar++)
            {
                if (bar % 4 == 3)
                {
                    continue;
                }
                int[] ch = chords[(bar / 2) % chords.Length];
                double t = (bar * 4 + 2) * beat;
                song.Bell(t, 4.0, Midi(ch[1 + (bar * 3) % 4] + 12), 0.05);
            }
            // Yumuşak üçgen ezgi ikinci turda (dokuzuncu ölçüden sonra), yavaş.
            int[] melody = { 76, 78, 81, 78, 76, 73, 74, 76 };
            for (int n = 0; n < melody.Length; n++)
            {
                song.Mallet((32 + n * 4) * beat, 2.4, Midi(melody[n]), 0.05);
            }
            return song.Render(0.2);
        }

        /// <summary>
        /// Bir renk alanı tamamen kapandı (ses turu, 2026-12-07): yumuşak, yukarı çıkan iki nota (G5 → D6) ve üstte beşli;
        /// oyun alan büyüdükçe perdeyi yükseltir.
        /// </summary>
        private static float[] Seal()
        {
            var output = new float[(int)(1.1 * Rate)];
            AddBell(output, 0.00, 783.99, 0.7, 0.22);
            AddBell(output, 0.09, 1174.7, 0.9, 0.22);
            AddBell(output, 0.09, 1568.0, 0.6, 0.05);
            return Normalize(output, 0.5f);
        }

        private static double Midi(int note) => 440.0 * Math.Pow(2.0, (note - 69) / 12.0);

        // ---------- Sentez ----------

        private sealed class Song
        {
            private readonly double _length;
            private readonly double[] _buffer;
            private const double Tail = 5.0;

            public Song(double lengthSeconds)
            {
                _length = lengthSeconds;
                _buffer = new double[(int)((lengthSeconds + Tail) * Rate)];
            }

            // Daire: sinüs dolgu (yavaş giriş, uzun çıkış).
            public void Pad(double start, double duration, double freq, double amp)
            {
                Add(start, duration + 1.6, i =>
                {
                    double t = i / (double)Rate;
                    double env = Math.Min(1.0, t / 0.9) * (t < duration ? 1.0 : Math.Exp(-(t - duration) / 0.5));
                    double ph = 2 * Math.PI * freq * t;
                    return amp * env * (Math.Sin(ph) + 0.12 * Math.Sin(2 * ph));
                });
            }

            // Kare: yumuşatılmış kare dalga (tek harmonikler, üstleri bastırılmış), kısa nabız.
            public void Pulse(double start, double duration, double freq, double amp)
            {
                Add(start, duration + 0.3, i =>
                {
                    double t = i / (double)Rate;
                    double env = Math.Min(1.0, t / 0.01) * (t < duration ? Math.Exp(-t / 0.6) : Math.Exp(-duration / 0.6) * Math.Exp(-(t - duration) / 0.08));
                    double ph = 2 * Math.PI * freq * t;
                    double v = 0;
                    for (int n = 1; n <= 7; n += 2)
                    {
                        v += Math.Sin(n * ph) / n / (1 + (n / 3.0) * (n / 3.0));
                    }
                    return amp * env * v;
                });
            }

            // Üçgen: bant sınırlı üçgen dalga, çekiç zarfı.
            public void Mallet(double start, double duration, double freq, double amp)
            {
                Add(start, duration, i =>
                {
                    double t = i / (double)Rate;
                    double env = Math.Min(1.0, t / 0.004) * Math.Exp(-t / 0.35);
                    double ph = 2 * Math.PI * freq * t;
                    double v = 0;
                    for (int k = 0; k < 4; k++)
                    {
                        int n = 2 * k + 1;
                        v += (k % 2 == 0 ? 1 : -1) * Math.Sin(n * ph) / (n * n);
                    }
                    return amp * env * v * 0.81;
                });
            }

            // Daire çanı: sinüs ve hafif kayık üst ses (çan rengi), uzun sönüm.
            public void Bell(double start, double duration, double freq, double amp)
            {
                Add(start, duration, i =>
                {
                    double t = i / (double)Rate;
                    double env = Math.Min(1.0, t / 0.006) * Math.Exp(-t / 1.1);
                    double ph = 2 * Math.PI * freq * t;
                    return amp * env * (Math.Sin(ph) + 0.25 * Math.Sin(2.76 * ph) * Math.Exp(-t / 0.3));
                });
            }

            private void Add(double start, double duration, Func<int, double> sample)
            {
                int from = (int)(start * Rate);
                int count = (int)(duration * Rate);
                for (int i = 0; i < count && from + i < _buffer.Length; i++)
                {
                    _buffer[from + i] += sample(i);
                }
            }

            /// <summary>Yankı ekler, kuyruğu döngünün başına katlar, tepe değeri ayarlar.</summary>
            public float[] Render(double reverbMix)
            {
                double[] wet = Reverb(_buffer);
                int loop = (int)(_length * Rate);
                var mixed = new double[loop];
                for (int i = 0; i < _buffer.Length; i++)
                {
                    double v = _buffer[i] * (1 - reverbMix) + wet[i] * reverbMix;
                    mixed[i % loop] += v; // kuyruk başa katlanır: kesintisiz döngü
                }
                double peak = 1e-9;
                foreach (double v in mixed)
                {
                    peak = Math.Max(peak, Math.Abs(v));
                }
                double gain = 0.7 / peak; // yaklaşık −3 dBFS
                var result = new float[loop];
                for (int i = 0; i < loop; i++)
                {
                    result[i] = (float)Math.Tanh(mixed[i] * gain * 1.1) ; // yumuşak sınırlama
                }
                return result;
            }

            // Schroeder yankısı: dört tarak ve iki tüm geçiren süzgeç (oda yerine yumuşak bir salon).
            private static double[] Reverb(double[] input)
            {
                int[] combs = { 1116, 1188, 1277, 1356 };
                int[] alls = { 225, 556 };
                var output = new double[input.Length];
                foreach (int d0 in combs)
                {
                    int d = d0 * Rate / 44100;
                    var line = new double[d];
                    int pos = 0;
                    double filter = 0;
                    for (int i = 0; i < input.Length; i++)
                    {
                        double y = line[pos];
                        filter = y * 0.75 + filter * 0.25;
                        line[pos] = input[i] + filter * 0.8;
                        output[i] += y * 0.25;
                        pos = (pos + 1) % d;
                    }
                }
                foreach (int d0 in alls)
                {
                    int d = d0 * Rate / 44100;
                    var line = new double[d];
                    int pos = 0;
                    for (int i = 0; i < output.Length; i++)
                    {
                        double b = line[pos];
                        double x = output[i];
                        line[pos] = x + b * 0.5;
                        output[i] = b - x * 0.5;
                        pos = (pos + 1) % d;
                    }
                }
                return output;
            }
        }

        /// <summary>
        /// "Blop": sinüs (daire, müziğin yumuşak sesi), frekans <paramref name="from"/>'dan <paramref name="to"/>'ya hızla
        /// kayar; hafif ikinci harmonik ve kısa yumuşak sönüm. Su damlası ya da baloncuk gibi; tiz tık yok.
        /// </summary>
        /// <summary>
        /// Tutorial bitişi (Ege, 2026-11-25: konfeti ve ses, lisanslı): özgün kutlama sesi. Önce yumuşak "pop"lar (konfeti
        /// patlaması: kısa yukarı kayan blop'lar), ardından F majör yükselen üçlü arpej (üçgen ve sinüs, çan gibi sönüm) ve
        /// üstte parlak bir akor. Müzikle aynı ses dili; dış kaynak yok.
        /// </summary>
        private static float[] Celebrate()
        {
            const double seconds = 1.9;
            int n = (int)(seconds * Rate);
            var output = new float[n];
            // Konfeti patlamaları: dört kısa pop.
            double[] popAt = { 0.00, 0.06, 0.11, 0.17 };
            double[] popFrom = { 300, 380, 340, 420 };
            for (int p = 0; p < popAt.Length; p++)
            {
                float[] pop = Blob(popFrom[p], popFrom[p] * 1.9, 0.12);
                int start = (int)(popAt[p] * Rate);
                for (int i = 0; i < pop.Length && start + i < n; i++)
                {
                    output[start + i] += 0.55f * pop[i];
                }
            }
            // Arpej: F5, A5, C6, F6 (üçgen + sinüs), sonra akor.
            double[] notes = { 698.46, 880.0, 1046.5, 1396.9 };
            for (int k = 0; k < notes.Length; k++)
            {
                AddBell(output, 0.22 + k * 0.11, notes[k], 0.9, 0.22);
            }
            foreach (double f in new[] { 698.46, 880.0, 1046.5 })
            {
                AddBell(output, 0.70, f, 1.15, 0.13);
            }
            float peak = 0f;
            foreach (float s in output)
            {
                peak = Math.Max(peak, Math.Abs(s));
            }
            float gain = peak > 0f ? 0.7f / peak : 1f;
            for (int i = 0; i < n; i++)
            {
                output[i] *= gain;
            }
            return output;
        }

        /// <summary>Gezegenin çeyreği kaplandı (polish, 2026-11-25): yumuşak iki notalı çan, C6 → G6, üstte hafif oktav.</summary>
        private static float[] Milestone()
        {
            var output = new float[(int)(1.3 * Rate)];
            AddBell(output, 0.00, 1046.5, 0.8, 0.25);
            AddBell(output, 0.12, 1568.0, 1.1, 0.25);
            AddBell(output, 0.12, 2093.0, 0.7, 0.06);
            return Normalize(output, 0.6f);
        }

        /// <summary>Oyun içinde en iyi skor geçildi (polish, 2026-11-25): iki pop, hızlı C majör merdiven ve parlak akor.</summary>
        private static float[] NewBest()
        {
            var output = new float[(int)(1.8 * Rate)];
            double[] popAt = { 0.00, 0.07 };
            for (int p = 0; p < popAt.Length; p++)
            {
                float[] pop = Blob(320 + 60 * p, (320 + 60 * p) * 1.9, 0.12);
                int start = (int)(popAt[p] * Rate);
                for (int i = 0; i < pop.Length && start + i < output.Length; i++)
                {
                    output[start + i] += 0.5f * pop[i];
                }
            }
            double[] notes = { 523.25, 659.26, 783.99, 1046.5, 1318.5 };
            for (int k = 0; k < notes.Length; k++)
            {
                AddBell(output, 0.14 + k * 0.075, notes[k], 0.7, 0.2);
            }
            foreach (double f in new[] { 523.25, 783.99, 1046.5, 1568.0 })
            {
                AddBell(output, 0.55, f, 1.2, 0.12);
            }
            return Normalize(output, 0.7f);
        }

        /// <summary>Temiz yerleştirme serisi (polish, 2026-11-25): tek kısa, parlak "ding"; oyun perdeyi seriyle yükseltir.</summary>
        private static float[] Streak()
        {
            var output = new float[(int)(0.6 * Rate)];
            AddBell(output, 0.0, 1318.5, 0.55, 0.22);
            AddBell(output, 0.0, 2637.0, 0.25, 0.05);
            return Normalize(output, 0.5f);
        }

        /// <summary>
        /// Yıldız karo bir rengi aldı (polish, 2026-12-07): yumuşak bir pop ve üstünden hızla yukarı çıkan üç ince çan
        /// (A6, C#7, E7; A majör), en üstte hafif oktav pırıltısı. Streak "ding"inden yumuşak ve daha "büyülü".
        /// </summary>
        private static float[] Star()
        {
            var output = new float[(int)(0.9 * Rate)];
            float[] pop = Blob(300, 560, 0.1);
            for (int i = 0; i < pop.Length; i++)
            {
                output[i] += 0.35f * pop[i];
            }
            double[] notes = { 1760.0, 2217.5, 2637.0 };
            for (int k = 0; k < notes.Length; k++)
            {
                AddBell(output, 0.03 + k * 0.045, notes[k], 0.55 - k * 0.08, 0.16);
            }
            AddBell(output, 0.12, 5274.0, 0.35, 0.03);
            return Normalize(output, 0.5f);
        }

        private static float[] Normalize(float[] output, float target)
        {
            float peak = 0f;
            foreach (float s in output)
            {
                peak = Math.Max(peak, Math.Abs(s));
            }
            float gain = peak > 0f ? target / peak : 1f;
            for (int i = 0; i < output.Length; i++)
            {
                output[i] *= gain;
            }
            return output;
        }

        // Çan gibi bir nota: üçgen ve sinüs karışımı, hızlı saldırı, üstel sönüm; sonda tık olmasın diye kısa iniş.
        private static void AddBell(float[] output, double at, double frequency, double length, double volume)
        {
            int start = (int)(at * Rate);
            int count = (int)(length * Rate);
            for (int i = 0; i < count && start + i < output.Length; i++)
            {
                double t = (double)i / Rate;
                double phase = frequency * t;
                double triangle = 2.0 * Math.Abs(2.0 * (phase - Math.Floor(phase + 0.5))) - 1.0;
                double sine = Math.Sin(2 * Math.PI * phase);
                double env = Math.Min(1.0, t / 0.004) * Math.Exp(-t / (length * 0.32)) * Math.Min(1.0, (length - t) / 0.03);
                output[start + i] += (float)(volume * env * (0.55 * sine + 0.45 * triangle));
            }
        }

        private static float[] Blob(double from, double to, double seconds)
        {
            int n = (int)(seconds * Rate);
            var output = new float[n];
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / Rate;
                double f = to + (from - to) * Math.Exp(-t / 0.03);
                phase += 2 * Math.PI * f / Rate;
                double attack = Math.Min(1.0, t / 0.006);
                double decay = Math.Exp(-t / 0.07);
                double tail = Math.Min(1.0, (seconds - t) / 0.02); // sonda tık olmasın
                double wave = Math.Sin(phase) + 0.18 * Math.Sin(2 * phase) * Math.Exp(-t / 0.03);
                output[i] = (float)(0.55 * attack * decay * tail * wave);
            }
            return output;
        }

        private static void WriteWav(string path, float[] samples)
        {
            using (var stream = new FileStream(path, FileMode.Create))
            using (var w = new BinaryWriter(stream))
            {
                int dataBytes = samples.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + dataBytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(Rate);
                w.Write(Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(dataBytes);
                foreach (float s in samples)
                {
                    w.Write((short)Math.Round(Math.Max(-1f, Math.Min(1f, s)) * 32767));
                }
            }
        }
    }
}
