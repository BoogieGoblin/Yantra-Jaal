using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cabinet : Interactables
{
    [SerializeField] GameObject cabinet;
    bool cabinetOpen = false;

    [SerializeField] BoxCollider screwBoxC;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip cabinetSFX;

    private void Start()
    {
        if(screwBoxC != null) 
        {
            screwBoxC.enabled = false;
        }
        
    }
    protected override void Interact()
    {
        audS.PlayOneShot(cabinetSFX);
        

        cabinetOpen = !cabinetOpen;
        cabinet.GetComponent<Animator>().SetBool("IsOpen", cabinetOpen);

        if(screwBoxC != null)
        {
            screwBoxC.enabled = cabinetOpen;
        }
        

    }
}
