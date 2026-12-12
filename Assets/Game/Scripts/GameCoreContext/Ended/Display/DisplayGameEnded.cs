using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GameCoreContext.Ended.Display
{
    public class DisplayGameEnded : MonoBehaviour
    {
        [SerializeField] private Image _title;
        [SerializeField] private Image _background;
        [SerializeField] private TMP_Text _map;
        [SerializeField] private Sprite[] _characters;

        public void Initialize(Sprite title, Sprite background, string map, int level, Sprite[] characters)
        {
            _title.sprite = title;
            _background.sprite = background;
            _map.text = $"{map} {level}";
        }
    }
}