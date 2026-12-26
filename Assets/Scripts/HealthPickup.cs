using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 50;

    [Tooltip("Sadece bu tag'e sahip olan alabilsin (Player).")]
    public string collectorTag = "Player";

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(collectorTag)) return;

        // Player root'ta Health varsa bulur
        Health h = other.GetComponentInParent<Health>();
        if (h == null) return;

        h.Heal(healAmount);
       
    }
}
