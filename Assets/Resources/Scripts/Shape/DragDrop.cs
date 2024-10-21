using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;

    private Vector3 originalScale = new Vector3();
    public Vector3 dragScale = new Vector3();

    public bool isPlaced = false;
    private bool isDragging = false;
    public Shape shape;

    void Start()
    {
        shape = this.GetComponent<Shape>();
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        originalScale = rectTransform.localScale;

        isPlaced = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && isDragging)
        {
            RotateShape();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Debug.Log("OnBeginDrag");
        GetComponent<Shape>().startPosition = rectTransform.localPosition;
        GetComponent<Shape>().shapeDragable = true;
        rectTransform.localScale = dragScale;
        isDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        isPlaced = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isPlaced = true;
        GameEvents.CheckIfShapeCanBePlaced();
        rectTransform.localScale = originalScale;
        isDragging = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Debug.Log("OnPointerDown");
    }

    private void RotateShape()
    {
        // Rotate the shape by 90 degrees
        rectTransform.Rotate(0, 0, -90);
        var currentShapes = shape.currentShape;

        // Rotate each individual shape component
        foreach (var shapeComponent in currentShapes)
        {
            shapeComponent.GetComponent<RectTransform>().Rotate(0, 0, 90);
        }

        IndexingSquare();
    }

    private void IndexingSquare()
    {
        char firstChar = shape.currentShapeData.name[0];
        Debug.Log(firstChar);

        float rotationZ = rectTransform.rotation.eulerAngles.z;

        if (Mathf.Approximately(rotationZ, 270f)) // 270 degrees
        {
            if (firstChar == 'I')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[2];
                currentColor[1] = temp[0];
                currentColor[2] = temp[1];
            }
            else if (firstChar == 'L')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[3];
                currentColor[1] = temp[0];
                currentColor[2] = temp[1];
                currentColor[3] = temp[2];
            }
            else if (firstChar == 'O')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[2];
                currentColor[1] = temp[0];
                currentColor[2] = temp[3];
                currentColor[3] = temp[1];
            }
            else if (firstChar == 'S')
            {
                // Do nothing
            }
            else if (firstChar == 'T')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[2];
                currentColor[2] = temp[1];
                currentColor[3] = temp[3];
            }
        }
        else if (Mathf.Approximately(rotationZ, 180f)) // 180 degrees
        {
            if (firstChar == 'I')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[1];
                currentColor[2] = temp[2];
            }
            else if (firstChar == 'L')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[3];
                currentColor[1] = temp[0];
                currentColor[2] = temp[1];
                currentColor[3] = temp[2];
            }
            else if (firstChar == 'O')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[2];
                currentColor[2] = temp[1];
                currentColor[3] = temp[3];
            }
            else if (firstChar == 'S')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[2];
                currentColor[1] = temp[3];
                currentColor[2] = temp[0];
                currentColor[3] = temp[1];
            }
            else if (firstChar == 'T')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[1];
                currentColor[1] = temp[3];
                currentColor[2] = temp[0];
                currentColor[3] = temp[2];
            }
        }
        else if (Mathf.Approximately(rotationZ, 90f)) // 90 degress
        {
            if (firstChar == 'I')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[1];
                currentColor[1] = temp[2];
                currentColor[2] = temp[0];
            }
            else if (firstChar == 'L')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[1];
                currentColor[1] = temp[2];
                currentColor[2] = temp[3];
                currentColor[3] = temp[0];
            }
            else if (firstChar == 'O')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[2];
                currentColor[1] = temp[0];
                currentColor[2] = temp[3];
                currentColor[3] = temp[1];
            }
            else if (firstChar == 'S')
            {
                // Do Nothing
            }
            else if (firstChar == 'T')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[2];
                currentColor[2] = temp[1];
                currentColor[3] = temp[3];
            }
        }
        else if (Mathf.Approximately(rotationZ, 0f)) // 0 degress
        {
            if (firstChar == 'I')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[1];
                currentColor[2] = temp[2];
            }
            else if (firstChar == 'L')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[1];
                currentColor[1] = temp[2];
                currentColor[2] = temp[3];
                currentColor[3] = temp[0];
            }
            else if (firstChar == 'O')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[0];
                currentColor[1] = temp[2];
                currentColor[2] = temp[1];
                currentColor[3] = temp[3];
            }
            else if (firstChar == 'S')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[2];
                currentColor[1] = temp[3];
                currentColor[2] = temp[0];
                currentColor[3] = temp[1];
            }
            else if (firstChar == 'T')
            {
                var currentColor = shape.colorsIndex;
                List<int> temp = new(currentColor);

                currentColor[0] = temp[1];
                currentColor[1] = temp[3];
                currentColor[2] = temp[0];
                currentColor[3] = temp[2];
            }
        }
    }

}
