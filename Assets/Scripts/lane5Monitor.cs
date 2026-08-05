using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lane5Monitor : MonoBehaviour
{
    // Start is called before the first frame update
    void Update()
    {
        if (JudgeKey()) settings.toDestroy[5] = settings.target[5];
        else settings.toDestroy[5] = -1;
    }

    bool JudgeKey()
    {
        KeyCode keyToCheck = KeyCode.Space;
        return Input.GetKeyDown(keyToCheck);
    }
}
