using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class changeOffset : MonoBehaviour
{
    // Start is called before the first frame update
    public void changeOffsetBy(float dt)
    {
        if (!(settings.offset + dt < -1 || settings.offset + dt > 1))
        {
            settings.offset += dt;
            settings.SongData.offset = settings.offset;
            string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
            File.WriteAllText(path, JsonUtility.ToJson(settings.SongData, true));
        }
    }
}
