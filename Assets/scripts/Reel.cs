using System.Collections;
using UnityEngine;

public class Reel : MonoBehaviour
{
    //Kulmat jossa kuva tulee reelin keskelle
    public readonly float[] angles = { 12.2f, 34.7f, 57.2f, 79.7f, 102.2f, 124.7f, 147.2f, 169.7f, 192.2f, 214.7f, 237.2f, 259.7f, 282.2f, 304.7f, 327.2f, 349.7f };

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

    public readonly Symbol[] reelstrip = new Symbol[] //Symboolien järjestys reeleissä. KUVAKKEET OVAT MUUTTUNEET EIVÄT MATCHAA OIKEITA KUVIA IGNORE grapes = banannin
    {
    Symbol.Wild,Symbol.Grapes,Symbol.Diamond,Symbol.Melon,Symbol.Orange,Symbol.Plum,Symbol.Lemon,Symbol.Cherry,
    Symbol.Wild,Symbol.Grapes,Symbol.Diamond,Symbol.Melon,Symbol.Orange,Symbol.Plum,Symbol.Lemon,Symbol.Cherry,
    };

    public bool isSpinning {  get; private set; }

    public IEnumerator SpinTo(Symbol target, int row, float duration)
    {
        isSpinning = true;
        int j = System.Array.IndexOf(reelstrip,target); //Etsitään symbolin paikka reelistä

        int rowOffset = 1 - row; //row 0 = ylärivi , 1 = keskirivi ja 2 = alarivi
        int centerIndex = ((j -  rowOffset) % reelstrip.Length + reelstrip.Length) % reelstrip.Length;
        

        float targetAngel = angles[centerIndex];

        float curX = transform.eulerAngles.x; //Tämän hetkinen kulma
        float delta = ((targetAngel - curX) % 360f + 360f) % 360f;
        float endX = curX + 3f * 360f + delta; //Kolme kokonaista kierrosta + matka lähimpään kohdekulmaan. Minne pitäisi päästä

        float startX = curX;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration; 
            float ease = t * t * (3f - 2f * t); //hidas alussa ja lopussa nopea kekselä
            float x = Mathf.Lerp(startX, endX, ease);
            transform.eulerAngles = new Vector3(x, 180f, 0f);
            yield return null; //odotetaan seruaava farme
        }

        transform.eulerAngles = new Vector3(endX % 360f, 180f, 0f);
        isSpinning = false;
    }


}
