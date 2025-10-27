using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("이동 관련 설정")]
    public float moveSpeed = 2f;           // 슬라임 이동 속도
    public float stopDistance = 1.5f;      // 플레이어와의 최소 거리
    public float detectRange = 10f;        // 플레이어 감지 거리

    [Header("공격 관련 설정")]
    public int attackDamage = 10;          // 공격 데미지
    public float attackDelay = 1.5f;       // 공격 쿨타임

    [Header("체력 관련 설정")]
    public int maxHealth = 50;             // 최대 체력
    private int currentHealth;
    private bool isAttacking = false;
    private bool isDead = false;

    [Header("체력 UI")]
    public Slider healthBar;               // 슬라임 머리 위 체력바

    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        currentHealth = maxHealth;

        // 체력바 초기화
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = maxHealth;
        }

        // 플레이어 찾기
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogWarning("⚠️ Player를 찾을 수 없습니다. Tag가 'Player'인지 확인하세요!");
        }
    }

    void Update()
    {
        if (isDead) return; // 죽으면 멈춤
        if (player == null) return;

        // 플레이어 거리 계산
        float distance = Vector3.Distance(transform.position, player.position);

        // 플레이어 감지 범위 안일 때만 행동
        if (distance <= detectRange)
        {
            // 플레이어 바라보기
            Vector3 dir = (player.position - transform.position);
            dir.y = 0;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 5f * Time.deltaTime);

            // 이동 or 공격
            if (distance > stopDistance)
            {
                transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            }
            else
            {
                if (!isAttacking)
                    StartCoroutine(Attack());
            }
        }
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        Debug.Log("👊 슬라임이 플레이어를 공격!");

        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);

        yield return new WaitForSeconds(attackDelay);
        isAttacking = false;
    }

    public void TakeDamage(int amount)
  {
       
    currentHealth -= amount;
    currentHealth = Mathf.Max(currentHealth, 0);

    Debug.Log($"[DEBUG] 체력 감소 실행됨! 현재 체력: {currentHealth}");

    if (healthBar != null)
    {
        healthBar.value = currentHealth;
        Debug.Log($"[DEBUG] 체력바 값: {healthBar.value}/{healthBar.maxValue}");
  }

   }

    void Die()
    {
        isDead = true;
        Debug.Log("💀 슬라임 사망!");
        Destroy(gameObject);
    }
}