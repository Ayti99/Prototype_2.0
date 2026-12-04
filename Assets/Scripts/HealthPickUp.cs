using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Configuración de Curación")]
    public int healAmount = 10;
    public AudioClip heal;

    private bool _collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>()
                ?? other.GetComponentInParent<PlayerHealth>()
                ?? other.GetComponentInChildren<PlayerHealth>();

            if (playerHealth != null)
            {
                _collected = true;
                playerHealth.Heal(healAmount);

                if (heal != null)
                {
                    AudioSource.PlayClipAtPoint(heal, transform.position);
                }

                Destroy(gameObject);
            }
        }
    }
}