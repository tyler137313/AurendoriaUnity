using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public InputActionAsset PlayerControls;

    private InputAction moveAction;
    private InputAction lookAction;
    private Vector2 moveInput;
    private Vector2 lookInput;

    new Rigidbody rigidbody;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    private void ReloadControls()
    {
        moveAction = PlayerControls.FindActionMap("gameplay").FindAction("Move");
        lookAction = PlayerControls.FindActionMap("gameplay").FindAction("Look");

        moveAction.performed += context => moveInput = context.ReadValue<Vector2>();
        moveAction.canceled += context => moveInput = Vector2.zero;
        lookAction.performed += context => lookInput = context.ReadValue<Vector2>();
        lookAction.canceled += context => lookInput = Vector2.zero;
    }

    public void Awake()
    {
        ReloadControls();
    }
    public void OnEnable()
    {
        ReloadControls();
        moveAction.Enable();
        lookAction.Enable();
    }
    public void OnDisable()
    {
        moveAction.Disable();
        lookAction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        transform.eulerAngles += new Vector3(0, lookInput.x * 60 * Time.deltaTime, 0);

        float moveSpeed = 5;

        Vector3 movement = new Vector3(moveInput.x, 0, moveInput.y);
        movement = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * movement;
        if (movement.magnitude > 1)
        {
            movement.Normalize();
        }
        rigidbody.velocity += moveSpeed * movement * Time.deltaTime * 12.5f;
    }
}
