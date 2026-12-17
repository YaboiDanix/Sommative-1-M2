using System;
using UnityEngine;
using UnityEngine.InputSystem;
using GameObject = UnityEngine.GameObject;
using Mathf = UnityEngine.Mathf;
using MonoBehaviour = UnityEngine.MonoBehaviour;
using Random = UnityEngine.Random;
using Rigidbody = UnityEngine.Rigidbody;
using Time = UnityEngine.Time;
using Vector3 = UnityEngine.Vector3;

public class PhysicsMovement : MonoBehaviour
{

    public bool _Accelerate = false;
    public bool _brake = false;
    
    public float _turndirection;
    private Rigidbody body;
    [SerializeField] private float _speedforce = 20;
    [SerializeField] private float _brakeforce = -15;
    [SerializeField] private float _rotationspeed = 5;
    [SerializeField] private float _maxspeed = 75f;



    void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    void FixedUpdate()
    {
        
        body.maxLinearVelocity = Random.Range(_maxspeed * 0.8f, _maxspeed * 1.2f);            
        if (_Accelerate) 
        { 
            body.AddForce(transform.forward * _speedforce, ForceMode.Acceleration); 
        }
        Vector3 velocity = transform.InverseTransformDirection(body.linearVelocity);
        if (velocity.magnitude > 0f)
        { 
            body.AddForce(transform.forward * _brakeforce, ForceMode.Acceleration);
        }

        if (body.linearVelocity.magnitude > 0f)
        { 
            body.AddTorque(Vector3.up * _turndirection, ForceMode.VelocityChange);
        }
           
        
    }

    public void OnAccelerate(InputAction.CallbackContext context)
    {
    _Accelerate = context.ReadValueAsButton();
    }

    public void OnTurn(InputAction.CallbackContext context)
    {
        _turndirection = context.ReadValue<float>();
    }
}