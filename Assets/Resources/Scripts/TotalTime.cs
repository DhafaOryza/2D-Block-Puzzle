using UnityEngine;

public class TotalTime : MonoBehaviour
{
    public float time;

    public static TotalTime Instance { get; set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public float CallculateProgressTime()
    {
        float calculateTime = 120f - time;
        return calculateTime;
    }
}
