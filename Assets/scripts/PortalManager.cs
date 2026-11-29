using System;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    public Transform destination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
      if(collision.CompareTag("Player"))  
      {
          if(Vector2.Distance(collision.transform.position, transform.position) > 0.3f)
          {
              collision.transform.position = destination.position;
          }
      }
    }

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
