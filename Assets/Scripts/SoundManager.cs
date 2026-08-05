using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class soundManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip[] levelTracks;
    double startTime;

    void Start()
    {
        int currentLevelID = PlayerPrefs.GetInt("LevelToLoad");
        //PlayLevelTrack(currentLevelID);
    }
    //public void PlayLevelTrack(int level)
    //{
    //    //musicSource.volume = settings.volume * 1.0f / 100;
    //    musicSource.clip = levelTracks[level];
    //    startTime = AudioSettings.dspTime + 5;
    //    musicSource.PlayScheduled(startTime);
    //}
}