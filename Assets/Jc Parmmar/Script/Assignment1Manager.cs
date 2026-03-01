using TMPro;
using UnityEngine;

public class Assignment1Manager : MonoBehaviour
{
    //Variables
    [SerializeField] private TMP_Text cubeDetailTxt;
    public BaseCube hoveredCube;
    private Camera _mainCam;

    private void Start()
    {
        _mainCam = Camera.main;
    }

    private void Update()
    {
        Ray ray = _mainCam.ScreenPointToRay(InputManager.MousePosition);

        //Check if mouse is hovering something
        if (Physics.Raycast(ray, out var hit))
        {
            if (hit.transform.TryGetComponent(out BaseCube hovered))
            {
                //On find the hover cube
                if (hovered == hoveredCube) return;//if mouse is already on cube the do nothing
                
                //if mouse move and is on new cube then
                //make sure the old cube is not seleced anymore
                //make new seleced cube highlight
                //set text (Assignment 1 task)
                hoveredCube?.DeselectCube();
                hoveredCube = hovered;
                hoveredCube.SelectCube();
                cubeDetailTxt.text = $"Mouse pointer at ({hoveredCube.row}, {hoveredCube.col})";
            }
        }
        else
        {
            //if mouse is out of grid the unhighlight old selected cube
            if(hoveredCube) hoveredCube.DeselectCube();
            cubeDetailTxt.text = $"Mouse pointer is not over any element.";
            hoveredCube = null;
        }
    }

    private void OnDisable()
    {
        //if script is disable but hover cube is pressent the make it unhighlight
        if(hoveredCube) hoveredCube.DeselectCube();
    }
}