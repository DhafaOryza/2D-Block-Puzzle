using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    public Image normalImage, hoverImage, activeImage;
    public List<Sprite> normalImages;

    public bool selected { get; set; }
    public int squareIndex { get; set; }
    public bool squareOccupied { get; set; }

    void Awake()
    {
        selected = false;
        squareOccupied = false;
        activeImage.sprite = null;
    }

    public void SetImage(bool setFirstImage)
    {
        normalImage.GetComponent<Image>().sprite = setFirstImage ? normalImages[1] : normalImages[0];
    }

    public bool CanUseThisSquare()
    {
        return hoverImage.gameObject.activeSelf;
    }

    public void PlacedShapeOnBoard()
    {
        ActiveSquare();
    }

    public void ActiveSquare()
    {
        hoverImage.gameObject.SetActive(false);
        activeImage.gameObject.SetActive(true);
        selected = true;
        squareOccupied = true;
    }

    public void Deactivate()
    {
        activeImage.sprite = null;
        activeImage.gameObject.SetActive(false);
    }

    public void ClearOccupied()
    {
        selected = false;
        squareOccupied = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (squareOccupied == false)
        {
            hoverImage.gameObject.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        selected = true;

        if (squareOccupied == false)
        {
            hoverImage.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (squareOccupied == false)
        {
            selected = false;
            hoverImage.gameObject.SetActive(false);
        }
    }
}
