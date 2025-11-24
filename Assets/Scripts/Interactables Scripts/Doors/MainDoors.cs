using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainDoors : Interactables
{

    protected override void Interact()
    {
        SceneManager.LoadScene(2);
    }
}
