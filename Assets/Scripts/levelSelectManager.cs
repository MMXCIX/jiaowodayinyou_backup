using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class levelSelectManager : MonoBehaviour
{
    public Transform contentPanel;
    public GameObject buttonPrefab;
    
    public string evaluate(float toEv)
    {
        int temp = (int)toEv;
        if (temp >= 1025000) return "S+";
        else if (temp >= 1000000) return "S";
        else if (temp >= 980000) return "A+";
        else if (temp >= 950000) return "A";
        else if (temp >= 920000) return "A-";
        else if (temp >= 880000) return "B+";
        else if (temp >= 840000) return "B";
        else if (temp >= 800000) return "B-";
        else if (temp >= 750000) return "C+";
        else if (temp >= 700000) return "C";
        else if (temp >= 600000) return "C-";
        else if (temp >= 500000) return "D";
        else return "F";
    }

    // Start is called before the first frame update
    void Start()
    {
        settings.initiate();
        
        if (settings.SongData.songs == null)
        {
            Debug.Log("incorrect json file read");
        }

        foreach (Song song in settings.SongData.songs)
        {
            GameObject btn = Instantiate(buttonPrefab, contentPanel);
            btn.GetComponent<RectTransform>().sizeDelta = new Vector2(500f, 80f);
            TMP_Text text = btn.transform.Find("LevelData").GetComponent<TMP_Text>();
            text.text = "[Lv. " + song.LV + "] " + song.name + " - " + song.artist + "\n\t" + evaluate(song.highScore) + "\t" + ((int)song.highScore).ToString("D7");
            text.fontSize = 13f;
            btn.transform.Find("LevelData").GetComponent<TMP_Text>().text = text.text;
            //btn.transform.Find("Cover").GetComponent<Image>().sprite = data.coverImage;
            btn.GetComponent<Button>().onClick.AddListener(() => {
                
                PlayerPrefs.SetInt("LevelToLoad", song.ID);
                UnityEngine.SceneManagement.SceneManager.LoadScene("GamePlay");
            });
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
