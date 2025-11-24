using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicBook : Interactables
{
    [SerializeField] GameObject magicItems;
    [SerializeField] GameObject ritualUI;
    // Start is called before the first frame update
    void Start()
    {
        magicItems.SetActive(false);
    }

    protected override void Interact()
    {
        ritualUI.SetActive(true);
        magicItems.SetActive(true);

    }

    private void Update()
    {
        if(ritualUI == null)
        {
            Destroy(gameObject);
        }

    }

    

}