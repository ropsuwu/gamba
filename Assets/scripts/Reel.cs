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

    public void Show(Symbol symbol)
    {
        for (int i = 0; i < reelstrip.Length; i++)
        {
            if (reelstrip[i] == symbol)
            {
                transform.eulerAngles = new Vector3(angles[i], 180, 0);
                return;
            }
        }
    }

}
