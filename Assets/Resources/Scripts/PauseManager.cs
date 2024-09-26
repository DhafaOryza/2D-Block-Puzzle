using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public Button pauseButton;
    public Button resumeButton;
    public GameObject pausePanel;
    private bool isPaused;

    private void Start()
    {
        // pause button
        pauseButton = GetComponent<Button>();
        pauseButton.onClick.AddListener(PauseFunc);

        // resume button
        resumeButton.onClick.AddListener(ResumeFunc);
    }

    private void Update()
    {
        if (isPaused)
        {
            Time.timeScale = 0;
            pausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
            pausePanel.SetActive(false);
        }
    }

    private void PauseFunc()
    {
        isPaused = true;
        Time.timeScale = 0;
        pausePanel.SetActive(true);
    }

    private void ResumeFunc()
    {
        isPaused = false;
        Time.timeScale = 1;
        pausePanel.SetActive(false);
    }
}
