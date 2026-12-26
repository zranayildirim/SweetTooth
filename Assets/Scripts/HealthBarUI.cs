using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Health targetHealth;
    public Slider slider;

    void Start()
    {
        if (targetHealth == null)
            targetHealth = GameObject.FindGameObjectWithTag("Player")?.GetComponentInParent<Health>();

        if (slider == null)
            slider = GetComponent<Slider>();

        if (targetHealth == null || slider == null)
        {
            Debug.LogError("HealthBarUI: targetHealth veya slider eksik!");
            return;
        }

        slider.minValue = 0;
        slider.maxValue = targetHealth.MaxHealth;
        slider.value = targetHealth.CurrentHealth;
    }

    void Update()
    {
        if (targetHealth == null || slider == null) return;

        // Max health deðiþirse uyumlasýn
        if (slider.maxValue != targetHealth.MaxHealth)
            slider.maxValue = targetHealth.MaxHealth;

        slider.value = targetHealth.CurrentHealth;
    }
}
