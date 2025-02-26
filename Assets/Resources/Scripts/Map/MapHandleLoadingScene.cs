using UnityEngine;
using UnityEngine.UI;

public class MapHandleLoadingScene : MonoBehaviour
{
    public Image background;

    public Sprite[] backgroundSprite;

    void Awake()
    {
        int indexTheme = IndexLevelCollection.Instance.levelIndexCollection;

        background.sprite = backgroundSprite[indexTheme];
    }
}
