using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Animator anim;

    [Header("Movement Settings")]
    public float speed = 6.0f;
    public float jumpForce = 12.0f; // 5.0f değerini 12.0f yaparak zıplamayı artırdık.
    public float rotationSpeed = 10.0f;

    private bool yerdeMi = true;
    public bool canControl = true;

    [Header("Pickups")]
    public TextMeshProUGUI countText;
    public float pickupRespawnTime = 30f;
    private int count;

    [Header("Health & Damage")]
    public Health health;
    public int enemyCollisionDamage = 25;
    public float damageCooldown = 1.0f;
    public float contactDamageInterval = 2.0f; // while an enemy keeps touching the player
    private float lastDamageTime = -999f;

    [Header("VFX & Audio")]
    public GameObject playerHitVFX;
    public GameObject pickupVFX;
    public AudioSource pickupAudioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        // Rigidbody ayarları
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        
        // Eğer karakter çok yavaş zıplıyorsa Rigidbody -> Mass değerinin 1 olduğundan emin ol.
        if (rb.mass > 1) rb.mass = 1f; 

        if (health == null) health = GetComponent<Health>();

        count = 0;
        SetCountText();

        rb.sleepThreshold = 0f; // keep ground contacts updating while standing still
    }

    void Update()
    {
        if (!canControl) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        float yatay = Input.GetAxis("Horizontal");
        float dikey = Input.GetAxis("Vertical");
        Vector3 hareketYonu = new Vector3(yatay, 0, dikey).normalized;

        if (hareketYonu.magnitude > 0.1f)
        {
            transform.Translate(hareketYonu * speed * Time.deltaTime, Space.World);
            
            Quaternion hedefDonus = Quaternion.LookRotation(hareketYonu);
            transform.rotation = Quaternion.Slerp(transform.rotation, hedefDonus, Time.deltaTime * rotationSpeed);
            
            anim.SetFloat("Speed", hareketYonu.magnitude);
        }
        else
        {
            anim.SetFloat("Speed", 0);
        }

        if (Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger("Attack");
        }

        // Zıplama mekaniği
        if (Input.GetKeyDown(KeyCode.Space) && yerdeMi)
        {
            // ForceMode.Impulse anlık patlama etkisi yaratır
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            anim.SetTrigger("Jump");
            yerdeMi = false;
        }
    }

    private void FixedUpdate()
    {
        // Set again by the collision callbacks below while there is ground under us
        yerdeMi = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckGround(collision);
        TakeEnemyDamage(collision, damageCooldown);
    }

    private void OnCollisionStay(Collision collision)
    {
        CheckGround(collision);
        TakeEnemyDamage(collision, contactDamageInterval);
    }

    // Only surfaces below the player count as ground, not walls or enemies at the side
    private void CheckGround(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                yerdeMi = true;
                return;
            }
        }
    }

    private void TakeEnemyDamage(Collision collision, float cooldown)
    {
        if (!canControl || health == null) return;
        if (!collision.gameObject.CompareTag("Enemy")) return;
        if (Time.time - lastDamageTime < cooldown) return;
        lastDamageTime = Time.time;

        if (playerHitVFX != null) Instantiate(playerHitVFX, transform.position, Quaternion.identity);
        health.TakeDamage(enemyCollisionDamage); // Health shows the lose screen at 0 HP
    }

    // Called by HealthPickup after it heals the player
    public void CollectPickup(GameObject pickup)
    {
        if (pickupVFX != null) Instantiate(pickupVFX, pickup.transform.position, Quaternion.identity);
        count++;
        SetCountText();
        if (pickupAudioSource != null) pickupAudioSource.Play();
        StartCoroutine(RespawnPickup(pickup));
    }

    private IEnumerator RespawnPickup(GameObject pickup)
    {
        pickup.SetActive(false);
        yield return new WaitForSeconds(pickupRespawnTime);
        pickup.SetActive(true);
    }

    void SetCountText() { if (countText != null) countText.text = "Count: " + count; }
}
