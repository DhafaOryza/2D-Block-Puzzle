using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    public SaveSystem saveSystem;
    public PopSoundSfx popSoundSfx;
    [SerializeField] Vector2Int gridSize;
    [SerializeField] private int unityGridSize;
    public GameObject gridSquare;
    public int UnityGridSize { get { return unityGridSize; } }
    public new ParticleSystem particleSystem;
    public GameObject smokeAnimation;
    public Transform mainCanvas;

    readonly List<Vector2> validPositions = new();
    readonly Dictionary<Vector2Int, Node> grid = new();
    private List<GameObject> gridSquareList = new List<GameObject>();
    private LineIndicator lineIndicator;

    void Start()
    {
        int gridX = LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[saveSystem.LoadLevelIndex()].gridSize.x;
        int gridY = LevelManager.Instance.GetLevelListByIndex(IndexLevelCollection.Instance.levelIndexCollection)[saveSystem.LoadLevelIndex()].gridSize.y;

        if (gridX != 0 && gridY != 0)
        {
            gridSize = new Vector2Int(gridX, gridY);
        }
        else
        {
            gridSize = new Vector2Int(9, 9);
        }

        lineIndicator = this.GetComponent<LineIndicator>();
        if (lineIndicator == null) { }
        SpawnGridSquares();
    }

    void Update()
    {
        CheckForMatches();
    }

    private void OnEnable()
    {
        GameEvents.CheckIfShapeCanBePlaced += CheckIfShapeCanBePlaced;
    }

    private void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= CheckIfShapeCanBePlaced;
    }

    private void SpawnGridSquares()
    {
        int square_index = 0;
        // Calculate the offset to center the grid
        Vector2Int offset = new(gridSize.x / 2, gridSize.y / 2);

        // Loop through x normally (left to right), but y in reverse (top to bottom)
        for (int y = gridSize.y - offset.y - 1; y >= -offset.y; y--)
        {
            for (int x = -offset.x; x < gridSize.x - offset.x; x++)
            {
                Vector2Int cords = new(x, y);
                Vector2 position = new(cords.x * unityGridSize, cords.y * unityGridSize); // Adjust position for spacing

                grid.Add(cords, new Node(cords));
                validPositions.Add(position);

                // Instantiate the square
                GameObject square = Instantiate(gridSquare, position, Quaternion.identity) as GameObject;
                gridSquareList.Add(square);
                gridSquareList[gridSquareList.Count - 1].GetComponent<GridSquare>().squareIndex = square_index;

                // Set the image color based on the position
                GridSquare gridSquareComponent = square.GetComponent<GridSquare>();
                bool isEven = (cords.x + cords.y) % 2 == 0; // Check if the sum of coordinates is even
                gridSquareComponent.SetImage(isEven); // Set image based on even/odd

                // Set the scale to normal size
                square.transform.localScale = new Vector3(1f, 1f, 1f); // Set to normal size

                // Set the parent and keep local scale
                square.transform.SetParent(this.transform, false); // Use 'false' to keep local scale
                square_index++;
            }
        }
    }

    private void CheckIfShapeCanBePlaced()
    {
        var squareIndexes = new List<int>();

        foreach (var square in gridSquareList)
        {
            var gridSquare = square.GetComponent<GridSquare>();

            if (gridSquare.selected && !gridSquare.squareOccupied)
            {
                squareIndexes.Add(gridSquare.squareIndex);
                gridSquare.selected = false;
                // gridSquare.ActiveSquare();
            }
        }

        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return;

        if (currentSelectedShape.totalSquareNumber == squareIndexes.Count)
        {
            for (int i = 0; i < squareIndexes.Count; i++)
            {
                // Get the square index from the grid
                int squareIndex = squareIndexes[i];

                // Place the shape on the grid (set the square as occupied)
                gridSquareList[squareIndex].GetComponent<GridSquare>().PlacedShapeOnBoard();

                // Get the corresponding color index for the current shape square
                int colorIndex = currentSelectedShape.colorsIndex[i];

                // Clear image grid
                gridSquareList[squareIndex].GetComponent<GridSquare>().activeImage.sprite = null;

                // Assign the sprite to the grid square based on the colorIndex
                gridSquareList[squareIndex].GetComponent<GridSquare>().activeImage.sprite = currentSelectedShape.sprites[colorIndex];
            }

            currentSelectedShape.colorsIndex.Clear();

            currentSelectedShape.shapeActive = false;

            var shapeDeactive = 0;
            foreach (var shape in shapeStorage.shapes)
            {
                if (!shape.shapeActive)
                {
                    shape.GetComponent<RotateButton>().mobileButton.SetActive(false);
                    popSoundSfx.PlayRandomFromUsedSound();
                    shapeDeactive++;
                }
            }

            if (shapeDeactive >= 3)
            {
                GameEvents.RequestNewShape();
                shapeDeactive = 0;
            }
        }
        else
        {
            GameEvents.MoveStartToStartPosition();
        }

    }

    // Function to check for matches after placing a shape
    private void CheckForMatches()
    {
        HashSet<Vector2Int> matchedBlocks = new HashSet<Vector2Int>(); // Store all matched blocks

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                GridSquare currentSquare = gridSquareList[y * gridSize.x + x].GetComponent<GridSquare>();

                if (currentSquare.squareOccupied)
                {
                    // Check horizontal match
                    if (x <= gridSize.x - 3)
                    {
                        int horizontalMatchLength = CheckMatchLength(x, y, 1, 0);  // Check horizontal direction
                        if (horizontalMatchLength >= 3)
                        {
                            // Add all matched horizontal blocks to the set
                            AddMatchedBlocksToSet(matchedBlocks, x, y, 1, 0, horizontalMatchLength);
                        }
                    }

                    // Check vertical match
                    if (y <= gridSize.y - 3)
                    {
                        int verticalMatchLength = CheckMatchLength(x, y, 0, 1);  // Check vertical direction
                        if (verticalMatchLength >= 3)
                        {
                            // Add all matched vertical blocks to the set
                            AddMatchedBlocksToSet(matchedBlocks, x, y, 0, 1, verticalMatchLength);
                        }
                    }
                }
            }
        }

        // Remove all matched blocks
        if (matchedBlocks.Count > 0)
        {
            RemoveAllMatchedBlocks(matchedBlocks);
        }
    }

    // Add matched blocks to the set (ensures no duplicate entries)
    private void AddMatchedBlocksToSet(HashSet<Vector2Int> matchedBlocks, int startX, int startY, int xOffset, int yOffset, int matchLength)
    {
        for (int i = 0; i < matchLength; i++)
        {
            matchedBlocks.Add(new Vector2Int(startX + i * xOffset, startY + i * yOffset));
        }
    }

    // Check if there is a match of 3 or more in the given direction
    private int CheckMatchLength(int x, int y, int xOffset, int yOffset)
    {
        GridSquare startSquare = gridSquareList[y * gridSize.x + x].GetComponent<GridSquare>();
        int matchLength = 1;  // Start with the current square

        // Check subsequent squares in the given direction (horizontally or vertically)
        while (true)
        {
            int newX = x + matchLength * xOffset;
            int newY = y + matchLength * yOffset;

            // Make sure we're within bounds
            if (newX < 0 || newX >= gridSize.x || newY < 0 || newY >= gridSize.y)
            {
                break;
            }

            GridSquare nextSquare = gridSquareList[newY * gridSize.x + newX].GetComponent<GridSquare>();

            // If the next square doesn't match, break out of the loop
            if (nextSquare.activeImage.sprite != startSquare.activeImage.sprite)
            {
                break;
            }

            matchLength++; // Increment the match length
        }

        return matchLength;
    }

    // Remove the matched blocks
    private void RemoveAllMatchedBlocks(HashSet<Vector2Int> matchedBlocks)
    {
        int matchSize = matchedBlocks.Count;

        // Calculate the average position of all matched blocks for particle effect
        Vector2 averagePosition = Vector2.zero;

        foreach (var blockPosition in matchedBlocks)
        {
            GridSquare matchedSquare = gridSquareList[blockPosition.y * gridSize.x + blockPosition.x].GetComponent<GridSquare>();

            // Accumulate positions to calculate average later
            averagePosition += (Vector2)matchedSquare.transform.position;

            // Play destroy animation
            matchedSquare.GetComponent<Animator>().SetTrigger("Destroy");

            // Start coroutine to wait for the destroy animation to finish
            StartCoroutine(WaitForDestroyAnimation(matchedSquare));

            // Deactivate the Square Collider
            matchedSquare.ClearOccupied();

            Vector2 matchedPosition = matchedSquare.transform.position;
            Instantiate(smokeAnimation, matchedPosition, Quaternion.identity, mainCanvas);
        }

        // Instantiate the particle system at the center of the matched blocks
        averagePosition /= matchSize;
        Instantiate(particleSystem, averagePosition, Quaternion.identity);
        StartCoroutine(PlaySoundsWithDelay(matchedBlocks.Count));

        // Trigger the AddScores event with the total score
        ComboManager.instance.AddMatch(matchSize);
    }

    // Waiting for Animation is done and then will Deactivate shape
    private IEnumerator WaitForDestroyAnimation(GridSquare matchedSquare)
    {
        Animator animator = matchedSquare.GetComponent<Animator>();

        // Wait until the animator enters the "Destroy" animation
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("GridSquare Animation - Destroy"))
        {
            yield return null;
        }

        // Wait for the Destroy animation to finish
        while (animator.GetCurrentAnimatorStateInfo(0).IsName("GridSquare Animation - Destroy") &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            yield return null;
        }

        // After the animation finishes, deactivate and clear the block
        matchedSquare.Deactivate();

        // Optionally, you can return to the idle state here if needed
        // animator.SetTrigger("Idle"); // If necessary, trigger the idle state explicitly
    }

    private IEnumerator PlaySoundsWithDelay(int count)
    {
        for (int i = 0; i < count; i++)
        {
            popSoundSfx.PlayRandomFromUsedSound();
            yield return new WaitForSeconds(0.1f);
        }
    }
}