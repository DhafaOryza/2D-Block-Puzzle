using UnityEngine;

public class IndexLevelCollection : MonoBehaviour
{
    public static IndexLevelCollection Instance { get; set; }
    public static event System.Action<int> OnLevelIndexChanged;

    private int _levelIndexCollection;
    public int levelIndexCollection
    {
        get => _levelIndexCollection;
        set
        {
            if (_levelIndexCollection != value)
            {
                _levelIndexCollection = value;
                OnLevelIndexChanged?.Invoke(_levelIndexCollection);
            }
        }
    }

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
}
