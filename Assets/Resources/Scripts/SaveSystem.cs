using UnityEngine;
using UnityEngine.UI;

public class SaveSystem : MonoBehaviour
{
    public static int index;
    public Text text;

    void Start()
    {
        text.text = index.ToString();
    }

    public void SaveLevelIndex(int levelIndex)
    {
        index = levelIndex;
    }

    public int LoadLevelIndex()
    {
        return index;
    }

    public void SaveNextLevelIndex()
    {
        index++;
    }
}
