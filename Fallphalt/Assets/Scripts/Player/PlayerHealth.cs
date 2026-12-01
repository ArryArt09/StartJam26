using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invulnerabilityDuration = 1f;
    [SerializeField] private Image healthBar;
    [SerializeField] private TMP_Text deathText;

    private float currentHealth;
    private float invulnerableUntil;
    private bool isDead;

    private bool IsInvulnerable => Time.time < invulnerableUntil;

    private void Start()
    {
        currentHealth = maxHealth;

        if (deathText != null)
        {
            deathText.gameObject.SetActive(false);
        }

        UpdateHealthBar();
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead || IsInvulnerable)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damageAmount, 0f);
        invulnerableUntil = Time.time + invulnerabilityDuration;

        UpdateHealthBar();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void UpdateHealthBar()
    {
            if (healthBar != null)
        {
            healthBar.fillAmount = currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (deathText != null)
        {
            deathText.text = "You Died!";
            deathText.gameObject.SetActive(true);
        }

        Destroy(gameObject);
    }
}
