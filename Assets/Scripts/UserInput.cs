using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class UserInput : MonoBehaviour
{
    public static UserInput Instance;

    public Vector2 MoveInput {get; private set;}
    public bool JumpJustPressed {get; private set;}
    public bool JumpBeingHeld {get; private set;}
    public bool JumpReleased {get; private set;}
    public bool AttackInput {get; private set;}
    public bool InteractInput {get; private set;}
    public bool PauseInput {get; private set;}

    public PlayerInput playerInput {get; private set;}

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;
    private InputAction _interactAction;
    private InputAction _pauseAction;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }

        playerInput = GetComponent<PlayerInput>();
        SetupInputActions();
    }

    void Update()
    {
        UpdateInputs();
    }

    void SetupInputActions()
    {
        _moveAction = playerInput.actions["Move"];
        _jumpAction = playerInput.actions["Jump"];
        _attackAction = playerInput.actions["Attack"];
        _interactAction = playerInput.actions["Interact"];
        _pauseAction = playerInput.actions["Pause"];
    }

    void UpdateInputs()
    {
        MoveInput = _moveAction.ReadValue<Vector2>();
        JumpJustPressed = _jumpAction.WasPressedThisFrame();
        JumpBeingHeld = _jumpAction.IsPressed();
        JumpReleased = _jumpAction.WasReleasedThisFrame();
        AttackInput = _attackAction.WasPressedThisFrame();
        InteractInput = _interactAction.WasPressedThisFrame();
        PauseInput = _pauseAction.WasPressedThisFrame();
    }
}
