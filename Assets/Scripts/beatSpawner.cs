using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class beatSpawner : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip[] levelTracks;
    //public static SoundManager Instance;
    double startTime;
    public GameObject beat; 
    public GameObject criticalBeat;
    public static float[] lanePositions = new float[10];
    public int currentNoteID = 0;
    public float audioLength;
    // Start is called before the first frame update
    void Start()
    {
        lanePositions[1] = -1.8f;
        lanePositions[2] = -0.6f;
        lanePositions[3] = 0.6f;
        lanePositions[4] = 1.8f;
        lanePositions[5] = 0;
        currentNoteID = 0;
        int currentLevelID = PlayerPrefs.GetInt("LevelToLoad");
        UnityEngine.Debug.Log("currentLevelID is: " +  currentLevelID);
        settings.levelNumber = currentLevelID;
        StartCoroutine(StartSpawn(currentLevelID));
        //musicSource.clip = null;
        //PlayLevelTrack(currentLevelID);

    }
    public void SpawnNote(int lane, int index)
    {
        Vector3 spawnPos = new Vector3(lanePositions[lane], 0, (4.8f + settings.offset) * settings.getSpeed());
        //UnityEngine.Debug.Log(spawnPos);
        if(lane == 5)
        {
            GameObject newBeat = Instantiate(criticalBeat, spawnPos, Quaternion.identity);
            noteMover mover = newBeat.GetComponent<noteMover>();
            mover.lane = (Lane)lane;
            mover.ID = index;
        }
        else
        {
            GameObject newBeat = Instantiate(beat, spawnPos, Quaternion.identity);
            noteMover mover = newBeat.GetComponent<noteMover>();
            mover.lane = (Lane)lane;
            mover.ID = index;
        }
    }
    public IEnumerator StartSpawn(int ID)
    {
        string file_name = "track_" + ID + ".json";
        string path = Path.Combine(Application.streamingAssetsPath, file_name);
        string json = File.ReadAllText(path);
        ChartData chartData = JsonUtility.FromJson<ChartData>(json);
        audioLength = chartData.duration;
        StartCoroutine(WaitForEnd(audioLength + 2f));
        settings.loadUsefulInfo(chartData);
        StartCoroutine(trackPlayer(ID));
        float beatLength = 60f / chartData.bpm;
        settings.reqForStartTimer();
        //SoundManager.Instance.PlayLevelTrack(ID);
        //for (int i = 0; i < chartData.notes.Count; i++)
        //{
        //    noteData temp = chartData.notes[i];
        //    float curtime = beatLength * (temp.beat - 1 + (float)temp.pn / (float)temp.pd);
        //    float prevtime;
        //    noteData prev;
        //    if(i == 0) {prevtime = 0;}
        //    else
        //    {
        //        prev = chartData.notes[i - 1];
        //        prevtime = beatLength * (prev.beat - 1 + (float)prev.pn / (float)prev.pd);
        //    }
        //    float gap = curtime - prevtime;
        //    yield return new WaitForSeconds(gap);
        //    SpawnNote(temp, i);
        //}
        yield break;
        
    }
    // Update is called once per frame

    void Update()
    {
        //UnityEngine.Debug.Log(settings.J.Length);
        //UnityEngine.Debug.Log(currentNoteID);
        //UnityEngine.Debug.Log(settings.target[1] + " " + settings.target[2] + " " + settings.target[3] + " " + settings.target[4] + " " + settings.target[5]);
        while(currentNoteID < settings.J.Length && (double)settings.gameTimer.Elapsed.TotalSeconds >= settings.J[currentNoteID].precisehit)
        {
            SpawnNote(settings.J[currentNoteID].lane, currentNoteID);
            currentNoteID++;
            if (currentNoteID >= settings.J.Length) break;
        }
    }
    public IEnumerator WaitForEnd(float timelength)
    {
        yield return new WaitForSeconds(timelength);
        SceneManager.LoadScene("GameOver");
    }
    public IEnumerator trackPlayer(int level)
    {
        PlayLevelTrack(level);
        yield break;
    }
    public void PlayLevelTrack(int level)
    {
        musicSource.volume = settings.volume * 1.0f / 100;
        musicSource.clip = levelTracks[level];
        startTime = AudioSettings.dspTime + 5;
        musicSource.PlayScheduled(startTime);
    }
}
