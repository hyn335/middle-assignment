using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class PlayerController : MonoBehaviour
{
    [Header("이동 관련")]
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpPower = 5f;
    public float gravity = -9.81f;

    [Header("카메라 관련")]
    public CinemachineVirtualCamera virtualCam;
    private CinemachinePOV pov;
    public float rotationSpeed = 10f;
    public float walkFOV = 60f;
    public float runFOV = 75f;

    [Header("카메라 흔들림 설정")]
    public float walkShake = 0f;     // 걷기 시 흔들림 세기
    public float runShake = 1f;      // 달리기 시 흔들림 세기

    [Header("참조")]
    public CinemachineSwitcher switcher;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isRunning = false;

    // 🔹 흔들림(Noise) 컴포넌트 저장용
    private CinemachineBasicMultiChannelPerlin virtualCamNoise;
    private CinemachineBasicMultiChannelPerlin freeLookNoise;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (virtualCam == null)
        {
            virtualCam = FindObjectOfType<CinemachineVirtualCamera>();
            if (virtualCam == null)
            {
                Debug.LogError("❌ 씬에 CinemachineVirtualCamera가 없습니다!");
                return;
            }
        }

        pov = virtualCam.GetCinemachineComponent<CinemachinePOV>();
        if (pov == null)
        {
            Debug.LogError("❌ VirtualCamera의 Body/Aim이 POV로 설정되지 않았습니다!");
            return;
        }

        // 🎯 시작 시 방향 일치
        float initialYaw = pov.m_HorizontalAxis.Value;
        transform.rotation = Quaternion.Euler(0f, initialYaw, 0f);

        // 🎥 시작 시 카메라 FOV
        virtualCam.m_Lens.FieldOfView = walkFOV;

        // 🎥 흔들림 컴포넌트 찾아서 저장
        virtualCamNoise = virtualCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        if (switcher != null && switcher.freeLookCam != null)
            freeLookNoise = switcher.freeLookCam.GetRig(1).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>(); 
        // 🔸 FreeLookCam은 Rig(0,1,2)가 있는데, 가운데(1) Rig이 주 시점
    }

    void Update()
    {
        // --- 달리기 입력 처리 ---
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isRunning = true;
            ChangeCameraEffect(runFOV, runShake);
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            isRunning = false;
            ChangeCameraEffect(walkFOV, walkShake);
        }

        // --- 이동 처리 ---
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 camForward = virtualCam.transform.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = virtualCam.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 move = (camForward * z + camRight * x).normalized;
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // --- 회전 ---
        float cameraYaw = pov.m_HorizontalAxis.Value;
        Quaternion targetRot = Quaternion.Euler(0f, cameraYaw, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

        // --- 점프 ---
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
            velocity.y = jumpPower;

        // --- 중력 ---
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // 🔸 카메라 효과 (FOV + 흔들림) 제어
    void ChangeCameraEffect(float targetFOV, float shakeIntensity)
    {
        if (switcher != null)
        {
            if (switcher.IsUsingFreeLook())
            {
                switcher.freeLookCam.m_Lens.FieldOfView = targetFOV;
                if (freeLookNoise != null)
                    freeLookNoise.m_AmplitudeGain = shakeIntensity;
            }
            else
            {
                switcher.virtualCam.m_Lens.FieldOfView = targetFOV;
                if (virtualCamNoise != null)
                    virtualCamNoise.m_AmplitudeGain = shakeIntensity;
            }
        }
        else
        {
            virtualCam.m_Lens.FieldOfView = targetFOV;
            if (virtualCamNoise != null)
                virtualCamNoise.m_AmplitudeGain = shakeIntensity;
        }
    }
}