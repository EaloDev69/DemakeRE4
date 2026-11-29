using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class enemigo : MonoBehaviour
{
    [Header("Salud")]
    public float salud = 50f;
    
    [Header("Disparo")]
    public Transform firepoint;
    public GameObject bala;
    public int distanciaPlayer;
    public float fireRate;
    private GameObject target;
    
    [Header("Animacion")]
    public Animator anim;
    
    [Header("Rotacion")]
    public bool mirandoEnemigo;

    [SerializeField] private float tiempoDisparo;
    private bool disparando = false;
    
    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (target == null)
        {
            Debug.LogError("TARGET ES NULL - el enemigo no encontró al Player");
            return;
        }

        float distancia = Vector2.Distance(target.transform.position, transform.position);
       // Debug.Log($"Distancia: {distancia} | distanciaPlayer: {distanciaPlayer} | disparando: {disparando}");

        if (distancia < distanciaPlayer)
        {
            tiempoDisparo += Time.deltaTime;
            if (tiempoDisparo >= fireRate && !disparando)
            {
                tiempoDisparo = 0;
                TriggerDisparar();
            }
            MirarJugador();
        }
        else
        {
            // Si el jugador sale del rango, cancela la animación
            anim.SetBool("Disparar", false);
            disparando = false;
        }
    }
    
    void TriggerDisparar()
    {
        disparando = true;
        anim.SetBool("Disparar", true);  // Activa la animación
    }

    // ⚠️ Este método lo llama el Animation Event en el frame exacto del disparo
    public void SpawnBala()
    {
        GameObject balin = Instantiate(bala, firepoint.position, firepoint.rotation);
        Destroy(balin, 0.7f);
    }

    // ⚠️ Este método lo llama el Animation Event al FINAL de la animación
    public void FinDisparar()
    {
        anim.SetBool("Disparar", false);
        disparando = false;
    }
    
    void MirarJugador()
    {
        if (mirandoEnemigo && target.transform.position.x > transform.position.x
            || !mirandoEnemigo && target.transform.position.x < transform.position.x)
        {
            mirandoEnemigo = !mirandoEnemigo;
            transform.Rotate(0f, 180f, 0f);
        }
    }

    public void getDamage(float dmg)
    {
        salud -= dmg;
        if (salud <= 0)
        {
            Destroy(gameObject);
        }
    }
}
