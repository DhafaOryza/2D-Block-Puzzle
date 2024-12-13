using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Route : MonoBehaviour
{

    [SerializeField] private Transform[] controlPoint; // Control points for the Bezier curve
    [SerializeField] private GameObject buttonPrefab; // Button prefab
    [SerializeField] private RectTransform parentCanvas; // Parent canvas to hold the buttons
    [SerializeField] private GameObject buttonsGroups;
    [SerializeField] private int buttonCount = 10; // Number of buttons to generate

    [SerializeField] public int indexCollection;

    private void Start()
    {
        GetNumberButtons(indexCollection);
        StartCoroutine(GenerateButtonsAlongCurve());
    }

    private IEnumerator GenerateButtonsAlongCurve()
    {
        yield return new WaitForEndOfFrame();

        try
        {
            if (buttonCount <= 1)
            {
                Debug.LogError("Button count must be greater than 1 to generate positions along the curve.");
                yield break; // Exit the coroutine if invalid buttonCount
            }

            var levelList = LevelManager.Instance.GetLevelListByIndex(indexCollection);

            if (levelList == null || levelList.Count < buttonCount)
            {
                throw new Exception("Level list is null or has fewer items than buttonCount.");
            }

            // Generate buttons at evenly spaced intervals along the curve
            for (int i = 0; i < buttonCount; i++)
            {
                float t = (float)i / (buttonCount - 1); // Normalize t between 0 and 1
                Vector2 positionOnCurve = CalculateBezierPoint(t);
                SpawnButton(positionOnCurve, levelList[i].levelNumber);
            }
        }
        catch (Exception e) // Catch all exceptions
        {
            Debug.LogError("Unexpected error: " + e.Message + ". Try resetting all data.");
            LevelManager.Instance.ResetAllLevelData();
        }

        yield return null;
    }

    private Vector2 CalculateBezierPoint(float t)
    {
        // Calculate the position on the Bezier curve for a given t (0 to 1)
        return Mathf.Pow(1 - t, 3) * controlPoint[0].position +
               3 * Mathf.Pow(1 - t, 2) * t * controlPoint[1].position +
               3 * (1 - t) * Mathf.Pow(t, 2) * controlPoint[2].position +
               Mathf.Pow(t, 3) * controlPoint[3].position;
    }

    private void SpawnButton(Vector2 position, int levelNumber)
    {
        // Instantiate the button prefab and set its position and label
        GameObject button = Instantiate(buttonPrefab, parentCanvas);
        RectTransform buttonRect = button.GetComponent<RectTransform>();

        // Convert the world position to the local position in the UI canvas
        Vector2 localPosition = WorldToCanvasPosition(position);
        buttonRect.anchoredPosition = localPosition;
        button.transform.SetParent(buttonsGroups.transform);

        // Set the button's label (assuming it has a Text component as a child)
        Text buttonText = button.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.text = $"{levelNumber}";
        }
    }

    private Vector2 WorldToCanvasPosition(Vector3 worldPosition)
    {
        // Convert the world position to a local canvas position
        Vector2 viewportPosition = Camera.main.WorldToViewportPoint(worldPosition);
        Vector2 canvasSize = parentCanvas.sizeDelta;

        return new Vector2(
            (viewportPosition.x - 0.5f) * canvasSize.x,
            (viewportPosition.y - 0.5f) * canvasSize.y
        );
    }

    private void OnDrawGizmos()
    {
        // Draw the curve in the editor for visualization
        if (controlPoint == null || controlPoint.Length < 4) return;

        Vector2 gizmosPosition;

        for (float t = 0; t <= 1; t += 0.05f)
        {
            gizmosPosition = CalculateBezierPoint(t);
            Gizmos.DrawSphere(gizmosPosition, 0.25f);
        }

        // Draw control lines
        Gizmos.DrawLine(controlPoint[0].position, controlPoint[1].position);
        Gizmos.DrawLine(controlPoint[2].position, controlPoint[3].position);
    }

    public IEnumerator GetNumberButtons(int indexCollection)
    {
        yield return new WaitForEndOfFrame();
        var level = LevelManager.Instance.GetLevelListByIndex(indexCollection);

        buttonCount = level.Count;
        yield return null;
    }
}
