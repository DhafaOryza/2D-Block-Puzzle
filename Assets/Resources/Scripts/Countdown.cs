using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Countdown : MonoBehaviour
{
    public Text text;
    public float[] timer;
    public ScoreManager scoreManager;
    public int indexScene;

    void Start()
    {
        StartCoroutine(Timer());
    }

    IEnumerator Timer()
    {
        yield return new WaitForEndOfFrame();

        while (timer[IndexLevelCollection.Instance.levelIndexCollection] > 0)
        {
            timer[IndexLevelCollection.Instance.levelIndexCollection] -= Time.deltaTime;
            text.text = Mathf.Floor(timer[IndexLevelCollection.Instance.levelIndexCollection]).ToString();

            TotalTime.Instance.time = timer[IndexLevelCollection.Instance.levelIndexCollection];
            yield return null;
        }

        scoreManager.SaveTotalScore();
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
        AdsManager.Instance.interstitialAds.IndexScene = this.indexScene;
    }

}
