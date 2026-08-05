using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class showResolution : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("当前分辨率: " + Screen.width + " x " + Screen.height);
    }
}
