using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyItem : Interactables
{
    AudioSource keyPickedAud;
    MeshRenderer keyVisible;
    BoxCollider keyCollider;
    private void Start()
    {
        keyPickedAud = GetComponent<AudioSource>();
        keyVisible = GetComponent<MeshRenderer>();
        keyCollider = GetComponent<BoxCollider>();
    }

    protected override void Interact()
    {
        if(!keyPickedAud.isPlaying)
        {
            keyPickedAud.Play();
        }
        
        keyVisible.enabled = false;
        keyCollider.enabled = false;
        Invoke("KeyPicked", 1.5f);
    }

    void KeyPicked()
    {
        
        Destroy(gameObject);
    }
}
