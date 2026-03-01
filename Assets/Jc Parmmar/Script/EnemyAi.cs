using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class EnemyAi : MonoBehaviour, Ai
{
    //Variable
    //Spawn Cube Location
    [SerializeField] private int spawnRow;
    [SerializeField] private int spawnCol;

    private GameManager _gameManager;
    [HideInInspector] public BaseCube currantCube;

    private IEnumerator Start()
    {
        _gameManager = GameManager.Instance;
        yield return new WaitUntil(() => _gameManager.getAllCubes.Any(cube => cube.row == spawnRow && cube.col == spawnCol));//Wait for spawn cube where enemy will start
        var startingCube = _gameManager.getAllCubes.First(cube => cube.row == spawnRow && cube.col == spawnCol);//get starting location cube
        transform.position = startingCube.transform.position;//set position
        currantCube = startingCube;//set starting cube
        
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Jump using DoTween
    /// </summary>
    /// <param name="location"></param>
    /// <param name="jumpTime"></param>
    private void Jump(Vector3 location, float jumpTime)
    {
        transform.DOJump(location, 1, 1, jumpTime);
    }

    /// <summary>
    /// Same logic for player check GameManaeger script 
    /// </summary>
    /// <param name="endCube"></param>
    public void MoveTo(BaseCube endCube)
    {
        var startRow = currantCube.row;
        var startCol = currantCube.col;
        var endRow =  endCube.row;
        var endCol =  endCube.col;
        
        var path = _gameManager.gridDetails.CheckAStarAlgo(new Cell(startRow, startCol), new Cell(endRow, endCol), true);

        List<BaseCube> pathCubes = new List<BaseCube>();

        while(path.Count > 1)
        {
            Cell p = path.Pop();
            BaseCube cube = _gameManager.getAllCubes.First(c => c.row == p.row && c.col == p.col);
            pathCubes.Add(cube);
        }

        StartCoroutine(MoveEnemy(pathCubes, 0.5f));
    }

    /// <summary>
    /// Same logic for player check GameManaeger script 
    /// </summary>
    /// <param name="path"></param>
    /// <param name="jumpTime"></param>
    /// <returns></returns>
    private IEnumerator MoveEnemy(List<BaseCube> path, float jumpTime)
    {
        for (int i = 0; i < path.Count; i++)
        {
            BaseCube targetCube = path[i];

            if (i == 0)
            {
                transform.position = targetCube.transform.position;
            }
            else
            {
                Jump(targetCube.transform.position, jumpTime);
                yield return new WaitForSeconds(jumpTime);
            }

            currantCube = targetCube;
        }
    }
}