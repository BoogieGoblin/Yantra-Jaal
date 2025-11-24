using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicItemHint : MonoBehaviour
{
    [SerializeField] GameObject textHint;
    [SerializeField] GameObject ritualBook;
    float waitingTime = 4f;
    float beforewait = 1.8f;
    // Start is called before the first frame update
    void Update()
    {
        if(ritualBook == null)
        {
            Invoke("DelayActive", beforewait);
        }
        
    }

    void DelayActive()
    {
        StartCoroutine(ActivatingHint());
    }

    IEnumerator ActivatingHint()
    {
        textHint.SetActive(true);
        yield return new WaitForSeconds(waitingTime);
        Destroy(textHint);
        Destroy(gameObject);
    }
}
