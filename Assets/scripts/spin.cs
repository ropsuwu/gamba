using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Threading;
using UnityEngine.U2D;



public class spin : MonoBehaviour
{
    public int coins = 100;
    public Reel[] reels; //sisältää reelit
    public int bet = 1;
    public int freeSpins = 0;
    public int kultaPossu = 3;

    bool isSpinning = false;
    public TMPro.TextMeshProUGUI coinsText;
    public TMPro.TextMeshProUGUI kultaPossuText;
    public WinLineDrawer winLineDrawer;
    public Lever lever;
    public AudioSource sfx;
    public AudioClip LeverSound;
    public AudioClip kultaPossuSound;
    public AudioClip nappi;
    public AudioClip win;
    public AudioClip lose;


    private void Start()
    {
        coins = GameManager.manager.coins;
        bet = GameManager.manager.bet;
        freeSpins = GameManager.manager.freeSpins;
        kultaPossu = GameManager.manager.kultaPossu;
        sfx.volume = GameManager.manager.sfxVol;
        UpdatecoinsUI();
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space) && !isSpinning)
        {
            TrySpin();
        }

    }

    public void TrySpin()
    {
        if (isSpinning)
        { return; }
        StopAllCoroutines();
        if (freeSpins > 0)
        {
            lever.Pull();
            StartCoroutine(DoSpin());
        }
        else if (bet <= coins)
        {
            lever.Pull();
            StartCoroutine(DoSpin());
        }
        else
        {
            StartCoroutine(ShowWinMessage("Laske panosta!"));
        }
    }


    void UpdatecoinsUI()
    {
        coinsText.text = $"kolikot: {coins}     PANOS: {bet}    ILMAISET: {freeSpins}";
        kultaPossuText.text = $"x {kultaPossu}";
    }

    IEnumerator ShowWinMessage(string message)
    {
        coinsText.text = message;
        yield return new WaitForSeconds(1.5f);
        UpdatecoinsUI();
    }

    IEnumerator DoSpin()
    {
        
        isSpinning = true;
        winLineDrawer.Hide();
        sfx.PlayOneShot(LeverSound);
        UpdatecoinsUI();

        if (freeSpins > 0)
        {
            freeSpins--; //vähennetään mahdollisesti ilmaispyöräytyksistä
        }
        else
        {
            coins -= 2 * bet; //vedon vähennys
        }

        Reel.Symbol symbol;
        int[] stops = new int[5];
        var spins = new List<Coroutine>();
        for (int i = 0; i < 5; i++)
        {
            stops[i] = Random.Range(0, 8);
            symbol = reels[i].reelstrip[stops[i]];
            spins.Add(StartCoroutine(reels[i].SpinTo(symbol, 1, 0.8f + i * 0.15f)));
        }
        foreach (var s in spins) yield return s;

        Reel.Symbol[,] grid = new Reel.Symbol[5, 3];

        for (int i = 0;i < 5;i++)
        {
            
            Reel.Symbol top;
            Reel.Symbol middle;
            Reel.Symbol bottom;
            top = reels[i].reelstrip[(stops[i] + 1 ) % 8];
            middle = reels[i].reelstrip[stops[i]];
            bottom = reels[i].reelstrip[(stops[i] + 7) % 8];
            Debug.Log($"{top}, {middle}, {bottom}");
            grid[i,0] = top;
            grid[i,1] = middle;
            grid[i,2] = bottom;
        }
        var winningLines = new List<string>();

        int totalWin = 0;
        int longestWild = 0;

        foreach (var line in paylineShapes)
        {
            int count = 0;
            int[] shape = line.Value;
            Reel.Symbol first = grid[0, shape[0]];


            while (count < 5 && grid[count, shape[count]] == first) //lasketaan kuinka monta samaa on peräkkäin
            {
                count++;
            }

            if (count >= 3) //jos samoja on 3 tai enemmän ne pystytään ilmoittamaan ja lisäämään listaan. symbolit ja voittolinjat.
            {
                if(first == Reel.Symbol.Wild && count > longestWild)
                {
                    longestWild = count;
                }
                foreach(var entry in resultInfo)
                {
                    if(entry.Value.symbol == first && entry.Value.count == count)
                    {
                        totalWin += linePayouts[entry.Key];
                    }
                }
                Debug.Log($"{first},{count}, {line.Key}");
                winningLines.Add(line.Key);
            }
        }
        Debug.Log(totalWin);
        coins += totalWin * bet;
        if (longestWild == 3)
        {
            freeSpins += 3;
        }
        else if (longestWild == 4)
        {
            freeSpins += 5;
        }

        else if (longestWild == 5)
        {
            Debug.Log("BONUS TIME");
        }

        if (longestWild >= 3 || totalWin != 0)
        {
            if (longestWild == 3)
            {
                StartCoroutine(ShowWinMessage("3 ilmaispyoraytsta!"));
            }
            else if (longestWild == 4)
            {
                StartCoroutine(ShowWinMessage("4 ilmaispyoraytsta!"));
            }
            else if (longestWild == 5)
            {
                StartCoroutine(ShowWinMessage("Bonuspeli!"));
            }
            else
            {
                StartCoroutine(ShowWinMessage($"Voitit {totalWin * bet} !"));
            }
        }


        /*LineResult result;
        result = RollLineResult();

        if (result != LineResult.Lose) //Tulosten käsittely
        {
            List<string> lines = new List<string>(paylineShapes.Keys);
            int riInt = Random.Range(0, lines.Count);
            string winningLine = lines[riInt];


            if (result == LineResult.Wild3)
            {
                
                freeSpins += 3;
                Debug.Log("3 ilmaiskierosta");
                
            }
            else if (result == LineResult.Wild4)
            {
                
                freeSpins += 5;
                Debug.Log("5 ilmaiskierrosa");
                
            }
            else if (result == LineResult.Wild5)
            {
                
                Debug.Log("BONUS");
                
            }
            else
            {
                coins += linePayouts[result] * bet;
                Debug.Log($"{winningLine}, {result}, +{linePayouts[result] * bet}"); //näyttää logissa voitto
                
            }

            //Näytetään voitto reeleillä
            var (symbol, count) = resultInfo[result];
            int[] lineShape = paylineShapes[winningLine];

            var spins = new List<Coroutine>();
            for (int i = 0; i < reels.Length; i++)
            {
                Reel.Symbol reelTarget;
                int row = 1;

                if (i < count)
                {
                    reelTarget = symbol;
                    row = lineShape[i];
                }
                else
                {
                    reelTarget = (Reel.Symbol)Random.Range(0, 8);
                }
                spins.Add(StartCoroutine(reels[i].SpinTo(reelTarget, row, 0.8f + i * 0.15f)));

            }
            foreach (var s in spins) yield return s; //odotetaan että kaikki pysähtyy

            winLineDrawer.ShowLine(lineShape, 2f); //näytetään voitto linjka
            sfx.PlayOneShot(win);

            if (result == LineResult.Wild3) StartCoroutine(ShowWinMessage("3 Ilmaiskierrosta!"));
            else if (result == LineResult.Wild4) StartCoroutine(ShowWinMessage("5 Ilmaiskierrosta!"));
            else if (result == LineResult.Wild5) StartCoroutine(ShowWinMessage("Bonuspeli!"));
            else StartCoroutine(ShowWinMessage($"Voitit {linePayouts[result] * bet} !"));
        }
        else //Hävio pyöräytys: Otetaan satunnaiset kuvat.
        {
            var spins = new List<Coroutine>();
            for (int i = 0; i < reels.Length; i++)
                spins.Add(StartCoroutine(reels[i].SpinTo((Reel.Symbol)Random.Range(0, 8), 1, 0.8f + i * 0.15f)));
            foreach (var s in spins) yield return s;
            StartCoroutine(ShowWinMessage("Havisit!"));
            sfx.PlayOneShot(lose);
        } */

        isSpinning = false;
        Debug.Log($"Koliket: {coins}, ilmaiskierkoste: {freeSpins}");
        ManagerSync();
    }


    //Panoksen nosto ja lasku
    public void IncBet()
    {
        if (!isSpinning)
        {
            sfx.PlayOneShot(nappi);
            bet++;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    public void RedBet()
    {
        if (bet != 1 && !isSpinning)
        {
            sfx.PlayOneShot(nappi);
            bet--;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    public void kultaP() //lisä rahaa tarvittaessa 
    {
        if (kultaPossu > 0 && !isSpinning)
        {
            sfx.PlayOneShot(kultaPossuSound);
            coins += 25;
            kultaPossu--;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    void ManagerSync()
    {
        GameManager.manager.coins = coins;
        GameManager.manager.bet = bet;
        GameManager.manager.freeSpins = freeSpins;
        GameManager.manager.kultaPossu = kultaPossu;
    }

    LineResult RollLineResult()
    {
        float total = 0f;
        foreach (var odds in lineOdds.Values) total += odds; //Otetaan koko tulosten mahd. summa 

        float roll = Random.value * total; //Otetaan satunnainen tulos
        float cumulative = 0f;
        foreach (var kvp in lineOdds) //kvp = KeyValuePair
        {
            cumulative += kvp.Value; //kvp.Value = mahdollisuus 
            if (roll < cumulative) return kvp.Key; //kvp.Key = Mikä symbooli ja määrä esim LineResult.Cherry3
        }
        return LineResult.Lose;
    }



    //Alla on Dictionaryt liittyen symboleihin ja voittolinjoihin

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


    private readonly Dictionary<LineResult, float> lineOdds = new()
    {
        //Kaikki mahdollisuudet jokaiselle lopputulokselle. Iso numero yleinen. Pieni numero harvinainen.
        { LineResult.Lose, 1.81f },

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

    readonly Dictionary<LineResult, (Reel.Symbol symbol, int count)> resultInfo = new()
    {
        {LineResult.Cherry3, (Reel.Symbol.Cherry, 3) },
        {LineResult.Cherry4, (Reel.Symbol.Cherry, 4) },
        {LineResult.Cherry5, (Reel.Symbol.Cherry, 5) },

        {LineResult.Plum3, (Reel.Symbol.Plum, 3) },
        {LineResult.Plum4, (Reel.Symbol.Plum, 4) },
        {LineResult.Plum5, (Reel.Symbol.Plum, 5) },

        {LineResult.Lemon3, (Reel.Symbol.Lemon, 3) },
        {LineResult.Lemon4, (Reel.Symbol.Lemon, 4) },
        {LineResult.Lemon5, (Reel.Symbol.Lemon, 5) },

        {LineResult.Orange3, (Reel.Symbol.Orange, 3) },
        {LineResult.Orange4, (Reel.Symbol.Orange, 4) },
        {LineResult.Orange5, (Reel.Symbol.Orange, 5) },

        {LineResult.Grapes3, (Reel.Symbol.Grapes, 3) },
        {LineResult.Grapes4, (Reel.Symbol.Grapes, 4) },
        {LineResult.Grapes5, (Reel.Symbol.Grapes, 5) },

        {LineResult.Melon3, (Reel.Symbol.Melon, 3) },
        {LineResult.Melon4, (Reel.Symbol.Melon, 4) },
        {LineResult.Melon5, (Reel.Symbol.Melon, 5) },

        {LineResult.Diamond3, (Reel.Symbol.Diamond, 3) },
        {LineResult.Diamond4, (Reel.Symbol.Diamond, 4) },
        {LineResult.Diamond5, (Reel.Symbol.Diamond, 5) },

        {LineResult.Wild3, (Reel.Symbol.Wild, 3) },
        {LineResult.Wild4, (Reel.Symbol.Wild, 4) },
        {LineResult.Wild5, (Reel.Symbol.Wild, 5) },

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


}
