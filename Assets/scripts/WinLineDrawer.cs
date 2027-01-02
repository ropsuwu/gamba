using System.Collections;
using UnityEngine;

public class WinLineDrawer : MonoBehaviour
{
    public LineRenderer line;
    public Transform[] rowPointsFlat;
    public float pullForward = 1f;
    Vector3[][] rowPositions;



    void Awake()
    {
        rowPositions = new Vector3[5][]; //otetaan rivien paikat ennen kuin reeelit pyörähtää jotta viivat eivät ilmesty jonnekkin minne niiden ei pitäisi esim. reelien alle.
        for (int r = 0; r < 5; r++)
        {
            rowPositions[r] = new Vector3[3];
            for (int row = 0; row < 3; row++)
            {
                rowPositions[r][row] = rowPointsFlat[r * 3 + row].position;
            }   
        }
        line.enabled = false;
    }

    public void ShowLine(int[] shape, float duration)
    {
        StopAllCoroutines();

        line.positionCount = shape.Length;
        Vector3 camPos = Camera.main.transform.position;
        for (int i = 0; i < shape.Length; i++)
            line.SetPosition(i, Vector3.MoveTowards(rowPositions[i][shape[i]], camPos, pullForward)); //siirretään viivat lähemmäs cameraa, jotta viivat eivät ilmesty reelien sisälle ja ne näkyy paremmin
        
        line.enabled = true;
        StartCoroutine(HideAfter(duration));
        
    }

    IEnumerator HideAfter(float delay)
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
