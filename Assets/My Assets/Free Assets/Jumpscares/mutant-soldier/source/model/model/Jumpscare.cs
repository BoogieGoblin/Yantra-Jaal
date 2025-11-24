using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jumpscare : MonoBehaviour
{

    [SerializeField] GameObject pianoKeys;
    [SerializeField] GameObject jumpscareModel;

    void Update()
    {
        if(pianoKeys == null)
        {
            if(jumpscareModel != null)
            {
                jumpscareModel.SetActive(true);
            }
            
        }
        
    }
}
