using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;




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
    public WinLineDrawer[] winLineDrawers;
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
        else if (bet <= coins && bet >= 2)
        {
            lever.Pull();
            StartCoroutine(DoSpin());
        }
        else if (coins <= 1 && kultaPossu > 0)
        {
            StartCoroutine(ShowWinMessage("Kultapossu gives money"));
        }
        else if (coins <= 1 && kultaPossu == 0)
        {
            StartCoroutine(ShowWinMessage("Bankrupt!"));
        }
        else
        {
            StartCoroutine(ShowWinMessage("Reduce bet!"));
        }
    }


    void UpdatecoinsUI()
    {
        coinsText.text = $"Money: {coins}     Bet: {bet}    Free Spins: {freeSpins}";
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
        foreach (var drawer in winLineDrawers) //piilotetaan kaikki voittolinja piirtäjät
        {
            drawer.Hide();

        }
        sfx.PlayOneShot(LeverSound);
        UpdatecoinsUI();

        if (freeSpins > 0)
        {
            freeSpins--; //vähennetään mahdollisesti ilmaispyöräytyksistä
        }
        else
        {
            coins -= bet; //vedon vähennys
        }

        Reel.Symbol symbol;
        int[] stops = new int[5]; //tehdään array kaikille reelien pysähdys paikoille
        var spins = new List<Coroutine>(); //tehdään lista kaikista Oikeista paikoista
        for (int i = 0; i < 5; i++)
        {
            stops[i] = Random.Range(0, 8);
            symbol = reels[i].reelstrip[stops[i]];  //symbooli saadaan reelien sattunnaisesta pysähtyneestä paikasta
            spins.Add(StartCoroutine(reels[i].SpinTo(symbol, 1, 0.8f + i * 0.15f))); //Siirretään se ns. oikeaan paikkaan ja lisätään se oikeiden paikkojen listaan
        }
        
        Reel.Symbol[,] grid = new Reel.Symbol[5, 3]; //2d array josta löytyy reelit (5) ja rivit (3)

        for (int i = 0;i < 5;i++)
        {
            
            Reel.Symbol top;
            Reel.Symbol middle;
            Reel.Symbol bottom;
            top = reels[i].reelstrip[(stops[i] + 1 ) % 8]; //ylin kun menemme yhden etenepäin joka on 0
            middle = reels[i].reelstrip[stops[i]];  //keskimmäisen symboolin paikka relissä joka on 1
            bottom = reels[i].reelstrip[(stops[i] + 7) % 8];  //mennään ympärin kohtaan 2
            Debug.Log($"{top}, {middle}, {bottom}");
            grid[i,0] = top;
            grid[i,1] = middle;
            grid[i,2] = bottom;
        }
        var winningLines = new List<string>();  //listataan kaikki voittavat linjat

        int totalWin = 0;
        int longestWild = 0;

        foreach (var line in paylineShapes) //käydään kaikki linjat läpi paylineshapeistä ja verrataan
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
        coins += totalWin * bet / 2;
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


        ManagerSync();
        foreach (var s in spins) yield return s;

        for (int i = 0; i < winningLines.Count; i++)
        {
            winLineDrawers[i].ShowLine(paylineShapes[winningLines[i]], 2f); //piirtää jokaisen voittolijnjan
        }

        if (longestWild >= 3 || totalWin != 0)
        {
            
            sfx.PlayOneShot(win);
            if (longestWild == 3)
            {
                StartCoroutine(ShowWinMessage("3 Free spins!"));
            }
            else if (longestWild == 4)
            {
                StartCoroutine(ShowWinMessage("5 Free spins!"));
            }
            else if (longestWild == 5)
            {
                StartCoroutine(ShowWinMessage("Bonus game!"));
            }
            else
            {
                StartCoroutine(ShowWinMessage($"You won: {totalWin * bet / 2} !"));
            }

        }
        else
        {
            StartCoroutine(ShowWinMessage("You lost!"));
            sfx.PlayOneShot(lose);
            if (bet > coins)
            {
                bet = 2;
            }
        }

        isSpinning = false;
        Debug.Log($"Koliket: {coins}, ilmaiskierkoste: {freeSpins}");
        ManagerSync();
        
    }


    //Nappulat rahakoneessa.
    public void IncBet() //nostaa panosta
    {
        if (!isSpinning && freeSpins == 0)
        {
            sfx.PlayOneShot(nappi);
            bet++;
            bet++;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    public void RedBet()  //vähentää panosta
    {
        if (bet > 2 && !isSpinning && freeSpins == 0)
        {
            sfx.PlayOneShot(nappi);
            bet--;
            bet--;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    public void KultaP() //lisä rahaa tarvittaessa 
    {
        if (kultaPossu > 0 && !isSpinning)
        {
            sfx.PlayOneShot(kultaPossuSound);
            coins += 50;
            kultaPossu--;
            UpdatecoinsUI();
            ManagerSync();
        }
    }

    public void MaxBet() //täys panos
    {
        if (!isSpinning && freeSpins == 0 && coins >= 2)
        {
            sfx.PlayOneShot(nappi);
            bet = coins - coins % 2; //halutaan pysyä tasaluvuissa
            UpdatecoinsUI();
            ManagerSync() ;
        }
    }

    public void MinBet() //vähinmäis panos eli 2
    {
        if(bet > 2 && !isSpinning && freeSpins==0)
        {
            sfx.PlayOneShot(nappi);
            bet = 2;
            UpdatecoinsUI() ;
            ManagerSync() ;
        }
    }

    public void Info()
    {
        if(!isSpinning)
        {
            sfx.PlayOneShot(nappi);
            ManagerSync();
            SceneManager.LoadScene("Info");
        }
    }


    void ManagerSync()
    {
        GameManager.manager.coins = coins;
        GameManager.manager.bet = bet;
        GameManager.manager.freeSpins = freeSpins;
        GameManager.manager.kultaPossu = kultaPossu;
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
