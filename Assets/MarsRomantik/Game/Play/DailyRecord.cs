using System;
using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Günlük gezegen oyununun sonucu: günün en iyisi, yeni mi, seri (art arda oynanan gün).</summary>
    public readonly struct DailyResult
    {
        public DailyResult(int best, bool isNewBest, int streak)
        {
            Best = best;
            IsNewBest = isNewBest;
            Streak = streak;
        }

        public int Best { get; }
        public bool IsNewBest { get; }
        public int Streak { get; }
    }

    /// <summary>
    /// Günlük gezegenin kaydı (Ege, 2026-12-03): her günün en iyi skoru ve art arda oynanan gün serisi. Normal rekor
    /// tablosundan ayrıdır.
    /// </summary>
    public sealed class DailyRecord
    {
        private const string BestPrefix = "MarsRomantik.Daily.Best.";
        private const string LastKey = "MarsRomantik.Daily.Last";
        private const string StreakKey = "MarsRomantik.Daily.Streak";

        private static DailyRecord _current;
        private readonly ISettingsStore _store;

        public DailyRecord(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Oyunun kaydı (oyunda PlayerPrefs; editör testlerinde bellek).</summary>
        public static DailyRecord Current
        {
            get => _current ?? (_current = new DailyRecord(Application.isPlaying
                ? (ISettingsStore)new PlayerPrefsSettingsStore()
                : new MemorySettingsStore()));
            set => _current = value; // testler ve QA bellek deposuyla değiştirir
        }

        /// <summary>Günün en iyi skoru; o gün oynanmadıysa false.</summary>
        public bool TryGetBest(int day, out int best) => _store.TryGet(BestPrefix + day, out best);

        /// <summary>
        /// Bugün itibarıyla seri: son oynanan gün bugün ya da dün ise kayıtlı seri, değilse 0 (seri koptu).
        /// </summary>
        public int StreakOn(int today)
        {
            if (!_store.TryGet(LastKey, out int last) || !_store.TryGet(StreakKey, out int streak))
            {
                return 0;
            }
            return last == today || last == DailyPlanet.PreviousDay(today) ? streak : 0;
        }

        /// <summary>
        /// Biten günlük oyunu yazar: günün en iyisi güncellenir; o gün ilk kez bitiriliyorsa seri bir artar (dün de
        /// oynandıysa) ya da 1'den başlar.
        /// </summary>
        public DailyResult Submit(int day, int score)
        {
            bool played = TryGetBest(day, out int best);
            bool isNew = !played || score > best;
            if (isNew)
            {
                best = score;
                _store.Set(BestPrefix + day, best);
            }
            int streak = StreakOn(day);
            bool hasLast = _store.TryGet(LastKey, out int last);
            if (!hasLast || last != day)
            {
                streak = hasLast && last == DailyPlanet.PreviousDay(day) ? streak + 1 : 1;
                if (!hasLast || last < day)
                {
                    _store.Set(LastKey, day);
                    _store.Set(StreakKey, streak);
                }
            }
            return new DailyResult(best, isNew, Math.Max(1, streak));
        }
    }
}
