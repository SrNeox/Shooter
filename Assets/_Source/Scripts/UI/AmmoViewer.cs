using TMPro;
using UnityEngine;

namespace _Source.Scripts.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class AmmoViewer : MonoBehaviour
    {
        [SerializeField] private global::_Source.Scripts.Weapon.Weapon _weapon;
        [SerializeField] private TMP_Text _text;

        private void Start()
        {
            UpdateText();

            _weapon.OnFire += UpdateText;
        }

        public void OnDestroy()
        {
            _weapon.OnFire -= UpdateText;
        }

        private void UpdateText()
        {
            _text.text = $"Ammo {_weapon.Ammo}";
        }
    }
}