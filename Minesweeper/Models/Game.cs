namespace Minesweeper.Models;

public class Game
{
    public int Rows { get; } = 9;
    public int Cols { get; } = 9;
    public int MineCount { get; } = 10;

    public Cell[,] Board { get; private set; }
    public Player CurrentPlayer { get; private set; }
    public Theme CurrentTheme { get; private set; }

    public bool IsOver { get; private set; }
    public bool IsWon { get; private set; }
    public int RevealedCount { get; private set; }
    public int FlagCount { get; private set; }

    private bool _firstMove = true;

    public Game(Player player, Theme theme)
    {
        CurrentPlayer = player;
        CurrentTheme = theme;
        Board = new Cell[Rows, Cols];

        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                Board[r, c] = new Cell(r, c);
    }

    private void PlaceMines(int safeRow, int safeCol)
    {
        var rng = new Random();
        int placed = 0;

        while (placed < MineCount)
        {
            int r = rng.Next(Rows);
            int c = rng.Next(Cols);

            if (Board[r, c].IsMine) continue;
            if (Math.Abs(r - safeRow) <= 1 && Math.Abs(c - safeCol) <= 1) continue;

            Board[r, c].IsMine = true;
            placed++;
        }

        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                if (!Board[r, c].IsMine)
                    Board[r, c].AdjacentMines = CountAdjacentMines(r, c);
    }

    private int CountAdjacentMines(int row, int col)
    {
        int count = 0;
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
            {
                int r = row + dr, c = col + dc;
                if (r >= 0 && r < Rows && c >= 0 && c < Cols && Board[r, c].IsMine)
                    count++;
            }
        return count;
    }

    public bool Reveal(int row, int col)
    {
        if (IsOver) return true;

        var cell = Board[row, col];
        if (cell.IsRevealed || cell.IsFlagged) return true;

        if (_firstMove)
        {
            _firstMove = false;
            PlaceMines(row, col);
        }

        if (cell.IsMine)
        {
            cell.IsRevealed = true;
            IsOver = true;
            IsWon = false;
            return false;
        }

        RevealCell(row, col);
        CheckWin();
        return true;
    }

    private void RevealCell(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols) return;
        var cell = Board[row, col];
        if (cell.IsRevealed || cell.IsFlagged || cell.IsMine) return;

        cell.IsRevealed = true;
        RevealedCount++;

        if (cell.AdjacentMines == 0)
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                    RevealCell(row + dr, col + dc);
    }

    public void ToggleFlag(int row, int col)
    {
        if (IsOver) return;
        var cell = Board[row, col];
        if (cell.IsRevealed) return;

        cell.IsFlagged = !cell.IsFlagged;
        FlagCount += cell.IsFlagged ? 1 : -1;
    }

    private void CheckWin()
    {
        int safeCells = Rows * Cols - MineCount;
        if (RevealedCount == safeCells)
        {
            IsOver = true;
            IsWon = true;
            CurrentPlayer.Score++;
        }
    }
}