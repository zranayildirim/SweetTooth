using System.Collections.Generic;
using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    public int damage = 25;
    public string enemyTag = "Enemy";

    // Enemies can have several colliders, so track who was hit, not which collider
    private HashSet<Health> hitSet = new HashSet<Health>();

    void OnEnable()
    {
        hitSet.Clear();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!(other.CompareTag(enemyTag) || other.transform.root.CompareTag(enemyTag)))
            return;

        Health h = other.GetComponentInParent<Health>();
        if (h == null || hitSet.Contains(h)) return;

        h.TakeDamage(damage);
        hitSet.Add(h);
    }
}


