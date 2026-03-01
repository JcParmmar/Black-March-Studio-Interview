using System;
using System.Collections.Generic;
using System.Linq;
using Jc_Parmmar.Script;
using UnityEngine;

[CreateAssetMenu(fileName = "Obstacles", menuName = "Obstacles Setup", order = 0)]
public class GridDetails : ScriptableObject
{
    //Grid Information
    public int rows;
    public int columns;
    public List<Cell> obstacleCells = new ();

    /// <summary>
    /// Check if the cell is blocked
    /// </summary>
    /// <param name="row"></param>
    /// <param name="col"></param>
    /// <returns></returns>
    public bool CheckCellHasObstacle(int row, int col)
    {
        return obstacleCells.Any(cell => cell.row == row && cell.col == col);
    }
    
    /// <summary>
    /// Run A* algoritham to serach best path
    /// </summary>
    /// <param name="start">starting location</param>
    /// <param name="end">end location</param>
    /// <param name="getByEnemy">if it is false then make currant enemy location as block cell</param>
    /// <returns></returns>
    public Stack<Cell> CheckAStarAlgo(Cell start, Cell end, bool getByEnemy = false)
    {
        //create block cell list which has enemy location
        var blockCell = new List<Cell> (obstacleCells);
        var enemyLocation = GameManager.Instance.enemy.currantCube;
        if(!getByEnemy) blockCell.Add (new Cell(enemyLocation.row, enemyLocation.col));

        return AStarSearch.FindPath( rows, columns, blockCell, start, end);//use simple c# script for Serach alogritham
    }
}

//Cell info class
[Serializable]
public class Cell
{
    public int row, col;
    
    public Cell(int r, int c) {
        row = r;
        col = c;
    }
}