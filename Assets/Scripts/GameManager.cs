using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using UnityEngine.UI;
using JetBrains.Annotations;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public static bool GameIsOver;

    public GameObject gameOverParent;
    public GameObject gameOverUI;
    public GameObject completeLevelUI;
    public GameObject GameReviveUi;

    public bool isrevied;
    public bool reviveDecline;

    private int enemiesalive;

    public Image YesButton;

    public GameObject[] Cards;
    public Transform cardCanvasRoot; // ek empty GameObject jo canvas ke beech me ho
    [Header("Card Storage")]
    public int StandardTurretCards = 0;
    public int MissileTurretCards = 0;
    public int LaserTurretCards = 0;
    public int HouseHealthCards = 0;
    [Header("Turret Unlocks")]
    public bool StandardTurretUnlocked = true; // by default unlocked
    public bool MissileTurretUnlocked = false;
    public bool LaserTurretUnlocked = false;
    public int houseCardWeight = 1;   // 👈 inspector se adjust kar sakte ho
    public int turretCardWeight = 3;  // 👈 inspector se adjust kar sakte ho

    public PauseMenu PauseMenuInstance;
    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        GameIsOver = false;
        isrevied = false;
        reviveDecline = false;
        YesButton.fillAmount = 1f; // Reset the fill amount at the start
    }
    // Har wave ke baad call karna
    /*public void SpawnRandomCard()
    {
        if (Cards.Length == 0 || cardCanvasRoot == null)
        {
            Debug.LogWarning("Cards ya cardCanvasRoot assign nahi hai!");
            return;
        }

        // Purane cards clear karo
        foreach (Transform child in cardCanvasRoot)
        {
            Destroy(child.gameObject);
        }

        // 🔹 Eligible cards ki list banao
        List<GameObject> eligibleCards = new List<GameObject>();

        foreach (GameObject card in Cards)
        {
            switch (card.name)
            {
                case "HouseCard":
                    if (PlayerTower.instance.currentHealth < PlayerTower.instance.maxHealth)
                    {
                        eligibleCards.Add(card);
                    }
                    break;

                case "StandardTurretCard":
                    if (StandardTurretUnlocked) eligibleCards.Add(card);
                    break;

                case "MissileTurretCard":
                    if (MissileTurretUnlocked) eligibleCards.Add(card);
                    break;

                case "LaserTurretCard":
                    if (LaserTurretUnlocked) eligibleCards.Add(card);
                    break;
            }
        }

        if (eligibleCards.Count == 0)
        {
            Debug.LogWarning("Koi eligible card available nahi!");
            return;
        }

        // Random prefab choose
        int randomIndex = Random.Range(0, eligibleCards.Count);
        GameObject cardPrefab = eligibleCards[randomIndex];

        // Spawn karo canvas ke center par
        GameObject spawnedCard = Instantiate(cardPrefab, cardCanvasRoot);

        // Random value generate
        int randomValue = Random.Range(1, 6);

        // Card ke andar Text dhundo aur assign karo
        Transform textTransform = spawnedCard.transform.Find("NumberOFcards");
        if (textTransform != null)
        {
            Text valueText = textTransform.GetComponent<Text>();
            if (valueText != null)
            {
                string displayText = "";

                switch (cardPrefab.name)
                {
                    case "StandardTurretCard":
                        StandardTurretCards += randomValue;
                        displayText = "x" + randomValue;
                        break;

                    case "MissileTurretCard":
                        MissileTurretCards += randomValue;
                        displayText = "x" + randomValue;
                        break;

                    case "LaserTurretCard":
                        LaserTurretCards += randomValue;
                        displayText = "x" + randomValue;
                        break;

                    case "HouseCard":
                        HouseHealthCards += randomValue;
                        displayText = "+" + randomValue;
                        break;
                }

                valueText.text = displayText;
            }
        }

        // 🔹 Card ko kuch time baad destroy karna
        StartCoroutine(HideCardAfterDelay(spawnedCard, 3f));
    }*/
    /*public GameObject SpawnRandomCard()
    {
        if (Cards.Length == 0 || cardCanvasRoot == null)
        {
            Debug.LogWarning("Cards ya cardCanvasRoot assign nahi hai!");
            return null;
        }

        // Purane cards clear karo
        foreach (Transform child in cardCanvasRoot)
        {
            Destroy(child.gameObject);
        }

        // 🔹 Filtered list banao
        List<GameObject> possibleCards = new List<GameObject>();

        foreach (var card in Cards)
        {
            // HouseCard tabhi include hoga jab health kam ho
            if (card.name == "HouseCard")
            {
                if (PlayerTower.instance != null &&
                    PlayerTower.instance.currentHealth < PlayerTower.instance.maxHealth)
                {
                    possibleCards.Add(card);
                }
            }
            // Turret cards tabhi include honge jab unlocked ho
            else if (card.name == "StandardTurretCard" && IsTurretUnlocked("Standard"))
            {
                possibleCards.Add(card);
            }
            else if (card.name == "MissileTurretCard" && IsTurretUnlocked("Missile"))
            {
                possibleCards.Add(card);
            }
            else if (card.name == "LaserTurretCard" && IsTurretUnlocked("Laser"))
            {
                possibleCards.Add(card);
            }
        }

        if (possibleCards.Count == 0)
        {
            Debug.LogWarning("Koi valid card available nahi hai!");
            return null;
        }

        // 🔹 Random prefab choose from filtered list
        int randomIndex = Random.Range(0, possibleCards.Count);
        GameObject cardPrefab = possibleCards[randomIndex];

        // Spawn karo canvas ke center par
        GameObject spawnedCard = Instantiate(cardPrefab, cardCanvasRoot);

        // Random value generate
        int randomValue = Random.Range(1, 6);

        // Card ke andar text dhundo aur assign karo
        Transform textTransform = spawnedCard.transform.Find("NumberOFcards");
        if (textTransform != null)
        {
            Text valueText = textTransform.GetComponent<Text>();
            if (valueText != null)
            {
                if (cardPrefab.name == "HouseCard")
                    valueText.text = "+" + randomValue;
                else
                    valueText.text = "x" + randomValue;
            }
        }

        // Store value according to card type
        switch (cardPrefab.name)
        {
            case "StandardTurretCard":
                StandardTurretCards += randomValue;
                PlayerPrefs.SetInt("StandardTurretCards", StandardTurretCards);
                break;
            case "MissileTurretCard":
                MissileTurretCards += randomValue;
                PlayerPrefs.SetInt("MissileTurretCards", MissileTurretCards);
                break;
            case "LaserTurretCard":
                LaserTurretCards += randomValue;
                PlayerPrefs.SetInt("LaserTurretCards", LaserTurretCards);
                break;
            case "HouseCard":
                HouseHealthCards += randomValue;
                PlayerPrefs.SetInt("HouseHealthCards", HouseHealthCards);
                break;
        }

        PlayerPrefs.Save();

        // Auto hide after 3 sec
        StartCoroutine(HideCardAfterDelay(spawnedCard, 3f));

        return spawnedCard;
    }*/
    public GameObject SpawnRandomCard()
    {
        if (Cards.Length == 0 || cardCanvasRoot == null)
        {
            Debug.LogWarning("Cards ya cardCanvasRoot assign nahi hai!");
            return null;
        }

        // ✅ Filtered + weighted list
        List<GameObject> availableCards = new List<GameObject>();

        foreach (var card in Cards)
        {
            if (card.name == "HouseCard")
            {
                // Sirf tab allow jab health low ho
                if (PlayerTower.instance.currentHealth < PlayerTower.instance.maxHealth)
                {
                    for (int i = 0; i < houseCardWeight; i++)
                        availableCards.Add(card);
                }
            }
            else if (card.name == "StandardTurretCard" && PlayerPrefs.GetInt("Turret_0_Unlocked", 0) == 1)
            {
                for (int i = 0; i < turretCardWeight; i++)
                    availableCards.Add(card);
            }
            else if (card.name == "MissileTurretCard" && PlayerPrefs.GetInt("Turret_1_Unlocked", 0) == 1)
            {
                for (int i = 0; i < turretCardWeight; i++)
                    availableCards.Add(card);
            }
            else if (card.name == "LaserTurretCard" && PlayerPrefs.GetInt("Turret_2_Unlocked", 0) == 1)
            {
                for (int i = 0; i < turretCardWeight; i++)
                    availableCards.Add(card);
            }
        }

        // ✅ Agar list ab bhi empty hai, fallback (safety net)
        if (availableCards.Count == 0)
        {
            Debug.Log("⚠ No eligible cards → fallback to turret cards if any unlocked");
            foreach (var card in Cards)
            {
                if (card.name != "HouseCard")
                    availableCards.Add(card);
            }
        }

        // ✅ Random card choose
        int randomIndex = Random.Range(0, availableCards.Count);
        GameObject cardPrefab = availableCards[randomIndex];

        // Purane cards clear
        foreach (Transform child in cardCanvasRoot)
            Destroy(child.gameObject);

        // Spawn canvas ke center par
        GameObject spawnedCard = Instantiate(cardPrefab, cardCanvasRoot);

        // Random value
        int randomValue = Random.Range(1, 6);

        // Update text
        Transform textTransform = spawnedCard.transform.Find("NumberOFcards");
        if (textTransform != null)
        {
            Text valueText = textTransform.GetComponent<Text>();
            if (valueText != null)
            {
                if (cardPrefab.name == "HouseCard")
                    valueText.text = "+100"; // Always full heal
                else
                    valueText.text = "x" + randomValue;
            }
        }

        // Save PlayerPrefs values
        switch (cardPrefab.name)
        {
            case "StandardTurretCard":
                int std = PlayerPrefs.GetInt("Turret_0_Cards", 0);
                std += randomValue;
                PlayerPrefs.SetInt("Turret_0_Cards", std);
                break;

            case "MissileTurretCard":
                int mis = PlayerPrefs.GetInt("Turret_1_Cards", 0);
                mis += randomValue;
                PlayerPrefs.SetInt("Turret_1_Cards", mis);
                break;

            case "LaserTurretCard":
                int las = PlayerPrefs.GetInt("Turret_2_Cards", 0);
                las += randomValue;
                PlayerPrefs.SetInt("Turret_2_Cards", las);
                break;

            case "HouseCard":
                // Tower heal
                if (PlayerTower.instance != null)
                {
                    PlayerTower.instance.currentHealth = PlayerTower.instance.maxHealth;
                    PlayerTower.instance.UpdateHealthBar();
                }
                break;
        }
        PlayerPrefs.Save();
        StartCoroutine(HideCardAfterDelay(spawnedCard, 3f));
        if (PauseMenuInstance != null)
        {
            PauseMenuInstance.UpdateUpgradeUI();
        }

        return spawnedCard;
    }


    public void TryUpgradeTurret(int turretIndex)
    {
        // Check card counts
        int required = 5; // example cost
        int current = PlayerPrefs.GetInt($"Cards_Turret_{turretIndex}", 0);

        if (current >= required)
        {
            // Deduct cards
            current -= required;
            PlayerPrefs.SetInt($"Cards_Turret_{turretIndex}", current);

            // Increase turret level
            int newLevel = PlayerPrefs.GetInt($"TurretLevel_{turretIndex}", 1) + 1;
            PlayerPrefs.SetInt($"TurretLevel_{turretIndex}", newLevel);

            PlayerPrefs.Save();

            // Upgrade all placed turrets
            Turret[] turrets = FindObjectsOfType<Turret>();
            foreach (var t in turrets)
            {
                if (t.turretIndex == turretIndex)
                    t.ApplyUpgradeLevel(newLevel);
            }

            Debug.Log($"Turret {turretIndex} upgraded to Level {newLevel}");
        }
        else
        {
            Debug.Log("Not enough cards to upgrade turret!");
        }
    }

    private bool IsTurretUnlocked(string turretType)
    {
        // Example check
        switch (turretType)
        {
            case "Standard": return PlayerPrefs.GetInt("StandardTurretUnlocked", 1) == 1; // by default unlocked
            case "Missile": return PlayerPrefs.GetInt("MissileTurretUnlocked", 0) == 1;
            case "Laser": return PlayerPrefs.GetInt("LaserTurretUnlocked", 0) == 1;
        }
        return false;
    }



    private IEnumerator HideCardAfterDelay(GameObject card, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (card != null)
        {
            Destroy(card);
        }
    }


    void Update()
    {
        if (GameIsOver)
        {
            EndGame();
            /*CameraController.instance.enabled = false;
            if (GameReviveUi.activeSelf)
            {
                YesButton.fillAmount -= Time.deltaTime / 2;
                if (YesButton.fillAmount <= 0)
                {
                    YesButton.fillAmount = 0;
                    EndGame();
                    GameReviveUi.SetActive(false);
                }
            }
            return;*/
        }

        if (PlayerStats.Lives <= 0)
        {
            /*if (isrevied || reviveDecline)
            {
                EndGame();
            }
            else
            {
                enemiesalive = WaveSpawner.EnemiesAlive;
                ReviveGame();
            }*/
            EndGame();
        }
    }

    void EndGame()
    {
        //PlayerStats.Rounds -=1;
        gameOverParent.SetActive(true);
        GameIsOver = true;
        gameOverUI.SetActive(true);
        //Time.timeScale = 0;
    }

    void ReviveGame()
    {
        GameIsOver = true;
        gameOverParent.SetActive(true);
        GameReviveUi.SetActive(true);
        YesButton.fillAmount = 1f; // Ensure fill amount is reset when revive option is presented
    }

    public void reviedYesbutton()
    {
        GameIsOver = false;
        Time.timeScale = 1f; // Resume game time
        WaveSpawner.EnemiesAlive = enemiesalive;
        Debug.Log(enemiesalive.ToString());
        Debug.Log(WaveSpawner.EnemiesAlive);
        PlayerStats.Lives = 66;
        PlayerTower.instance.currentHealth = 66; // Sync PlayerTower health
        PlayerTower.instance.UpdateHealthBar(); // Update health bar
        isrevied = true;
        gameOverParent.SetActive(false);
        GameReviveUi.SetActive(false);
        CameraController.instance.enabled = true; // Re-enable CameraController
        YesButton.fillAmount = 1f; // Reset fill amount for next use
    }

    public void RevivedNoButton()
    {
        EndGame();
        GameReviveUi.SetActive(false);
        reviveDecline = true;
    }

    public void WinLevel()
    {
        int lastSceneIndex = SceneManager.sceneCountInBuildSettings - 1;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (lastSceneIndex > currentSceneIndex)
        {
            PlayerPrefs.SetInt("levelReached", currentSceneIndex + 1);
        }
        SaveStars(currentSceneIndex, PlayerTower.instance.currentHealth);
        //GameIsOver = true;
        completeLevelUI.SetActive(true);
    }

    public void SaveStars(int levelIndex, float starsEarned)
    {
        // Create a unique key for each level
        string key = "StarsLevel" + levelIndex;
        PlayerPrefs.SetFloat(key, starsEarned);
        PlayerPrefs.Save();
    }
}
