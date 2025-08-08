using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneController : MonoBehaviour
{
    public string sceneName;               // Target scene
    public GameObject loadingScreen;       // Loading panel
    public Slider progressBar;             // Progress bar slider
    public float additionalDelay = 2f;     // Delay after slider is full (in seconds)

    public void SceneChange()
    {
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        loadingScreen.SetActive(true); // Show loading screen

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float targetProgress = 0;

        while (!operation.isDone)
        {
            // Calculate target progress
            targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Smoothly fill the slider to match the loading progress
            if (progressBar != null)
                progressBar.value = Mathf.MoveTowards(progressBar.value, targetProgress, Time.deltaTime);

            // When loading reaches 90% (Unity's async threshold), wait
            if (operation.progress >= 0.9f && progressBar.value >= 0.99f)
            {
                // Optional: keep slider at full for a moment
                yield return new WaitForSeconds(additionalDelay);

                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
