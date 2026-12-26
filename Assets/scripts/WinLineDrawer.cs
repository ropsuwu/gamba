using System.Collections;
using UnityEngine;

public class WinLineDrawer : MonoBehaviour
{
    public LineRenderer line;
    public Transform[] rowPointsFlat;

    Transform[][] rowPoints;


    void Awake()
    {
        rowPoints = new Transform[5][];
        for (int r = 0; r < 5; r++)
        {
            rowPoints[r] = new Transform[3];
            for (int row = 0; row < 3; row++)
            {
                rowPoints[r][row] = rowPointsFlat[r * 3 + row];
            }   
        }
        line.enabled = false;
    }

    public void ShowLine(int[] shape, float duration)
    {
        StopAllCoroutines();

        line.positionCount = shape.Length;
        for (int i = 0; i < shape.Length; i++)
            line.SetPosition(i, rowPoints[i][shape[i]].position);
        
        line.enabled = true;
        StartCoroutine(FadeOut(duration));
    }

    IEnumerator FadeOut(float delay)
    {
        yield return new WaitForSeconds(delay);
        line.enabled = false;
    }

    public void Hide()
    {
        StopAllCoroutines();
        line.enabled = false;
    }
}
