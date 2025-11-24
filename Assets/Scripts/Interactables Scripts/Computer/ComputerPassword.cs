using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ComputerPassword : Interactables
{

    [SerializeField] TMP_Text typedTextDisplay; // assign in Inspector

    [SerializeField] GameObject passText;
    [SerializeField] GameObject boxUnlockedText;
    [SerializeField] GameObject wrongPassText;

    [SerializeField] GameObject compExitUI;

    [SerializeField] string correctPassword = "godwonthelp";

    [SerializeField] Animator mechanicalBox;

    [SerializeField] FirstPersonMovement playerMovement;

    [SerializeField] SphereCollider magicItem;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip drawerAud;


    string userInput = "";
    bool isTyping = false;
    float delayTime = 0.8f;

    protected override void Interact()
    {
        Invoke("TakePassword", delayTime);
    }

    private void Update()
    {
        if (isTyping)
        {
            foreach (char c in Input.inputString)
            {
                if (c == '\b') // Backspace
                {
                    if (userInput.Length > 0)
                    {
                        userInput = userInput.Substring(0, userInput.Length - 1);
                    }
                }
                else if (c == '\n' || c == '\r') // Enter key
                {
                    wrongPassText.SetActive(false);
                    boxUnlockedText.SetActive(false);
                    CheckPassword(); // This function checks the input
                }
                else
                {
                    userInput += c;
                }

                typedTextDisplay.text = userInput;
            }
        }

        if(Input.GetKeyDown(KeyCode.Tab))
        {
            playerMovement.isDisable = false;
           
            compExitUI.SetActive(false);
            passText.SetActive(false);
            gameObject.GetComponent<BoxCollider>().enabled = true;
        }
    }

    void TakePassword()
    {
        if (!passText.activeInHierarchy)
        {
            passText.SetActive(true);
            compExitUI.SetActive(true);
            playerMovement.isDisable = true;
            gameObject.GetComponent<BoxCollider>().enabled = false;
        }

        // Now allow typing
        isTyping = true;
        userInput = "";
        typedTextDisplay.text = ""; // clear any old text
    }

    void CheckPassword()
    {
        if (userInput.ToLower() == correctPassword)
        {
            mechanicalBox.SetBool("IsOpen", true);
            audS.PlayOneShot(drawerAud);
            boxUnlockedText.SetActive(true);
            magicItem.enabled = true;
            gameObject.layer = default;
            // Do something, like turn on something or play sound
        }
        else
        {
            wrongPassText.SetActive(true);
            // Optional: show error message or shake screen
        }

        userInput = "";
        typedTextDisplay.text = "";
    }
}
