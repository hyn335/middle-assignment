using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;
    int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // ✅ 총알에서 호출할 공개 함수
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"Enemy HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy Died!");
        Destroy(gameObject); // 사망 시 슬라임 제거
    }
}
