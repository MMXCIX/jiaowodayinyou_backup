using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;

public class usefuls
{
    public float precisehit;
    public float origstart;
    public float actualstart;
    public float end;
    public int lane;
    public int nextInSameLane;
}
public static class settings
{
    public static SongData SongData;

    //load perferences
    public static float speed;
    public static float offset;
    public static int volume;


    public static float score;
    public static int[] typesOfHits = new int[10]; // 0 = miss, 1 = bad, 2 = good, 3 = perfect, 4 = PERFECT
    public static int numOfNotes;
    public static bool effectsOnOff;
    public static float timing;
    public static string hitStatus;
    public static float bpm;
    public static usefuls[] J;
    public static int[] toDestroy = new int[10];
    public static int[] target = new int[10];
    public static float marker;
    public static Stopwatch gameTimer;
    public static int combo;
    public static int levelNumber;
    public static int maxCombo;
    public static void initiate()
    {
        effectsOnOff = true;
        string path = Path.Combine(Application.streamingAssetsPath, "songList.json");
        string json = File.ReadAllText(path);
        SongData = JsonUtility.FromJson<SongData>(json);

        speed = SongData.noteSpeed;
        UnityEngine.Debug.Log("speed: " + SongData.noteSpeed);
        offset = SongData.offset;
        UnityEngine.Debug.Log("Offset: " + SongData.offset);
        volume = SongData.volume;
        UnityEngine.Debug.Log("volume: " + SongData.volume);
    }
    // Start is called before the first frame update
    public static float getSpeed()
    {
        return speed;
    }
    public static void loadUsefulInfo(ChartData chart)
    {
        timing = 0f;
        score = 0;
        combo = 0;
        maxCombo = 0;
        hitStatus = "";
        for(int i=0; i<typesOfHits.Length; i++)
        {
            typesOfHits[i] = 0;
            toDestroy[i] = -1;
            target[i] = -1;
        }
        J = new usefuls[chart.notes.Count];
        numOfNotes = J.Length;
        bpm = chart.bpm;
        float beatLength = 60f / bpm;
        int[] rnisl = new int[6];
        for (int i = 0; i < 6; i++) {
            rnisl[i] = -1;
        } //UnityEngine.Debug.Log("line 41 successfully run");
        for (int i = chart.notes.Count - 1; i >= 0; i--)
        {
            J[i] = new usefuls();
            noteData temp = chart.notes[i]; //UnityEngine.Debug.Log("line 43 successfully run");
            int nowLane = temp.lane; //UnityEngine.Debug.Log("line 44 successfully run");
            J[i].lane = nowLane;
            float htime = beatLength * (temp.beat - 1 + (float)temp.pn / (float)temp.pd);// UnityEngine.Debug.Log("line 45 successfully run");
            J[i].precisehit = htime;
            //J[i].end = htime + 0.2f; //UnityEngine.Debug.Log("line 46 successfully run");
            J[i].nextInSameLane = rnisl[nowLane];
            rnisl[nowLane] = i;
        }
        for(int i=1; i<=5; i++)
        {
            target[i] = rnisl[i];
        }
    }
    public static void reqForStartTimer()
    {
        gameTimer = new Stopwatch();
        gameTimer.Start();
    }
    public static void calcScore() // good 75%, perfect 100%£¬ PERFECT 105%
    {
        score = typesOfHits[2] * 1.0f / numOfNotes * 0.75f + typesOfHits[3] * 1.0f / numOfNotes + typesOfHits[4] * 1.0f / numOfNotes * 1.05f;
        score *= 1000000;
    }
}
