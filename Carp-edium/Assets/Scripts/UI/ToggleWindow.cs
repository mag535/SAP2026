using UnityEngine;
using UnityEngine.EventSystems;

public class ToggleWindow : MonoBehaviour
{
    [SerializeField]
    private GameObject window;
    [SerializeField]
    private GameObject firstSelected;

    [SerializeField]
    private GameObject previousFirstSelection;

    public void CloseWindow() {
        EventSystem.current.SetSelectedGameObject(previousFirstSelection);
        window.SetActive(false);
    }

    public void OpenWindow() {
        window.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
}
