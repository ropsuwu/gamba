using System.Collections;
using UnityEngine;

public class Reel : MonoBehaviour
{
    //Kulmat jossa kuva tulee reelin keskelle
    readonly float[] angles = { 12.2f, 34.7f, 57.2f, 79.7f, 102.2f, 124.7f, 147.2f, 169.7f, 192.2f, 214.7f, 237.2f, 259.7f, 282.2f, 304.7f, 327.2f, 349.7f };

    public enum Symbol //Jokainen symbooli reeleissä.
    {
        Cherry,
        Plum,
        Lemon,
        Orange,
        Grapes,
        Melon,
        Diamond,
        Wild
    }

    readonly Symbol[] reelstrip = new Symbol[] //Symboolien järjestys reeleissä.
    {
    Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
    Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
    };

    public bool isSpinning {  get; private set; }

    public IEnumerator SpinTo(Symbol target, float duration)
    {
        isSpinning = true;

        float targetAngel = 0f; //kohde kulma reelistä
        for (int i = 0; i < reelstrip.Length; i++)
        {
            if (reelstrip[i] == target)
            {
                targetAngel = angles[i];
                break;
            }
        }

        float curX = transform.eulerAngles.x; //Kuinka paljon pitää pitkälle pitää pyöriä
        float delta = ((targetAngel - curX) % 360f + 360f) % 360f;
        float endX = curX + 3f * 360f + delta; //Kolme kokonaista kierrosta + matka lähimpään kohdekulmaan

        float startX = curX;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration; //hidas alussa ja lopussa nopea kekselä
            float ease = t * t * (3f - 2f * t);
            float x = Mathf.Lerp(startX, endX, ease);
            transform.eulerAngles = new Vector3(x, 180f, 0f);
            yield return null; //odotetaan seruaava farme
        }

        transform.eulerAngles = new Vector3(endX % 360f, 180f, 0f);
        isSpinning = false;
    }


}
