using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwipeController : MonoBehaviour
{
    [Header("Map Name References")]
    [SerializeField] private List<string> _mapsName = new List<string>();
    [SerializeField] private Text _mapText;

    public Button nextBtn, previousBtn;

    [SerializeField] int CurrentTheme;
    [SerializeField] int MaxTheme;

    void Start()
    {
        CurrentTheme = IndexLevelCollection.Instance.levelIndexCollection;
        MovePage();
        UpdateCursorButton();
    }

    public void Next()
    {
        CurrentTheme++;
        MovePage();
        UpdateCursorButton();
    }

    public void Previous()
    {
        CurrentTheme--;
        MovePage();
        UpdateCursorButton();
    }

    void MovePage()
    {
        if (CurrentTheme == 0)
        {
            _mapText.text = _mapsName[CurrentTheme];
            IndexLevelCollection.Instance.levelIndexCollection = CurrentTheme;
        }
        else if (CurrentTheme == 1)
        {
            _mapText.text = _mapsName[CurrentTheme];
            IndexLevelCollection.Instance.levelIndexCollection = CurrentTheme;
        }
        else if (CurrentTheme == 2)
        {
            _mapText.text = _mapsName[CurrentTheme];
            IndexLevelCollection.Instance.levelIndexCollection = CurrentTheme;
        }
    }

    void UpdateCursorButton()
    {
        nextBtn.interactable = true;
        previousBtn.interactable = true;

        if (CurrentTheme == 0) previousBtn.interactable = false;
        else if (CurrentTheme == MaxTheme) nextBtn.interactable = false;
    }
}
