using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    public List<ShapeData> shapeDatas;
    public List<Shape> shapes;

    private void OnEnable()
    {
        GameEvents.RequestNewShape += RequestNewShape;
    }

    private void OnDisable()
    {
        GameEvents.RequestNewShape -= RequestNewShape;
    }

    void Start()
    {
        foreach (var shape in shapes)
        {
            var shapeIndex = Random.Range(0, shapeDatas.Count);
            shape.GenerateShape(shapeDatas[shapeIndex]);
        }
    }

    void Update()
    {
        int DeactivateShape = 0;

        foreach (var shape in shapes)
        {
            if (!shape.shapeActive)
            {
                DeactivateShape++;
            }
        }

        if (DeactivateShape >= 3)
        {
            RequestNewShape();
        }
    }

    public Shape GetCurrentSelectedShape()
    {
        foreach (var shape in shapes)
        {
            if (shape.isOnStartPosition() == false && shape.IsAnyOfShapeSquareActive() && shape.shapeDragable)
            {
                return shape;
            }
        }

        Debug.LogError("There is no selected shape!");
        return null;
    }

    private void RequestNewShape()
    {
        foreach (var shape in shapes)
        {
            var shapeIndex = Random.Range(0, shapeDatas.Count);
            shape.RequestNewShape(shapeDatas[shapeIndex]);
            shape.shapeActive = true;
        }
    }

}
