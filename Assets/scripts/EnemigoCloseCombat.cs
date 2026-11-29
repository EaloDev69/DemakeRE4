using UnityEngine;

public class EnemigoCloseCombat : MonoBehaviour
{
    [Header("Salud")]
    public float salud = 50f;

    [Header("Ataque")]
    public Transform attackPoint;       // Punto desde donde se detecta el golpe
    public float attackRange = 0.5f;    // Radio del hitbox del golpe
    public LayerMask playerLayer;       // Layer del jugador para detectar el hit
    public float damage = 10f;          // Daño por golpe
    public int distanciaPlayer;         // Distancia para activar el combate
    public float fireRate;              // Tiempo entre ataques (reutilizamos el nombre para consistencia)

    [Header("Animacion")]
    public Animator anim;

    [Header("Rotacion")]
    public bool mirandoEnemigo;

    [SerializeField] private float tiempoDisparo;
    private bool atacando = false;
    private GameObject target;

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

        if (distancia < distanciaPlayer)
        {
            tiempoDisparo += Time.deltaTime;
            if (tiempoDisparo >= fireRate && !atacando)
            {
                tiempoDisparo = 0;
                TriggerAtacar();
            }
            MirarJugador();
        }
        else
        {
            // Si el jugador sale del rango, cancela la animación
            anim.SetBool("Atacar", false);
            atacando = false;
        }
    }

    void TriggerAtacar()
    {
        atacando = true;
        anim.SetBool("Atacar", true);  // Activa la animación
    }

    // ⚠️ Este método lo llama el Animation Event en el frame exacto del golpe
    public void SpawnGolpe()
    {
        // Detecta todos los colliders del jugador dentro del rango
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);
        foreach (Collider2D hit in hits)
        {
            // Busca el script de salud del jugador y aplica daño
            // Ajusta "getDamage" al nombre real del método en tu script de jugador
            hit.GetComponent<PlayerManager>()?.getDamage(damage);
        }
    }

    // ⚠️ Este método lo llama el Animation Event al FINAL de la animación
    public void FinAtacar()
    {
        anim.SetBool("Atacar", false);
        atacando = false;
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

    // Dibuja el hitbox en el editor para facilitar el ajuste
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
