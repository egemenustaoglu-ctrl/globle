using System;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Görev kuralı ayarları (denge laboratuvarında ölçülür). <see cref="None"/> kural sürümü 4'ün kurallarıdır (aktif
    /// Şimşek, herkese aynı ödül); oyun <see cref="GameConfig.DefaultQuestVariant"/> kullanır (kural paketi 1). Değişmezdir.
    /// </summary>
    public sealed class QuestVariant
    {
        /// <summary>Kural sürümü 4'ün görev kuralları (bütün ayarlar kapalı).</summary>
        public static readonly QuestVariant None = new QuestVariant();

        /// <param name="energyReward">Enerji görevinin ödülü; −1 ise genel görev ödülü.</param>
        /// <param name="flagReward">Bayrak (Kapatma) görevinin ödülü; −1 ise genel görev ödülü.</param>
        /// <param name="rewardDecayStep">0 kapalı; değilse ödül her bu kadar konan karoda 1 azalır.</param>
        /// <param name="rewardMin">Azalan ödülün alt sınırı (taban ödül daha küçükse o).</param>
        /// <param name="softEnergy">
        /// Yumuşak Enerji koşulu: grubun kenarı bulunan karolardan birinde herhangi bir Şimşek kenarı olması yeter
        /// (kapalıyken: aktif, yani başka bir Şimşek kenarıyla birleşmiş Şimşek kenarı gerekir).
        /// </param>
        public QuestVariant(int energyReward = -1, int flagReward = -1, int rewardDecayStep = 0, int rewardMin = 2,
            bool softEnergy = false)
        {
            if (energyReward < -1 || flagReward < -1 || rewardDecayStep < 0 || rewardMin < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(energyReward), "Ödüller −1 ya da negatif olmayan, azalma adımı ve alt sınır negatif olmayan olmalı.");
            }
            EnergyReward = energyReward;
            FlagReward = flagReward;
            RewardDecayStep = rewardDecayStep;
            RewardMin = rewardMin;
            SoftEnergy = softEnergy;
        }

        public int EnergyReward { get; }
        public int FlagReward { get; }
        public int RewardDecayStep { get; }
        public int RewardMin { get; }
        public bool SoftEnergy { get; }

        /// <summary>Bütün ayarlar kapalı mı (kural sürümü 4).</summary>
        public bool IsNone => EnergyReward < 0 && FlagReward < 0 && RewardDecayStep == 0 && !SoftEnergy;

        /// <summary>Tamamlanan görevin ödülü: türüne göre taban ödül, azalma açıksa konan karo sayısıyla azalır.</summary>
        public int RewardFor(QuestKind kind, int baseReward, int placedCount)
        {
            int reward = kind == QuestKind.Energy && EnergyReward >= 0 ? EnergyReward
                : kind == QuestKind.Close && FlagReward >= 0 ? FlagReward
                : baseReward;
            if (RewardDecayStep > 0)
            {
                int floor = Math.Min(RewardMin, reward);
                reward = Math.Max(floor, reward - placedCount / RewardDecayStep);
            }
            return reward;
        }
    }
}