using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;
    public float detectRange = 10f;
    public float attackRange = 1.5f;
    public float attackDelay = 1.0f;
    public int damage = 10;

    private bool isAttacking = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; // 회전 제한

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }
    }

    void FixedUpdate() // ✅ 물리 이동은 FixedUpdate에서!
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > detectRange) return; // 너무 멀면 멈춤

        Vector3 dir = (player.position - transform.position);
        dir.y = 0; // 높이 차이 제거
        dir.Normalize();

        // 플레이어 방향 바라보기
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, 5f * Time.deltaTime);

        if (distance > attackRange)
        {
            // ✅ 실제 전진 이동
            Vector3 movePos = transform.position + dir * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(movePos);
        }
        else
        {
            // ✅ 공격 범위 안이면 공격 시작
            if (!isAttacking)
                StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        Debug.Log("Slime attacks!");
        player.GetComponent<PlayerHealth>()?.TakeDamage(damage);

        // 점프 효과
        rb.AddForce(Vector3.up * 3f, ForceMode.Impulse);

        yield return new WaitForSeconds(attackDelay);
        isAttacking = false;
    }
}