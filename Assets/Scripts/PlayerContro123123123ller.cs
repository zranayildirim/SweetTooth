using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Animator anim;
    private Camera mainCamera;

    [Header("Movement Settings")]
    public float speed = 6.0f;
    public float jumpForce = 12.0f; // 5.0f değerini 12.0f yaparak zıplamayı artırdık.
    public float rotationSpeed = 10.0f;

    private bool yerdeMi = true;
    public bool canControl = true;

    [Header("Pickup / Win Condition")]
    public int winCount = 11;
    private int count;
    public TextMeshProUGUI countText;

    [Header("Health & Damage")]
    public Health health;
    public int enemyCollisionDamage = 25;
    public float damageCooldown = 1.0f;
    private float lastDamageTime = -999f;

    [Header("UI Elements")]
    public GameObject winTextObject;
    public GameObject restartUIObject;
    public float uiOffsetDistance = 2.0f;

    [Header("VFX & Audio")]
    public GameObject playerHitVFX;
    public GameObject pickupVFX;
    public GameObject enemyDestroyVFX;
    public AudioSource pickupAudioSource;
    public AudioSource winAudioSource;
    public AudioSource loseAudioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        mainCamera = Camera.main;

        // Rigidbody ayarları
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        
        // Eğer karakter çok yavaş zıplıyorsa Rigidbody -> Mass değerinin 1 olduğundan emin ol.
        if (rb.mass > 1) rb.mass = 1f; 

        if (health == null) health = GetComponent<Health>();

        count = 0;
        SetCountText();

        if (winTextObject != null) winTextObject.SetActive(false);
        if (restartUIObject != null) restartUIObject.SetActive(false);
    }

    void Update()
    {
        if (!canControl) return;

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

    private void OnCollisionEnter(Collision collision)
    {
        // Yere değdiğimizi kontrol et
        if (collision.gameObject.CompareTag("Ground") || collision.contacts[0].normal.y > 0.5f)
        {
            yerdeMi = true;
        }

        if (collision.gameObject.CompareTag("Enemy") && canControl)
        {
            if (Time.time - lastDamageTime < damageCooldown) return;
            lastDamageTime = Time.time;

            if (playerHitVFX != null) Instantiate(playerHitVFX, transform.position, Quaternion.identity);

            if (health != null)
            {
                health.TakeDamage(enemyCollisionDamage);
                if (health.CurrentHealth <= 0) HandleLose();
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        yerdeMi = true; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canControl) return;

        if (other.gameObject.CompareTag("PickUp"))
        {
            if (pickupVFX != null) Instantiate(pickupVFX, other.transform.position, Quaternion.identity);
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            pickupAudioSource?.Play();

            if (count >= winCount) HandleWin();
        }
    }

    void HandleWin()
    {
        canControl = false;
        rb.isKinematic = true;
        ShowEndUI("You Win!");
        CleanEnemies();
        winAudioSource?.Play();
    }

    void HandleLose()
    {
        canControl = false;
        rb.isKinematic = true;
        ShowEndUI("You Lose!");
        loseAudioSource?.Play();
    }

    void ShowEndUI(string mesaj)
    {
        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            var tmp = winTextObject.GetComponent<TextMeshProUGUI>();
            if (tmp != null) tmp.text = mesaj;
        }
        PositionUItoCamera();
        if (restartUIObject != null) restartUIObject.SetActive(true);
    }

    void PositionUItoCamera()
    {
        if (restartUIObject != null && mainCamera != null)
        {
            restartUIObject.transform.position = mainCamera.transform.position + (mainCamera.transform.forward * uiOffsetDistance);
            restartUIObject.transform.rotation = mainCamera.transform.rotation;
        }
    }

    void SetCountText() { if (countText != null) countText.text = "Count: " + count; }

    void CleanEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemyDestroyVFX != null) Instantiate(enemyDestroyVFX, enemy.transform.position, Quaternion.identity);
            Destroy(enemy);
        }
    }
}