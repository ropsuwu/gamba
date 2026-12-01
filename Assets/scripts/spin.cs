using UnityEngine;
using System.Collections.Generic;


public class spin : MonoBehaviour
{
    public int coins = 100;
    public Reel[] reels; //sisältää reelit
    public int bet = 1;
    public int freeSpins = 0;

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            DoSpin();
        }
    }

    void DoSpin()
    {
        if (freeSpins > 0)
        {
            freeSpins--;
        }
        else
        {
            coins -= bet;
        }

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

    private readonly Dictionary<LineResult, float> lineOdds = new()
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


    private readonly Symbol[] reelstrip = new Symbol[] //Symboolien järjestys reeleissä.
    {
        Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
        Symbol.Cherry,Symbol.Plum,Symbol.Lemon,Symbol.Orange,Symbol.Grapes,Symbol.Melon,Symbol.Diamond,Symbol.Wild,
    };

    private readonly Dictionary<LineResult, int> linePayouts = new() //Voitto määrä
    {
        {LineResult.Lose, 0 },

        { LineResult.Cherry3, 2 },
        { LineResult.Cherry4, 3 },
        { LineResult.Cherry5, 5 },

        { LineResult.Plum3, 3 },
        { LineResult.Plum4, 5 },
        { LineResult.Plum5, 8 },

        { LineResult.Lemon3, 4 },
        { LineResult.Lemon4, 7 },
        { LineResult.Lemon5, 12 },

        { LineResult.Orange3, 5 },
        { LineResult.Orange4, 9 },
        { LineResult.Orange5, 15 },

        { LineResult.Grapes3, 6 },
        { LineResult.Grapes4, 11 },
        { LineResult.Grapes5, 18 },

        { LineResult.Melon3, 7 },
        { LineResult.Melon4, 13 },
        { LineResult.Melon5, 20 },

        { LineResult.Diamond3, 8 },
        { LineResult.Diamond4, 15 },
        { LineResult.Diamond5, 25 },

        { LineResult.Wild3, 0 },
        { LineResult.Wild4, 0 },
        { LineResult.Wild5, 0 },
    };

    readonly Dictionary<LineResult, (Symbol symbol, int count)> resultInfo = new()
    {
        {LineResult.Cherry3, (Symbol.Cherry, 3) },
        {LineResult.Cherry4, (Symbol.Cherry, 4) },
        {LineResult.Cherry5, (Symbol.Cherry, 5) },

        {LineResult.Plum3, (Symbol.Plum, 3) },
        {LineResult.Plum4, (Symbol.Plum, 4) },
        {LineResult.Plum5, (Symbol.Plum, 5) },

        {LineResult.Lemon3, (Symbol.Lemon, 3) },
        {LineResult.Lemon4, (Symbol.Lemon, 4) },
        {LineResult.Lemon5, (Symbol.Lemon, 5) },

        {LineResult.Orange3, (Symbol.Orange, 3) },
        {LineResult.Orange4, (Symbol.Orange, 4) },
        {LineResult.Orange5, (Symbol.Orange, 5) },

        {LineResult.Grapes3, (Symbol.Grapes, 3) },
        {LineResult.Grapes4, (Symbol.Grapes, 4) },
        {LineResult.Grapes5, (Symbol.Grapes, 5) },

        {LineResult.Melon3, (Symbol.Melon, 3) },
        {LineResult.Melon4, (Symbol.Melon, 4) },
        {LineResult.Melon5, (Symbol.Melon, 5) },

        {LineResult.Diamond3, (Symbol.Diamond, 3) },
        {LineResult.Diamond4, (Symbol.Diamond, 4) },
        {LineResult.Diamond5, (Symbol.Diamond, 5) },

        {LineResult.Wild3, (Symbol.Wild, 3) },
        {LineResult.Wild4, (Symbol.Wild, 4) },
        {LineResult.Wild5, (Symbol.Wild, 5) },

    };

    private readonly Dictionary<string, int[]> paylineShapes = new() // 0 = ylärivi, 1 = keskirivi, 2 = alarivi
    {
        {"Line1", new[] {1,1,1,1,1} }, //täys keski
        {"Line2", new[] {0,0,0,0,0} }, //täys ylä
        {"Line3", new[] {2,2,2,2,2} }, //täys ala
        {"Line4", new[] {0,1,2,1,0} }, //V
        {"Line5", new[] {2,1,0,1,2} }, //Väärinpäin V
        {"Line6", new[] {0,1,0,1,0} }, //aalto yläkerrassa
        {"Line7", new[] {2,1,2,1,2} }, //aalto alakerrassa
        {"Line8", new[] {1,0,1,2,1} }, //väkänen aalto 1
        {"Line9", new[] {1,2,1,0,1} }, //väkänen aalto 2
        {"Line10", new[] {0,0,1,2,2} }, // \: muotoinen
        {"Line11", new[] {2,2,1,0,0} }, // /:muotoinen
        {"Line12", new[] {0,1,1,1,2}  }, //alas porrastava
        {"Line13", new[] {2,1,1,1,0}  }, //ylös porrastava
        {"Line14", new[] {0,0,1,2,0}  }, //väärinpäin check
        {"Line15", new[] {2,2,1,0,2}  }, // ylösalas check
        {"Line16", new[] {1,1,2,1,0}  }, //chcekmark
        {"Line17", new[] {1,1,0,1,2}  }, //ylösalas väärinpäin check
        {"Line18", new[] {0,2,0,2,0}  }, //W
        {"Line19", new[] {2,0,2,0,2}  }, // väärinpäin W
        {"Line20", new[] {1,2,2,2,1}  }, //sled
        {"Line21", new[] {1,0,0,0,1}  }, //ylösalas sled
    };

    private void SpinOutcome(LineResult result)
    {
        if (result == LineResult.Lose)
        {
            coins -= bet;
        }
        coins += linePayouts[result] * bet;
    }
}
