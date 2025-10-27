using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject projectilePrefab; // 발사할 총알 Prefab
    public Transform firePoint;         // 총구 위치 (빈 오브젝트)
    Camera cam;                         // 메인 카메라 참조

    void Start()
    {
        cam = Camera.main; // 🔹 메인 카메라 자동 가져오기
    }

    void Update()
    {
        // 마우스 왼쪽 클릭 시 발사
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // 🔹 화면의 마우스 좌표에서 광선(Ray)을 쏨
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Vector3 targetPoint;
        targetPoint = ray.GetPoint(50f); // 50 유닛 거리까지 쏜 위치

        // 🔹 발사 방향 계산 (총구 → 마우스가 가리키는 위치)
        Vector3 direction = (targetPoint - firePoint.position).normalized;

        // 🔹 총알 생성
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
    }
}
