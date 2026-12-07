using TMPro;
using UnityEngine;

namespace Game.Scripts.MV.Counter
{
    public abstract class CounterText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        protected void OnValueChanged(int value)
        {
            _text.text = value.ToString();
        }
    }
}