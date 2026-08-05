using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class volumeShower : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    // Start is called before the first frame update
    void Update()
    {
        textDisplay.text = settings.volume.ToString("D") + "%";
    }
}
