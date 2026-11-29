using UnityEngine;

public class enemigoArma : MonoBehaviour
{
    public Transform arma;

    public Transform firePoint;
    public GameObject bala;

    public float fireRate = 1f;
    public float distanciaPlayer = 10f;
    
    public float anguloMin = -45f;
    public float anguloMax = 45f;

    private GameObject target;

    private float tiempoDisparo;

    public bool mirandoEnemigo;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float distancia = Vector2.Distance(target.transform.position, transform.position);
        if (distancia < distanciaPlayer)
        {
            tiempoDisparo += Time.deltaTime;
            if (tiempoDisparo >= fireRate)
            {
                tiempoDisparo = 0;
                Disparar();
            }

            MirarJugador();
            RotarArma();
        }
            
            
    }
    
    private void Disparar()
    {
        GameObject balin = Instantiate(bala, firePoint.position,firePoint.rotation);
        Destroy(balin, 0.7f);
    }
    void MirarJugador()
    {
        if(mirandoEnemigo && target.transform.position.x > transform.position.x
           || !mirandoEnemigo&&target.transform.position.x < transform.position.x)
        {
            mirandoEnemigo = !mirandoEnemigo;
            transform.Rotate(0f, 180f, 0f);
        }
    }
    
    void RotarArma()
    {
        //depende de la vista se cambia los angulos en esta parte del codigo//
        Vector3 direccion = target.transform.position - arma.position;
        Vector3 direccionLocal = transform.InverseTransformDirection(direccion);
        float angulo = Mathf.Atan2(direccionLocal.y, direccionLocal.x) * Mathf.Rad2Deg;
        float anguloLimitado = Mathf.Clamp(angulo, anguloMin, anguloMax);
        arma.localRotation = Quaternion.Euler(0f, 0f, anguloLimitado);
    }
}
