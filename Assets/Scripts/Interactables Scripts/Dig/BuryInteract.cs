using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuryInteract : Interactables
{
    [SerializeField] GameObject dollItem;
    [SerializeField] GameObject handDoll;

    float destroyDelay = 1f;
    protected override void Interact()
    {
        ShowBury();
    }

    void ShowBury()
    {
        handDoll.SetActive(false);
        dollItem.SetActive(true);
        gameObject.GetComponent<MeshCollider>().enabled = false;
        gameObject.GetComponent<MeshRenderer>().enabled = false;

        Invoke("DeleteDirt", destroyDelay);
    }

    void DeleteDirt()
    {
        Destroy(gameObject);
    }
}
