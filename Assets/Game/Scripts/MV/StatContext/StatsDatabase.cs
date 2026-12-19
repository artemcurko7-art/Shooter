using System;
using System.Collections.Generic;
using Game.Scripts.MV.StatContext.Type;
using UnityEngine;

namespace Game.Scripts.MV.StatContext
{
    [CreateAssetMenu(
        fileName = "StatsDatabase",
        menuName = "Game/Genetic/Stats Database")]
    public class StatsDatabase : ScriptableObject
    {
        [Serializable]
        public class StatInfo
        {
            public StatType type;
            public int id;
            public Sprite icon;

            [Header("Upgrade")]
            public float increaseValue = 0.5f;

            [Header("Save")]
            public string saveFieldName;
        }

        [SerializeField] private List<StatInfo> _stats = new();

        public int Count => _stats.Count;

        public StatInfo GetStat(StatType type)
        {
            return _stats.Find(stat =>
                stat != null && stat.type == type);
        }

        public StatInfo GetStatAt(int index)
        {
            if (_stats.Count == 0)
                return null;

            index = (index % _stats.Count + _stats.Count) % _stats.Count;

            return _stats[index];
        }

        public int GetId(StatType type)
        {
            return GetStat(type)?.id ?? 0;
        }

        public Sprite GetIcon(StatType type)
        {
            return GetStat(type)?.icon;
        }
    }
}