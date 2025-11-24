using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLantern : MonoBehaviour
{
    [SerializeField] GameObject light;
    [SerializeField] GameObject showLantern;
    [SerializeField] GameObject lantern;

    [SerializeField] GameObject keyHint;

    float destroyDelay = 2f;


    private void Start()
    {
        light.SetActive(false);
        showLantern.SetActive(false);
    }

    private void Update()
    {
        if (lantern == null || !lantern.activeSelf)
        {
            LanternText();

            if (Input.GetKeyDown(KeyCode.F))
            {
                light.SetActive(!light.activeSelf);
                showLantern.SetActive(!showLantern.activeSelf);
            }
            
        }
    }

   void LanternText()
    {
        if(keyHint != null)
        {
            keyHint.SetActive(true);
            Invoke("DestroyHint", destroyDelay);
        }
        
    }

    void DestroyHint()
    {
        if(keyHint != null)
        {
            Destroy(keyHint);
        }
        
    }   
}
