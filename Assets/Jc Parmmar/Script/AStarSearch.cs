using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Jc_Parmmar.Script
{

    /// <summary>
    /// Details: https://www.geeksforgeeks.org/dsa/a-search-algorithm/
    /// </summary>
    public class AStarSearch
    {
        // Creating a shortcut for KeyValuePair<int, int>
        public struct Pair
        {
            public int first, second;

            public Pair(int x, int y)
            {
                first = x;
                second = y;
            }
        }

        // A structure to hold the necessary parameters
        public struct S_Cell
        {
            // Row and Column index of its parent
            // Note that 0 <= i <= ROW-1 & 0 <= j <= COL-1
            public int parent_i, parent_j;
            // f = g + h
            public double f, g, h;
        }

        // A Function to find the shortest path between
        // a given source S_Cell to a destination S_Cell according
        // to A* Search Algorithm
        public static void AStar(int[,] grid, Pair src, Pair dest, out Stack<Cell> path)
        {
            int ROW = grid.GetLength(0);
            int COL = grid.GetLength(1);
            path = new();

            // If the source or destination is out of range
            if (!IsValid(src.first, src.second, ROW, COL) || !IsValid(dest.first, dest.second, ROW, COL))
            {
                Debug.Log("Source or destination is invalid");
                return;
            }

            // Either the source or the destination is blocked
            if (!IsUnBlocked(grid, src.first, src.second) || !IsUnBlocked(grid, dest.first, dest.second))
            {
                Debug.Log("Source or the destination is blocked");
                return;
            }

            // If the destination S_Cell is the same as the source S_Cell
            if (src.first == dest.first && src.second == dest.second)
            {
                Debug.Log("We are already at the destination");
                return;
            }

            // Create a closed list and initialise it to false which
            // means that no S_Cell has been included yet. This closed
            // list is implemented as a boolean 2D array
            bool[,] closedList = new bool[ROW, COL];

            // Declare a 2D array of structure to hold the details
            // of that S_Cell
            S_Cell[,] S_CellDetails = new S_Cell[ROW, COL];

            for (int i = 0; i < ROW; i++)
            {
                for (int j = 0; j < COL; j++)
                {
                    S_CellDetails[i, j].f = double.MaxValue;
                    S_CellDetails[i, j].g = double.MaxValue;
                    S_CellDetails[i, j].h = double.MaxValue;
                    S_CellDetails[i, j].parent_i = -1;
                    S_CellDetails[i, j].parent_j = -1;
                }
            }

            // Initialising the parameters of the starting node
            int x = src.first, y = src.second;
            S_CellDetails[x, y].f = 0.0;
            S_CellDetails[x, y].g = 0.0;
            S_CellDetails[x, y].h = 0.0;
            S_CellDetails[x, y].parent_i = x;
            S_CellDetails[x, y].parent_j = y;

            /*
                Create an open list having information as-
                <f, <i, j>>
                where f = g + h,
                and i, j are the row and column index of that S_Cell
                Note that 0 <= i <= ROW-1 & 0 <= j <= COL-1
                This open list is implemented as a SortedSet of tuple (f, (i, j)).
                We use a custom comparer to compare tuples based on their f values.
            */
            SortedSet<(double, Pair)> openList = new SortedSet<(double, Pair)>(
                Comparer<(double, Pair)>.Create((a, b) => a.Item1.CompareTo(b.Item1)));

            // Put the starting S_Cell on the open list and set its
            // 'f' as 0
            openList.Add((0.0, new Pair(x, y)));

            // We set this boolean value as false as initially
            // the destination is not reached.
            bool foundDest = false;

            while (openList.Count > 0)
            {
                (double f, Pair pair) p = openList.Min;
                openList.Remove(p);

                // Add this vertex to the closed list
                x = p.pair.first;
                y = p.pair.second;
                closedList[x, y] = true;

                // Generating all the 8 successors of this S_Cell
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        if (i == 0 && j == 0)
                            continue;

                        int newX = x + i;
                        int newY = y + j;

                        // If this successor is a valid S_Cell
                        if (IsValid(newX, newY, ROW, COL))
                        {
                            // If the destination S_Cell is the same as the
                            // current successor
                            if (IsDestination(newX, newY, dest))
                            {
                                S_CellDetails[newX, newY].parent_i = x;
                                S_CellDetails[newX, newY].parent_j = y;
                                Debug.Log("The destination S_Cell is found");
                                //TracePath(S_CellDetails, dest);
                                path = ConvertIntoCellStack(S_CellDetails, dest);
                                foundDest = true;
                                return;
                            }

                            // If the successor is already on the closed
                            // list or if it is blocked, then ignore it.
                            if (!closedList[newX, newY] && IsUnBlocked(grid, newX, newY))
                            {
                                double gNew = S_CellDetails[x, y].g + 1.0;
                                double hNew = CalculateHValue(newX, newY, dest);
                                double fNew = gNew + hNew;

                                // If it isn’t on the open list, add it to
                                // the open list. Make the current square
                                // the parent of this square. Record the
                                // f, g, and h costs of the square S_Cell
                                if (S_CellDetails[newX, newY].f == double.MaxValue || S_CellDetails[newX, newY].f > fNew)
                                {
                                    openList.Add((fNew, new Pair(newX, newY)));

                                    // Update the details of this S_Cell
                                    S_CellDetails[newX, newY].f = fNew;
                                    S_CellDetails[newX, newY].g = gNew;
                                    S_CellDetails[newX, newY].h = hNew;
                                    S_CellDetails[newX, newY].parent_i = x;
                                    S_CellDetails[newX, newY].parent_j = y;
                                }
                            }
                        }
                    }
                }
            }

            // When the destination S_Cell is not found and the open
            // list is empty, then we conclude that we failed to
            // reach the destination S_Cell. This may happen when the
            // there is no way to destination S_Cell (due to
            // blockages)
            if (!foundDest)
                Debug.Log("Failed to find the Destination S_Cell");
        }

        // A Utility Function to check whether given S_Cell (row, col)
        // is a valid S_Cell or not.
        public static bool IsValid(int row, int col, int ROW, int COL)
        {
            // Returns true if row number and column number
            // is in range
            return (row >= 0) && (row < ROW) && (col >= 0) && (col < COL);
        }

        // A Utility Function to check whether the given S_Cell is
        // blocked or not
        public static bool IsUnBlocked(int[,] grid, int row, int col)
        {
            // Returns true if the S_Cell is not blocked else false
            return grid[row, col] == 1;
        }

        // A Utility Function to check whether destination S_Cell has
        // been reached or not
        public static bool IsDestination(int row, int col, Pair dest)
        {
            return (row == dest.first && col == dest.second);
        }

        // A Utility Function to calculate the 'h' heuristics.
        public static double CalculateHValue(int row, int col, Pair dest)
        {
            // Return using the distance formula
            return Math.Sqrt(Math.Pow(row - dest.first, 2) + Math.Pow(col - dest.second, 2));
        }

        // A Utility Function to trace the path from the source
        // to destination
        public static void TracePath(S_Cell[,] S_CellDetails, Pair dest)
        {
            Debug.Log("\nThe Path is ");
            int ROW = S_CellDetails.GetLength(0);
            int COL = S_CellDetails.GetLength(1);

            int row = dest.first;
            int col = dest.second;

            Stack<Pair> Path = new Stack<Pair>();

            while (!(S_CellDetails[row, col].parent_i == row && S_CellDetails[row, col].parent_j == col))
            {
                Path.Push(new Pair(row, col));
                int temp_row = S_CellDetails[row, col].parent_i;
                int temp_col = S_CellDetails[row, col].parent_j;
                row = temp_row;
                col = temp_col;
            }

            Path.Push(new Pair(row, col));
            while (Path.Count > 0)
            {
                Pair p = Path.Peek();
                Path.Pop();
                Debug.Log($" -> ({p.first},{p.second}) ");
            }
        }
        
        private static Stack<Cell> ConvertIntoCellStack(S_Cell[,] S_CellDetails, Pair dest)
        {
            Debug.Log("\nThe Path is ");
            int ROW = S_CellDetails.GetLength(0);
            int COL = S_CellDetails.GetLength(1);

            int row = dest.first;
            int col = dest.second;

            Stack<Cell> Path = new Stack<Cell>();

            while (!(S_CellDetails[row, col].parent_i == row && S_CellDetails[row, col].parent_j == col))
            {
                Path.Push(new Cell(row, col));
                int temp_row = S_CellDetails[row, col].parent_i;
                int temp_col = S_CellDetails[row, col].parent_j;
                row = temp_row;
                col = temp_col;
            }

            Path.Push(new Cell(row, col));
            return Path;
        }

        // Driver method
        public static Stack<Cell> FindPath(int r, int c, List<Cell> obstacleCells, Cell start, Cell end)
        {
            int[,] grid = new int[r, c];

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if(obstacleCells.Any(cell => cell.row == i && cell.col == j))
                        grid[i, j] = 0;
                    else 
                        grid[i, j] = 1;
                }
            }
            
            // Source is the left-most bottom-most corner
            Pair src = new Pair(start.row, start.col);

            // Destination is the left-most top-most corner
            Pair dest = new Pair(end.row, end.col);

            AStar(grid, src, dest, out var path);

            return path;
        }
        
        // public static void Main(string[] args)
        // {
        //     /* Description of the Grid-
        //         1--> The S_Cell is not blocked
        //         0--> The S_Cell is blocked */
        //     int[,] grid =
        //     {
        //         {1, 0, 1, 1, 1, 1, 0, 1, 1, 1},
        //         {1, 1, 1, 0, 1, 1, 1, 0, 1, 1},
        //         {1, 1, 1, 0, 1, 1, 0, 1, 0, 1},
        //         {0, 0, 1, 0, 1, 0, 0, 0, 0, 1},
        //         {1, 1, 1, 0, 1, 1, 1, 0, 1, 0},
        //         {1, 0, 1, 1, 1, 1, 0, 1, 0, 0},
        //         {1, 0, 0, 0, 0, 1, 0, 0, 0, 1},
        //         {1, 0, 1, 1, 1, 1, 0, 1, 1, 1},
        //         {1, 1, 1, 0, 0, 0, 1, 0, 0, 1}
        //     };
        //
        //     // Source is the left-most bottom-most corner
        //     Pair src = new Pair(8, 0);
        //
        //     // Destination is the left-most top-most corner
        //     Pair dest = new Pair(0, 0);
        //
        //     AStar(grid, src, dest);
        // }
    }
}