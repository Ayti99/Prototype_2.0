using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Ataque al Jugador")]
    public int attackDamage = 10;
    public float attackRange = 2.0f;
    public float attackCooldown = 1.2f;
    private float _nextAttackTime;

    [Header("Efectos y Audio")]
    public AudioClip hitClip;
    public AudioClip deathClip;
    public AudioClip dropSound;

    public GameObject healthPickupPrefab;
    public GameObject ammoPickupPrefab;
    public GameObject collectablePrefab;

    private static int enemyDeathCounter = 0;

    [Header("Seguimiento")]
    public Transform player;
    private NavMeshAgent navMeshAgent;
    private PlayerHealth _playerHealth;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        currentHealth = maxHealth;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (player != null)
        {
            _playerHealth = player.GetComponent<PlayerHealth>();
            if (_playerHealth == null)
            {
                _playerHealth = player.GetComponentInChildren<PlayerHealth>();
            }
        }
    }

    void Update()
    {
        if (player == null || navMeshAgent == null || !navMeshAgent.enabled || !navMeshAgent.isOnNavMesh)
            return;

        navMeshAgent.SetDestination(player.position);

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange && Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + attackCooldown;
            AtacarJugador();
        }
    }

    private void AtacarJugador()
    {

        if (_playerHealth != null)
        {
            _playerHealth.TakeDamage(attackDamage);
        }
        else
        {
            PlayerHealth ph = FindObjectOfType<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("Damage enemy: "+damage);
        currentHealth -= damage;

        if (currentHealth > 0)
        {
            if (hitClip != null)
            {
                AudioSource.PlayClipAtPoint(hitClip, transform.position, 1.0f);
            }
        }
        else
        {
            Die();
        }
    }

    void Die()
    {
        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, transform.position);
        }

        
        enemyDeathCounter++;

        if (collectablePrefab != null)
        {
            Instantiate(collectablePrefab, transform.position, Quaternion.identity);
            PlayDropSound();
        }

        if (enemyDeathCounter % 3 == 0)
        {
            if (ammoPickupPrefab != null)
            {
                Vector3 ammoPos = transform.position + (Vector3.up * 0.05f) + (Vector3.right * 1.5f);
                Instantiate(ammoPickupPrefab, ammoPos, Quaternion.identity);
            }
            if (healthPickupPrefab != null)
            {
                Vector3 healthPos = transform.position + (Vector3.up * 0.05f) + (Vector3.left * 1.5f);
                Instantiate(healthPickupPrefab, healthPos, Quaternion.identity);
            }
            PlayDropSound();
        }

        Destroy(gameObject);
    }

    void PlayDropSound()
    {
        if (dropSound != null)
        {
            AudioSource.PlayClipAtPoint(dropSound, transform.position, 1.0f);
        }
    }
}