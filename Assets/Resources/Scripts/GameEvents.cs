using System;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static Action CheckIfShapeCanBePlaced;
    public static Action MoveStartToStartPosition;
    public static Action RequestNewShape;
    public static Action<int> AddScores;
}
