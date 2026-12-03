using UnityEngine;

public class ToggleWindow : MonoBehaviour
{
    [SerializeField]
    private GameObject window;

    public void CloseWindow() {
        window.SetActive(false);
    }

    public void OpenWindow() {
        window.SetActive(true);
    }
}
