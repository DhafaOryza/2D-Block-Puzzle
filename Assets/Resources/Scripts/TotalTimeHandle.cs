using UnityEngine;
using UnityEngine.UI;

public class TotalTimeHandle : MonoBehaviour
{
    public Text totalTimeText;

    void Start()
    {
        int totalTime = Mathf.FloorToInt(TotalTime.Instance.CallculateProgressTime());

        totalTimeText.text = "Time: " + totalTime.ToString();
    }
}
