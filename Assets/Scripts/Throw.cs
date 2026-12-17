using UnityEngine;
using UnityEngine.InputSystem;

public class Throw : MonoBehaviour
{
    [SerializeField] private GameObject _object;   
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private float _launchforce;

    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Launch()
    {
        GameObject Launched = Instantiate(_object, _launchPoint.position, _launchPoint.rotation);
        if (Launched.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(_launchPoint.transform.forward * _launchforce, ForceMode.Impulse);
        }
    }

    public void OnLaunched(InputAction.CallbackContext context)
    {
        if(context.canceled)
        {
            Launch();
        }
    }
}
