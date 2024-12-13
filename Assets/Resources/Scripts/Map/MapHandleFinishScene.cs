using UnityEngine;
using UnityEngine.UI;

public class MapHandleFinishScene : MonoBehaviour
{
    public Image background;
    public Image resultBackground;

    public Sprite[] backgroundSprite;
    public Sprite[] resultBgsprite;

    void Awake()
    {
        int indexTheme = IndexLevelCollection.Instance.levelIndexCollection;

        background.sprite = backgroundSprite[indexTheme];
        resultBackground.sprite = resultBgsprite[indexTheme];
    }
}
