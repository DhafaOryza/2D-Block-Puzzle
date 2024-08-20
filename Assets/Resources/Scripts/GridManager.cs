using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] Vector2Int gridSize;
    [SerializeField] int unityGridSize;
    [SerializeField] GameObject Prefab;
    public int UnityGridSize { get { return unityGridSize; } }

    Dictionary<Vector2Int, Node> grid = new Dictionary<Vector2Int, Node>();
    Dictionary<Vector2Int, Node> Grid { get { return grid; } }

    private void Awake()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        Vector2Int offset = new(gridSize.x / 2, gridSize.y / 2); // Adjust based on your grid size
        for (int x = -offset.x; x < gridSize.x - offset.x; x++) // Start from negative offset
        {
            for (int y = -offset.y; y < gridSize.y - offset.y; y++) // Start from negative offset
            {
                Vector2Int cords = new Vector2Int(x, y);
                Vector2 position = new Vector2(cords.x, cords.y); // Adjust position calculation if needed

                if (Physics2D.OverlapPoint(position, LayerMask.GetMask("Obstacle")) == null)
                {
                    grid.Add(cords, new Node(cords)); // Only add if no obstacle
                    GameObject prefab = Instantiate(Prefab, position, Prefab.transform.rotation);
                    prefab.transform.SetParent(transform);
                }
            }
        }
    }
}
