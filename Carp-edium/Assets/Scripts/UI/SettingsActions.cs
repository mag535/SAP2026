using UnityEngine;
using UnityEngine.UI;

namespace Carp {
    public class SettingsActions : MonoBehaviour
    {
        private Slider slider;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            slider = GetComponent<Slider>();
        }

        public void SendChangeCharacterSpeedRequest() {
            EvtSystem.EventDispatcher.Raise<RequestChangeCharacterSpeed>( new
                    RequestChangeCharacterSpeed { newCharacterSpeed = slider.value });
        }

        public void SendChangePunctuationDelayRequest() {
            EvtSystem.EventDispatcher.Raise<RequestChangePunctuationDelay>( new
                    RequestChangePunctuationDelay { newPunctuationDelay = slider.value });
        }
    }
}
