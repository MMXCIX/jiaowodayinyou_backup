using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShowOffset : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    // Start is called before the first frame update
    void Update()
    {
        if(settings.offset <= 0) textDisplay.text = (settings.offset * 1000).ToString("F0") + "ms";
        else textDisplay.text = "+" + (settings.offset * 1000).ToString("F0") + "ms";
    }
}
