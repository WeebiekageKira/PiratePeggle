using System;
using UnityEngine;

public class Boat : MonoBehaviour
{

    public static event Action<int> shipWreck;
    private float speed = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

  
    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, Time.deltaTime * speed, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("They hit the boat");
        if (collision.gameObject.CompareTag("Ball"))
        {
            Destroy(gameObject, 1f);
            shipWreck?.Invoke(1);
            
        }
        if (collision.gameObject.CompareTag("Blue"))
        {
            speed = 1f;
            Debug.Log("They hit the boat");
        }
        else 
        {
            speed = 0.1f;
        }
        
    }
}
