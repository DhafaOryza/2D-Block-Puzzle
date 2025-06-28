using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class ProcessBar : MonoBehaviour
{
    [Header("Game Class")]
    public SaveSystem saveSystem;
    public ScoreManager scoreManager;
    public Scores scores;

    [Header("Game Object")]
    public Text processText;
    public Text scoreText;
    public Image processFill;
    public int indexScene;

    void Start()
    {
        StartCoroutine(StartFunction());
    }

    private IEnumerator StartFunction()
    {
        yield return new WaitForEndOfFrame();

        int levelIndex = saveSystem.LoadLevelIndex();
        if (levelIndex >= 0 && levelIndex < LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection).Count)
        {
            int targetPoint = LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[levelIndex].targetPoint;
            processText.text = targetPoint.ToString();
            StartCoroutine(UpdateProgressBar(targetPoint));
        }
        else
        {
            Debug.LogError($"Level index {levelIndex} is out of range. Ensure that it is between 0 and {LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection).Count - 1}.");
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
        while (scores.currentScore < targetPoint)
        {
            // Calculate the progress as a fraction of the target
            float processValue = Mathf.Clamp01(float.Parse(scores.currentScore.ToString()) / targetPoint);

            // Update the fill amount
            processFill.fillAmount = processValue;

            // Update the score text
            scoreText.text = $"{scores.currentScore}";

            // Update the text position
            UpdateTextPosition(processValue);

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
        Time.timeScale = 0f;

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        LoadingAnimation.Instance.StartLoadScene(nextSceneIndex);
    }

    private void UpdateTextPosition(float fillAmount)
    {
        // Get the progress bar's RectTransform
        RectTransform progressBarRect = processFill.GetComponent<RectTransform>();

        // Get the text's RectTransform
        RectTransform textRect = scoreText.GetComponent<RectTransform>();

        // Calculate the new position of the text based on the fill amount
        Vector2 newPosition = new Vector2(
            Mathf.Lerp(progressBarRect.rect.xMin, progressBarRect.rect.xMax, fillAmount),
            textRect.anchoredPosition.y // Keep the same Y position
        );

        // Set the new anchored position of the text
        textRect.anchoredPosition = newPosition;
    }

}