using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class SongData
{
    public int volume;
    public float noteSpeed;
    public float offset;
    public List<Song> songs;
}

[System.Serializable]
public class Song
{
    public int ID;
    public string name;
    public string artist;
    public int LV;
    public float highScore;
}
