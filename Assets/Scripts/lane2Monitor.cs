using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lane2Monitor : MonoBehaviour
{
    // Start is called before the first frame update
    void Update()
    {
        //Debug.Log(settings.target[2]);
        if (JudgeKey()) settings.toDestroy[2] = settings.target[2];
        else settings.toDestroy[2] = -1;
    }

    bool JudgeKey()
    {
        KeyCode keyToCheck = KeyCode.G;
        return Input.GetKeyDown(keyToCheck);
    }
}
