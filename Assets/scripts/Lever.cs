using System.Collections;
using UnityEngine;

public class Lever : MonoBehaviour
{
    public void Pull()
    {
        StartCoroutine(Rotate(0.2f));
    }

    public IEnumerator Rotate(float duration)
    {
        float startX = 0f;
        float endX = -30f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float ease = t * t * (3f - 2f * t);
            float x = Mathf.Lerp(startX, endX, ease);
            transform.localEulerAngles = new Vector3(x, 0f, 0f);
            yield return null;
        }
        t = 0f;
        transform.localEulerAngles = new Vector3(endX, 0f, 0f);
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float ease = t * t * (3f - 2f * t);
            float x = Mathf.Lerp(endX, startX, ease);
            transform.localEulerAngles = new Vector3( x, 0f, 0f);
            yield return null;
        }
        transform.localEulerAngles = new Vector3(startX, 0f, 0f);
    }
}
