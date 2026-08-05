using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class changeVolume : MonoBehaviour
{
    // Start is called before the first frame update
    public void changeVolumeBy(int dv)
    {
        if (!(settings.volume + dv < 0 || settings.volume + dv > 100))
        {
            settings.volume += dv;
            settings.SongData.volume = settings.volume;
            string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
            File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
        }
    }
}
