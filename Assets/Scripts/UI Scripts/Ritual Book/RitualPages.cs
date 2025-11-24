using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RitualPages : MonoBehaviour
{
    FirstPersonMovement movementScript;

    [SerializeField] private List<GameObject> pages;
    [SerializeField] private GameObject nextImage;
    [SerializeField] private GameObject backImage;
    [SerializeField] private GameObject exitImage;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip pageFlip;
    [SerializeField] AudioClip bookSFX;

    private int currentPage = 0;

    private void Start()
    {
        audS.PlayOneShot(bookSFX);
        movementScript = FindAnyObjectByType<FirstPersonMovement>();
        UpdatePages();
    }

    private void Update()
    {
        movementScript.isDisable = true;
        if (Input.GetKeyDown(KeyCode.D))
        {
            if(!audS.isPlaying && currentPage != 5)
            {
                audS.PlayOneShot(pageFlip);
            }

            if (currentPage < pages.Count - 1)
            {
                currentPage++;
                UpdatePages();
            }
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            if (!audS.isPlaying && currentPage != 0)
            {
                audS.PlayOneShot(pageFlip);
            }

            if (currentPage > 0)
            {
                currentPage--;
                UpdatePages();
            }
        }
        else if (Input.GetKeyDown(KeyCode.E) && currentPage == pages.Count - 1)
        {
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(bookSFX);
            }

            movementScript.isDisable = false;
            Destroy(gameObject);
        }
    }

    private void UpdatePages()
    {
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(i == currentPage);
        }

        nextImage.SetActive(currentPage < pages.Count - 1);
        backImage.SetActive(currentPage > 0);
        exitImage.SetActive(currentPage == pages.Count - 1);
    }
}