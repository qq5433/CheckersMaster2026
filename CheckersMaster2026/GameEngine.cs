using System;
using System.Collections.Generic;
using System.Linq;

namespace CheckersMaster2026
{
    public enum CellColor { White, Black }
    public enum PieceColor { White, Black }
    public enum PlayerType { Human, Computer }
    public enum GameResult { WhiteWins, BlackWins, Draw, Abandoned }

    public class BoardPosition
    {
        public int Row { get; set; }
        public int Col { get; set; }

        public BoardPosition(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public override bool Equals(object obj)
        {
            return obj is BoardPosition pos && pos.Row == Row && pos.Col == Col;
        }

        public override int GetHashCode()
        {
            return Row * 100 + Col;
        }
    }

    public class GamePiece
    {
        public PieceColor Color { get; set; }
        public bool IsKing { get; set; }
        public BoardPosition Position { get; set; }

        public GamePiece(PieceColor color, BoardPosition position)
        {
            Color = color;
            IsKing = false;
            Position = position;
        }

        public GamePiece Clone()
        {
            return new GamePiece(Color, new BoardPosition(Position.Row, Position.Col))
            {
                IsKing = this.IsKing
            };
        }
    }

    public class MoveHistory
    {
        public BoardPosition From { get; set; }
        public BoardPosition To { get; set; }
        public bool IsCapture { get; set; }
        public List<BoardPosition> CapturedPieces { get; set; }
        public string Description { get; set; }

        public MoveHistory(BoardPosition from, BoardPosition to, bool isCapture = false)
        {
            From = from;
            To = to;
            IsCapture = isCapture;
            CapturedPieces = new List<BoardPosition>();
            Description = $"{ConvertToChessNotation(from)} → {ConvertToChessNotation(to)}";
        }

        private string ConvertToChessNotation(BoardPosition pos)
        {
            char col = (char)('A' + pos.Col);
            int row = pos.Row + 1;
            return $"{col}{row}";
        }

        public override string ToString()
        {
            string capture = IsCapture ? " (взятие)" : "";
            return $"{Description}{capture}";
        }
    }

    public class GameEngine
    {
        public int BoardSize { get; private set; }
        public GamePiece[,] Board { get; private set; }
        public PieceColor CurrentTurn { get; set; }
        public List<MoveHistory> Moves { get; private set; }
        public bool AllowBackwardCapture { get; set; }
        public bool AllowQueenLongMove { get; set; }
        public PieceColor PlayerColor { get; set; }
        public PlayerType WhitePlayer { get; set; }
        public PlayerType BlackPlayer { get; set; }
        public bool IsGameOver { get; set; }
        public GameResult Result { get; set; }

        private Random random = new Random();

        public GameEngine(int boardSize = 8)
        {
            BoardSize = boardSize;
            Board = new GamePiece[boardSize, boardSize];
            Moves = new List<MoveHistory>();
            CurrentTurn = PieceColor.White;
            AllowBackwardCapture = false;
            AllowQueenLongMove = true;
            IsGameOver = false;
            Result = GameResult.Draw;
            InitializeBoard();
        }

        public void InitializeBoard()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    Board[row, col] = null;
                }
            }

            int pieceRows = (BoardSize / 2) - 1;

            // Белые фишки (снизу)
            for (int row = BoardSize - pieceRows; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if ((row + col) % 2 != 0)
                    {
                        Board[row, col] = new GamePiece(PieceColor.White, new BoardPosition(row, col));
                    }
                }
            }

            // Черные фишки (сверху)
            for (int row = 0; row < pieceRows; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if ((row + col) % 2 != 0)
                    {
                        Board[row, col] = new GamePiece(PieceColor.Black, new BoardPosition(row, col));
                    }
                }
            }
        }

        public bool IsValidCell(int row, int col)
        {
            return row >= 0 && row < BoardSize && col >= 0 && col < BoardSize;
        }

        public bool IsBlackCell(int row, int col)
        {
            return (row + col) % 2 != 0;
        }

        public List<BoardPosition> GetValidMoves(BoardPosition from)
        {
            var piece = Board[from.Row, from.Col];
            if (piece == null) return new List<BoardPosition>();

            var moves = new List<BoardPosition>();
            int direction = piece.Color == PieceColor.White ? -1 : 1;

            // Проверка взятия
            var captures = GetCaptureMoves(from);
            if (captures.Count > 0)
            {
                return captures;
            }

            // Обычные ходы
            if (piece.IsKing)
            {
                // Дамка может ходить на любое расстояние
                if (AllowQueenLongMove)
                {
                    for (int dr = -1; dr <= 1; dr += 2)
                    {
                        for (int dc = -1; dc <= 1; dc += 2)
                        {
                            int row = from.Row + dr;
                            int col = from.Col + dc;
                            while (IsValidCell(row, col))
                            {
                                if (Board[row, col] != null) break;
                                moves.Add(new BoardPosition(row, col));
                                row += dr;
                                col += dc;
                            }
                        }
                    }
                }
                else
                {
                    // Дамка ходит как обычная
                    for (int dr = -1; dr <= 1; dr += 2)
                    {
                        for (int dc = -1; dc <= 1; dc += 2)
                        {
                            int row = from.Row + dr;
                            int col = from.Col + dc;
                            if (IsValidCell(row, col) && Board[row, col] == null)
                            {
                                moves.Add(new BoardPosition(row, col));
                            }
                        }
                    }
                }
            }
            else
            {
                // Обычная шашка
                int[] directions = { direction };
                for (int dr = 0; dr < directions.Length; dr++)
                {
                    for (int dc = -1; dc <= 1; dc += 2)
                    {
                        int row = from.Row + directions[dr];
                        int col = from.Col + dc;
                        if (IsValidCell(row, col) && Board[row, col] == null)
                        {
                            moves.Add(new BoardPosition(row, col));
                        }
                    }
                }
            }

            return moves;
        }

        public List<BoardPosition> GetCaptureMoves(BoardPosition from)
        {
            var piece = Board[from.Row, from.Col];
            if (piece == null) return new List<BoardPosition>();

            var captures = new List<BoardPosition>();
            int direction = piece.Color == PieceColor.White ? -1 : 1;

            if (piece.IsKing)
            {
                // Дамка может бить на любое расстояние
                if (AllowQueenLongMove)
                {
                    for (int dr = -1; dr <= 1; dr += 2)
                    {
                        for (int dc = -1; dc <= 1; dc += 2)
                        {
                            int row = from.Row + dr;
                            int col = from.Col + dc;
                            bool foundEnemy = false;

                            while (IsValidCell(row, col))
                            {
                                if (Board[row, col] != null)
                                {
                                    if (Board[row, col].Color != piece.Color && !foundEnemy)
                                    {
                                        foundEnemy = true;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                                else if (foundEnemy)
                                {
                                    captures.Add(new BoardPosition(row, col));
                                }
                                row += dr;
                                col += dc;
                            }
                        }
                    }
                }
                else
                {
                    // Дамка бьет как обычная
                    for (int dr = -1; dr <= 1; dr += 2)
                    {
                        for (int dc = -1; dc <= 1; dc += 2)
                        {
                            int row = from.Row + dr;
                            int col = from.Col + dc;
                            if (IsValidCell(row, col) && Board[row, col] != null &&
                                Board[row, col].Color != piece.Color)
                            {
                                int captureRow = row + dr;
                                int captureCol = col + dc;
                                if (IsValidCell(captureRow, captureCol) &&
                                    Board[captureRow, captureCol] == null)
                                {
                                    captures.Add(new BoardPosition(captureRow, captureCol));
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                // Обычная шашка
                int[] dirs = { direction };
                if (AllowBackwardCapture)
                {
                    dirs = new int[] { -1, 1 };
                }

                for (int dr = 0; dr < dirs.Length; dr++)
                {
                    for (int dc = -1; dc <= 1; dc += 2)
                    {
                        int captureRow = from.Row + dirs[dr];
                        int captureCol = from.Col + dc;
                        int landRow = from.Row + 2 * dirs[dr];
                        int landCol = from.Col + 2 * dc;

                        if (IsValidCell(captureRow, captureCol) &&
                            Board[captureRow, captureCol] != null &&
                            Board[captureRow, captureCol].Color != piece.Color &&
                            IsValidCell(landRow, landCol) &&
                            Board[landRow, landCol] == null)
                        {
                            captures.Add(new BoardPosition(landRow, landCol));
                        }
                    }
                }
            }

            return captures;
        }

        public bool MakeMove(BoardPosition from, BoardPosition to)
        {
            var piece = Board[from.Row, from.Col];
            if (piece == null) return false;

            var validMoves = GetValidMoves(from);
            if (!validMoves.Any(m => m.Row == to.Row && m.Col == to.Col)) return false;

            var moveHistory = new MoveHistory(from, to);
            bool isCapture = false;

            // Проверка взятия
            var captures = GetCaptureMoves(from);
            if (captures.Any(m => m.Row == to.Row && m.Col == to.Col))
            {
                isCapture = true;
                // Удаление сбитых фишек
                if (piece.IsKing && AllowQueenLongMove)
                {
                    // логика для дамки
                    int dr = Math.Sign(to.Row - from.Row);
                    int dc = Math.Sign(to.Col - from.Col);
                    int row = from.Row + dr;
                    int col = from.Col + dc;
                    while (row != to.Row || col != to.Col)
                    {
                        if (Board[row, col] != null && Board[row, col].Color != piece.Color)
                        {
                            Board[row, col] = null;
                            moveHistory.CapturedPieces.Add(new BoardPosition(row, col));
                        }
                        row += dr;
                        col += dc;
                    }
                }
                else
                {
                    int midRow = (from.Row + to.Row) / 2;
                    int midCol = (from.Col + to.Col) / 2;
                    if (Board[midRow, midCol] != null)
                    {
                        Board[midRow, midCol] = null;
                        moveHistory.CapturedPieces.Add(new BoardPosition(midRow, midCol));
                    }
                }
            }

            // Перемещение фишки
            Board[to.Row, to.Col] = piece;
            Board[from.Row, from.Col] = null;
            piece.Position = to;

            // Превращение в дамку
            if (!piece.IsKing)
            {
                if ((piece.Color == PieceColor.White && to.Row == 0) ||
                    (piece.Color == PieceColor.Black && to.Row == BoardSize - 1))
                {
                    piece.IsKing = true;
                }
            }

            moveHistory.IsCapture = isCapture;
            Moves.Add(moveHistory);

            // Проверка на продолжение взятия
            var additionalCaptures = GetCaptureMoves(to);
            if (isCapture && additionalCaptures.Count > 0)
            {
                // Если есть дополнительные взятия, не меняем ход
                return true;
            }

            // Смена хода
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;

            // Проверка окончания игры
            CheckGameOver();

            return true;
        }

        private void CheckGameOver()
        {
            bool hasWhite = false;
            bool hasBlack = false;
            bool hasWhiteMoves = false;
            bool hasBlackMoves = false;

            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    var piece = Board[row, col];
                    if (piece != null)
                    {
                        if (piece.Color == PieceColor.White) hasWhite = true;
                        else hasBlack = true;

                        var moves = GetValidMoves(new BoardPosition(row, col));
                        if (moves.Count > 0)
                        {
                            if (piece.Color == PieceColor.White) hasWhiteMoves = true;
                            else hasBlackMoves = true;
                        }
                    }
                }
            }

            if (!hasWhite || !hasWhiteMoves)
            {
                IsGameOver = true;
                Result = hasBlack ? GameResult.BlackWins : GameResult.Draw;
            }
            else if (!hasBlack || !hasBlackMoves)
            {
                IsGameOver = true;
                Result = hasWhite ? GameResult.WhiteWins : GameResult.Draw;
            }
        }

        public List<BoardPosition> GetPiecesByColor(PieceColor color)
        {
            var pieces = new List<BoardPosition>();
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (Board[row, col] != null && Board[row, col].Color == color)
                    {
                        pieces.Add(new BoardPosition(row, col));
                    }
                }
            }
            return pieces;
        }

        public GameEngine Clone()
        {
            var clone = new GameEngine(BoardSize);
            clone.AllowBackwardCapture = this.AllowBackwardCapture;
            clone.AllowQueenLongMove = this.AllowQueenLongMove;
            clone.PlayerColor = this.PlayerColor;
            clone.WhitePlayer = this.WhitePlayer;
            clone.BlackPlayer = this.BlackPlayer;
            clone.CurrentTurn = this.CurrentTurn;

            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (Board[row, col] != null)
                    {
                        clone.Board[row, col] = Board[row, col].Clone();
                    }
                }
            }

            return clone;
        }

        public bool MakeComputerMove()
        {
            var pieces = GetPiecesByColor(CurrentTurn);
            if (pieces.Count == 0) return false;

            var allMoves = new List<Tuple<BoardPosition, BoardPosition>>();

            foreach (var from in pieces)
            {
                var moves = GetValidMoves(from);
                foreach (var to in moves)
                {
                    allMoves.Add(Tuple.Create(from, to));
                }
            }

            if (allMoves.Count == 0) return false;

            // Приоритет: взятие > ход в дамки > центральные клетки
            var captures = allMoves.Where(m =>
            {
                var captureMoves = GetCaptureMoves(m.Item1);
                return captureMoves.Any(c => c.Row == m.Item2.Row && c.Col == m.Item2.Col);
            }).ToList();

            if (captures.Count > 0)
            {
                var selectedMove = captures[random.Next(captures.Count)];
                return MakeMove(selectedMove.Item1, selectedMove.Item2);
            }

            // Поиск ходов, которые превращают в дамку
            var kingMoves = new List<Tuple<BoardPosition, BoardPosition>>();
            foreach (var move in allMoves)
            {
                var piece = Board[move.Item1.Row, move.Item1.Col];
                if (!piece.IsKing)
                {
                    if ((piece.Color == PieceColor.White && move.Item2.Row == 0) ||
                        (piece.Color == PieceColor.Black && move.Item2.Row == BoardSize - 1))
                    {
                        kingMoves.Add(move);
                    }
                }
            }

            if (kingMoves.Count > 0)
            {
                var selectedMove = kingMoves[random.Next(kingMoves.Count)];
                return MakeMove(selectedMove.Item1, selectedMove.Item2);
            }

            // Обычный ход
            var selectedMove2 = allMoves[random.Next(allMoves.Count)];
            return MakeMove(selectedMove2.Item1, selectedMove2.Item2);
        }

        public bool IsComputerTurn()
        {
            if (CurrentTurn == PieceColor.White)
                return WhitePlayer == PlayerType.Computer;
            else
                return BlackPlayer == PlayerType.Computer;
        }
    }
}


