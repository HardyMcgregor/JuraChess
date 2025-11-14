using UnityEngine;

public class PiecePlacer : MonoBehaviour
{
    [Header("Prefabs White")]
    public GameObject whitePawnPrefab;
    public GameObject whiteRookPrefab;
    public GameObject whiteKnightPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject whiteQueenPrefab;
    public GameObject whiteKingPrefab;

    [Header("Prefabs Black")]
    public GameObject blackPawnPrefab;
    public GameObject blackRookPrefab;
    public GameObject blackKnightPrefab;
    public GameObject blackBishopPrefab;
    public GameObject blackQueenPrefab;
    public GameObject blackKingPrefab;

    public Transform boardTransform;

    int whitePawnRow = 1;    
    int blackPawnRow = 6;      
    int whiteMainRow = 0;    
    int blackMainRow = 7;    

    void Start()
    {
        PlacePieces();
    }

    void PlacePieces()
    {
        // White Pawns
        for (int col = 0; col < 8; col++)
        {
            string tileName = $"Tile_{(char)('A' + col)}2";
            Transform tile = boardTransform.Find(tileName);
            if (tile)
            {
                GameObject go = Instantiate(whitePawnPrefab, tile.position, Quaternion.identity, tile);
                Piece piece = go.GetComponent<Piece>();
                if (piece != null)
                {
                    piece.SetCoordinates(col, whitePawnRow);
                    piece.isWhite = true; // Removed pieceColor assignment
                    GameManager.Instance.board[col, whitePawnRow] = piece;
                }
            }
        }

        // Black Pawns
        for (int col = 0; col < 8; col++)
        {
            string tileName = $"Tile_{(char)('A' + col)}7";
            Transform tile = boardTransform.Find(tileName);
            if (tile)
            {
                GameObject go = Instantiate(blackPawnPrefab, tile.position, Quaternion.identity, tile);
                Piece piece = go.GetComponent<Piece>();
                if (piece != null)
                {
                    piece.SetCoordinates(col, blackPawnRow);
                    piece.isWhite = false; // Removed pieceColor assignment
                    GameManager.Instance.board[col, blackPawnRow] = piece;
                }
            }
        }

        // Main Pieces Order
        string[] order = { "Rook", "Knight", "Bishop", "Queen", "King", "Bishop", "Knight", "Rook" };

        for (int col = 0; col < 8; col++)
        {
            string tileWhite = $"Tile_{(char)('A' + col)}1";
            string tileBlack = $"Tile_{(char)('A' + col)}8";

            GameObject whitePrefab = GetPiecePrefab(true, order[col]);  // Changed to bool
            GameObject blackPrefab = GetPiecePrefab(false, order[col]); // Changed to bool

            Transform tileW = boardTransform.Find(tileWhite);
            Transform tileB = boardTransform.Find(tileBlack);

            if (tileW && whitePrefab)
            {
                GameObject go = Instantiate(whitePrefab, tileW.position, Quaternion.identity, tileW);
                Piece piece = go.GetComponent<Piece>();
                if (piece != null)
                {
                    piece.SetCoordinates(col, whiteMainRow);
                    piece.isWhite = true; // Removed pieceColor assignment
                    GameManager.Instance.board[col, whiteMainRow] = piece;
                }
            }

            if (tileB && blackPrefab)
            {
                GameObject go = Instantiate(blackPrefab, tileB.position, Quaternion.identity, tileB);
                Piece piece = go.GetComponent<Piece>();
                if (piece != null)
                {
                    piece.SetCoordinates(col, blackMainRow);
                    piece.isWhite = false; // Removed pieceColor assignment
                    GameManager.Instance.board[col, blackMainRow] = piece;
                }
            }
        }
    }

    GameObject GetPiecePrefab(bool isWhite, string type) // Changed parameter from string color to bool isWhite
    {
        string prefix = isWhite ? "white" : "black";

        switch (prefix + "_" + type)
        {
            case "white_Rook": return whiteRookPrefab;
            case "white_Knight": return whiteKnightPrefab;
            case "white_Bishop": return whiteBishopPrefab;
            case "white_Queen": return whiteQueenPrefab;
            case "white_King": return whiteKingPrefab;
            case "black_Rook": return blackRookPrefab;
            case "black_Knight": return blackKnightPrefab;
            case "black_Bishop": return blackBishopPrefab;
            case "black_Queen": return blackQueenPrefab;
            case "black_King": return blackKingPrefab;
            default: return null;
        }
    }
}