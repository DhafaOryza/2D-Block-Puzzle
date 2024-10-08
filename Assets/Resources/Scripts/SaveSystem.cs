using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static int index;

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
