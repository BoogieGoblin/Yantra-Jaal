using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroSlides : MonoBehaviour
{
    public List<Image> uiImages = new List<Image>(); // Add images in Inspector
    public Button previousButton; // Assign in Inspector

    private int currentIndex = 0;

    void Start()
    {
        ShowImage(currentIndex);
        UpdatePreviousButtonState();
    }

    public void ShowNextImage()
    {
        uiImages[currentIndex].gameObject.SetActive(false);
        currentIndex++;

        if (currentIndex >= uiImages.Count)
        {
            SceneManager.LoadScene(1);
            return;
        }

        ShowImage(currentIndex);
        UpdatePreviousButtonState();
    }

    public void ShowPreviousImage()
    {
        if (currentIndex > 0)
        {
            uiImages[currentIndex].gameObject.SetActive(false);
            currentIndex--;
            ShowImage(currentIndex);
            UpdatePreviousButtonState();
        }
    }

    private void ShowImage(int index)
    {
        uiImages[index].gameObject.SetActive(true);
    }

    private void UpdatePreviousButtonState()
    {
        if (previousButton != null)
            previousButton.gameObject.SetActive(currentIndex > 0); // Hide completely if on first image
    }
}
