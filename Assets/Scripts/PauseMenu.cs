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

     public void OnPause(InputAction.CallbackContext context)
     {
         _paused = context.performed;
     }
 
     public void SwitchPause()
     {
         _paused = !_paused;
         _panel.SetActive(_paused);
         _continue.SetActive(_paused);
         _Exit.SetActive(_paused);
         Time.timeScale = _paused ? 0 : 1;
     }
}
