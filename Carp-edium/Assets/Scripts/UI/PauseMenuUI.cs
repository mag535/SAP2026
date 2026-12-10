using UnityEngine;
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
            menu.SetActive(gameIsPaused);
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
            menu.SetActive(gameIsPaused);
            EventSystem.current.SetSelectedGameObject(firstFocusedButton);
            EvtSystem.EventDispatcher.Raise<RequestPauseGame>( new RequestPauseGame {});
        }
        
        private void Close() {
            gameIsPaused = false;
            menu.SetActive(gameIsPaused);
            EventSystem.current.SetSelectedGameObject(null);
            EvtSystem.EventDispatcher.Raise<RequestResumeGame>( new RequestResumeGame {});
        }

        void OnDestroy() {
            EvtSystem.EventDispatcher.RemoveListener<TogglePauseMenu>(HandleToggleMenu);
        }
    }
}
