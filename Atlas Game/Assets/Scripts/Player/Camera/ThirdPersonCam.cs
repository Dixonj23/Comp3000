using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public InputManager inputManager;
    public Transform orientation;
    public Transform player;
    public Transform playerObj;
    public Rigidbody rb;
    public TargetingController targetingController;

    public CinemachineCamera combatCamera;
    public CinemachineInputAxisController inputAxis;

    public float rotationSpeed;
    public bool allowRotation;

    public Transform combatLookAt;
    [HideInInspector] public Vector2 stanceInput;


    public GameObject thirdPersonCam;
    public GameObject combatCam;
    public GameObject topDownCam;

    public CameraStyle currentStyle;
    public enum CameraStyle
    {
        Basic,
        Combat,
        Topdown
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // switch styles
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SwitchCameraStyle(CameraStyle.Basic);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SwitchCameraStyle(CameraStyle.Combat);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SwitchCameraStyle(CameraStyle.Topdown);

        allowRotation = !targetingController.IsTargeting;
        if (inputAxis != null)
        {
           inputAxis.enabled = allowRotation;
        }

        // rotate orientation
        Vector3 viewDir = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        orientation.forward = viewDir.normalized;
        

        // rotate player object
        if (currentStyle == CameraStyle.Basic || currentStyle == CameraStyle.Topdown)
        {
            Vector3 inputDir = orientation.forward * inputManager.verticalInput + orientation.right * inputManager.horizontalInput;

            if (inputDir != Vector3.zero)
                playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
        }

        else if (currentStyle == CameraStyle.Combat)
        {
            Transform lookAt = combatLookAt;

            if (targetingController.IsTargeting && targetingController.CurrentTarget != null)
            {
                lookAt = targetingController.CurrentTarget.transform;
            }

            Vector3 dir =
                lookAt.position -
                new Vector3(transform.position.x, lookAt.position.y, transform.position.z);

            if (dir.sqrMagnitude > 0.001f)
            {
                Vector3 flatDir = dir.normalized;

                orientation.forward = flatDir;
                playerObj.forward = flatDir;
            }
        }

    }

    private void SwitchCameraStyle(CameraStyle newStyle)
    {
        combatCam.SetActive(false);
        thirdPersonCam.SetActive(false);
        topDownCam.SetActive(false);

        if (newStyle == CameraStyle.Basic)
        {
            thirdPersonCam.SetActive(true);
            thirdPersonCam.tag = "MainCamera";
        }
        if (newStyle == CameraStyle.Combat)
        {
            combatCam.SetActive(true);
            combatCam.tag = "MainCamera";
        }
        if (newStyle == CameraStyle.Topdown)
        {
            topDownCam.SetActive(true);
            topDownCam.tag = "MainCamera";
        }

        currentStyle = newStyle;
    }
}
