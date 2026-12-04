using UnityEngine;

public class CollectablePickup : MonoBehaviour
{
    [Header("Configuración")]
    public int xpAmount = 1;
    public AudioClip pickupSound;

    private bool _collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            PlayerXP playerXP = other.GetComponent<PlayerXP>()
                ?? other.GetComponentInParent<PlayerXP>()
                ?? other.GetComponentInChildren<PlayerXP>();

            if (playerXP != null)
            {
                _collected = true;
                playerXP.AddXP(xpAmount);

                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                Destroy(gameObject);
            }
        }
    }
}