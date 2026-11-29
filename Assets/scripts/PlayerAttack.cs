using System;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform controlGolpe;

    [SerializeField] private float radioGolpe;

    [SerializeField] private float damageGolpe;

    [SerializeField] private float tiemEntreAtaque;

    [SerializeField] private float tiemSigAtaque;

    private Animator anim;

    private Movimiento mov;

    private bool atacando;
    
    [Header("Combo")]
    
    [SerializeField] private int Combo = 1;

    private bool atacandoCombo;
    
    //public AudioSource AttackAudio;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        mov = GetComponent<Movimiento>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire2") && atacando == false)
        {
            //anim.SetTrigger("atacar");
            tiemSigAtaque = tiemEntreAtaque;
        }
        
        if(tiemSigAtaque > 0)
        {
            tiemSigAtaque -= Time.deltaTime;
            atacando = true;
        }
        else
        {
            atacando = false;
        }
        
        Combos();
        
    }
    
    public void Atacar()
    {
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(controlGolpe.position, radioGolpe);
        foreach (Collider2D enemigo in enemigos)
        {
            if (enemigo.CompareTag("Enemigo"))
            {
                enemigo.transform.GetComponent<enemigo>().getDamage(damageGolpe);
            }
        }
    }
    public void Combos()
    {
        if(Input.GetButtonDown("Fire2") && !atacandoCombo)
        {
            atacandoCombo = true;
            anim.SetTrigger("Attack"+Combo);
        }
    }
    
    public void StartCombo()
    {
        atacandoCombo = false;
        if (Combo <= 3)
        {
            Combo++;
        }

       // AttackAudio.Play();
    }
    
    public void FinishCombo()
    {
        Debug.Log("Se reinicia el combo");
        atacandoCombo = false;
        Combo = 1;
    }
    public void StopMove()
    {
        mov.attack = true;
        mov.horizontal = 0;
        mov.anim.SetFloat("Caminar", 0);
    }
    
    public void RestartMove()
    {
        mov.attack = false;
    }  
        

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(controlGolpe.position, radioGolpe);
    }
}

