using UnityEngine;

/// <summary>
/// purpose of this script is just to change cube visual to get more information what happening the scene based on the assignment
/// </summary>
public class BaseCube : MonoBehaviour
{
    //Variables
    //cube location in grid
    public int row;
    public int col;
    
    [Header("Hover Visuals")]
    [SerializeField] private MeshRenderer cubeMeshRenderer;//Cube body mesh ref
    [SerializeField] private Material unselectedMaterial;//normal cube
    [SerializeField] private Material selectedMaterial;// highlighted cube
    private bool _selected;
    
    [Header("Move Visuals")]
    [SerializeField] private Material startMat;//if cube is starting location whene player move
    [SerializeField] private Material endMaterial;//if cube is End location whene player move

    [Header("Obstacles ")]
    [SerializeField] private GameObject obstacle;//red Sphere to show cube is blocked

    //set when cube is spawn
    public void SetRowAndCol(int r, int c)
    {
        row = r;
        col = c;
    }


    //in all the method i am just change the visual of cube to show different states of cube
    #region Assignment 1

    public void SelectCube()
    {
        if(_selected) return;
        _selected = true;
        cubeMeshRenderer.material = selectedMaterial;
    }

    public void DeselectCube()
    {
        if (!_selected) return;
        _selected = false;
        
        cubeMeshRenderer.material = unselectedMaterial;  
    } 

    #endregion

    #region Assignment 2

    public void ActivateObstacle()
    {
        obstacle.SetActive(true);
    }

    public void DeactivateObstacle()
    {
        obstacle.SetActive(false);
    }

    #endregion

    #region Assignment 3

    public void PathCube()
    {
        cubeMeshRenderer.material = selectedMaterial;
    }

    public void RestCube()
    {
        cubeMeshRenderer.material = unselectedMaterial;  
    }

    public void StartingCube()
    {
        cubeMeshRenderer.material = startMat;
    }

    public void EndingCube()
    {
        cubeMeshRenderer.material = endMaterial;
    }

    #endregion
}
