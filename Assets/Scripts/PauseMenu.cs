using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour {

	public GameObject ui;
	public GameObject uiShop;
    [Header("Upgrade System UI")]
    public Image[] TurretsFillImage;
    public Button[] UpgradeButton;
    public Text[] UpgradeText;
    public Text[] LevelText;
    public int[] RequiredCards; // e.g. {5, 8, 10} – kitne cards chahiye har upgrade ke liye

    public string menuSceneName = "MainMenu 1";

	public SceneFader sceneFader;
    private void OnEnable()
    {
        UpdateUpgradeUI();
    }
    void Update ()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
		{
			Toggle();
		}
	}

	public void Toggle ()
	{
		ui.SetActive(!ui.activeSelf);

		if (ui.activeSelf)
		{
			Time.timeScale = 0f;
		} else
		{
			Time.timeScale = 1f;
		}
	}
	
	public void ToggleShop ()
	{
		uiShop.SetActive(!uiShop.activeSelf);

		if (uiShop.activeSelf)
		{
			Time.timeScale = 0f;
		} else
		{
			Time.timeScale = 1f;
		}
	}

	public void Retry ()
	{
		Toggle();
		sceneFader.FadeTo(SceneManager.GetActiveScene().name);
    }

	public void Menu ()
	{
		Toggle();
		sceneFader.FadeTo(menuSceneName);
	}
    public void UpdateUpgradeUI()
    {
        // pehle unlock list load karo
        string unlockedIndexesString = PlayerPrefs.GetString("UnlockedTurrets", "");
        HashSet<int> unlockedTurrets = new HashSet<int>();
        if (!string.IsNullOrEmpty(unlockedIndexesString))
        {
            string[] indexes = unlockedIndexesString.Split(',');
            foreach (var indexStr in indexes)
            {
                if (int.TryParse(indexStr, out int index))
                    unlockedTurrets.Add(index);
            }
        }

        for (int i = 0; i < TurretsFillImage.Length; i++)
        {
            bool unlocked = unlockedTurrets.Contains(i);

            if (!unlocked)
            {
                TurretsFillImage[i].fillAmount = 0f;
                UpgradeText[i].text = "Locked";
                UpgradeButton[i].interactable = false;
                LevelText[i].text = "Lvl 0";
                continue;
            }

            int currentCards = PlayerPrefs.GetInt($"Turret_{i}_Cards", 0);
            int currentLevel = PlayerPrefs.GetInt($"TurretLevel_{i}", 1);
            int required = RequiredCards[Mathf.Clamp(currentLevel - 1, 0, RequiredCards.Length - 1)];

            float progress = Mathf.Clamp01((float)currentCards / required);
            TurretsFillImage[i].fillAmount = progress;

            UpgradeText[i].text = progress >= 1f ? "Upgrade Now" : $"{currentCards}/{required}";
            LevelText[i].text = $"Lvl {currentLevel}";

            UpgradeButton[i].interactable = progress >= 1f;
        }
    }


    public void UpgradeTurret(int index)
    {
        int currentCards = PlayerPrefs.GetInt($"Turret_{index}_Cards", 0);
        int currentLevel = PlayerPrefs.GetInt($"TurretLevel_{index}", 1);
        int required = RequiredCards[Mathf.Clamp(currentLevel - 1, 0, RequiredCards.Length - 1)];

        if (currentCards >= required)
        {
            currentCards -= required;
            currentLevel++;

            PlayerPrefs.SetInt($"Turret_{index}_Cards", currentCards);
            PlayerPrefs.SetInt($"TurretLevel_{index}", currentLevel);
            PlayerPrefs.Save();

            // 🔄 Replace all already placed turrets of this type with upgradedPrefab
            TurretBlueprint bp = BuildManager.instance.GetBlueprintByIndex(index);
            if (bp != null && bp.upgradedPrefab != null)
            {
                Turret[] turrets = FindObjectsOfType<Turret>();
                foreach (var t in turrets)
                {
                    if (t.turretIndex == index)
                    {
                        Vector3 pos = t.transform.position;
                        Quaternion rot = t.transform.rotation;
                        Destroy(t.gameObject);

                        GameObject newTurret = Instantiate(bp.upgradedPrefab, pos, rot);
                        Turret newComp = newTurret.GetComponent<Turret>();
                        newComp.turretIndex = index;
                    }
                }
            }

            Debug.Log($"Global upgrade: Turret {index} is now Level {currentLevel}");
            UpdateUpgradeUI();
        }
    }




}
