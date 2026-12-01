using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour, IDamagable
{
    [SerializeField] private float enemyHealth = 100f;

    private float currentHealth;

    public bool HasTakenDamage { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    private void Start()
    {
        currentHealth = enemyHealth;
    }

    public void Damage(float damageAmount)
    {
        currentHealth = Mathf.Max(currentHealth - damageAmount, 0f);


        Debug.Log($"Enemy health: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}