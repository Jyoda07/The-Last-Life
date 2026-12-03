using Unity.AppUI.UI;
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public EnemyTargetSpawner spawner;

    public bool moveDown = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void SetSpawner(EnemyTargetSpawner targetSpawner)
    {
        spawner = targetSpawner;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        spawner.TargetDestroyed();
        Destroy(gameObject);
    }
}