using Game.Scripts.GameCoreContext.Paused.Type;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GameCoreContext.Paused
{
    [RequireComponent(typeof(Button))]
    public class GameCorePausedButton : MonoBehaviour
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
            GamePaused.Set(GamePausedType.Pause);
        }
    }
}