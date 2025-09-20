using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour {

	//public Text livesText;
	public Image livesImage;
	// Update is called once per frame
	void Update () {
		//livesText.text = PlayerStats.Lives.ToString() + " LIVES";
		livesImage.fillAmount = (float)PlayerStats.Lives/3;
	}
}
