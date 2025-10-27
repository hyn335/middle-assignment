using System.Collections; 
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Projectile : MonoBehaviour
{
    [Header("Motion")]
    public float speed = 20f;      // 탄속
    public float lifeTime = 3f;    // 자동 삭제 시간(초)

    [Header("Damage")]
    public int damage = 20;        // 적에게 줄 데미지

    private Rigidbody rb;

    void Awake()
    {
        // Rigidbody 필수
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void OnEnable()
    {
        // 생성 즉시 전방으로 속도 부여 (Translate 대신 물리 이동)
        rb.velocity = transform.forward * speed;

        // 메모리 누수 방지: 일정 시간 뒤 자동 제거
        CancelInvoke(nameof(SelfDestruct));
        Invoke(nameof(SelfDestruct), lifeTime);
    }

    void SelfDestruct()
    {
        Destroy(gameObject);
    }

    // ✅ 트리거 충돌: Projectile의 Collider는 IsTrigger=ON이어야 함
    private void OnTriggerEnter(Collider other)
    {
        // 벽/지형에 닿으면 바로 삭제하고 싶다면 태그를 "Environment"로 쓰거나,
        // else 구문 없이 바로 제거해도 됨.
        if (other.CompareTag("Enemy"))
        {
            // 적 체력 깎기
            var hp = other.GetComponent<EnemyHealth>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
            }

            // 총알 제거
            Destroy(gameObject);
        }
        else if (other.CompareTag("Environment")) // 선택
        {
            Destroy(gameObject);
        }
        // 그 외 태그는 무시하고 관통시키고 싶으면 아무 것도 하지 않거나, 여기에서 return.
    }
}