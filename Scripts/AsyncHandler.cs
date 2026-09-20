using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AsyncHandler : MonoBehaviour
{
	public GameObject loading_screen;
    public void DisplayLoadingScreen(string scene)
	{
		loading_screen.SetActive(true);
		StartCoroutine(LoadMainScene(scene));
	}

	IEnumerator LoadMainScene(string scene)
	{
		AsyncOperation load_operation = SceneManager.LoadSceneAsync(scene);
		while(!load_operation.isDone)
		{
			yield return null;
		}
	}
}
