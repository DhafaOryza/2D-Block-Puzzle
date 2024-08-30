using UnityEngine;
using UnityEngine.UI;

public class ShapeSquare : MonoBehaviour
{
    public Image occupiedImage;

    void Start()
    {
        occupiedImage.gameObject.SetActive(false);
    }
    
    void Update()
    {
        if (GetComponentInParent<Shape>().shapeActive == false)
        {
            DeactivateShape();
        }
        else if (GetComponentInParent<Shape>().shapeActive == true)
        {
            ActivateShape();
        }
        else
        {
            ActivateShape();
        }
    }

    public void DeactivateShape()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
        gameObject.SetActive(false);
    }

    public void ActivateShape()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = true;
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Tile"))
        {
            Debug.Log("Hit Tile");
            if (GetComponentInParent<DragDrop>().isPlaced)
            {
                DeactivateShape();
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if (collider.CompareTag("Tile"))
        {
            Debug.Log("Hit Tile");
            if (GetComponentInParent<DragDrop>().isPlaced)
            {
                DeactivateShape();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        ActivateShape();
    }
}
