using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightsClue : MonoBehaviour
{
    [SerializeField] GameObject lightsHint;

    float waitingTime = 4f;

    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(ActivatingHint());
    }

    IEnumerator ActivatingHint()
    {
        lightsHint.SetActive(true);
        yield return new WaitForSeconds(waitingTime);
        Destroy(lightsHint);
        Destroy(gameObject);
    }

}
