using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoPrefab : MonoBehaviour
{
    public Transform firePoint;
    public GameObject BalaPrefab;
    
    [Header("Animacion")]
    public Animator anim;
    
    private bool disparando = false;

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && !disparando)
        {
            disparando = true;
            anim.SetBool("disparo", true);
        }
    }
   
    // Animation Event - frame del disparo
    public void SpawnBala()
    {
        Instantiate(BalaPrefab, firePoint.position, firePoint.rotation);
    }

    // Animation Event - último frame
    public void FinDisparar()
    {
        anim.SetBool("disparo", false);
        disparando = false;
    }
}
