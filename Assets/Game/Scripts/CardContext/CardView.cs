using Game.Scripts.CardContext.ButtonContext;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Configs.CardContext;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.CardContext
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] private CardButton _button;
        [SerializeField] private CardStar[] _stars;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _description;
        
        public void Initialize(CardConfig config, string name, Sprite icon, string description, int level)
        {
            _button.Initialize(config);
            _name.text = name;
            _icon.sprite = icon;
            _description.text = description;
            
            HandleStars(level);
        }

        private void HandleStars(int level)
        {
            for (int i = 0; i < _stars.Length; i++)
            {
                if (i + 1 <= level)
                {
                    _stars[i].Level.gameObject.SetActive(true);
                    continue;
                }

                _stars[i].NextLevel.gameObject.SetActive(true);
                
                return;
            }
        }
    }
}