using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int attackDamage = 10;       // 한 번 공격 시 줄 데미지
    public float attackRange = 1.5f;    // 공격 거리
    public float attackDelay = 1.0f;    // 공격 쿨타임 (초)

    private Transform player;
    private PlayerHealth playerHealth;
    private float lastAttackTime = 0f;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (player == null || playerHealth == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 일정 거리 안에 들어오면 공격
        if (distance <= attackRange && Time.time >= lastAttackTime + attackDelay)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    void Attack()
    {
        Debug.Log("👊 Enemy attacks the player!");
        playerHealth.TakeDamage(attackDamage);
    }
}
