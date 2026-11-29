using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoRaycast : MonoBehaviour
{
    public Transform firePoint;
    public float dmg = 25f;
    public LineRenderer line;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            StartCoroutine(Disparar());
        }
    }
    
    IEnumerator Disparar()
    {  
     RaycastHit2D hitInfo = Physics2D.Raycast(firePoint.position, firePoint.right);
     if (hitInfo)
     {
         Debug.Log(hitInfo.transform.name);
         line.SetPosition(0, firePoint.position);
         line.SetPosition(1, hitInfo.point);
         if (hitInfo.collider.CompareTag("Enemigo"))
         {
             hitInfo.collider.GetComponent<enemigo>().getDamage(dmg);
         }
     }
     else
     {
         line.SetPosition(0, firePoint.position);
         line.SetPosition(1, firePoint.position + firePoint.right * 100);
     }
        line.enabled = true;
        yield return new WaitForSeconds(0.02f);
        line.enabled = false;
        

    }
}
