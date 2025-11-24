using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodPot : Interactables
{
    [SerializeField] VisibleMagicItem magicItemScript;
    [SerializeField] GameObject enemy;
    [SerializeField] GameObject magicDoll;
    public int ritualDollActive = 0; 
    float delayActivation = 1f;

    protected override void Interact()
    {
        if(magicDoll != null && magicItemScript.isDollVisible == 1)
        {
            magicDoll.SetActive(false);
            Invoke("DollActivation", delayActivation);
        }
    }

    void DollActivation()
    {
        magicDoll.SetActive(true);
        magicDoll.GetComponent<Renderer>().material.color = Color.red;
        ritualDollActive = 1;
        enemy.layer = LayerMask.NameToLayer("Interactable");
    }

}
