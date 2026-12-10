using Game.Scripts.GameCoreContext.Paused;
using Game.Scripts.GameCoreContext.Paused.Type;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GameCoreContext.Resumed
{
    public class GameCoreResumedButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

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
            GamePaused.Set(GamePausedType.Play);
        }
    }
}