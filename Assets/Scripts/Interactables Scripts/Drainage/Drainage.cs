using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drainage : Interactables
{
    // Start is called before the first frame update
    [SerializeField] GameObject crowbar;
    [SerializeField] GameObject buttonWm;

    [SerializeField] BoxCollider buttonCollider;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip itemReqAud;

    private void Start()
    {
        buttonWm.SetActive(false);
        buttonCollider.enabled = false;
    }

    protected override void Interact()
    {
        if(crowbar == null)
        {
            
            Invoke("ButtonFound", 0.5f);
            
            
        }

        else
        {
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            } 
            
        }
    }

    void ButtonFound()
    {
        buttonWm.SetActive(true);
        buttonCollider.enabled = true;
        OhoTagChange();
    }

    void OhoTagChange()
    {

        gameObject.layer = 0;
        
    }
}
