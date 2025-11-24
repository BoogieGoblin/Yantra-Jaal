using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackyardDoor : Interactables
{
    protected override void Interact()
    {
        SceneManager.LoadScene(4);
    }
}
