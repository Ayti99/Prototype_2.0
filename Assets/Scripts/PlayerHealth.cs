using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Configuración de Salud")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Interfaz de Usuario")]
    public TextMeshProUGUI healthText;
    public GameObject gameOverUI; // Panel de Game Over

    [Header("Efectos de Sonido")]
    public AudioClip playerHitClip;
    public AudioClip gameRestartedClip;

    [Header("Tiempo entre golpes (Inmunidad)")]
    public float damageCooldown = 1.0f; // Espera 1 segundo entre cada golpe
    private float lastDamageTime;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("PlayerHealth Initiated. Health: " + currentHealth);

        UpdateUI();

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || Time.time < lastDamageTime + damageCooldown) return;

        lastDamageTime = Time.time;
        currentHealth -= damage;

        if (currentHealth < 0) currentHealth = 0;

        if (playerHitClip != null)
        {
            AudioSource.PlayClipAtPoint(playerHitClip, transform.position);
        }

        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth; // Evita superar la salud máxima
        }

        UpdateUI();
    }

    public void ReiniciarSalud()
    {
        CancelInvoke(nameof(RestartLevel));
        isDead = false;
        currentHealth = maxHealth;
        lastDamageTime = -damageCooldown;

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth;
            Debug.Log("TextUI Updated to Health: " + currentHealth);
        }
        else
        {
            Debug.LogError("ERROR: variable healthText IS NOT assigned to Player!");
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player Dead!");

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        if (gameRestartedClip != null)
        {
            AudioSource.PlayClipAtPoint(gameRestartedClip, transform.position);
        }

        // Reinicia la escena actual como consecuencia visible tras 2 segundos
        Invoke(nameof(RestartLevel), 2f);
    }

    void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    // Detectar contacto físico directo con el enemigo
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(10);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(10);
        }
    }
}