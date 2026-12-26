using System.Collections.Generic;
using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    public int damage = 25;
    public string enemyTag = "Enemy";

    private HashSet<Collider> hitSet = new HashSet<Collider>();

    void OnEnable()
    {
        hitSet.Clear();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!(other.CompareTag(enemyTag) || other.transform.root.CompareTag(enemyTag)))
            return;

        if (hitSet.Contains(other)) return;

        Health h = other.GetComponentInParent<Health>();
        if (h == null) return;

        h.TakeDamage(damage);
        hitSet.Add(other);
    }
}


