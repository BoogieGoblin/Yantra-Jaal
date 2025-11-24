using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlierInteract : Interactables
{
    [SerializeField] GameObject screw;
    [SerializeField] BoxCollider plierBox;
    [SerializeField] GameObject lights;
    [SerializeField] AudioSource audS; // The AudioSource on the pliers
    [SerializeField] AudioSource persistentAudioSource; // Reference to AudioSource on AudioManager
    [SerializeField] AudioClip pickPlier;
    [SerializeField] AudioClip itemReqAud;
    [SerializeField] AudioClip lightFlicker;

    float delayLightsOut = 1.5f;

    protected override void Interact()
    {
        if (screw == null)
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(pickPlier);
            }
            gameObject.GetComponent<MeshRenderer>().enabled = false;
            plierBox.enabled = false;
            if (persistentAudioSource != null)
            {
                persistentAudioSource.PlayOneShot(lightFlicker);
            }
            else
            {
                Debug.LogWarning("persistentAudioSource is not assigned in PlierInteract!");
            }
            Invoke("LightsOut", delayLightsOut);
        }
        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            }
        }
    }

    void LightsOut()
    {
        lights.SetActive(false);
        Destroy(gameObject);
    }
}