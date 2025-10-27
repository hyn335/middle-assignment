using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CinemachineSwitcher : MonoBehaviour
{
    public CinemachineVirtualCamera virtualCam;
    public CinemachineFreeLook freeLookCam;
    private bool usingFreeLook = false;

    void Start()
    {
        if (virtualCam != null) virtualCam.Priority = 20;
        if (freeLookCam != null) freeLookCam.Priority = 0;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            usingFreeLook = !usingFreeLook;
            if (usingFreeLook)
            {
                freeLookCam.Priority = 20;
                virtualCam.Priority = 0;
            }
            else
            {
                virtualCam.Priority = 20;
                freeLookCam.Priority = 0;
            }
        }
    }

    // 🔹 PlayerController에서 호출할 수 있게 공개 메서드 추가
    public bool IsUsingFreeLook() => usingFreeLook;
}