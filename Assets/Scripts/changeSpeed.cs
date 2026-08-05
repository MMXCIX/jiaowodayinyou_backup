using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class changeSpeed : MonoBehaviour
{
    public void changeSpeedBy(float dv)
    {
        if (!(settings.speed + dv < 1 || settings.speed + dv > 100))
        {
            settings.speed += dv;
            settings.SongData.noteSpeed = settings.speed;
            string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
            File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
        }
    }
}
