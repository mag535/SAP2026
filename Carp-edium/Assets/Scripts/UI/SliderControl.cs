using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Carp {
    public class SliderControl : MonoBehaviour
    {
        [SerializeField]
        private Slider slider;
        [SerializeField]
        private float step = 5;

        public void IncreaseValue() {
            slider.value += step;
        }

        public void DecreaseValue() {
            slider.value -= step;
        }
    }
}
