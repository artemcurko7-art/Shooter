using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.ResourceContext
{
    public class ResourceView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _valueText;
        
        public void Initialize(Sprite icon, int value, float width, float height)
        {
            _icon.sprite = icon;
            Initialize(value);
            _icon.rectTransform.sizeDelta = new Vector2(width, height);
        }

        public void Initialize(int value)
        {
            _valueText.text = value.ToString();
        }
    }
}