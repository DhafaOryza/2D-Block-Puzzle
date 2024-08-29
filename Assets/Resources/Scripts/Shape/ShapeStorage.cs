using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    public List<ShapeData> shapeDatas;
    public List<Shape> shapes;

    void Start()
    {
        foreach (var shape in shapes)
        {
            var shapeIndex = Random.Range(0, shapeDatas.Count);
            shape.CreateShape(shapeDatas[shapeIndex]);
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

}
