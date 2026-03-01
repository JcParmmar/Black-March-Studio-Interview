using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    //Mouse Input Status
    public static bool MouseUp;
    public static bool MousePressed;
    public static bool MouseDown;
    public static Vector3 MousePosition;

    #region New Input Syste

    /// <summary>
    /// Get Mouse Click Info
    /// </summary>
    /// <param name="value"></param>
    public void GetMousePress(InputAction.CallbackContext value)
    {
        if (value.ReadValueAsButton())
        {
            //On Mouse Press
            if (!MousePressed)
            {
                //make mousePress and mouseDown True
                MouseDown = true;
                MousePressed = true;
                StartCoroutine(ResetStatus());
            }
        }
        else
        {
            if (MousePressed)
            {
                //make mousePress - false and mouseUp - True
                MouseUp = true;
                MousePressed = false;
                StartCoroutine(ResetStatus());
            }
        }
    }

    /// <summary>
    /// Get Mouse Possition
    /// </summary>
    /// <param name="value"></param>
    public void GetMousePos(InputAction.CallbackContext value)
    {
        MousePosition = value.ReadValue<Vector2>();
    }

    /// <summary>
    /// Reset mouseDown and mouseUp 
    /// </summary>
    /// <returns></returns>
    private IEnumerator ResetStatus()
    {
        //at the end of frame make mouseDown and mouseUp false
        yield return new WaitForEndOfFrame();
        MouseDown = false;
        MouseUp = false;
    }

    #endregion
}
