using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class backToDefault : MonoBehaviour
{
    public void startChanging()
    {
        settings.offset = 0;
        settings.speed = 30;
        settings.volume = 100;
        settings.SongData.offset = 0;
        settings.SongData.noteSpeed = 30;
        settings.SongData.volume = 100;
        string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
        File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
        SceneManager.LoadScene("Settings");
    }

    public void ultimateChanging()
    {
        startChanging();
        foreach (Song song in settings.SongData.songs)
        {
            song.highScore = 0;
        }
        string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
        File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
    }
}
