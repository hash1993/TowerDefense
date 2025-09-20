using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneFader : MonoBehaviour {


	public static SceneFader instance;
	public Image img;
	public AnimationCurve curve;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start ()
	{
		StartCoroutine(FadeIn());
	}

	public void FadeTo (string scene)
	{
		StartCoroutine(FadeOut(scene));
	}
	//fade out to new panel instead of scene
	public void FadeToPanel (GameObject Panel)
	{
		StartCoroutine(FadeOutPanel(Panel));
	}

	IEnumerator FadeIn ()
	{
		float t = 1f;

		while (t > 0f)
		{
			t -= Time.deltaTime;
			//transparent karta black screen ko 
			float a = curve.Evaluate(t);
			img.color = new Color (0f, 0f, 0f, a);
			yield return 0;
		}
	}

	IEnumerator FadeOut(string scene)
	{
		float t = 0f;

		while (t < 1f)
		{
			t += Time.deltaTime;
			//transparent se opaque karta
			float a = curve.Evaluate(t);
			img.color = new Color(0f, 0f, 0f, a);
			yield return 0;
		}

		SceneManager.LoadScene(scene);
	}
	
	IEnumerator FadeOutPanel(GameObject Panel)
	{
		float t = 0f;

		while (t < 1f)
		{
			t += Time.deltaTime;
			//transparent se opaque karta
			float a = curve.Evaluate(t);
			img.color = new Color(0f, 0f, 0f, a);
			yield return 0;
			StartCoroutine(FadeIn());
		}

		Panel.gameObject.SetActive(true);
	}

}
