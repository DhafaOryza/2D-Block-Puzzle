using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Countdown : MonoBehaviour
{
    public Text text;
    public float timer;
    public ScoreManager scoreManager;
    public string nextScene;

    void Start()
    {
        StartCoroutine(Timer());
    }

    IEnumerator Timer()
    {
        yield return new WaitForEndOfFrame();

        while (timer > 0)
        {
            timer -= Time.deltaTime;
            text.text = Mathf.Floor(timer).ToString();

            TotalTime.Instance.time = timer;
            yield return null;
        }

        scoreManager.SaveTotalScore();
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
        AdsManager.Instance.interstitialAds.nextScene = this.nextScene;
        Debug.Log("Times Up, watch the ad");
    }

}
