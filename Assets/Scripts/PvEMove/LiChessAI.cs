using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections.Generic;

public class LichessAI : MonoBehaviour
{
    private const string LICHESS_API_URL = "https://lichess.org/api/cloud-eval";

    [System.Serializable]
    public class LichessResponse
    {
        public int depth;
        public LichessMove[] pvs;
    }

    [System.Serializable]
    public class LichessMove
    {
        public string moves;
        public int cp; // centipawn evaluation
        public int mate; // mate in X moves (if applicable)
    }

    // Different difficulty settings
    private Dictionary<GameStartManager.AIDifficulty, int> difficultySettings = new Dictionary<GameStartManager.AIDifficulty, int>()
    {
        { GameStartManager.AIDifficulty.Kid, 1 },      // Depth 1, very weak
        { GameStartManager.AIDifficulty.Teen, 3 },     // Depth 3, moderate
        { GameStartManager.AIDifficulty.Dad, 5 },      // Depth 5, strong  
        { GameStartManager.AIDifficulty.GrandFather, 8 } // Depth 8, very strong
    };

    public IEnumerator GetAIMove(string fenPosition, GameStartManager.AIDifficulty difficulty, System.Action<string> onMoveReceived)
    {
        // For easier difficulties, sometimes make random moves
        if (ShouldMakeRandomMove(difficulty))
        {
            string randomMove = GetRandomLegalMove(fenPosition);
            if (!string.IsNullOrEmpty(randomMove))
            {
                onMoveReceived(randomMove);
                yield break;
            }
        }

        string url = $"{LICHESS_API_URL}?fen={UnityWebRequest.EscapeURL(fenPosition)}&multiPv=3";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    LichessResponse response = JsonUtility.FromJson<LichessResponse>(request.downloadHandler.text);

                    if (response.pvs != null && response.pvs.Length > 0)
                    {
                        string bestMove = SelectMoveBasedOnDifficulty(response, difficulty);
                        onMoveReceived(bestMove);
                    }
                    else
                    {
                        // Fallback to random move
                        string fallbackMove = GetRandomLegalMove(fenPosition);
                        onMoveReceived(fallbackMove);
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError("Error parsing Lichess response: " + e.Message);
                    string fallbackMove = GetRandomLegalMove(fenPosition);
                    onMoveReceived(fallbackMove);
                }
            }
            else
            {
                Debug.LogError("Lichess API Error: " + request.error);
                // Fallback to random move
                string fallbackMove = GetRandomLegalMove(fenPosition);
                onMoveReceived(fallbackMove);
            }
        }
    }

    private bool ShouldMakeRandomMove(GameStartManager.AIDifficulty difficulty)
    {
        // Make random moves sometimes for easier difficulties
        float randomChance = difficulty switch
        {
            GameStartManager.AIDifficulty.Kid => 0.4f,        // 40% random moves
            GameStartManager.AIDifficulty.Teen => 0.2f,       // 20% random moves  
            GameStartManager.AIDifficulty.Dad => 0.05f,       // 5% random moves
            GameStartManager.AIDifficulty.GrandFather => 0f,  // Always best move
            _ => 0f
        };

        return UnityEngine.Random.value < randomChance;
    }

    private string SelectMoveBasedOnDifficulty(LichessResponse response, GameStartManager.AIDifficulty difficulty)
    {
        if (response.pvs.Length == 0) return "";

        // For easier difficulties, sometimes pick suboptimal moves
        int moveIndex = difficulty switch
        {
            GameStartManager.AIDifficulty.Kid => UnityEngine.Random.Range(0, Mathf.Min(3, response.pvs.Length)),
            GameStartManager.AIDifficulty.Teen => UnityEngine.Random.Range(0, Mathf.Min(2, response.pvs.Length)),
            GameStartManager.AIDifficulty.Dad => response.pvs.Length > 1 && UnityEngine.Random.value < 0.1f ? 1 : 0,
            GameStartManager.AIDifficulty.GrandFather => 0, // Always best move
            _ => 0
        };

        string moves = response.pvs[moveIndex].moves;
        return moves.Split(' ')[0]; // Get first move from the sequence
    }

    private string GetRandomLegalMove(string fenPosition)
    {
        // This is a fallback - you'll need to implement this based on your current legal move generation
        // For now, return empty string to indicate no move found
        return "";
    }

    // Utility method to convert your board state to FEN notation
    public string BoardToFEN(Piece[,] board, bool isWhiteTurn, int halfmoveClock = 0, int fullmoveNumber = 1)
    {
        string fen = "";

        // Board representation (rank 8 to rank 1)
        for (int rank = 7; rank >= 0; rank--)
        {
            int emptyCount = 0;
            for (int file = 0; file < 8; file++)
            {
                Piece piece = board[file, rank];
                if (piece == null)
                {
                    emptyCount++;
                }
                else
                {
                    if (emptyCount > 0)
                    {
                        fen += emptyCount.ToString();
                        emptyCount = 0;
                    }
                    fen += PieceToFENChar(piece);
                }
            }
            if (emptyCount > 0)
                fen += emptyCount.ToString();

            if (rank > 0) fen += "/";
        }

        // Active color
        fen += isWhiteTurn ? " w " : " b ";

        // Castling availability (simplified - you may want to check actual castling rights)
        fen += "KQkq ";

        // En passant target square (simplified - set to -)
        fen += "- ";

        // Halfmove clock
        fen += halfmoveClock + " ";

        // Fullmove number
        fen += fullmoveNumber;

        return fen;
    }

    private string PieceToFENChar(Piece piece)
    {
        string baseChar = piece switch
        {
            King => "k",
            Queen => "q",
            Rook => "r",
            Bishop => "b",
            Knight => "n",
            Pawn => "p",
            _ => ""
        };

        return piece.isWhite ? baseChar.ToUpper() : baseChar;
    }
}