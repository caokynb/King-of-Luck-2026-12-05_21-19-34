
using UnityEngine;
using UnityEngine.InputSystem;

public class Drag : MonoBehaviour
{
    public Rigidbody2D rb;
    public Transform tf;
    public InputActionAsset inputActions;
    private InputAction moveAction;
    private Vector2 moveInput;
    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveInput*2f;
    }
}
