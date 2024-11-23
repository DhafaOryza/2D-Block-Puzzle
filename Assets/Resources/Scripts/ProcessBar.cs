using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ProcessBar : MonoBehaviour
{
    public LevelManager levelManager;
    public SaveSystem saveSystem;
    public ScoreManager scoreManager;

    public Text scoreText;
    public Text processText;
    public Image processFill;
    public string nextScene;

    void Start()
    {
        StartCoroutine(StartFunction());
    }

    private IEnumerator StartFunction()
    {
        yield return new WaitForEndOfFrame();

        int levelIndex = saveSystem.LoadLevelIndex();
        if (levelIndex >= 0 && levelIndex < levelManager.levelCollection.levelCollection.Count)
        {
            int targetPoint = levelManager.levelCollection.levelCollection[levelIndex].targetPoint;
            processText.text = targetPoint.ToString();
            StartCoroutine(UpdateProgressBar(targetPoint));
        }
        else
        {
            Debug.LogError($"Level index {levelIndex} is out of range. Ensure that it is between 0 and {levelManager.levelCollection.levelCollection.Count - 1}.");
        }
    }


    IEnumerator UpdateProgressBar(int targetPoint)
    {
        // Prevent division by zero
        if (targetPoint <= 0)
        {
            Debug.LogWarning("Target point is zero or negative; progress bar will stay at 0.");
            processFill.fillAmount = 1f;
            yield break;
        }

        // Continuously update until we reach or exceed the target
        while (int.Parse(scoreText.text) < targetPoint)
        {
            // Debug log to track score progress
            Debug.Log($"Current Score: {scoreText.text}, Target Score: {targetPoint}");

            // Calculate the progress as a fraction of the target
            float processValue = Mathf.Clamp01(float.Parse(scoreText.text) / targetPoint);

            // Update the fill amount
            processFill.fillAmount = processValue;

            // Wait until the next frame before continuing the loop
            yield return null;
        }

        // Ensure the progress bar fills completely when the target is reached
        processFill.fillAmount = 1f;
        LoadIfTargetReached();
        Debug.Log("Target reached! Progress bar filled.");
    }

    private void LoadIfTargetReached()
    {
        scoreManager.SaveTotalScore();
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
        AdsManager.Instance.interstitialAds.nextScene = this.nextScene;
    }
}