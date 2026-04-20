using System;
using UnityEngine;

// Define the Game winning condi
public class Goal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
            Debug.Log("YOU WON");
    }

    private void Update()
    {
        
    }
}
