using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayKeys : Interactables
{
    [SerializeField] GameObject pianoUI;

    private void Start()
    {
        if(pianoUI != null)
        {
            pianoUI.SetActive(false);
        }
        
    }

    protected override void Interact()
    {
        if(pianoUI != null)
        {
            pianoUI.SetActive(true);
        }
        
    }

}
