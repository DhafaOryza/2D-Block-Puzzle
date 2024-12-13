using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinishWindowManager : MonoBehaviour
{
    [Header("Function")]
    public SaveSystem saveSystem;
    public ScoreManager scoreManager;

    [Header("Image Source")]
    public List<Sprite> winTextSprite;

    [Header("Game Object")]
    public Text levelText;
    public Image winText;
    public Button restartButton;
    public Button nextButton;

    // Unlock the next level after winning
    public void UnlockNextLevel()
    {
        levelText.text = $"Level {LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[saveSystem.LoadLevelIndex()].levelNumber}";
        StartCoroutine(CheckTargetPointReached());
    }

    IEnumerator CheckTargetPointReached()
    {
        yield return new WaitForEndOfFrame();

        int currentLevelIndex = saveSystem.LoadLevelIndex();

        if (currentLevelIndex < 0 || currentLevelIndex >= LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection).Count)
        {
            yield break;
        }

        int targetPoint = LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].targetPoint;

        // Keep checking until we reach the target
        while (scoreManager.totalScores.currentScores < targetPoint)
        {
            int currentScores = scoreManager.totalScores.currentScores;

            winText.sprite = winTextSprite[0];
            LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].unfinished = true;

            nextButton.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(true);
            // Wait a frame before checking again
            yield return null;
        }

        // When the target point is reached, update the level information
        LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].star = 3;

        if (LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].star == 3)
        {
            if (currentLevelIndex + 1 < LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection).Count)
            {
                LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex + 1].isLocked = false;
                LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].unfinished = false;
                LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[currentLevelIndex].finished = true;
                nextButton.gameObject.SetActive(true);
                restartButton.gameObject.SetActive(false);
                winText.sprite = winTextSprite[1];
                LevelManager.Instance.SaveLevels();
            }
            else
            {
                nextButton.gameObject.SetActive(false);
                restartButton.gameObject.SetActive(true);
            }
        }
    }
}
