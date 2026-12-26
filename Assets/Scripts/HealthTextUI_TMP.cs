using UnityEngine;
using TMPro;

public class HealthTextUI_TMP : MonoBehaviour
{
    public Health targetHealth;
    public TMP_Text text;

    void Start()
    {
        if (text == null) text = GetComponent<TMP_Text>();

        if (targetHealth == null)
            targetHealth = GameObject.FindGameObjectWithTag("Player")?.GetComponentInParent<Health>();

        UpdateText();
    }

    void Update()
    {
        UpdateText();
    }

    void UpdateText()
    {
        if (targetHealth == null || text == null) return;

        text.text = $"HP: {targetHealth.CurrentHealth} / {targetHealth.MaxHealth}";
    }
}
