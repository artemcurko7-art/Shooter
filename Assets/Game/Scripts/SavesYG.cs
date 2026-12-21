using System;
using System.Collections.Generic;

namespace YG
{
    public partial class SavesYG
    {
        public int IdSavedStatCount = 0;

        public float Health = 1f;
        public float Damage = 1f;
        public float Defence = 1f;
        public float Speed = 1f;
        public float CriticalChance = 1f;
        public float CriticalDamage = 1f;
        public float Distance = 1f;
        public float Radius = 1f;
        public float Magnet = 1f;

        [Serializable]
        public class SavedAddition
        {
            public string CategoryId;
            public string RewardId;
            public int Count;
            public bool IsClaimed;

            // Старое поле оставлено для миграции сохранений.
            public int UnlockIndex = -1;

            // Количество прокачек, необходимое для открытия.
            public int RequiredStatCount = -1;
        }

        public List<SavedAddition> SavedAdditions = new();

        public List<int> TakenDailyGiftDays = new();
        public List<int> TakenDailyGiftBoxes = new();
        public int TotalCollectedGifts;
        public int DailyGiftWeek;
        public long GiftEndTime;

        public int Energy = 130; // было значение 0
        public string NextEnergyRestoreTime = string.Empty;

        public List<string> OpenedAvatarIds = new() { "1", "2" };
        public string SelectedAvatarId = "1";

        public string Nickname = "Player1";
        public bool Music = true;
        public bool Sound = true;
        public bool Animation = true;
    }
}