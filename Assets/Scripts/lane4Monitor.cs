using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lane4Monitor : MonoBehaviour
{
    // Start is called before the first frame update
    void Update()
    {
        if (JudgeKey()) settings.toDestroy[4] = settings.target[4];
        else settings.toDestroy[4] = -1;
    }

    bool JudgeKey()
    {
        KeyCode keyToCheck = KeyCode.J;
        return Input.GetKeyDown(keyToCheck);
    }
}
