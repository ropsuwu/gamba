using UnityEngine;
using System.Collections.Generic;


public class spin : MonoBehaviour
{
    //Kulmat jossa kuva tulee reelin keskelle
    float[] angles = { 12.2f, 34.7f, 57.2f, 79.7f, 102.2f, 124.7f, 147.2f, 169.7f, 192.2f, 214.7f, 237.2f, 259.7f, 282.2f, 304.7f, 327.2f, 349.7f };
    public int coins;
    public Transform[] reels;

    public int bet = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyUp(KeyCode.Space))
        {
            Rotate();
        }
    }

    public void Rotate()
    {
        int index = Random.Range(0, angles.Length);
        float rangle = angles[index];
        transform.eulerAngles = new Vector3(rangle, 180, 0);

    }

    public enum LineResult
    {
        //Sisältää kaikki lopputulokset
        Lose,
        Cherry3, Cherry4, Cherry5,
        Plum3, Plum4, Plum5,
        Lemon3, Lemon4, Lemon5,
        Orange3, Orange4, Orange5,
        Grapes3, Grapes4, Grapes5,
        Melon3, Melon4, Melon5,
        Diamond3, Diamond4, Diamond5,
        Wild3, Wild4, Wild5
    }

    private Dictionary<LineResult, float> lineOdds = new()
    {
        //Kaikki mahdollisuudet jokaiselle lopputulokselle. Iso numero yleinen. Pieni numero harvinainen.
        { LineResult.Lose, 0.60f },

        { LineResult.Cherry3, 0.070f },
        { LineResult.Cherry4, 0.024f },
        { LineResult.Cherry5, 0.005f },

        { LineResult.Plum3, 0.058f },
        { LineResult.Plum4, 0.019f },
        { LineResult.Plum5, 0.004f },

        { LineResult.Lemon3, 0.048f },
        { LineResult.Lemon4, 0.015f },
        { LineResult.Lemon5, 0.003f },

        { LineResult.Orange3, 0.038f },
        { LineResult.Orange4, 0.012f },
        { LineResult.Orange5, 0.0022f },

        { LineResult.Grapes3, 0.030f },
        { LineResult.Grapes4, 0.009f },
        { LineResult.Grapes5, 0.0016f },

        { LineResult.Melon3, 0.023f },
        { LineResult.Melon4, 0.007f },
        { LineResult.Melon5, 0.0012f },

        { LineResult.Diamond3, 0.017f },
        { LineResult.Diamond4, 0.005f },
        { LineResult.Diamond5, 0.0008f },

        { LineResult.Wild3, 0.011f },
        { LineResult.Wild4, 0.003f },
        { LineResult.Wild5, 0.0004f },
    };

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

    private readonly Symbol[] reelstrip = new Symbol[] //Symboolien järjestys reeleissä.
    {
        Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
        Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
    };

    private Dictionary<LineResult,int> linePayouts = new()
    {
        {LineResult.Lose, 0 }
    }

    private void SpinOutcome(LineResult result)
    {
        if (result == LineResult.Lose)
        {
            coins -= bet;
        }
        coins += linePayouts[result] * bet;
    }
}
