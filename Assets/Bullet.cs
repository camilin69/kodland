using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private GameObject impactEffect;
    
    private Vector3 direction;
    private GameObject shooter;
    private float lifeTimer;

    void Start()
    {
        lifeTimer = lifeTime;
    }

    void Update()
    {
        // Movimiento de la bala
        transform.position += direction * speed * Time.deltaTime;
        
        // Destruir después de tiempo de vida
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;
    }

    public void SetShooter(GameObject obj)
    {
        shooter = obj;
    }

    void OnTriggerEnter(Collider other)
    {
        // Evitar que la bala colisione con el shooter
        if (other.gameObject == shooter)
            return;

        // Colisión con enemigo
        if (other.CompareTag("Enemy"))
        {
            // Crear efecto de impacto (opcional)
            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, Quaternion.identity);
            }

            // Destruir enemigo
            Destroy(other.gameObject);

            // Notificar al jugador
            if (shooter != null)
            {
                PlayerController player = shooter.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.EnemyDestroyed();
                }
            }

            // Destruir bala
            Destroy(gameObject);
        }
        else if (!other.CompareTag("Player") && 
                 !other.CompareTag("Finish") &&
                 !other.isTrigger)
        {
            // Crear efecto de impacto
            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, Quaternion.identity);
            }

            // Destruir bala
            Destroy(gameObject);
        }
    }
}