using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class movoAddForce : MonoBehaviour
{
    public float fuerza = 2f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal");
        if(movimientoHorizontal != 0)
        {
         rb.AddForce(new Vector2(movimientoHorizontal * fuerza, 0));
        }
    }
}

