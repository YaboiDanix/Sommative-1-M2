using System;
using Unity.VisualScripting;
using UnityEngine;
public class collect : MonoBehaviour
{
    [SerializeField] GameObject box;
    public bool collected = false;
    [SerializeField] Rigidbody _rb;
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            collected = true;
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
