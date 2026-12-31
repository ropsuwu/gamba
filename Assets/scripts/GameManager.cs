using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager manager;

    public int coins = 100;
    public int freeSpins;
    public int bet = 2;
    public int kultaPossu = 3;
    public float musicVol = 0.5f;
    public float sfxVol = 0.5f;
    private void Awake()
    {
        if (manager == null) //Onko manageria onlemassa. Jos ei ole niin tämä on manager, jota ei saa tuhota kun scene vaihtuu.
        {
            DontDestroyOnLoad(gameObject);
            manager = this;
        }
        else //Jos manager on jo olemassa ja ollaan luomassa toista.
        {
            Destroy(gameObject);
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name == "SlotGame")
        {
            SceneManager.LoadScene("PauseMenu");
        }
    }
    public void Save()
    {
        Debug.Log("Game saved");
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/playerInfo.dat");
        PlayerData data = new PlayerData();
        data.coins = coins; //data objekti coins arvo on yhtä kuin game managerin coin arvo
        data.freeSpins = freeSpins; //data objekti FS arvo on yhtä kuin game amangerin FS arvo
        data.bet = bet; //sama mutta betille
        data.kultaPossu = kultaPossu;
        bf.Serialize(file, data);
        file.Close();
    }

    public void Load()
    {
        //Tarkistetaan onko tallennettu tiedosota olemassa. Jos on niin load tapahtuu
        if(File.Exists(Application.persistentDataPath+"/playerInfo.dat"))
        {
            Debug.Log("Game loaded");
            BinaryFormatter bf =new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/playerInfo.dat", FileMode.Open);
            PlayerData data = (PlayerData)bf.Deserialize(file);
            file.Close();

            //siirretään ladattu info Game Manageriin
            coins = data.coins;
            freeSpins = data.freeSpins;
            bet = data.bet;
            kultaPossu = data.kultaPossu;

        }
    }

    public void ResetGame()
    {
        coins = 100;
        freeSpins = 0;
        bet = 2;
        kultaPossu = 3;
    }

}

//Serialisoitu luokka joka pitää tallennus datan sisällään.
[Serializable]

class PlayerData
{
    public int coins;
    public int freeSpins;
    public int bet;
    public int kultaPossu;

}
