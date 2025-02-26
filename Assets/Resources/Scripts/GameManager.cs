using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Awake()
    {
        AdsManager.Instance.bannerAds.LoadAd();
    }
}
