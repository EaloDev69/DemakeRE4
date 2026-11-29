using UnityEngine;


public class Bala : MonoBehaviour
{
    public float velocidad = 40f;

    public float dmg = 25f;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.right * velocidad;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemigo"))
        {
            collision.GetComponent<enemigo>().getDamage(dmg);
            Destroy(gameObject);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
