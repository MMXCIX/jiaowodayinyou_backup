using UnityEngine;
using TMPro;

public class ShowVariable : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;

    void Update()
    {
        textDisplay.text = settings.speed.ToString("F0");
    }
}
