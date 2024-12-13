using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapHandle : MonoBehaviour
{
    public Image BackgroundGame;
    public Image playArea;
    public Image blockBoard;

    [Header("Sprite")]
    public Sprite[] backgroundSprite;
    public Sprite[] playAreaSprite;
    public Sprite[] blockBoardSprite;

    void Awake()
    {
        int indexTheme = IndexLevelCollection.Instance.levelIndexCollection;

        BackgroundGame.sprite = backgroundSprite[indexTheme];
        playArea.sprite = playAreaSprite[indexTheme];
        blockBoard.sprite = blockBoardSprite[indexTheme];
    }
}
