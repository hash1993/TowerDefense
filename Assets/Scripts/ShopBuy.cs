using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class ShopItem
{
    public GameObject Turret; // The game object to activate/deactivate
    public int price; // The price of the turret
    public bool isUnlocked; // The unlock status
    public int index; // The index of the turret
    public bool unlockWithAds; // Whether the turret can be unlocked with ads
    public int requiredAds; // Number of ads required to unlock
    public int watchedAds; // Number of ads watched so far
    public int requiredLevel; // Level required to unlock via ads
}

public class ShopBuy : MonoBehaviour
{
    public static ShopBuy Instance;

    public ScrollRect scrollView; // Scroll View containing the buttons
    public Text displayText; // Text element to display the corresponding price text
    public List<ShopItem> shopItems; // List of shop items
    public GameObject buyButton; // Buy button
    public GameObject watchAdButton; // Watch Ad button
    private int selectedIndex = -1; // Index of the currently selected turret
    public GameObject CoinText;  //coins text to play animation of not enough coins

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Ensure the lists are of the same length
        if (scrollView.content.childCount != shopItems.Count)
        {
            Debug.LogError("The number of buttons and shop items must be the same.");
            return;
        }

        // Add click listeners to buttons in the scroll view
        for (int i = 0; i < scrollView.content.childCount; i++)
        {
            var button = scrollView.content.GetChild(i).GetComponent<Button>();
            if (button != null)
            {
                int index = i; // Capture the current index for the listener
                shopItems[i].index = i; // Set the index for each shop item
                button.onClick.AddListener(() => OnButtonClick(index));
            }
        }

        // Initially set all game objects to inactive
        foreach (var item in shopItems)
        {
            item.Turret.SetActive(false);
        }

        // Clear the display text initially
        if (displayText != null)
        {
            displayText.text = "";
        }

        // Initialize buy button
        buyButton.GetComponent<Button>().onClick.AddListener(BuyTurret);
        buyButton.SetActive(false);

        // Initialize watch ad button
        watchAdButton.GetComponent<Button>().onClick.AddListener(WatchAd);
        watchAdButton.SetActive(false);

        // Load the unlock status from player preferences
        LoadUnlockStatus();
    }

    void OnButtonClick(int index)
    {
        // Set all game objects to inactive
        foreach (var item in shopItems)
        {
            item.Turret.SetActive(false);
        }

        // Activate the game object corresponding to the clicked button
        if (index >= 0 && index < shopItems.Count)
        {
            var selectedItem = shopItems[index];
            selectedItem.Turret.SetActive(true);
            selectedIndex = index;

            int levelReached = PlayerPrefs.GetInt("levelReached", 1);

            // Update the display text with the price text corresponding to the selected item
            if (displayText != null)
            {
                if (selectedItem.isUnlocked)
                {
                    buyButton.SetActive(false);
                    watchAdButton.SetActive(false);
                    displayText.text = "Unlocked";
                }
                else if (selectedItem.unlockWithAds)
                {
                    if (levelReached >= selectedItem.requiredLevel)
                    {
                        buyButton.SetActive(false);
                        watchAdButton.SetActive(true);
                        displayText.text = "Ads: " + (selectedItem.requiredAds - selectedItem.watchedAds);
                        watchAdButton.GetComponent<Button>().interactable = true;
                    }
                    else
                    {
                        buyButton.SetActive(false);
                        watchAdButton.SetActive(false);
                        displayText.text = "Unlocked On level "+(selectedItem.requiredLevel);
                    }
                }
                else
                {
                    buyButton.SetActive(true);
                    watchAdButton.SetActive(false);
                    displayText.text = selectedItem.price.ToString();
                    buyButton.GetComponent<Button>().interactable = true;
                }
            }
        }
    }

    void BuyTurret()
    {
        if (selectedIndex >= 0 && selectedIndex < shopItems.Count)
        {
            var selectedItem = shopItems[selectedIndex];
            int currentCoins = PlayerPrefs.GetInt("Coins", 0);

            if (currentCoins >= selectedItem.price)
            {
                // Deduct the coins
                currentCoins -= selectedItem.price;
                PlayerPrefs.SetInt("Coins", currentCoins);
                PlayerPrefs.Save();
                MainMenu.instance.CoinUpdate();
                // Unlock the turret
                selectedItem.isUnlocked = true;
                displayText.text = "Unlocked!";
                buyButton.SetActive(false);

                // Save the unlock status
                SaveUnlockStatus();
            }
            else
            {
                CoinText.GetComponent<Animator>().SetBool("LessCoins", true);
                buyButton.GetComponent<Animator>().Play("Disabled");
                // CoinText.GetComponent<Animator>().Play("CoinTextAnimation"); 
                Invoke("CoinTextAnim", 1f);
            }
        }
    }

    public void WatchAd()
    {
        if (selectedIndex >= 0 && selectedIndex < shopItems.Count)
        {
            var selectedItem = shopItems[selectedIndex];
            if (selectedItem.unlockWithAds && !selectedItem.isUnlocked)
            {
                selectedItem.watchedAds++;

                if (selectedItem.watchedAds >= selectedItem.requiredAds)
                {
                    // Unlock the turret
                    selectedItem.isUnlocked = true;
                    displayText.text = "Unlocked!";
                    watchAdButton.SetActive(false);

                    // Save the unlock status
                    SaveUnlockStatus();
                }
                else
                {
                    displayText.text = "Ads: " + (selectedItem.requiredAds - selectedItem.watchedAds);
                }

                // Save the current ad watching progress
                SaveUnlockStatus();
            }
        }
    }

    void CoinTextAnim()
    {
        CoinText.GetComponent<Animator>().SetBool("LessCoins", false);
    }

    void SaveUnlockStatus()
    {
        List<int> unlockedIndexes = new List<int>();
        Dictionary<int, int> adsWatched = new Dictionary<int, int>();

        foreach (var item in shopItems)
        {
            if (item.isUnlocked || item.price == 0)
            {
                unlockedIndexes.Add(item.index);
            }
            if (item.unlockWithAds)
            {
                adsWatched[item.index] = item.watchedAds;
            }
        }

        PlayerPrefs.SetString("UnlockedTurrets", string.Join(",", unlockedIndexes));
        foreach (var kvp in adsWatched)
        {
            PlayerPrefs.SetInt($"Turret_{kvp.Key}_AdsWatched", kvp.Value);
        }
        PlayerPrefs.Save();
    }

    void LoadUnlockStatus()
    {
        string unlockedIndexesString = PlayerPrefs.GetString("UnlockedTurrets", "");
        if (!string.IsNullOrEmpty(unlockedIndexesString))
        {
            string[] indexes = unlockedIndexesString.Split(',');

            foreach (var indexStr in indexes)
            {
                if (int.TryParse(indexStr, out int index) && index >= 0 && index < shopItems.Count)
                {
                    shopItems[index].isUnlocked = true;
                }
            }
        }

        foreach (var item in shopItems)
        {
            if (item.unlockWithAds)
            {
                item.watchedAds = PlayerPrefs.GetInt($"Turret_{item.index}_AdsWatched", 0);
            }
        }

        SaveUnlockStatus();
    }
}
