using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpscarePiano : MonoBehaviour
{
    Jumpscare jumpscareScript;
    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip jumpscare1;

    [SerializeField] GameObject playerCam;
    [SerializeField] FirstPersonMovement playerMousemove;

    float destroyingJumpscare = 2f;

    private void Start()
    {
        playerMousemove.enabled = false;
        playerCam.transform.LookAt(gameObject.transform);
        audS.PlayOneShot(jumpscare1);
        Invoke("DestroyJumpscare", destroyingJumpscare);

    }

    void DestroyJumpscare()
    {
        playerMousemove.enabled = true;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Destroy(jumpscareScript);
    }
}
