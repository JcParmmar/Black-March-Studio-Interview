using UnityEngine;

public class Assignment3Manager : MonoBehaviour
{
    //Variables
    private Camera _mainCam;
    private Player _player;
    public BaseCube hoveredCube;
    [SerializeField] private bool resetPlayerPos;

    private void Start()
    {
        _mainCam = Camera.main;
        if(resetPlayerPos) GameManager.Instance.SetPlayer();// set player location and cube on start of assignment 3
        
        _player = GameManager.Instance.player;
    }
    
    private void Update()
    {
        if(_player.isMoving) return;//Check if player is moving if it is the do nothing

        Ray ray = _mainCam.ScreenPointToRay(InputManager.MousePosition);

        if (Physics.Raycast(ray, out var hit))
        {

            if (hit.transform.TryGetComponent(out BaseCube selectedCube))
            {
                if (InputManager.MouseDown)
                {
                    //On click on cube send player to that cube location
                    _player.isMoving = true;

                    if (hoveredCube) hoveredCube.DeselectCube();
                    hoveredCube = null;

                    GameManager.Instance.MovePlayerTo(selectedCube.row, selectedCube.col);
                    return;
                }

                if (selectedCube == hoveredCube) return;

                hoveredCube?.DeselectCube();
                hoveredCube = selectedCube;
                hoveredCube.SelectCube();
            }
            else
            {
                if (hoveredCube) hoveredCube.DeselectCube();
                hoveredCube = null;
            }
        }
    }

    private void OnDisable()
    {
        if (hoveredCube) hoveredCube.DeselectCube();
    }
}