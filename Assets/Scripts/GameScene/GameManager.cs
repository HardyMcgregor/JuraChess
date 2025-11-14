using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Objects")]
    public GameObject highlightPrefab;

    [Header("Promotion UI")]
    public PromotionUI promotionUI;

    [Header("Promotion Prefabs")]
    public GameObject whiteQueenPrefab;
    public GameObject whiteRookPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject whiteKnightPrefab;
    public GameObject blackQueenPrefab;
    public GameObject blackRookPrefab;
    public GameObject blackBishopPrefab;
    public GameObject blackKnightPrefab;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public Text gameOverTitle;
    public Text gameOverMessage;
    public Button restartButton;
    public Button quitButton;

    [Header("AI Settings")]
    public LichessAI lichessAI;
    private bool isPvEMode = false;
    private GameStartManager.AIDifficulty aiDifficulty = GameStartManager.AIDifficulty.Kid;
    private bool isAIThinking = false;
    public enum GameState
    {
        Playing,
        Check,
        Checkmate,
        Stalemate,
        Draw
    }

    public GameState currentGameState = GameState.Playing;

    // Game State
    private List<GameObject> currentHighlights = new List<GameObject>();
    private Piece selectedPiece;
    private bool isWhiteTurn = true;
    public Piece[,] board = new Piece[8, 8];

    // Check State
    private bool whiteKingInCheck = false;
    private bool blackKingInCheck = false;
    private GameObject checkedTile = null;
    private Color originalTileColor;
    private Color checkTileColor = new Color(0.66f, 0.15f, 0.15f);

    #region Unity Lifecycle
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        isPvEMode = GameStartManager.isPvEMode;
        aiDifficulty = GameStartManager.selectedDifficulty;

        if (isPvEMode)
        {
            lichessAI = GetComponent<LichessAI>();
            if (lichessAI == null)
                lichessAI = gameObject.AddComponent<LichessAI>();
        }
    }
    #endregion

    #region Piece Selection
    public void SelectPiece(Piece piece)
    {
        if (currentGameState != GameState.Playing)
            return;
        if (piece.isWhite != isWhiteTurn) return;
        if (isPvEMode && !piece.isWhite) return;

        if (selectedPiece == piece)
        {
            DeselectPiece();
            return;
        }
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceSelectSound();
        }

        selectedPiece = piece;
        ShowAvailableMoves();
    }

    private void DeselectPiece()
    {
        selectedPiece = null;
        ClearHighlights();
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPieceDeselectSound();
        }
    }

    private void ShowAvailableMoves()
    {
        ClearHighlights();

        List<Vector2Int> moves = selectedPiece.GetAvailableMoves(board);
        List<Vector2Int> legalMoves = FilterLegalMoves(selectedPiece, moves);

        CreateHighlights(legalMoves);
    }

    private List<Vector2Int> FilterLegalMoves(Piece piece, List<Vector2Int> moves)
    {
        List<Vector2Int> legalMoves = new List<Vector2Int>();
        foreach (Vector2Int move in moves)
        {
            if (IsLegalMove(piece, move))
                legalMoves.Add(move);
        }
        return legalMoves;
    }

    private void CreateHighlights(List<Vector2Int> moves)
    {
        foreach (var move in moves)
        {
            string tileName = $"Tile_{(char)('A' + move.x)}{move.y + 1}";
            GameObject tileObject = GameObject.Find(tileName);

            if (tileObject != null)
            {
                GameObject highlight = Instantiate(highlightPrefab, tileObject.transform);
                highlight.transform.localPosition = Vector3.zero;
                currentHighlights.Add(highlight);

                HighlightTile ht = highlight.GetComponent<HighlightTile>();
                if (ht != null)
                    ht.movePosition = move;
            }
        }
    }

    private void ClearHighlights()
    {
        foreach (GameObject highlight in currentHighlights)
            Destroy(highlight);
        currentHighlights.Clear();
    }
    #endregion

    #region Move Execution
    public void MoveSelectedPieceTo(Vector2Int targetPos)
    {
        if (selectedPiece == null) return;

        // Handle special moves
        if (IsCastlingMove(selectedPiece, targetPos))
        {
            PerformCastling(targetPos);
            return;
        }

        if (IsPawnPromotion(selectedPiece, targetPos))
        {
            ExecuteMove(targetPos);
            ShowPromotionUI();
            return;
        }

        // Normal move
        if (IsLegalMove(selectedPiece, targetPos))
        {
            ExecuteMove(targetPos);
            EndTurn();
        }
    }

    private bool IsCastlingMove(Piece piece, Vector2Int targetPos)
    {
        return piece is King && Mathf.Abs(targetPos.x - piece.currentX) == 2;
    }

    private bool IsPawnPromotion(Piece piece, Vector2Int targetPos)
    {
        if (!(piece is Pawn)) return false;
        return (piece.isWhite && targetPos.y == 7) || (!piece.isWhite && targetPos.y == 0);
    }

    private void ExecuteMove(Vector2Int targetPos)
    {
        // Capture piece if present
        Piece capturedPiece = board[targetPos.x, targetPos.y];
        bool isCapture = capturedPiece != null;
        if (capturedPiece != null)
            Destroy(capturedPiece.gameObject);

        // Update board array
        Vector2Int oldPos = selectedPiece.boardPosition;
        board[oldPos.x, oldPos.y] = null;
        board[targetPos.x, targetPos.y] = selectedPiece;

        // Mark pieces as moved for castling
        MarkPieceAsMoved(selectedPiece);

        // Move piece visually
        MovePieceToTile(selectedPiece, targetPos);

        // Update piece data
        selectedPiece.SetCoordinates(targetPos.x, targetPos.y);

        if(AudioManager.Instance != null)
        {
            if (isCapture)
            {
                AudioManager.Instance.PlayCaptureSound();
            } else
            {
                AudioManager.Instance.PlayMoveSound();
            }
        }
    }

    private void MarkPieceAsMoved(Piece piece)
    {
        if (piece is King king)
            king.hasMoved = true;
        else if (piece is Rook rook)
            rook.hasMoved = true;
    }

    private void MovePieceToTile(Piece piece, Vector2Int position)
    {
        string tileName = $"Tile_{(char)('A' + position.x)}{position.y + 1}";
        GameObject tileObject = GameObject.Find(tileName);

        if (tileObject != null)
        {
            piece.transform.SetParent(tileObject.transform);
            piece.transform.localPosition = Vector3.zero;
        }
    }

    private void EndTurn()
    {
        selectedPiece = null;
        ClearHighlights();
        isWhiteTurn = !isWhiteTurn;
        CheckForCheck();
        if (isPvEMode && !isWhiteTurn && currentGameState == GameState.Playing && !isAIThinking)
        {
            StartCoroutine(MakeAIMove());
        }
    }
    private IEnumerator MakeAIMove()
    {
        isAIThinking = true;

        // Small delay to make it feel more natural
        yield return new WaitForSeconds(0.5f);

        string currentFEN = lichessAI.BoardToFEN(board, isWhiteTurn);
        Debug.Log("Current FEN: " + currentFEN);

        yield return StartCoroutine(lichessAI.GetAIMove(currentFEN, aiDifficulty, OnAIMoveReceived));
    }
    private void OnAIMoveReceived(string move)
    {
        isAIThinking = false;

        if (string.IsNullOrEmpty(move))
        {
            Debug.LogWarning("AI returned empty move, trying random legal move");
            move = GetRandomLegalMoveFromBoard();
        }

        if (!string.IsNullOrEmpty(move))
        {
            ExecuteAIMove(move);
        }
        else
        {
            Debug.LogError("No legal moves available for AI");
        }
    }
    private void ExecuteAIMove(string move)
    {
        if (move.Length < 4) return;

        // Parse move notation (e.g., "e2e4")
        int fromFile = move[0] - 'a';
        int fromRank = int.Parse(move[1].ToString()) - 1;
        int toFile = move[2] - 'a';
        int toRank = int.Parse(move[3].ToString()) - 1;

        Vector2Int fromPos = new Vector2Int(fromFile, fromRank);
        Vector2Int toPos = new Vector2Int(toFile, toRank);

        // Find the piece to move
        Piece pieceToMove = board[fromPos.x, fromPos.y];
        if (pieceToMove != null && pieceToMove.isWhite == isWhiteTurn)
        {
            // Set as selected piece and execute move
            selectedPiece = pieceToMove;
            MoveSelectedPieceTo(toPos);
        }
    }
    private string GetRandomLegalMoveFromBoard()
    {
        List<string> legalMoves = new List<string>();

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board[x, y];
                if (piece != null && piece.isWhite == isWhiteTurn)
                {
                    List<Vector2Int> moves = piece.GetAvailableMoves(board);
                    List<Vector2Int> legalMoves2 = FilterLegalMoves(piece, moves);

                    foreach (Vector2Int move in legalMoves2)
                    {
                        string moveNotation = $"{(char)('a' + x)}{y + 1}{(char)('a' + move.x)}{move.y + 1}";
                        legalMoves.Add(moveNotation);
                    }
                }
            }
        }

        if (legalMoves.Count > 0)
            return legalMoves[UnityEngine.Random.Range(0, legalMoves.Count)];

        return "";
    }
    #endregion

    #region Move Validation
    public bool IsLegalMove(Piece piece, Vector2Int targetPos)
    {
        Vector2Int originalPos = piece.boardPosition;
        Piece capturedPiece = board[targetPos.x, targetPos.y];

        // Simulate move
        board[originalPos.x, originalPos.y] = null;
        board[targetPos.x, targetPos.y] = piece;
        piece.SetCoordinates(targetPos.x, targetPos.y);

        bool wouldBeInCheck = IsKingInCheck(piece.isWhite);

        // Restore state
        piece.SetCoordinates(originalPos.x, originalPos.y);
        board[originalPos.x, originalPos.y] = piece;
        board[targetPos.x, targetPos.y] = capturedPiece;

        return !wouldBeInCheck;
    }

    public bool IsKingInCheck(bool isWhiteKing)
    {
        King king = FindKing(isWhiteKing);
        if (king == null) return false;

        Vector2Int kingPos = new Vector2Int(king.currentX, king.currentY);

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board[x, y];
                if (piece != null && piece.isWhite != isWhiteKing && !(piece is King))
                {
                    List<Vector2Int> moves = piece.GetAvailableMoves(board);
                    if (moves.Contains(kingPos))
                        return true;
                }
            }
        }
        return false;
    }

    private King FindKing(bool isWhite)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board[x, y];
                if (piece != null && piece is King && piece.isWhite == isWhite)
                    return (King)piece;
            }
        }
        return null;
    }
    #endregion

    #region Game State Checks
    public bool IsCheckmate(bool isWhiteKing)
    {
        if (!IsKingInCheck(isWhiteKing)) return false;

        return !HasAnyLegalMoves(isWhiteKing);
    }

    public bool IsStalemate(bool isWhiteKing)
    {
        if (IsKingInCheck(isWhiteKing)) return false;

        return !HasAnyLegalMoves(isWhiteKing);
    }

    private bool HasAnyLegalMoves(bool isWhitePlayer)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board[x, y];
                if (piece != null && piece.isWhite == isWhitePlayer)
                {
                    List<Vector2Int> moves = piece.GetAvailableMoves(board);
                    foreach (Vector2Int move in moves)
                    {
                        if (IsLegalMove(piece, move))
                            return true;
                    }
                }
            }
        }
        return false;
    }

    private void CheckForCheck()
    {
        ClearCheckHighlight();

        bool kingInCheck = IsKingInCheck(isWhiteTurn);

        if (kingInCheck)
        {
            HandleCheckState();
        }
        else
        {
            HandleNormalState();
        }

        UpdateCheckState(kingInCheck);
    }

    private void HandleCheckState()
    {
        King king = FindKing(isWhiteTurn);
        if (king != null)
        {
            HighlightKingInCheck(king);

            if (IsCheckmate(isWhiteTurn))
            {
                currentGameState = GameState.Checkmate;
                gameOverPanel.gameObject.SetActive(true);
                if(AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCheckmateSound();
                }
            } else
            {
                if(AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCheckSound();
                }
            }
        }
    }

    private void HandleNormalState()
    {
        if (IsStalemate(isWhiteTurn))
        {
            currentGameState = GameState.Stalemate;
            gameOverPanel.gameObject.SetActive(true);
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayStalemateSound();
        }
    }

    private void UpdateCheckState(bool inCheck)
    {
        if (isWhiteTurn)
            whiteKingInCheck = inCheck;
        else
            blackKingInCheck = inCheck;
    }
    #endregion

    #region Check Highlighting
    private void HighlightKingInCheck(King king)
    {
        string tileName = $"Tile_{(char)('A' + king.currentX)}{king.currentY + 1}";
        GameObject tileObject = GameObject.Find(tileName);

        if (tileObject != null)
        {
            Image tileImage = tileObject.GetComponent<Image>();
            if (tileImage != null)
            {
                checkedTile = tileObject;
                originalTileColor = tileImage.color;
                tileImage.color = checkTileColor;
            }
        }
    }

    private void ClearCheckHighlight()
    {
        if (checkedTile != null)
        {
            Image tileImage = checkedTile.GetComponent<Image>();
            if (tileImage != null)
                tileImage.color = originalTileColor;
            checkedTile = null;
        }
    }
    #endregion

    #region Castling
    private void PerformCastling(Vector2Int kingTargetPos)
    {
        King king = (King)selectedPiece;
        bool kingside = kingTargetPos.x > king.currentX;
        int row = king.isWhite ? 0 : 7;

        int rookStartCol = kingside ? 7 : 0;
        int rookEndCol = kingside ? 5 : 3;

        Rook rook = (Rook)board[rookStartCol, row];

        // Move both pieces
        MoveCastlingPieces(king, rook, kingTargetPos, new Vector2Int(rookEndCol, row));

        // Mark as moved
        king.hasMoved = true;
        rook.hasMoved = true;

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCastlingSound();
        }

        EndTurn();
    }

    private void MoveCastlingPieces(King king, Rook rook, Vector2Int kingTarget, Vector2Int rookTarget)
    {
        // Update board array
        Vector2Int kingOld = king.boardPosition;
        Vector2Int rookOld = rook.boardPosition;

        board[kingOld.x, kingOld.y] = null;
        board[rookOld.x, rookOld.y] = null;
        board[kingTarget.x, kingTarget.y] = king;
        board[rookTarget.x, rookTarget.y] = rook;

        // Update piece positions
        king.SetCoordinates(kingTarget.x, kingTarget.y);
        rook.SetCoordinates(rookTarget.x, rookTarget.y);

        // Move visually
        MovePieceToTile(king, kingTarget);
        MovePieceToTile(rook, rookTarget);
    }
    #endregion

    #region Pawn Promotion
    private void ShowPromotionUI()
    {
        promotionUI.ShowPromotionUI((Pawn)selectedPiece, selectedPiece.boardPosition);
    }

    public void CompletePawnPromotion(Pawn pawn, Vector2Int position, string pieceType)
    {
        // Remove old pawn
        board[position.x, position.y] = null;
        Destroy(pawn.gameObject);

        // Create new piece
        GameObject newPiecePrefab = GetPromotionPrefab(pawn.isWhite, pieceType);
        if (newPiecePrefab != null)
        {
            CreatePromotedPiece(newPiecePrefab, position, pawn.isWhite);
        }

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPromotionSound();
        }

        EndTurn();
    }

    private void CreatePromotedPiece(GameObject prefab, Vector2Int position, bool isWhite)
    {
        string tileName = $"Tile_{(char)('A' + position.x)}{position.y + 1}";
        GameObject tileObject = GameObject.Find(tileName);

        if (tileObject != null)
        {
            GameObject newPieceObj = Instantiate(prefab, tileObject.transform);
            newPieceObj.transform.localPosition = Vector3.zero;

            Piece newPiece = newPieceObj.GetComponent<Piece>();
            if (newPiece != null)
            {
                newPiece.SetCoordinates(position.x, position.y);
                newPiece.isWhite = isWhite;
                board[position.x, position.y] = newPiece;
            }
        }
    }

    private GameObject GetPromotionPrefab(bool isWhite, string pieceType)
    {
        string key = (isWhite ? "White" : "Black") + pieceType;

        return key switch
        {
            "WhiteQueen" => whiteQueenPrefab,
            "WhiteRook" => whiteRookPrefab,
            "WhiteBishop" => whiteBishopPrefab,
            "WhiteKnight" => whiteKnightPrefab,
            "BlackQueen" => blackQueenPrefab,
            "BlackRook" => blackRookPrefab,
            "BlackBishop" => blackBishopPrefab,
            "BlackKnight" => blackKnightPrefab,
            _ => null
        };
    }
    #endregion
    #region button feature
    public void ClickToRestart()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
        SceneManager.LoadScene("StartScene");
    }
    public void ClickToEndGame()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    #endregion
}