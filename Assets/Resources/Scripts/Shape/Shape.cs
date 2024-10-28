using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Shape : MonoBehaviour
{
    public GameObject squareShepaImage;
    public int activeSquareCount;

    [HideInInspector]
    public ShapeData currentShapeData;
    public List<GameObject> currentShape = new List<GameObject>();
    public Vector3 startPosition;

    public int totalSquareNumber { get; set; }

    public bool shapeDragable = true;
    private RectTransform rectTransform;
    private Canvas canvas;
    public bool shapeActive = true;
    public List<Sprite> sprites;
    public List<int> colorsIndex;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        shapeDragable = false;
        shapeActive = true;
    }

    private void OnEnable()
    {
        GameEvents.MoveStartToStartPosition += MoveStartToStartPosition;
    }

    private void OnDisable()
    {
        GameEvents.MoveStartToStartPosition -= MoveStartToStartPosition;
    }

    void Update()
    {
        activeSquareCount = currentShape.Count(square => square.activeSelf);

        //  fix the bug
        if (!isOnStartPosition() && !IsAnyOfShapeSquareActive() && shapeActive == true)
        {
            shapeActive = false;
        }
    }

    public bool isOnStartPosition()
    {
        return rectTransform.localPosition == startPosition;
    }


    public bool IsAnyOfShapeSquareActive()
    {
        foreach (var square in currentShape)
        {
            if (square.gameObject.activeSelf)
            {
                return true;
            }
        }

        return false;
    }

    public void GenerateShape(ShapeData shapeData)
    {
        // Create the shape structure (the shapeData should have the arrangement)
        CreateShape(shapeData);

        // You can define here the number of different sprites you want per shape.
        // int colorCount = 2; // For shapes like those in the image, you want 2 different colors

        // Randomly select two different color indices
        int colorIndex1 = Random.Range(0, sprites.Count);
        int colorIndex2;

        do
        {
            colorIndex2 = Random.Range(0, sprites.Count);
        } while (colorIndex2 == colorIndex1); // Ensure the second color is different

        // Assign the first half of the shape with the first color, the second half with the second color
        for (int i = 0; i < currentShape.Count; i++)
        {
            var colorShape = currentShape[i].GetComponent<Image>();

            if (i < currentShape.Count / 2) // First half of squares
            {
                colorShape.sprite = sprites[colorIndex1];
                if (currentShape[i].activeSelf)
                {
                    colorsIndex.Add(colorIndex1);
                }
            }
            else // Second half of squares
            {
                colorShape.sprite = sprites[colorIndex2];
                if (currentShape[i].activeSelf)
                {
                    colorsIndex.Add(colorIndex2);
                }
            }
        }
    }

    public void RequestNewShape(ShapeData shapeData)
    {
        this.GetComponent<RotateButton>().mobileButton.SetActive(true);
        rectTransform.rotation = Quaternion.Euler(0, 0, 0);
        foreach (var shapeComponent in currentShape)
        {
            shapeComponent.GetComponent<RectTransform>().rotation = Quaternion.Euler(0, 0, 0);
        }
        rectTransform.localPosition = startPosition;
        colorsIndex = new List<int>();
        CreateShape(shapeData);

        // int colorCount = 2; // Again, using two different colors

        // Randomly select two different color indices
        int colorIndex1 = Random.Range(0, sprites.Count);
        int colorIndex2;

        do
        {
            colorIndex2 = Random.Range(0, sprites.Count);
        } while (colorIndex2 == colorIndex1);

        // Assign the first half of the shape with the first color, the second half with the second color
        for (int i = 0; i < currentShape.Count; i++)
        {
            var colorShape = currentShape[i].GetComponent<Image>();

            if (i < currentShape.Count / 2) // First half of squares
            {
                colorShape.sprite = sprites[colorIndex1];
                colorsIndex.Add(colorIndex1);
            }
            else // Second half of squares
            {
                colorShape.sprite = sprites[colorIndex2];
                colorsIndex.Add(colorIndex2);
            }
        }
    }

    public void CreateShape(ShapeData shapeData)
    {
        currentShapeData = shapeData;
        totalSquareNumber = GetNumberOfSquares(shapeData);

        while (currentShape.Count <= totalSquareNumber)
        {
            currentShape.Add(Instantiate(squareShepaImage, transform) as GameObject);
        }

        foreach (var square in currentShape)
        {
            square.gameObject.transform.position = Vector3.zero;
            square.gameObject.SetActive(false);
        }

        var squareRect = squareShepaImage.GetComponent<RectTransform>();
        var moveDistance = new Vector2(squareRect.rect.width * squareRect.localScale.x, squareRect.rect.height * squareRect.localScale.y);

        int currentIndexList = 0;

        for (var row = 0; row < shapeData.rows; row++)
        {
            for (var column = 0; column < shapeData.columns; column++)
            {
                if (shapeData.board[row].column[column])
                {
                    currentShape[currentIndexList].SetActive(true);
                    currentShape[currentIndexList].GetComponent<RectTransform>().localPosition =
                        new Vector2(GetXPositionForShapeSquare(shapeData, column, moveDistance),
                            GetYPositionForShapeSquare(shapeData, row, moveDistance));

                    currentIndexList++;
                }
            }
        }
    }

    private float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        float shiftOnY = 0f;

        if (shapeData.rows > 1)
        {
            if (shapeData.rows % 2 != 0)
            {
                var middleSquareIndex = (shapeData.rows - 1) / 2;
                var multiplier = (shapeData.rows - 1) / 2;

                if (row < middleSquareIndex)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData.rows == 2) ? 1 : (shapeData.rows / 2);
                var middleSquareIndex1 = (shapeData.rows == 2) ? 0 : shapeData.rows - 2;
                var multiplier = shapeData.rows / 2;

                if (row == middleSquareIndex1 || row == middleSquareIndex2)
                {
                    {
                        if (row == middleSquareIndex2)
                            shiftOnY = (moveDistance.y / 2) * -1;

                        if (row == middleSquareIndex1)
                            shiftOnY = (moveDistance.y / 2);
                    }
                }

                if (row < middleSquareIndex1 && row < middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex1 && row > middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
        }

        return shiftOnY;
    }

    private float GetXPositionForShapeSquare(ShapeData shapeData, int column, Vector2 moveDistance)
    {
        float shiftOnX = 0f;

        if (shapeData.columns > 1)
        {
            if (shapeData.columns % 2 != 0)
            {
                var middleSquareIndex = (shapeData.columns - 1) / 2;
                var multiplier = (shapeData.columns - 1) / 2;
                if (column < middleSquareIndex)
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex)
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = (shapeData.columns == 2) ? 1 : (shapeData.columns / 2);
                var middleSquareIndex1 = (shapeData.columns == 2) ? 0 : shapeData.columns - 1;
                var multiplier = shapeData.columns / 2;

                if (column == middleSquareIndex1 || column == middleSquareIndex2)
                {
                    if (column == middleSquareIndex2)
                        shiftOnX = moveDistance.x / 2;
                    if (column == middleSquareIndex1)
                        shiftOnX = (moveDistance.x / 2) * -1;
                }

                if (column < middleSquareIndex1 && column < middleSquareIndex2)
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex1 && column > middleSquareIndex2)
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }
            }
        }

        return shiftOnX;
    }

    private int GetNumberOfSquares(ShapeData shapeData)
    {
        int number = 0;

        foreach (var rowData in shapeData.board)
        {
            foreach (var active in rowData.column)
            {
                if (active)
                {
                    number++;
                }
            }
        }

        return number;
    }

    private void MoveStartToStartPosition()
    {
        if (shapeDragable)
        {
            rectTransform.localPosition = startPosition;
        }
    }

}
