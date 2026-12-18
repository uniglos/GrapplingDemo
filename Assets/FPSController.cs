using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FPSController : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 6f;
    public float jumpPower = 300f;
    public float lookSpeed = 0.2f;
    public float lookXLimit = 80f;

    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        #region Handles Movment
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        float verticalInput = keyboard.wKey.IsPressed() && keyboard.sKey.IsPressed() ? 0 : (keyboard.wKey.IsPressed() ? 1 : (keyboard.sKey.IsPressed() ? -1 : 0));
        float horizontalInput = keyboard.dKey.IsPressed() && keyboard.aKey.IsPressed() ? 0 : (keyboard.dKey.IsPressed() ? 1 : (keyboard.aKey.IsPressed() ? -1 : 0));
        float curSpeedX = walkSpeed * verticalInput;
        float curSpeedY = walkSpeed * horizontalInput;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);
        #endregion

        #region Handles Jumping
        bool isGrounded = Physics.Raycast(transform.position, -Vector3.up, 1f) || rb.linearVelocity.y * rb.linearVelocity.y < 0.1f;
        moveDirection.y = keyboard.spaceKey.wasPressedThisFrame && isGrounded ? jumpPower : 0;
        #endregion

        #region Handles Rotation
        rb.AddForce(moveDirection);
        rotationX += -mouse.delta.ReadValue().y * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouse.delta.ReadValue().x * lookSpeed, 0);
        #endregion
    }
}