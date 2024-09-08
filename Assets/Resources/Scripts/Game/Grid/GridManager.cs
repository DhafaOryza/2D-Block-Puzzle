using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    [SerializeField] Vector2Int gridSize;
    [SerializeField] private int unityGridSize;
    public GameObject gridSquare;
    public int UnityGridSize { get { return unityGridSize; } }

    readonly List<Vector2> validPositions = new();
    readonly Dictionary<Vector2Int, Node> grid = new();
    private List<GameObject> gridSquareList = new List<GameObject>();
    private LineIndicator lineIndicator;

    void Start()
    {
        lineIndicator = GetComponent<LineIndicator>();
        if (lineIndicator == null)
        {
            Debug.LogError("There's no LineIndicator component's in this gameObject");
        }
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
        int square_index = 0;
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
                gridSquareList[gridSquareList.Count - 1].GetComponent<GridSquare>().squareIndex = square_index;

                // Set the image color based on the position
                GridSquare gridSquareComponent = square.GetComponent<GridSquare>();
                bool isEven = (cords.x + cords.y) % 2 == 0; // Check if the sum of coordinates is even
                gridSquareComponent.SetImage(isEven); // Set image based on even/odd

                // Set the scale to normal size
                square.transform.localScale = new Vector3(1f, 1f, 1f); // Set to normal size

                // Set the parent and keep local scale
                square.transform.SetParent(this.transform, false); // Use 'false' to keep local scale
                square_index++;
            }
        }
    }

    private void CheckIfShapeCanBePlaced()
    {
        var squareIndexes = new List<int>();

        foreach (var square in gridSquareList)
        {
            var gridSquare = square.GetComponent<GridSquare>();

            if (gridSquare.selected && !gridSquare.squareOccupied)
            {
                squareIndexes.Add(gridSquare.squareIndex);
                gridSquare.selected = false;
                // gridSquare.ActiveSquare();
            }
        }

        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return;

        if (currentSelectedShape.totalSquareNumber == squareIndexes.Count)
        {
            foreach (var squareIndex in squareIndexes)
            {
                gridSquareList[squareIndex].GetComponent<GridSquare>().PlacedShapeOnBoard();
                foreach (var shapeSquare in currentSelectedShape.currentShape)
                {
                    Sprite shapeColor = shapeSquare.GetComponent<Image>().sprite;
                    gridSquareList[squareIndex].GetComponent<GridSquare>().activeImage.sprite = shapeColor;
                }
            }

            currentSelectedShape.shapeActive = false;

            var shapeDeactive = 0;
            foreach (var shape in shapeStorage.shapes)
            {
                if (!shape.shapeActive)
                {
                    shapeDeactive++;
                }
            }

            if (shapeDeactive == 3)
            {
                GameEvents.RequestNewShape();
                shapeDeactive = 0;
            }
        }
        else
        {
            GameEvents.MoveStartToStartPosition();
        }

        CheckIfAnyLineIsCompleted();
    }

    void CheckIfAnyLineIsCompleted()
    {
        List<int[]> lines = new List<int[]>();

        //columns
        foreach (var column in lineIndicator.columnIndex)
        {
            lines.Add(lineIndicator.GetVerticalLine(column));
        }

        //rows
        for (var row = 0; row < 9; row++)
        {
            List<int> data = new List<int>(9);
            for (var index = 0; index < 9; index++)
            {
                data.Add(lineIndicator.line_data[row, index]);
            }

            lines.Add(data.ToArray());
        }

        var completedLines = CheckIfSquaresAreCompleted(lines);

        if (completedLines > 2)
        {
            //TODO: Play Bonus Animation
        }

        //TODO: Add Scores
    }

    private int CheckIfSquaresAreCompleted(List<int[]> data)
    {
        List<int[]> completedLines = new List<int[]>();

        var linesCompleted = 0;

        foreach (var line in data)
        {
            var lineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = gridSquareList[squareIndex].GetComponent<GridSquare>();
                if (comp.squareOccupied == false)
                {
                    lineCompleted = false;
                }
            }

            if (lineCompleted)
            {
                completedLines.Add(line);
            }
        }

        foreach (var line in completedLines)
        {
            var completed = false;

            foreach (var squareIndex in line)
            {
                var comp = gridSquareList[squareIndex].GetComponent<GridSquare>();
                comp.Deactivate();
                completed = true;
            }

            foreach (var squareIndex in line)
            {
                var comp = gridSquareList[squareIndex].GetComponent<GridSquare>();
                comp.ClearOccupied();
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        return linesCompleted;
    }
}