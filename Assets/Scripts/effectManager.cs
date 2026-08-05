using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class effectManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(waitForDelete());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator waitForDelete()
    {
        yield return new WaitForSeconds(0.07f);
        Destroy(gameObject);
    }
}
