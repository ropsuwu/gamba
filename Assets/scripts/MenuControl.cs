using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControl : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("SlotGame");
    }

    public void Save()
    {
        //tämä ajetaan menusta kun painetaan save painiketta
        GameManager.manager.Save();

    }

    public void Options()
    {
        SceneManager.LoadScene("Options");
    }

    public void Load()
    {
        //tämä ajetaan menusta kun painetaan load painiketta
        GameManager.manager.Load();

    }

    public void MainMenu()
    {
        
        SceneManager.LoadScene("MainMenu");
    }

    public void NewGame()
    {
        GameManager.manager.ResetGame();
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
