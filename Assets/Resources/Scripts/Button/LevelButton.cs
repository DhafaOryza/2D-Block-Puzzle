using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public List<Button> buttons;
    public Sprite Unlocked, Locked, Unfinished, Finished;
    public Route route;
    public SaveSystem saveSystem;

    void Start()
    {
        StartCoroutine(InitializeButtonsFlow());
    }

    private IEnumerator InitializeButtonsFlow()
    {
        yield return new WaitForSeconds(0.0001f);
        // GetButtons first
        yield return StartCoroutine(GetButtons());
    }

    private IEnumerator GetButtons()
    {
        buttons.Clear();
        yield return new WaitForEndOfFrame();

        for (int i = 0; i < transform.childCount; i++)
        {
            var button = transform.GetChild(i).GetComponent<Button>();
            if (button != null)
            {
                buttons.Add(button);
            }
            else
            {
                Debug.LogWarning($"Child {transform.GetChild(i).name} does not have a Button component!");
            }
        }

        Debug.Log($"Total buttons added: {buttons.Count}");
        yield return StartCoroutine(LoadButtons());
    }

    private IEnumerator LoadButtons()
    {
        yield return new WaitForEndOfFrame();

        var level = LevelManager.Instance.GetLevelListByIndex(route.indexCollection);

        for (int i = 0; i < level.Count; i++)
        {
            if (buttons != null)
            {
                // Locked ? true || false
                if (level[i].isLocked)
                {
                    buttons[i].interactable = false;
                    buttons[i].GetComponent<Image>().sprite = Locked;
                }
                else
                {
                    buttons[i].GetComponent<Image>().sprite = Unlocked;
                }

                // Finished ? true || false
                if (level[i].unfinished && !level[i].finished)
                {
                    buttons[i].GetComponent<Image>().sprite = Unfinished;
                }
                else if (level[i].finished)
                {
                    buttons[i].GetComponent<Image>().sprite = Finished;
                }

                buttons[i].onClick.AddListener(OnButtonClick);
            }
        }

        yield return StartCoroutine(LoadIndexButtons());
    }

    private IEnumerator LoadIndexButtons()
    {
        yield return new WaitForEndOfFrame();

        for (int i = 0; i < buttons.Count; i++)
        {
            int index = i; // Create a local copy of i
            buttons[i].onClick.AddListener(() => saveSystem.SaveLevelIndex(index));
        }

        yield return null;
    }

    private void OnButtonClick()
    {
        FindAnyObjectByType<AudioManager>().TouchButtonSfx();
        FindAnyObjectByType<LoadAsync>().TaskOnClick(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
