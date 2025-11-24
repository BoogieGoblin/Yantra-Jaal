using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackyardDoorCam : MonoBehaviour
{
    public GameObject backyardCam;

    public void CameraActive()
    {
        backyardCam.SetActive(true);
    }

    public void CameraDeactive()
    {
        backyardCam.SetActive(false);
    } 
}
