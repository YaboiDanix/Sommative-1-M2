using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private GameObject _Exit;
    [SerializeField] private GameObject _continue;


    public bool _paused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _panel.SetActive(false);
        _continue.SetActive(false);
        _Exit.SetActive(false);
    }

    public void ExitPlay()
    {
        SceneManager.LoadScene("Scenes/MainMenu");

    }

    public bool PauseState()
    {
        if (_paused)
        {
            Debug.Log("true");
        }

        if (!_paused)
        {
            Debug.Log("false");
        }

        return _paused;
    }

    public void SwitchPause(PlayerInput playerInput)
    {
        _paused = !_paused;
        _panel.SetActive(_paused);
        _continue.SetActive(_paused);
        _Exit.SetActive(_paused);
        Time.timeScale = _paused ? 0 : 1;
        Debug.Log("Switchpause");
        PlayerInput[] players = FindObjectsByType<PlayerInput>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (PlayerInput player in players)
        {
            if (_paused)
            {
                player.SwitchCurrentActionMap("Ui");
                Debug.Log("Ui action map");
                if (player != playerInput)
                {
                    player.actions.Disable();
                }

            }else
            {
                player.SwitchCurrentActionMap("Game");
                Debug.Log("Game action map");
                player.actions.Enable();
            }
        }
    }

    public void Resume()
    {
        _paused = false;
        Time.timeScale = 1;
        _panel.SetActive(false);
        _continue.SetActive(false);
        _Exit.SetActive(false);
        PlayerInput[] players = FindObjectsByType<PlayerInput>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (PlayerInput player in players)
        {
            player.SwitchCurrentActionMap("Game");
            Debug.Log("Game action map");
            player.actions.Enable();
        }
    }
}
