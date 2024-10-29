using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public List<Button> buttons;
    public Sprite Unlocked, Locked;
    public LevelManager levelManager;


    void Update()
    {
        var level = levelManager.levelCollection.levelCollection;
        for (int i = 0; i < level.Count; i++)
        {
            if (level[i].isLocked)
            {
                buttons[i].interactable = false;
                buttons[i].GetComponent<Image>().sprite = Locked;
                buttons[i].transform.GetChild(1).gameObject.SetActive(true);
            }
            else
            {
                buttons[i].GetComponent<Image>().sprite = Unlocked;
                buttons[i].transform.GetChild(1).gameObject.SetActive(false);
            }
        }
    }
}
