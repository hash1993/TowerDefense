using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    public static MainMenu instance;

    public GameObject LevelPanel; //this is the panel object where it will on and off level panel
    public GameObject UpperCnvas; //this is the panel object where it will on and off uper canvas
    public GameObject ShopPanel;  //shop panel
    public GameObject StartPanel;  //start panel with daily rewards
    public GameObject TurrentsHolder; // shop turrents ko inactive karna

    public GameObject ShopButton;  //shop kay text aur button ka reference

    public Text CoinsText;         //coins text reference

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    private void Start()
    {
        CoinUpdate();
        StartPanel.SetActive(true);
        //ShopBuy.Instance.LoadUnlockStatus();
    }

    public void Play()
    {
        SceneFader.instance.FadeTo("Level1");
        //SceneFader.instance.FadeToPanel(LevelPanel);
        TurrentOnOff.instance.TurrentOff();
        StartPanel.SetActive(false);
        CoinsText.gameObject.SetActive(false);
    } 
    
    public void LevelBack()
    {
        SceneFader.instance.FadeToPanel(StartPanel);
        Invoke("LevelBackforInvoke", 1);
    }

    private void LevelBackforInvoke()
    {
        LevelPanel.SetActive(false);
        TurrentOnOff.instance.TurrentOn();
        CoinsText.gameObject.SetActive(true);

    }

    public void Shop()
    {
        ShopPanel.SetActive(true);
        StartPanel.SetActive(false);
        TurrentOnOff.instance.TurrentOff();
        TurrentsHolder.SetActive(true);
    }

    public void ShopBack()
    {
        TurrentOnOff.instance.TurrentOn();
        StartPanel.SetActive(true);
        ShopPanel.SetActive(false);
        TurrentsHolder.SetActive(false);
    }


    public void Quit()
    {
        Debug.Log("Exciting...");
        Application.Quit();
    }

    public void CoinUpdate()
    {
        PlayerPrefs.SetInt("Coins",100);
        PlayerPrefs.Save();
        CoinsText.text = PlayerPrefs.GetInt("Coins").ToString();
    }

}
