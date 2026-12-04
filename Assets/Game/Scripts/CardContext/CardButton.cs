using Game.Scripts.CardContext.Type;
using Game.Scripts.Service.Card;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Scripts.CardContext.ButtonContext
{
    public class CardButton : MonoBehaviour
    {
        [SerializeField] private Button _button;

        private CardType _type;
        private CardService _service;
        
        [Inject]
        public void Construct(CardService service) // test
        {
            _service = service;
        }

        public void Initialize(CardType type)
        {
            _type = type;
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
            _service.Select(_type);
        }
    }
}