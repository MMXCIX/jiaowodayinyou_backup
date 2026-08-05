using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class scoreShower : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;

    void Update()
    {
        textDisplay.text = "SCORE " + ((int)settings.score).ToString("D7");
    }
}
