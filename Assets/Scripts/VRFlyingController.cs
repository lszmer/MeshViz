using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

/// <summary>
/// VR Flying Controller - Allows flying through the scene using VR controller thumbsticks.
/// Left thumbstick: Move forward/back and left/right relative to head direction.
/// Right thumbstick Y: Move up/down vertically.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class VRFlyingController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second")]
    [SerializeField] private float moveSpeed = 3.0f;
    
    [Tooltip("Vertical movement speed in units per second")]
    [SerializeField] private float verticalSpeed = 2.0f;
    
    [Tooltip("Sprint multiplier when sprint button is held")]
    [SerializeField] private float sprintMultiplier = 2.0f;
    
    [Header("Input Actions")]
    [Tooltip("Input action for horizontal movement (left thumbstick)")]
    [SerializeField] private InputActionProperty moveAction;
    
    [Tooltip("Input action for vertical movement (right thumbstick Y or buttons)")]
    [SerializeField] private InputActionProperty verticalMoveAction;
    
    [Tooltip("Input action for sprint")]
    [SerializeField] private InputActionProperty sprintAction;
    
    [Header("References")]
    [Tooltip("The head camera transform (usually the main camera in VR rig)")]
    [SerializeField] private Transform headCamera;
    
    private CharacterController characterController;
    private Vector2 moveInput;
    private float verticalInput;
    private bool isSprinting;
    
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        
        // Configure CharacterController for flying (no gravity)
        // Note: CharacterController doesn't have a gravity property, but we handle it in movement
        // We'll use Move() which doesn't apply gravity automatically
        
        // If head camera is not assigned, try to find it
        if (headCamera == null)
        {
            // Try to find the main camera
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                headCamera = mainCam.transform;
            }
            else
            {
                // Try to find any camera in children
                headCamera = GetComponentInChildren<Camera>()?.transform;
            }
        }
        
        // Enable input actions
        if (moveAction.action != null)
            moveAction.action.Enable();
        if (verticalMoveAction.action != null)
            verticalMoveAction.action.Enable();
        if (sprintAction.action != null)
            sprintAction.action.Enable();
    }
    
    private void OnEnable()
    {
        if (moveAction.action != null)
            moveAction.action.Enable();
        if (verticalMoveAction.action != null)
            verticalMoveAction.action.Enable();
        if (sprintAction.action != null)
            sprintAction.action.Enable();
    }
    
    private void OnDisable()
    {
        if (moveAction.action != null)
            moveAction.action.Disable();
        if (verticalMoveAction.action != null)
            verticalMoveAction.action.Disable();
        if (sprintAction.action != null)
            sprintAction.action.Disable();
    }
    
    private void Update()
    {
        // Read input
        moveInput = moveAction.action?.ReadValue<Vector2>() ?? Vector2.zero;
        verticalInput = verticalMoveAction.action?.ReadValue<Vector2>().y ?? 0f;
        isSprinting = sprintAction.action?.IsPressed() ?? false;
        
        // Calculate movement
        Vector3 movement = CalculateMovement();
        
        // Apply movement
        if (movement.magnitude > 0.01f)
        {
            characterController.Move(movement * Time.deltaTime);
        }
    }
    
    private Vector3 CalculateMovement()
    {
        if (headCamera == null)
        {
            Debug.LogWarning("VRFlyingController: Head camera not assigned!");
            return Vector3.zero;
        }
        
        // Get head forward and right vectors (flattened to horizontal plane)
        Vector3 headForward = headCamera.forward;
        Vector3 headRight = headCamera.right;
        
        // Remove vertical component for horizontal movement
        headForward.y = 0f;
        headRight.y = 0f;
        headForward.Normalize();
        headRight.Normalize();
        
        // Calculate horizontal movement relative to head direction
        Vector3 horizontalMovement = (headForward * moveInput.y + headRight * moveInput.x) * moveSpeed;
        
        // Calculate vertical movement
        Vector3 verticalMovement = Vector3.up * verticalInput * verticalSpeed;
        
        // Combine movements
        Vector3 totalMovement = horizontalMovement + verticalMovement;
        
        // Apply sprint multiplier
        if (isSprinting)
        {
            totalMovement *= sprintMultiplier;
        }
        
        return totalMovement;
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw movement direction gizmo
        if (headCamera != null && Application.isPlaying)
        {
            Vector3 headForward = headCamera.forward;
            headForward.y = 0f;
            headForward.Normalize();
            
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(transform.position, headForward * 2f);
            
            Gizmos.color = Color.red;
            Vector3 headRight = headCamera.right;
            headRight.y = 0f;
            headRight.Normalize();
            Gizmos.DrawRay(transform.position, headRight * 2f);
        }
    }
}

