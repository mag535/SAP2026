using UnityEngine;
using UnityEngine.UI;

namespace Carp {
    public class PlayerUIControls : MonoBehaviour
    {
        [SerializeField]
        private GameObject inventoryButton;
        [SerializeField]
        private Sprite inventoryDefaultIcon;
        [SerializeField]
        private Sprite inventoryOpenIcon;


        [SerializeField]
        private GameObject notebookButton;
        [SerializeField]
        private Sprite notebookDefaultIcon;
        [SerializeField]
        private Sprite notebookOpenIcon;
        [SerializeField]
        private bool isInventoryOpen;
        private bool isNotebookOpen;

        private void Awake() {
            EvtSystem.EventDispatcher.AddListener<RequestCloseInventory>(HandleCloseInventory);
            EvtSystem.EventDispatcher.AddListener<RequestCloseNotebook>(HandleCloseNotebook);
        }

        private void Start() {
            isInventoryOpen = false;
            isNotebookOpen = false;
        }

        public void ToggleInventory() {
            if (isInventoryOpen) { // close inventory
                isInventoryOpen = false;
                EvtSystem.EventDispatcher.Raise<RequestCloseInventory>(new
                        RequestCloseInventory {});
                Image im = inventoryButton.GetComponent<Image>();
                im.sprite = inventoryDefaultIcon;
            } else { // open inventory
                isInventoryOpen = true;
                EvtSystem.EventDispatcher.Raise<RequestOpenInventory>(new
                        RequestOpenInventory {});

                Image im = inventoryButton.GetComponent<Image>();
                im.sprite = inventoryOpenIcon;
            }
        }

        public void ToggleNotebook() {
            if (isNotebookOpen) { // close
                isNotebookOpen = false;
                EvtSystem.EventDispatcher.Raise<RequestCloseNotebook>(new
                        RequestCloseNotebook {});
                Image im = notebookButton.GetComponent<Image>();
                im.sprite = notebookDefaultIcon;
            } else { // open
                isNotebookOpen = true;
                EvtSystem.EventDispatcher.Raise<RequestOpenNotebookPre>(new
                        RequestOpenNotebookPre {});

                Image im = notebookButton.GetComponent<Image>();
                im.sprite = notebookOpenIcon;
            }
        }

        private void HandleCloseInventory(RequestCloseInventory _) {
            isInventoryOpen = false;
            Image im = inventoryButton.GetComponent<Image>();
            im.sprite = inventoryDefaultIcon;
        }

        private void HandleCloseNotebook(RequestCloseNotebook _) {
            isNotebookOpen = false;
            Image im = notebookButton.GetComponent<Image>();
            im.sprite = notebookDefaultIcon;
        }

        private void OnDestroy() {
            EvtSystem.EventDispatcher.RemoveListener<RequestCloseInventory>(HandleCloseInventory);
            EvtSystem.EventDispatcher.RemoveListener<RequestCloseNotebook>(HandleCloseNotebook);
        }
    }
}
