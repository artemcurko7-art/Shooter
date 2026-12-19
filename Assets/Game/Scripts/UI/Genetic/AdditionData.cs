
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI.Items;
using UnityEngine;

namespace Game.Scripts.UI.Genetic
{
    [CreateAssetMenu(
        fileName = "AdditionsData",
        menuName = "Data/Additions Data")]
    public class AdditionData : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [SerializeField] private RewardDefinition _definition;
            [SerializeField, Min(0f)] private float _chance = 1f;
            [SerializeField, Min(1)] private int _count = 1;

            public RewardDefinition Definition => _definition;
            public float Chance => _chance;
            public int Count => Mathf.Max(1, _count);
        }

        [SerializeField] private List<Entry> _entries = new();

        public IReadOnlyList<Entry> Entries => _entries;

        public bool TryGetRandomReward(
            out RewardDefinition definition,
            out int count)
        {
            definition = null;
            count = 1;

            if (_entries == null || _entries.Count == 0)
                return false;

            var totalChance = _entries
                .Where(entry => entry != null && entry.Definition && 
                                !(entry.Chance <= 0f)).Sum(entry => entry.Chance);

            if (totalChance <= 0f)
                return false;

            var randomValue = UnityEngine.Random.value * totalChance;

            foreach (var entry in _entries
                         .Where(entry => entry != null && entry.Definition && !(entry.Chance <= 0f)))
            {
                randomValue -= entry.Chance;

                if (randomValue > 0f)
                    continue;

                definition = entry.Definition;
                count = entry.Count;

                return true;
            }

            return false;
        }

        public bool TryGetReward(
            string rewardId,
            out RewardDefinition definition)
        {
            definition = null;

            if (string.IsNullOrEmpty(rewardId) || _entries == null)
                return false;

            foreach (var entry in _entries
                         .Where(entry => entry != null && entry.Definition)
                         .Where(entry => entry.Definition.Id == rewardId))
            {
                definition = entry.Definition;
                return true;
            }

            return false;
        }
    }
}
