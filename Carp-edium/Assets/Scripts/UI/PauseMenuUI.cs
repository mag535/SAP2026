using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Carp {
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField]
        private GameObject menu;
        [SerializeField]
        private GameObject firstFocusedButton;

        private bool gameIsPaused;

        void Awake() {
            EvtSystem.EventDispatcher.AddListener<TogglePauseMenu>(HandleToggleMenu);
        }

        void Start()
        {
            gameIsPaused = false;
        }

        void HandleToggleMenu(TogglePauseMenu _) {
            if (gameIsPaused) {
                Close();
            } else {
                Open();
            }
        }

        private void Open() {
            gameIsPaused = true;
            
            var panelCG = menu.GetComponent<CanvasGroup>();
            panelCG.alpha = 1f;
            panelCG.blocksRaycasts = gameIsPaused;
            panelCG.interactable = gameIsPaused;

            //EventSystem.current.SetSelectedGameObject(firstFocusedButton);
            EvtSystem.EventDispatcher.Raise<RequestPauseGame>( new RequestPauseGame {});
        }
        
        private void Close() {
            gameIsPaused = false;
            
            var panelCG = menu.GetComponent<CanvasGroup>();
            panelCG.alpha = 0f;
            panelCG.blocksRaycasts = gameIsPaused;
            panelCG.interactable = gameIsPaused;

            //EventSystem.current.SetSelectedGameObject(null);
            EvtSystem.EventDispatcher.Raise<RequestResumeGame>( new RequestResumeGame {});
        }

        void OnDestroy() {
            EvtSystem.EventDispatcher.RemoveListener<TogglePauseMenu>(HandleToggleMenu);
        }
    }
}
