using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class cameraController : MonoBehaviour
{

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float verticalRotationLimit = 85f;
    [SerializeField] private Transform player; // The Player GameObject

    private float verticalRotation = 0f;

    private void Start()
    {
        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (player == null)
        {
            Debug.LogError("Player not assigned!");
        }

        Debug.Log("Camera Controller Started");
    }

    void LateUpdate()
    {
        // Handle camera movement and rotation based on mouse input
        float mouseY = Input.GetAxis("Mouse Y");
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;

        // Vertical camera rotation
        verticalRotation -= mouseY * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -verticalRotationLimit, verticalRotationLimit);

        // Apply rotation
        transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // Horizontal camera rotation (rotate player body)
        player.Rotate(Vector3.up * mouseX);

        // Optional: Add logic to make the camera follow the player
        // Example: Position the camera behind the player at a fixed offset
        Vector3 offset = new Vector3(0f, 1.5f, -5f); // Camera offset relative to player (behind and slightly above)
        transform.position = player.position + offset;
    }

}
