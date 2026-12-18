using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FPSController : MonoBehaviour
{

    public float walkSpeed = 6f;
    public float jumpPower = 300f;
    public float lookSpeed = 0.2f;
    public float lookXLimit = 80f;

    float rotationX;
    Vector3 moveDirection;
    Keyboard keyboard;
    Mouse mouse;
    Camera playerCamera;
    Rigidbody rb;

    void Start()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        //Handles Movment
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        float verticalInput = keyboard.wKey.IsPressed() && keyboard.sKey.IsPressed() ? 0 : (keyboard.wKey.IsPressed() ? walkSpeed : (keyboard.sKey.IsPressed() ? -walkSpeed : 0));
        float horizontalInput = keyboard.dKey.IsPressed() && keyboard.aKey.IsPressed() ? 0 : (keyboard.dKey.IsPressed() ? walkSpeed : (keyboard.aKey.IsPressed() ? -walkSpeed : 0));
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * verticalInput) + (right * horizontalInput);

        //Handles Jumping
        bool isGrounded = Physics.Raycast(transform.position, -Vector3.up, 1f) || rb.linearVelocity.y * rb.linearVelocity.y < 0.1f;
        moveDirection.y = keyboard.spaceKey.wasPressedThisFrame && isGrounded ? jumpPower : 0;

        //Handles Rotation
        rb.AddForce(moveDirection);
        rotationX += -mouse.delta.ReadValue().y * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouse.delta.ReadValue().x * lookSpeed, 0);

    }
}