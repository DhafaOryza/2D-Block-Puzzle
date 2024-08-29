using UnityEngine;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;

    private Vector3 originalScale = new Vector3();
    public Vector3 dragScale = new Vector3();

    public bool isPlaced = false;


    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        originalScale = rectTransform.localScale;

        isPlaced = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Debug.Log("OnBeginDrag");
        GetComponent<Shape>().startPosition = rectTransform.localPosition;
        GetComponent<Shape>().shapeDragable = true;
        rectTransform.localScale = dragScale;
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
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Debug.Log("OnPointerDown");
    }
}
