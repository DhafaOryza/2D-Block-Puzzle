using UnityEngine;
using UnityEngine.UI;

public class RotateButton : MonoBehaviour
{
    public GameObject mobileButton;
    public DragDrop dragDrop;

    void Start()
    {
        Button button = mobileButton.GetComponent<Button>();
        button.onClick.AddListener(RotateButtonShape);
        // if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        // {
        //     mobileButton.SetActive(true);
        // }
        // else
        // {
        //     mobileButton.SetActive(false);
        // }
    }

    public void RotateButtonShape()
    {
        dragDrop.RotateShape();
    }
}
