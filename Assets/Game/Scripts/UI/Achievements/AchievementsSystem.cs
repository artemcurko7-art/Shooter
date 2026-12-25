using Game.Scripts.UI.TabContext;
using UnityEngine;

namespace Game.Scripts.UI.Achievements
{
    public class AchievementsSystem : MonoBehaviour
    {
        [SerializeField] private AchieveData _data;
        [SerializeField] private AchieveBar _barPrefab;
        [SerializeField] private RectTransform _container;
        [SerializeField] private TabView _tabView;

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            foreach (var achieve in _data.Achieves)
            {
                var bar = Instantiate(_barPrefab, _container);
                bar.Init(achieve,_tabView);
                bar.UpdateVisual();
            }
        }
    }
}