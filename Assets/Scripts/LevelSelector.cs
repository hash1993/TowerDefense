using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour {

	public SceneFader fader;

	public Button[] levelButtons;
	public Image[] LockImages;
    public Image[] StarsFillImage;

	void Start ()
	{
		int levelReached = PlayerPrefs.GetInt("levelReached", 1);

		for (int i = 0; i < levelButtons.Length; i++)
		{
			if (i + 1 > levelReached)
            {
                levelButtons[i].interactable = false;
                LockImages[i].gameObject.SetActive(true);
            }
            else
            {
                LockImages[i].gameObject.SetActive(false);
            }
				

            string key = "StarsLevel" + (i + 1);
            float stars = 0;

            // Check if the key exists
            if (PlayerPrefs.HasKey(key))
            {
                stars = PlayerPrefs.GetFloat(key);
            }
            else
            {
                // Set default stars value (0) if key doesn't exist
                PlayerPrefs.SetFloat(key, stars);
                PlayerPrefs.Save();
            }
            if (StarsFillImage.Length > i)
            {
                StarsFillImage[i].fillAmount = stars/100;
            }
        }
	}

	public void Select (string levelName)
	{
        if (FirebaseManager.Instance)
        {
            FirebaseManager.Instance.LogLevelStartedEvent(levelName);
        }
		fader.FadeTo(levelName);
	}

}
