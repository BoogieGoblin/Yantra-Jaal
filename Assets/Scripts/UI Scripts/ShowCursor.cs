using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCursor : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = true;  // Show the cursor
        Cursor.lockState = CursorLockMode.None; // Unlock cursor
    }
}
