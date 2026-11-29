using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class movoTranslate : MonoBehaviour
{
    public float velocidad = 5f;
    public Vector2 movimiento;

    // Update is called once per frame
    void Update()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal");
        float movimientoVertical = Input.GetAxis("Vertical");
        
        movimiento = new Vector2(movimientoHorizontal, movimientoVertical);
        transform.Translate(movimiento * velocidad * Time.deltaTime);
        
    }
    
}
