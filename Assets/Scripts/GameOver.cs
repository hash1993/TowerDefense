using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour {

	public string menuSceneName = "MainMenuWithMaps 1";
	public string GamePlay = "Level1";

	public SceneFader sceneFader;

    public void Retry()
    {
        Time.timeScale = 1f; // sabse pehle
        WaveSpawner.EnemiesAlive = 0;
        GameManager.GameIsOver = false;
        PlayerStats.Lives = PlayerTower.instance.maxHealth;
        PlayerStats.Rounds = 0;
        GameManager.Instance.gameOverUI.SetActive(false);
        GameManager.Instance.gameOverParent.SetActive(false);
        Debug.Log("Reloading scene...");
        SceneManager.LoadScene(GamePlay);
    }



    public void Menu ()
	{
        WaveSpawner.EnemiesAlive = 0;
        GameManager.GameIsOver = false;
        PlayerStats.Lives = PlayerTower.instance.maxHealth;
        //sceneFader.FadeTo(menuSceneName);
        SceneManager.LoadScene(menuSceneName);
	}

}
