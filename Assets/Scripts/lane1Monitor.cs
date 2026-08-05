using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class lane1Monitor : MonoBehaviour
{
    // Start is called before the first frame update
    // Update is called once per frame
    void Update()
    {
        if (JudgeKey()) settings.toDestroy[1] = settings.target[1];
        else settings.toDestroy[1] = -1;
    }

    bool JudgeKey()
    {
        KeyCode keyToCheck = KeyCode.F;
        return Input.GetKeyDown(keyToCheck);
    }
}
