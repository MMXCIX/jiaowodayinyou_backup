using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class cameraTiltEffect : MonoBehaviour
{
    public float totalDuration = 0.05f; 

    private Quaternion originalRotation;

    void Start()
    {
        originalRotation = transform.localRotation;
    }

    public void TriggerTilt(float theta)
    {
        StopAllCoroutines();
        StartCoroutine(TiltEffect(theta));
    }

    IEnumerator TiltEffect(float tiltAngle)
    {
        float halfDuration = totalDuration / 2f;

        Quaternion targetRotation = originalRotation * Quaternion.Euler(0, 0, tiltAngle);

        float t = 0;
        while (t < halfDuration)
        {
            transform.localRotation = Quaternion.Slerp(originalRotation, targetRotation, t / halfDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localRotation = targetRotation;

        t = 0;
        while (t < halfDuration)
        {
            transform.localRotation = Quaternion.Slerp(targetRotation, originalRotation, t / halfDuration);
            t += Time.deltaTime;
            yield return null;
        }
        transform.localRotation = originalRotation;
    }
}

