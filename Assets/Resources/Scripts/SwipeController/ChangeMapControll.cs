using UnityEngine;

public class ChangeMapControll : MonoBehaviour
{
    private int currentPage = 0;

    [SerializeField] private GameObject campMap;
    [SerializeField] private GameObject beachMap;
    [SerializeField] private GameObject farmMap;
    [SerializeField] private Transform parentMap;

    void Start()
    {
        // Subscribe to the event
        IndexLevelCollection.OnLevelIndexChanged += OnLevelIndexChanged;

        // Initialize the map based on the current index when the scene loads
        InitializeMap(IndexLevelCollection.Instance.levelIndexCollection);
    }

    private void OnDestroy()
    {
        // Unsubscribe from the event to avoid memory leaks
        IndexLevelCollection.OnLevelIndexChanged -= OnLevelIndexChanged;
    }

    void OnLevelIndexChanged(int newIndex)
    {
        // Update the map visibility based on the new index
        UpdateMap(newIndex);

        // Update the current page
        currentPage = newIndex;
    }

    private void InitializeMap(int initialIndex)
    {
        // Set the correct map to be displayed based on the initial index
        UpdateMap(initialIndex);
        currentPage = initialIndex;
    }

    private void UpdateMap(int mapIndex)
    {
        // Set the specified map as the last sibling, effectively bringing it to the front
        if (mapIndex == 0)
        {
            campMap.transform.SetAsLastSibling();
        }
        else if (mapIndex == 1)
        {
            beachMap.transform.SetAsLastSibling();
        }
        else if (mapIndex == 2)
        {
            farmMap.transform.SetAsLastSibling();
        }
    }
}
