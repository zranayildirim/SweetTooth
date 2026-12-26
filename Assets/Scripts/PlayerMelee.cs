using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMelee : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject hitboxObject; // child object with SwordDamage + trigger collider

    [Header("Timing")]
    public float hitboxActiveTime = 0.15f;
    public float attackCooldown = 0.25f;

    bool attacking;

    void Start()
    {
        if (hitboxObject != null)
            hitboxObject.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Attack();
    }

    public void Attack()
    {
        if (attacking) return;
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        attacking = true;

        if (hitboxObject != null)
            hitboxObject.SetActive(true);

        yield return new WaitForSeconds(hitboxActiveTime);

        if (hitboxObject != null)
            hitboxObject.SetActive(false);

        yield return new WaitForSeconds(attackCooldown);
        attacking = false;
    }
}
