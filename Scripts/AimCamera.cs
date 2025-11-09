using UnityEngine;
using Cinemachine;

public class AimCamera : MonoBehaviour
{
    public CinemachineVirtualCamera aimCamera;
    public CinemachineVirtualCamera thirdPersonCamera;
    public GameObject crosshair;
    public GameObject player;
    public float rotationSpeed = 5f;

    private CinemachineBrain mainCameraBrain;
    private Transform cameraTransform;

    void Start()
    {
        // Get the CinemachineBrain component from the main camera
        mainCameraBrain = Camera.main.GetComponent<CinemachineBrain>();
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        HandleCameraSwitch();
        if (Input.GetButton("Fire2"))
        {
            RotatePlayerWithAim();
        }
    }

    void HandleCameraSwitch()
    {
        if (Input.GetButton("Fire2"))
        {
            thirdPersonCamera.Priority = 0;
            aimCamera.Priority = 10;
            crosshair.SetActive(true);
        }
        else
        {
            thirdPersonCamera.Priority = 10;
            aimCamera.Priority = 0;
            crosshair.SetActive(false);
        }
    }

    void RotatePlayerWithAim()
    {
        // Get the camera's forward direction, ignoring vertical rotation
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0;
        cameraForward.Normalize();

        // Only rotate if we have a valid direction
        if (cameraForward != Vector3.zero)
        {
            // Calculate the target rotation based on camera's forward direction
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);

            // Smoothly rotate the player
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}