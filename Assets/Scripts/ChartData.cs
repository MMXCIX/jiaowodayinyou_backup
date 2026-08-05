using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//public class ChartData : MonoBehaviour
//{
//    // Start is called before the first frame update
//    void Start()
//    {
        
//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}

[Serializable]
public class ChartData
{
    public string title;
    public float bpm;
    public float duration;
    public List<noteData> notes;
}

[Serializable]
public class noteData
{
    public int lane;
    public int beat;
    public int pn;
    public int pd;
}
