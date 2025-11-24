using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float distance = 3f;

    [SerializeField] private LayerMask mask;

    private PlayerUI playerUI;
    // Start is called before the first frame update
    void Start()
    {
        playerUI = GetComponent<PlayerUI>();
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.UpdateText(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        RaycastHit hitInfo;
        if(Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            if(hitInfo.collider.GetComponent<Interactables>() != null)
            {
                Interactables interactables = hitInfo.collider.GetComponent<Interactables>();
                playerUI.UpdateText(interactables.promptMessage);
                if(Input.GetKeyDown(KeyCode.E))
                {
                    interactables.BaseInteract();
                }
            }
        }
    }
}
