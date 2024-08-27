using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] Vector2Int gridSize;
    [SerializeField] private int unityGridSize;
    public GameObject gridSquare;
    public int UnityGridSize { get { return unityGridSize; } }

    readonly List<Vector2> validPositions = new();
    readonly Dictionary<Vector2Int, Node> grid = new();
    private List<GameObject> gridSquareList = new List<GameObject>();

    void Start()
    {
        SpawnGridSquares();
    }

    private void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
    }

    private void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
    }

    private void SpawnGridSquares()
    {
        // Calculate the offset to center the grid
        Vector2Int offset = new(gridSize.x / 2, gridSize.y / 2);
        
        for (int x = -offset.x; x < gridSize.x - offset.x; x++)
        {
            for (int y = -offset.y; y < gridSize.y - offset.y; y++)
            {
                Vector2Int cords = new(x, y);
                Vector2 position = new(cords.x * unityGridSize, cords.y * unityGridSize); // Adjust position for spacing

                grid.Add(cords, new Node(cords));
                validPositions.Add(position);
                
                // Instantiate the square
                GameObject square = Instantiate(gridSquare, position, Quaternion.identity) as GameObject;
                gridSquareList.Add(square);

                // Set the image color based on the position
                GridSquare gridSquareComponent = square.GetComponent<GridSquare>();
                bool isEven = (cords.x + cords.y) % 2 == 0; // Check if the sum of coordinates is even
                gridSquareComponent.SetImage(isEven); // Set image based on even/odd

                // Set the scale to normal size
                square.transform.localScale = new Vector3(1f, 1f, 1f); // Set to normal size
                
                // Set the parent and keep local scale
                square.transform.SetParent(this.transform, false); // Use 'false' to keep local scale
            }
        }
    }

    private void CheckIfShapeCanBePlaced()
    {
        foreach (var square in gridSquareList)
        {
            var gridSquare = square.GetComponent<GridSquare>();

            if(gridSquare.CanUseThisSquare() == true)
            {
                gridSquare.ActiveSquare();
            }
        }
    }
}