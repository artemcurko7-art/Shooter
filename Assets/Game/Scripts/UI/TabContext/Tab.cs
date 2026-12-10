using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Scripts.UI.TabContext
{
    public abstract class Tab : MonoBehaviour
    {
        [SerializeField] private Button _button;
        
        [field: SerializeField] protected List<TabView> Views { get; private set; }
        protected TabView[] CommonViews; // test в дальнейшем подругому написать

        [Inject]
        public void Construct(TabView[] views)
        {
            CommonViews = views;
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        protected virtual void OnClick()
        {
            foreach (var view in CommonViews)
            {
                if (!view)
                    continue;

                view.Clear();
            }
        }
    }
}