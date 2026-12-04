using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletCtrl : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private float speed = 2500f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private bool esBalaDeEnemigo = false;

    private Rigidbody _rb;
    private bool _hasHit = false;

    public void ConfigurarProyectil(bool desdeEnemigo, int nuevoDanio, float nuevaVelocidad = -1f)
    {
        esBalaDeEnemigo = desdeEnemigo;
        damage = nuevoDanio;
        if (nuevaVelocidad > 0f)
        {
            speed = nuevaVelocidad;
        }
    }

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    void Start()
    {
        if (_rb != null)
        {
            _rb.AddForce(transform.forward * speed, ForceMode.Impulse);
        }

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_hasHit) return;

        if (esBalaDeEnemigo)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                AplicarDanioAJugadorYDestruir(collision.gameObject);
            }
            else if (!collision.gameObject.CompareTag("Enemy"))
            {
                _hasHit = true;
                Destroy(gameObject);
            }
        }
        else
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                AplicarDanioAEnemigoYDestruir(collision.gameObject);
            }
            else
            {
                _hasHit = true;
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit) return;

        if (esBalaDeEnemigo && other.CompareTag("Player"))
        {
            AplicarDanioAJugadorYDestruir(other.gameObject);
        }
        else if (!esBalaDeEnemigo && other.CompareTag("Enemy"))
        {
            AplicarDanioAEnemigoYDestruir(other.gameObject);
        }
    }

    private void AplicarDanioAJugadorYDestruir(GameObject objetivo)
    {
        _hasHit = true;

        PlayerHealth playerHealth = objetivo.GetComponent<PlayerHealth>()
            ?? objetivo.GetComponentInParent<PlayerHealth>()
            ?? objetivo.GetComponentInChildren<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    private void AplicarDanioAEnemigoYDestruir(GameObject objetivo)
    {
        _hasHit = true;

        EnemyAI enemyAI = objetivo.GetComponent<EnemyAI>()
            ?? objetivo.GetComponentInParent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}