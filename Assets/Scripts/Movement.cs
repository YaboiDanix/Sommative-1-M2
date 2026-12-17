using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{
   
    private float _speed = 5f;
    private float _turndirection = 0f;
    [SerializeField] private Rigidbody[] bodies;
    [SerializeField] private float _speedGained = 1;
    [SerializeField] private float _rotationspeed = 50;
    [SerializeField] private Key _forwardkey = Key.W;
    [SerializeField] private Key _leftkey = Key.A;
    [SerializeField] private Key _rightkey = Key.D;
    [SerializeField] private float _maxspeed = 75f;
   // [SerializeField]private float _minspeed = 15f;
   [SerializeField] GameObject _panel;
   void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!_panel.activeSelf)
        {
        bool forwardkey = Keyboard.current[_forwardkey].isPressed;
        //Keyboard.current.wkey.ispressed

        bool rightkeymovement = Keyboard.current[_rightkey].isPressed;

        bool leftkeymovement = Keyboard.current[_leftkey].isPressed;
        if (forwardkey)
        {
            //voiture avance
            _speed += _speedGained;

        }
        else
        {
            _speed -= _speedGained;
        }

        _speed = Mathf.Clamp(_speed, 0, _maxspeed);
        transform.Translate(Vector3.forward * (_speed * Time.deltaTime));
        //la voiture tourne pas
        if (leftkeymovement)
        {
            _turndirection = -1f;
        }
        else if (rightkeymovement)
        {
            _turndirection = 1f;
        }
        else
        {
            _turndirection = 0f;
        }

        if (_speed > 0)
        {
            transform.Rotate(Vector3.up * (_turndirection * _rotationspeed * Time.deltaTime));
        }

          
        }
    }
}
