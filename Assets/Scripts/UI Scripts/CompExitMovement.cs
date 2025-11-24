using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompExitMovement : MonoBehaviour
{
    [SerializeField] FirstPersonMovement moveScript;
    void OnEnable()
    {
        moveScript.isDisable = true;
    }

    private void OnDisable()
    {
        moveScript.isDisable = false;
    }
}
