using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarPause : MonoBehaviour
{
    [SerializeField] private PauseMenu pauseMenu;
    public PlayerInput playerInput;
    private bool _paused = false;
    private void Start()
    {
        playerInput.SwitchCurrentActionMap("Game");
        pauseMenu = FindFirstObjectByType<PauseMenu>();
        
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (pauseMenu && context.canceled)
        {
            pauseMenu.SwitchPause();
            _paused = !_paused;
            if (_paused)
            {
                playerInput.SwitchCurrentActionMap("Ui");
                Debug.Log("UI action map");
            }
           if (!_paused)
           {
               playerInput.SwitchCurrentActionMap("Game");
                Debug.Log("Game action map");
            }
        }
    }
}
