using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class gameOverTextManager : MonoBehaviour
{
    public TextMeshProUGUI clearOrFail;
    public TextMeshProUGUI score;
    public TextMeshProUGUI rank;
    public TextMeshProUGUI PERFECT;
    public TextMeshProUGUI Perfect;
    public TextMeshProUGUI Good;
    public TextMeshProUGUI bad;
    public TextMeshProUGUI miss;
    public TextMeshProUGUI levelTitle;
    public TextMeshProUGUI maxCombo;
    public TextMeshProUGUI newBest;
    // Start is called before the first frame update
    void Start()
    {
        if (settings.typesOfHits[4] + settings.typesOfHits[3] == settings.numOfNotes)
        {
            maxCombo.color = Color.yellow;
            maxCombo.text = settings.maxCombo.ToString("D") + "  ALL PERFECT";
        }
        else if (settings.maxCombo == settings.numOfNotes)
        {
            maxCombo.color = new Color(135f / 255f, 206f / 255f, 235f / 255f);
            maxCombo.text = settings.maxCombo.ToString("D") + "  FULL COMBO";
        }
        else maxCombo.text = settings.maxCombo.ToString("D");
        levelTitle.text = settings.SongData.songs[settings.levelNumber].name;
        clearOrFail.text = settings.score > 600000 ? "CLEAR!" : "FAILED...";
        score.text = ((int)settings.score).ToString("D7");
        int temp = (int)settings.score;
        if (temp >= 1025000) rank.text = "S+";
        else if (temp >= 1000000) rank.text = "S";
        else if (temp >= 980000) rank.text = "A+";
        else if (temp >= 950000) rank.text = "A";
        else if (temp >= 920000) rank.text = "A-";
        else if (temp >= 880000) rank.text = "B+";
        else if (temp >= 840000) rank.text = "B";
        else if (temp >= 800000) rank.text = "B-";
        else if (temp >= 750000) rank.text = "C+";
        else if (temp >= 700000) rank.text = "C";
        else if (temp >= 600000) rank.text = "C-";
        else if (temp >= 500000) rank.text = "D";
        else rank.text = "F";
        PERFECT.text = (settings.typesOfHits[4]).ToString("D");
        Perfect.text = (settings.typesOfHits[3]).ToString("D");
        Good.text = (settings.typesOfHits[2]).ToString("D");
        bad.text = (settings.typesOfHits[1]).ToString("D");
        miss.text = (settings.typesOfHits[0]).ToString("D");
        if (settings.score > settings.SongData.songs[settings.levelNumber].highScore)
        {
            settings.SongData.songs[settings.levelNumber].highScore = settings.score;
            newBest.text = "NEW BEST";
            string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
            File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
        }
        else
        {
            newBest.text = "";
        }
    }

}
