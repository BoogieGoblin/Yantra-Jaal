using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public struct PiecePosition
{
    public int row; // 1-based row (1 to 3)
    public int col; // 1-based column (1 to 3)
}

public class SlidingPuzzle : MonoBehaviour
{
    // Single 600x600 sprite, divided into 9 pieces
    [SerializeField] private Sprite puzzleSprite;
    // Array of 9 UI Image components, defining size (200x200) and position
    [SerializeField] private Image[] puzzlePieces;
    // Array of positions for each piece, set in Inspector (e.g., (1,1) to (3,3))
    [SerializeField] private PiecePosition[] piecePositions;

    [SerializeField] GameObject unsolvedPuzzle;
    [SerializeField] GameObject solvedPuzzle;

    private int gridSize = 3; // 3x3 grid
    private int emptyIndex = 8; // Index of the empty piece
    private int selectedIndex = 0; // Index of the selected piece
    private float pieceSize = 200f; // 200x200 pixels per piece
    private Vector3 selectedScale = new Vector3(1.1f, 1.1f, 1f); // Scale up when selected
    private Vector3 originalScale = Vector3.one; // Original scale
    private bool isSolved = false; // Prevents repeated win logs

    [SerializeField] GameObject comExit;
    [SerializeField] GameObject slidingControls;
    [SerializeField] GameObject treePhoto;

    [SerializeField] FirstPersonMovement playerMovementScript;

    float delay = 0.5f;

    void Start()
    {
        // Validate inputs
        if (puzzleSprite == null)
        {
            Debug.LogError("Puzzle Sprite not assigned!");
            return;
        }
        if (puzzlePieces == null || puzzlePieces.Length != 9)
        {
            Debug.LogError("Puzzle Pieces array must have 9 Image components!");
            return;
        }
        if (piecePositions == null || piecePositions.Length != 9)
        {
            Debug.LogError("Piece Positions array must have 9 positions!");
            return;
        }

        // Validate piece positions
        HashSet<string> positions = new HashSet<string>();
        foreach (var pos in piecePositions)
        {
            if (pos.row < 1 || pos.row > 3 || pos.col < 1 || pos.col > 3)
            {
                Debug.LogError($"Invalid position: ({pos.row}, {pos.col}) must be between 1 and 3!");
                return;
            }
            string key = $"{pos.row},{pos.col}";
            if (!positions.Add(key))
            {
                Debug.LogError($"Duplicate position: ({pos.row}, {pos.col})!");
                return;
            }
        }

        // Initialize pieces with sprite portions based on piecePositions
        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            if (puzzlePieces[i] == null)
            {
                Debug.LogError($"Puzzle Piece at index {i} is null!");
                continue;
            }
            // Set empty piece based on (3,3) position
            if (piecePositions[i].row == 3 && piecePositions[i].col == 3)
            {
                puzzlePieces[i].enabled = false;
                emptyIndex = i;
            }
            else
            {
                puzzlePieces[i].enabled = true;
                SetupPuzzlePiece(i);
            }
            Outline outline = puzzlePieces[i].GetComponent<Outline>();
            if (outline != null)
            {
                outline.enabled = (i == selectedIndex);
            }
            // Set initial scale
            puzzlePieces[i].rectTransform.localScale = (i == selectedIndex) ? selectedScale : originalScale;
        }
        UpdateSelectionHighlight();
    }

    void Update()
    {
        if(!isSolved)
        {
            playerMovementScript.isDisable = true;
            StartCoroutine(MovementScriptOn(false));
        }
        // Cycle selection with E key
        if (Input.GetKeyDown(KeyCode.E))
        {
            selectedIndex = (selectedIndex + 1) % puzzlePieces.Length;
            UpdateSelectionHighlight();
        }
        // Move selected piece with WASD
        if (Input.GetKeyDown(KeyCode.W))
        {
            TryMovePiece(Vector2Int.down); // Move up (empty space above)
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            TryMovePiece(Vector2Int.left); // Move left (empty space right)
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            TryMovePiece(Vector2Int.up); // Move down (empty space below)
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            TryMovePiece(Vector2Int.right); // Move right (empty space left)
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            playerMovementScript.isDisable = false;
            StartCoroutine(MovementScriptOn(true));
            comExit.SetActive(false);
            slidingControls.SetActive(false);
            treePhoto.SetActive(false);
            gameObject.SetActive(false);
           
        }
    }

    // Assigns a 200x200 portion of the 600x600 sprite based on piecePositions
    void SetupPuzzlePiece(int index)
    {
        Image piece = puzzlePieces[index];
        // Use Inspector-defined row and col (1-based, convert to 0-based)
        int row = piecePositions[index].row - 1;
        int col = piecePositions[index].col - 1;
        Rect spriteRect = new Rect(
            col * (puzzleSprite.texture.width / gridSize), // X: 0, 200, or 400
            (gridSize - 1 - row) * (puzzleSprite.texture.height / gridSize), // Y: 400, 200, or 0
            puzzleSprite.texture.width / gridSize, // Width: 200
            puzzleSprite.texture.height / gridSize // Height: 200
        );
        piece.sprite = Sprite.Create(
            puzzleSprite.texture,
            spriteRect,
            new Vector2(0.5f, 0.5f),
            pieceSize
        );
    }

    // Updates the selection highlight and scale
    void UpdateSelectionHighlight()
    {
        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            Outline outline = puzzlePieces[i].GetComponent<Outline>();
            if (outline != null)
            {
                outline.enabled = (i == selectedIndex);
            }
            // Scale up selected piece, scale down others
            puzzlePieces[i].rectTransform.localScale = (i == selectedIndex) ? selectedScale : originalScale;
        }
    }

    // Attempts to move the selected piece
    void TryMovePiece(Vector2Int direction)
    {
        int selectedRow = selectedIndex / gridSize;
        int selectedCol = selectedIndex % gridSize;
        int targetRow = selectedRow + direction.y;
        int targetCol = selectedCol + direction.x;
        if (targetRow < 0 || targetRow >= gridSize || targetCol < 0 || targetCol >= gridSize)
        {
            return;
        }
        int targetIndex = targetRow * gridSize + targetCol;
        if (targetIndex == emptyIndex)
        {
            SwapPieces(selectedIndex, targetIndex);
        }
    }

    IEnumerator MovementScriptOn(bool abcd)
    {
        playerMovementScript.enabled = abcd;
        yield return new WaitForSeconds(delay);
    }

    // Swaps two pieces
    void SwapPieces(int pieceIndex, int targetIndex)
    {
        Image piece = puzzlePieces[pieceIndex];
        Image target = puzzlePieces[targetIndex];
        Sprite tempSprite = piece.sprite;
        bool tempEnabled = piece.enabled;
        piece.sprite = target.sprite;
        piece.enabled = target.enabled;
        target.sprite = tempSprite;
        target.enabled = tempEnabled;
        if (pieceIndex == emptyIndex)
        {
            emptyIndex = targetIndex;
        }
        else if (targetIndex == emptyIndex)
        {
            emptyIndex = pieceIndex;
        }
        if (pieceIndex == selectedIndex)
        {
            selectedIndex = targetIndex;
        }
        else if (targetIndex == selectedIndex)
        {
            selectedIndex = pieceIndex;
        }
        UpdateSelectionHighlight();
        CheckWinCondition();
    }

    // Checks if the puzzle is solved
    void CheckWinCondition()
    {
        if (isSolved)
        {
            return; // Prevent repeated logs
        }

        for (int i = 0; i < puzzlePieces.Length; i++)
        {
            // Current grid position (0-based)
            int gridRow = i / gridSize;
            int gridCol = i % gridSize;
            // Expected PiecePosition for this grid position
            int expectedRow = gridRow + 1; // Convert to 1-based
            int expectedCol = gridCol + 1;
            // Find the PiecePosition assigned to this grid position
            int positionIndex = -1;
            for (int j = 0; j < piecePositions.Length; j++)
            {
                if (piecePositions[j].row == expectedRow && piecePositions[j].col == expectedCol)
                {
                    positionIndex = j;
                    break;
                }
            }
            if (positionIndex == -1)
            {
                return; // No matching PiecePosition
            }

            // Expected sprite Rect for this PiecePosition
            int spriteRow = piecePositions[positionIndex].row - 1;
            int spriteCol = piecePositions[positionIndex].col - 1;
            Rect expectedRect = new Rect(
                spriteCol * (puzzleSprite.texture.width / gridSize),
                (gridSize - 1 - spriteRow) * (puzzleSprite.texture.height / gridSize),
                puzzleSprite.texture.width / gridSize,
                puzzleSprite.texture.height / gridSize
            );

            // Check empty piece (3,3)
            if (piecePositions[positionIndex].row == 3 && piecePositions[positionIndex].col == 3)
            {
                if (puzzlePieces[i].enabled)
                {
                    return; // Empty piece should be disabled
                }
            }
            else
            {
                // Check non-empty piece sprite
                if (puzzlePieces[i].sprite == null || puzzlePieces[i].sprite.rect != expectedRect)
                {
                    return; // Wrong sprite for this grid position
                }
            }
        }

        // All pieces are in their correct grid positions
        isSolved = true;
        if (isSolved)
        {
            playerMovementScript.isDisable = false;
            StartCoroutine(MovementScriptOn(true));
            solvedPuzzle.SetActive(true);
            Destroy(unsolvedPuzzle);
            Invoke("EndPuzzle", 0.5f);
            
        }
        
    }

    void EndPuzzle()
    {
        gameObject.SetActive(false);
        comExit.SetActive(false);
        Destroy(slidingControls);
        Destroy(treePhoto);
        Destroy(gameObject);
    }

    
}