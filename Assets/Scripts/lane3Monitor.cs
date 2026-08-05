using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lane3Monitor : MonoBehaviour
{
    // Start is called before the first frame update
    void Update()
    {
        if (JudgeKey()) settings.toDestroy[3] = settings.target[3];
        else settings.toDestroy[3] = -1;
    }

    bool JudgeKey()
    {
        KeyCode keyToCheck = KeyCode.H;
        return Input.GetKeyDown(keyToCheck);
    }
}
