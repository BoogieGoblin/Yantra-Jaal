using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderStarter : MonoBehaviour
{
    [SerializeField] GameObject spider;
    private void OnTriggerEnter(Collider other)
    {
        spider.SetActive(true);
        Destroy(gameObject);
    }
}
