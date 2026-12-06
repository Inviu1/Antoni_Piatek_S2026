using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public InputActionReference restart;

    public void RestartGame(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            SceneManager.LoadScene(0);
        }

    }
    private void OnEnable()
    {
        restart.action.Enable();
        restart.action.performed += RestartGame;
    }
    private void OnDisable()
    {
        restart.action.performed -= RestartGame;
        restart.action.Disable();
    }
}
