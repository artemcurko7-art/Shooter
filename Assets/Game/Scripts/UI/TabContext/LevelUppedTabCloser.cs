using System;
using Game.Scripts.MV.GlobalLevelContext.Upped;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.TabContext
{
    public class LevelUppedTabCloser : MonoBehaviour
    {
        [SerializeField] private DisplayLevelUpped _display;
        [SerializeField] private Button _button;

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            _display.gameObject.SetActive(false);
        }
    }
}