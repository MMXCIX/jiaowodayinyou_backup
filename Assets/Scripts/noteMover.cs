using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Lane { D, F, G, H, J, Space };
public class noteMover : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 16f;
    public Lane lane;
    public int ID;
    public GameObject effectP;
    public GameObject effectp;
    public GameObject effectg;
    public GameObject effectb;
    public int[] todestroy = new int[6];
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(settings.getSpeed() * Time.deltaTime * Vector3.back);
        float nowTime = (float)settings.gameTimer.Elapsed.TotalSeconds;
        if (nowTime > settings.J[ID].precisehit + settings.offset + 4.4 && nowTime < settings.J[ID].precisehit + settings.offset + 5 && settings.toDestroy[(int)lane] == ID)
        {
            Destroy(gameObject);
            float deltaTime = Mathf.Abs(nowTime - (settings.J[ID].precisehit + 4.8f + settings.offset));
            Vector3 spawnPos = new Vector3(beatSpawner.lanePositions[(int)lane], 0, 50);
            if (deltaTime > 0.2f)
            {
                settings.typesOfHits[1]++;
                settings.hitStatus = "bad";
                settings.combo = 0;
                if ((int)lane != 5)
                {
                    GameObject newEffect = Instantiate(effectb, spawnPos, Quaternion.identity);
                }
            }
            else if (deltaTime > 0.08f)
            {
                settings.typesOfHits[2]++;
                settings.hitStatus = "Good";
                settings.combo++;
                settings.maxCombo = settings.combo > settings.maxCombo ? settings.combo : settings.maxCombo;
                if ((int)lane != 5)
                {
                    GameObject newEffect = Instantiate(effectg, spawnPos, Quaternion.identity);
                }
            }
            else if (deltaTime > 0.04f)
            {
                settings.typesOfHits[3]++;
                settings.hitStatus = "Perfect";
                settings.combo++;
                settings.maxCombo = settings.combo > settings.maxCombo ? settings.combo : settings.maxCombo;
                if ((int)lane != 5)
                {
                    GameObject newEffect = Instantiate(effectp, spawnPos, Quaternion.identity);
                }
            }
            else
            {
                settings.typesOfHits[4]++;
                settings.hitStatus = "PERFECT";
                settings.combo++;
                settings.maxCombo = settings.combo > settings.maxCombo ? settings.combo : settings.maxCombo;
                if ((int)lane != 5)
                {
                    GameObject newEffect = Instantiate(effectP, spawnPos, Quaternion.identity);
                }
            }
            if((int)lane == 5)
            {
                if (ID % 2 == 0)
                {
                    Camera.main.GetComponent<cameraTiltEffect>().TriggerTilt(5f);
                }
                else
                {
                    Camera.main.GetComponent<cameraTiltEffect>().TriggerTilt(-5f);
                }
            }
            settings.calcScore();
            //Debug.Log("score: " + settings.score);
            settings.target[(int)lane] = settings.J[ID].nextInSameLane;
        }
        if (nowTime > settings.J[ID].precisehit + settings.offset + 5 && settings.target[(int)lane] == ID)
        {
            settings.typesOfHits[0]++;
            Destroy(gameObject);
            Debug.Log("miss");
            settings.combo = 0;
            settings.hitStatus = "miss";
            settings.target[(int)lane] = settings.J[ID].nextInSameLane;
            
        }
    }

}
