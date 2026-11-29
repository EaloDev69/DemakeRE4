using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public float salud = 50f;
    
    
    public void getDamage(float dmg)
    {
        salud -= dmg;
        if(salud <= 0)
        {
            GameManager.Instance.SetVidas();
             if(GameManager.Instance.vidas < 0)
             {
                 Destroy(gameObject);
             }
        }
    }
    
  
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
