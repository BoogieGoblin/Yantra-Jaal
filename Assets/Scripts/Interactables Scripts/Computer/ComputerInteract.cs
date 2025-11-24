using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // if using TextMeshPro

public class ComputerInteract : Interactables
{
    [SerializeField] GameObject compScreen;
    [SerializeField] GameObject microprocessor;

    [SerializeField] GameObject connectionfailedText;
    [SerializeField] GameObject checkingText;
    [SerializeField] GameObject detectedText;
    [SerializeField] GameObject uploadingText;
    [SerializeField] GameObject successText;
    [SerializeField] GameObject enterPassText;
    [SerializeField] BoxCollider compPassUI;

    bool textVanish = false;
    bool sequenceStarted = false;


    float delayTime1 = 1.5f;
    float delayTime2 = 3f;
    float delayTime3 = 4.5f;

    private void Start()
    {
        compPassUI.enabled = false;
    }

    protected override void Interact()
    {
        compScreen.SetActive(true);
    }

    private void Update()
    {
        if (compScreen.activeInHierarchy)
        {
            if (compScreen != null && !sequenceStarted)
            {
                if (microprocessor == null)
                {
                    connectionfailedText.SetActive(false);
                    checkingText.SetActive(true);

                    sequenceStarted = true; // Prevent multiple starts
                    StartCoroutine(MpDetected());
                }
            }

        }

    }


    IEnumerator MpDetected()
    {
        yield return new WaitForSeconds(delayTime1);
        detectedText.SetActive(true);

        StartCoroutine(Uploading());
    }

    IEnumerator Uploading()
    {
        yield return new WaitForSeconds(delayTime1);
        uploadingText.SetActive(true);

        StartCoroutine(Success());
    }

    IEnumerator Success()
    {
        yield return new WaitForSeconds(delayTime2);
        successText.SetActive(true);

        textVanish = true;
        StartCoroutine(EnterPass());
    }

    IEnumerator EnterPass()
    {
        yield return new WaitForSeconds(delayTime3);

        if (textVanish != false)
        {
            checkingText.SetActive(false);
            detectedText.SetActive(false);
            uploadingText.SetActive(false);
            successText.SetActive(false);
        }

        enterPassText.SetActive(true);
        gameObject.GetComponent<BoxCollider>().enabled = false;
        compPassUI.enabled = true;
    }


}
