using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Countdown : MonoBehaviour
{
    public static Countdown Instance { get; set; }

    public Text text;
    public float[] timer;
    public ScoreManager scoreManager;
    public int indexScene;

    [SerializeField] private Canvas _mainCanvas;
    [SerializeField] private GameObject _endAnimation;

    public void StartTimer()
    {
        StartCoroutine(Timer());
    }

    public IEnumerator Timer()
    {
        yield return new WaitForEndOfFrame();

        while (timer[IndexLevelCollection.Instance.levelIndexCollection] > 1)
        {
            timer[IndexLevelCollection.Instance.levelIndexCollection] -= Time.deltaTime;
            text.text = Mathf.Floor(timer[IndexLevelCollection.Instance.levelIndexCollection]).ToString();

            TotalTime.Instance.time = timer[IndexLevelCollection.Instance.levelIndexCollection];
            yield return null;
        }

        Instantiate(_endAnimation, _mainCanvas.transform);
        scoreManager.SaveTotalScore();
    }

}
