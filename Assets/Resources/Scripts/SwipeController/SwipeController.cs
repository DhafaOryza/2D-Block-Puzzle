using UnityEngine;
using UnityEngine.UI;

public class SwipeController : MonoBehaviour
{
    [Header("Game Object")]
    public GameObject campMapName;
    public GameObject beachMapName;
    public GameObject farmMapName;
    public Transform parentMapName;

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
            campMapName.transform.SetAsLastSibling();
            IndexLevelCollection.Instance.levelIndexCollection = CurrentTheme;
        }
        else if (CurrentTheme == 1)
        {
            beachMapName.transform.SetAsLastSibling();
            IndexLevelCollection.Instance.levelIndexCollection = CurrentTheme;
        }
        else if (CurrentTheme == 2)
        {
            farmMapName.transform.SetAsLastSibling();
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
