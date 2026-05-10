using OniricStreams.Core.Player;
using OniricStreams.Core.Primitives;
using OniricStreams.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace OniricStreams.Unity.Player;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Input (New Input System)")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string sprintActionName = "Sprint";

    [Header("Config")]
    [SerializeField] private PlayerMovementConfigSO movementConfig;

    [Header("Presentation (Optional)")]
    [SerializeField] private Animator animator;

    private readonly PlayerMovementState movementState = new();
    private readonly PlayerMovementSystem movementSystem = new();

    private Rigidbody2D rb;
    private InputActionMap playerMap;
    private InputAction moveAction;
    private InputAction sprintAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void OnEnable()
    {
        if (inputActions == null) return;

        playerMap = inputActions.FindActionMap(actionMapName, throwIfNotFound: false);
        if (playerMap == null) return;

        moveAction = playerMap.FindAction(moveActionName, throwIfNotFound: false);
        sprintAction = playerMap.FindAction(sprintActionName, throwIfNotFound: false);

        playerMap.Enable();
    }

    private void OnDisable()
    {
        playerMap?.Disable();
        playerMap = null;
        moveAction = null;
        sprintAction = null;
    }

    private void Update()
    {
        if (movementConfig == null) return;

        var move = moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
        movementState.MoveInput = new Float2(move.x, move.y);
        movementState.IsSprinting = sprintAction != null && sprintAction.IsPressed();
        movementState.UpdateFacingFromMoveInput();

        if (animator != null)
        {
            animator.SetFloat("MoveX", move.x);
            animator.SetFloat("MoveY", move.y);
            animator.SetFloat("Speed", move.sqrMagnitude);
            animator.SetBool("IsSprinting", movementState.IsSprinting);
        }
    }

    private void FixedUpdate()
    {
        if (movementConfig == null) return;

        var vel = movementSystem.ComputeVelocity(movementState, movementConfig);
        rb.linearVelocity = new Vector2(vel.X, vel.Y);
    }
}
