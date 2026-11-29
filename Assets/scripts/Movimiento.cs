using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    [Header("Movimiento")]
    public float velocidad = 5f;
    public float horizontal;
    public bool mirandoDerecha = true;
    public bool attack = false;

    [Header("Salto")]
    public float speedSalto = 20f;
    public Transform checkPiso;
    public LayerMask layerPiso;
    public int maxJumps = 1;
    public int jumpcount = 0;

    [Header("Salto")] 
    [SerializeField] private Transform checkPared;
  private bool enPared;
    private bool deslizando;
    [SerializeField] private float veloDeslizar;
    [SerializeField] private LayerMask layerPared;
    [SerializeField] private float fuerzasaltoparedx;
    [SerializeField] private float fuerzasaltoparedy;
    [SerializeField] private float tiemposaltopared;
  private bool saltandopared;
  [Header("Dash")]
  [SerializeField] private float dashPower = 10f;
  [SerializeField] private float dashTime = 0.2f;
  [SerializeField] private float dashCooldown = 1f;
  private bool canDash = true;
  private bool isDashing;
  
    public Animator anim;
    private bool isJumping = false;
    private Vector3 posInicial;
    //Update is called once per frame

    public AudioSource audioSrc;
    private void Start()
    {
        posInicial = gameObject.transform.position;
    }

    void Update()
    { 
        if (attack == false) 
        {  
            horizontal = Input.GetAxisRaw("Horizontal");
         
         if (isGrounded())
         {
            jumpcount = 0;
            if (isJumping)
            {
                isJumping = false;
            }
         }
        
        if (Input.GetButtonDown("Jump") && jumpcount<maxJumps)
         {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, speedSalto);
            jumpcount++;
            isJumping = true;
         }
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y>0)
         {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
         }
        
         voltear();
        
         horizontal = Input.GetAxisRaw("Horizontal");
        
        if (horizontal>0 || horizontal<0)
         {
            anim.SetFloat("Caminar", Mathf.Abs(horizontal));
         }
         else
         {
            anim.SetFloat("Caminar", 0);
         }
         anim.SetFloat("Caminar", Mathf.Abs(horizontal));
        
         if (isGrounded())
         {
            anim.SetBool("Saltar", false);
         }
         else
         {
            anim.SetBool("Saltar", true);
         }
        
          enPared = isWalled();
          if (Input.GetButtonDown("Jump") && !isGrounded() && !deslizando)
          {
              rb.linearVelocity = new Vector2(rb.linearVelocity.x, speedSalto);
          }
          if (!isGrounded() && enPared && horizontal != 0)
            {
              deslizando = true;
             anim.SetBool("Walljump", true);
            }
          else
            {
              deslizando = false;
              anim.SetBool("Walljump", false);
            }
         
        } 
        if(Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }

    }
    
    

    private void FixedUpdate()
    {
       if(isDashing) return;
       
     if (!saltandopared)
     {
         rb.linearVelocity = new Vector2(horizontal*velocidad, rb.linearVelocity.y);
     }
       
     if (deslizando)
     {
       rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -veloDeslizar, float.MaxValue));}
        
      rb.linearVelocity = new Vector2(horizontal*velocidad, rb.linearVelocity.y); } 
                  
    public bool isWalled()
    {
        return Physics2D.OverlapCircle(checkPared.position, 0.2f, layerPared);
    }
    
  private void SaltoPared()
  {
      enPared = false;
      rb.linearVelocity = new Vector2(fuerzasaltoparedx * -horizontal, fuerzasaltoparedy);
      StartCoroutine(CambioSaltoPared());
  }
    
  private IEnumerator CambioSaltoPared()
  {
      saltandopared = true;
      yield return new WaitForSeconds(tiemposaltopared);
      saltandopared = false;
  }
    
   private IEnumerator Dash()
   {
       Debug.Log("Dashing");
       canDash = false;
       isDashing = true;
       float originalGravity = rb.gravityScale;
       rb.gravityScale = 0f;
       rb.linearVelocity = new Vector2(horizontal * dashPower, 0f);
       yield return new WaitForSeconds(dashTime);
       rb.gravityScale = originalGravity;
       isDashing = false;
       yield return new WaitForSeconds(dashCooldown);
       canDash = true;
   }
    
    public bool isGrounded()
    {
        return Physics2D.OverlapCircle(checkPiso.position, 0.2f, layerPiso);
    }
    private void voltear()
    {
        if (mirandoDerecha && horizontal < 0f || !mirandoDerecha && horizontal>0f)
        {
            mirandoDerecha=!mirandoDerecha;
            transform.Rotate(0f, 180f, 0f);
        }
        
    }
    

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaMovil")
        {
            transform.parent = collision.transform;
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PlataformaMovil")
        {
            transform.parent = null;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("final"))
        {
        transform.position = posInicial;
        //GameManager.SetVidas();
        }
    }
    
}