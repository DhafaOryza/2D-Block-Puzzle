using UnityEngine;

public class Node
{
    public Vector2Int cords;
    public int gCost;
    public int hCost;
    public Node parent;

    public int fCost { get { return gCost + hCost; } }

    public Node(Vector2Int cords)
    {
        this.cords = cords;
    }
}