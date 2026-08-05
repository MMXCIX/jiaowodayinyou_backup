using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class showHitStatus : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;

    void Update()
    {
        textDisplay.text = settings.hitStatus;
        switch (settings.hitStatus)
        {
            case "PERFECT":
                textDisplay.color = new Color(1, 215f / 255f, 0);
                break;

            case "Perfect":
                textDisplay.color = new Color(152f / 255f, 251f / 255f, 152f / 255f); 
                break;

            case "Good":
                textDisplay.color = new Color(135f / 255f, 206f / 255f, 235f / 255f); 
                break;

            case "bad":
                textDisplay.color = Color.red;
                break;

            default:
                textDisplay.color = Color.gray;
                break;
        }
    }
}
