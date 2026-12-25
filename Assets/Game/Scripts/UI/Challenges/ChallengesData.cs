using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.UI.Challenges
{
    [CreateAssetMenu(fileName = "ChallengesData", menuName = "Data/ChallengeData")]
    public class ChallengesData : ScriptableObject
    {
        public List<Challenge> Challenges = new();

        [Serializable]
        public class Challenge
        {
            public Sprite icon;
            public Color color;
            public LocalizedName ChallengeNameTranslations;
            public LocalizedDescription ChallengeDescriptionTranslations;
            public bool isOpened;

            [Serializable]
            public class LocalizedName
            {
                public string Ru;
                public string En;
                public string Tr;
            }

            [Serializable]
            public class LocalizedDescription
            {
                public string Ru;
                public string En;
                public string Tr;
            }

            public string GetLocalizedName(string languageCode)
            {
                return languageCode switch
                {
                    "ru" => ChallengeNameTranslations.Ru,
                    "en" => ChallengeNameTranslations.En,
                    "tr" => ChallengeNameTranslations.Tr,
                    _ => ChallengeNameTranslations.En,
                };
            }

            public string GetLocalizedDescription(string languageCode)
            {
                return languageCode switch
                {
                    "ru" => ChallengeDescriptionTranslations.Ru,
                    "en" => ChallengeDescriptionTranslations.En,
                    "tr" => ChallengeDescriptionTranslations.Tr,
                    _ => ChallengeDescriptionTranslations.En,
                };
            }
        }
    }
}