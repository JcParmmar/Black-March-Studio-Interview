using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Setup Instance
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }

    //Variables
    [SerializeField] private BaseCube baseCubePrefab; //cube ref for spawning
    [SerializeField] public Player player;
    [SerializeField] public EnemyAi enemy;
    [SerializeField] public GridDetails gridDetails;//Grid scriptable object
    [SerializeField] private Vector3 spawnPosition;//location to start createing cube
    [SerializeField] private float spaceBetweenCubs = 2f;//space between 2 cubes

    private readonly List<BaseCube> _allCubes = new();//ref of all cubes in grid
    public List<BaseCube> getAllCubes => _allCubes;//get all the cubes but for sefty so it cant change from outside
    [HideInInspector] public List<BaseCube> obstacleCubes = new();//ref of all blocked cube in grid

    private void Start()
    {
        SetCubePrefab();//spawn cubes and set the grid
        player.gameObject.SetActive(false);
    }

    /// <summary>
    /// Spawn Cube in grid
    /// </summary>
    private void SetCubePrefab()
    {
        for (int i = 0; i < gridDetails.rows; i++)
        {
            for (int j = 0; j < gridDetails.columns; j++)
            {
                var spawnLocation = spawnPosition + Vector3.forward * i * spaceBetweenCubs + Vector3.left * spaceBetweenCubs * j;
                var cube = Instantiate(baseCubePrefab, spawnLocation, Quaternion.identity);
                cube.transform.SetParent(transform);
                cube.SetRowAndCol(i, j);
                _allCubes.Add(cube);
                
                if(gridDetails.CheckCellHasObstacle(i, j)) obstacleCubes.Add(cube);
            }
        }
    }

    /// <summary>
    /// On starting of assignment 3 set player location and starting cube
    /// </summary>
    public void SetPlayer()
    {
        player.SetPlayerLocation(_allCubes.First(cube => cube.row == 0 && cube.col == 0));
    }

    /// <summary>
    /// Called when user select cube in assignment 3 or 4
    /// </summary>
    /// <param name="endRow">End location cube row</param>
    /// <param name="endCol">End location cube colum</param>
    public void MovePlayerTo(int endRow, int endCol)
    {
        //Set starting location basend on player position
        var startRow = player.currantCube.row;
        var startCol = player.currantCube.col;
        
        var path = gridDetails.CheckAStarAlgo(new Cell(startRow, startCol), new Cell(endRow, endCol));//run A* algoritham for serach
        
        //for some reasone user select the same cube which player is or any issue occure in serach then do nothing
        if (path == null || path.Count == 0) return;

        //make list to move on cube
        List<BaseCube> pathCubes = new List<BaseCube>();

        Cell p = path.Pop();//get cell detail from path stack
        BaseCube cube = _allCubes.First(c => c.row == p.row && c.col == p.col);//find that cell detail cube in grid
        cube.StartingCube();//if it is starting position then make it green
        pathCubes.Add(cube);

        while (path.Count > 1)
        {
            p = path.Pop();
            cube = _allCubes.First(c => c.row == p.row && c.col == p.col);
            cube.PathCube();

            pathCubes.Add(cube);
        }

        p = path.Pop();
        cube = _allCubes.First(c => c.row == p.row && c.col == p.col);
        cube.EndingCube();
        pathCubes.Add(cube);

        StartCoroutine(MovePlayer(pathCubes, 0.5f));
    }

    /// <summary>
    /// Player movement animation
    /// </summary>
    /// <param name="path"></param>
    /// <param name="jumpTime"></param>
    /// <returns></returns>
    private IEnumerator MovePlayer(List<BaseCube> path, float jumpTime)
    {
       
        //go through the list
        for (int i = 0; i < path.Count; i++)
        {
            BaseCube targetCube = path[i];

            if (i == 0)
            {
                //if player is not at starting location then move him there
                player.transform.position = targetCube.transform.position;
            }
            else
            {
                //move player Cube by Cube
                player.JumpPlayer(targetCube.transform.position, jumpTime);
                yield return new WaitForSeconds(jumpTime);//player jumping form one to another so wait to complete that jump
            }

            //set player currant cube location
            player.currantCube = targetCube;
        }

        //set player is not moving
        player.isMoving = false;

        //if enemy is active then move him too
        if (enemy.gameObject.activeInHierarchy)
            enemy.MoveTo(player.currantCube);

        //make all the path cube unhighlithed
        foreach (var baseCube in _allCubes)
        {
            baseCube.RestCube();
        }
    }

    /// <summary>
    /// active obstacle object on cube
    /// </summary>
    public void ActivateAllObstacles()
    {
        foreach (var cube in obstacleCubes)
        {
            cube.ActivateObstacle();
        }
    }

    /// <summary>
    /// deactive obstacle object on cube
    /// </summary>
    public void DeactivateAllObstacles()
    {
        foreach (var cube in obstacleCubes)
        {
            cube.DeactivateObstacle();
        }
    }


    /// <summary>
    /// quit button code for closing the game
    /// </summary>
    public void QuitButton()
    {
        Application.Quit();
    }
}
