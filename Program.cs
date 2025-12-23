using System;
using System.Collections.Generic;

namespace ConsoleSudoku
{
    class Program
    {
        static int[,] board = new int[9, 9];
        static int[,] solution = new int[9, 9];
        static bool[,] fixedCells = new bool[9, 9];

        static int cursorX = 0;
        static int cursorY = 0;

        static Random random = new Random();

        static void Main()
        {
            Console.CursorVisible = false;
            GenerateNewPuzzle();

            while (true)
            {
                DrawBoard();

                if (IsWin())
                    ShowWinScreen();

                HandleInput();
            }
        }

        // ================== PUZZLE GENERATION ==================

        static void GenerateNewPuzzle()
        {
            ClearBoard(solution);
            SolveCell(solution, 0, 0);

            CopyBoard(solution, board);
            RemoveNumbers(board, 40); // difficulty (30 hard, 40 medium, 50 easy)

            MarkFixedCells();
        }

        static bool SolveCell(int[,] grid, int row, int col)
        {
            if (row == 9)
                return true;

            int nextRow = (col == 8) ? row + 1 : row;
            int nextCol = (col == 8) ? 0 : col + 1;

            if (grid[row, col] != 0)
                return SolveCell(grid, nextRow, nextCol);

            foreach (int num in GetShuffledNumbers())
            {
                if (IsValid(grid, row, col, num))
                {
                    grid[row, col] = num;
                    if (SolveCell(grid, nextRow, nextCol))
                        return true;
                    grid[row, col] = 0;
                }
            }

            return false;
        }

        static void RemoveNumbers(int[,] grid, int count)
        {
            while (count > 0)
            {
                int x = random.Next(9);
                int y = random.Next(9);

                if (grid[y, x] != 0)
                {
                    grid[y, x] = 0;
                    count--;
                }
            }
        }

        // ================== DRAWING ==================

        static void DrawBoard()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Console Sudoku");
            Console.ResetColor();

            Console.WriteLine("Arrows: Move | 1-9: Place | 0: Clear | R: New Board | Q: Quit");
            Console.WriteLine();

            for (int y = 0; y < 9; y++)
            {
                if (y % 3 == 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("+-------+-------+-------+");
                    Console.ResetColor();
                }

                for (int x = 0; x < 9; x++)
                {
                    if (x % 3 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        Console.Write("| ");
                        Console.ResetColor();
                    }

                    bool isCursor = (x == cursorX && y == cursorY);

                    if (isCursor)
                        Console.BackgroundColor = ConsoleColor.DarkGray;

                    if (board[y, x] == 0)
                    {
                        Console.Write(". ");
                    }
                    else if (fixedCells[y, x])
                    {
                        Console.ForegroundColor = ConsoleColor.Blue; // indigo-like
                        Console.Write(board[y, x] + " ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(board[y, x] + " ");
                    }

                    Console.ResetColor();
                }

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("|");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("+-------+-------+-------+");
            Console.ResetColor();
        }

        // ================== INPUT ==================

        static void HandleInput()
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Q)
                Environment.Exit(0);

            if (key == ConsoleKey.R)
            {
                GenerateNewPuzzle();
                return;
            }

            if (key == ConsoleKey.LeftArrow) cursorX = Math.Max(0, cursorX - 1);
            if (key == ConsoleKey.RightArrow) cursorX = Math.Min(8, cursorX + 1);
            if (key == ConsoleKey.UpArrow) cursorY = Math.Max(0, cursorY - 1);
            if (key == ConsoleKey.DownArrow) cursorY = Math.Min(8, cursorY + 1);

            if (fixedCells[cursorY, cursorX])
                return;

            if (key >= ConsoleKey.D1 && key <= ConsoleKey.D9)
            {
                int value = key - ConsoleKey.D0;
                if (IsValid(board, cursorY, cursorX, value))
                    board[cursorY, cursorX] = value;
            }

            if (key == ConsoleKey.D0 || key == ConsoleKey.Backspace)
                board[cursorY, cursorX] = 0;
        }

        // ================== WIN CHECK ==================

        static bool IsWin()
        {
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    if (board[y, x] == 0)
                        return false;

            for (int i = 0; i < 9; i++)
            {
                if (!CheckSet(GetRow(i))) return false;
                if (!CheckSet(GetColumn(i))) return false;
            }

            for (int y = 0; y < 9; y += 3)
                for (int x = 0; x < 9; x += 3)
                    if (!CheckSet(GetBox(y, x))) return false;

            return true;
        }

        static void ShowWinScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("✨ YOU SOLVED THE SUDOKU ✨");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Press R for a new puzzle");
            Console.WriteLine("Press Q to quit");

            while (true)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.R)
                {
                    GenerateNewPuzzle();
                    return;
                }
                if (key == ConsoleKey.Q)
                    Environment.Exit(0);
            }
        }

        // ================== VALIDATION ==================

        static bool IsValid(int[,] grid, int row, int col, int num)
        {
            for (int i = 0; i < 9; i++)
            {
                if (grid[row, i] == num) return false;
                if (grid[i, col] == num) return false;
            }

            int boxRow = (row / 3) * 3;
            int boxCol = (col / 3) * 3;

            for (int y = boxRow; y < boxRow + 3; y++)
                for (int x = boxCol; x < boxCol + 3; x++)
                    if (grid[y, x] == num) return false;

            return true;
        }

        static bool CheckSet(int[] values)
        {
            bool[] seen = new bool[10];
            foreach (int v in values)
            {
                if (v < 1 || v > 9 || seen[v])
                    return false;
                seen[v] = true;
            }
            return true;
        }

        static int[] GetRow(int row)
        {
            int[] result = new int[9];
            for (int i = 0; i < 9; i++)
                result[i] = board[row, i];
            return result;
        }

        static int[] GetColumn(int col)
        {
            int[] result = new int[9];
            for (int i = 0; i < 9; i++)
                result[i] = board[i, col];
            return result;
        }

        static int[] GetBox(int startRow, int startCol)
        {
            int[] result = new int[9];
            int index = 0;

            for (int y = startRow; y < startRow + 3; y++)
                for (int x = startCol; x < startCol + 3; x++)
                    result[index++] = board[y, x];

            return result;
        }

        // ================== HELPERS ==================

        static void ClearBoard(int[,] grid)
        {
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    grid[y, x] = 0;
        }

        static void CopyBoard(int[,] source, int[,] target)
        {
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    target[y, x] = source[y, x];
        }

        static void MarkFixedCells()
        {
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    fixedCells[y, x] = board[y, x] != 0;
        }

        static List<int> GetShuffledNumbers()
        {
            List<int> numbers = new List<int>();
            for (int i = 1; i <= 9; i++)
                numbers.Add(i);

            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            return numbers;
        }
    }
}

