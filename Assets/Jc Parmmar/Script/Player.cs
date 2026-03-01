using DG.Tweening;
using UnityEngine;

public class Player : MonoBehaviour
{
    //Variable
    public bool isMoving = false;//Moving Status
    public BaseCube currantCube;//Currant Player Location based on cube

    //Custom set player location and cube
    public void SetPlayerLocation(BaseCube cube)
    {
        currantCube = cube;
        transform.position = cube.transform.position;
    }

    /// <summary>
    /// Jump function using DoTween
    /// </summary>
    /// <param name="location">Location to Jump</param>
    /// <param name="jumpTime">Duration of Jump</param>
    public void JumpPlayer(Vector3 location, float jumpTime)
    {
        transform.DOJump(location, 1, 1, jumpTime);
    }
}