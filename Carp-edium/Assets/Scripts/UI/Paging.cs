using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Paging : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> pages = new List<GameObject>();
    [SerializeField]
    private int currentPageIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPageIndex = 0;
        foreach( Transform child in gameObject.transform ) {
            if (child.gameObject.name.Contains("Page ")) {
                pages.Add(child.gameObject);
            }
        }
    }

    public void GoToNextPage() {
        int previousPageIndex = currentPageIndex;

        currentPageIndex++;
        if (currentPageIndex >= pages.Count) {
            currentPageIndex = 0;
        }

        DisplayPage(previousPageIndex);
    }

    public void GoToPreviousPage() {
        int previousPageIndex = currentPageIndex;

        currentPageIndex--;
        if (currentPageIndex < 0) {
            currentPageIndex = pages.Count-1;
        }

        DisplayPage(previousPageIndex);
    }

    private void DisplayPage(int previousPageIndex) {
        pages[previousPageIndex].SetActive(false);
        pages[currentPageIndex].SetActive(true);
    }
}
