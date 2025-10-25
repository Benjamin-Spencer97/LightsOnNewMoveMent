using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class InputManager : MonoBehaviour
{
    private Rigidbody rb;
    private PlayerInput playerInput;

    private InputAction actionSprint;
    private InputAction actionFlashlight;
    private InputAction actionReload;

    public static UnityEvent SprintStart = new UnityEvent();
    public static UnityEvent SprintEnd = new UnityEvent();
    public static UnityEvent Reload = new UnityEvent();
    public static UnityEvent FlashLightChange = new UnityEvent();

    bool usingCamera = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();

        InputSystem_Actions InputSystemActions = new InputSystem_Actions();
        InputSystemActions.Player.MoveView.performed += MovementPerformed;
    }

    private void OnEnable()
    {
        actionSprint = InputSystem.actions.FindAction("Sprint");
        actionSprint.Enable();
        actionFlashlight = InputSystem.actions.FindAction("FlashLight");
        actionFlashlight.Enable();
        actionReload = InputSystem.actions.FindAction("Reload");
        actionReload.Enable();

        actionSprint.performed += ctx => OnSprint(ctx);
        actionSprint.canceled += ctx => OnSprint(ctx);
        actionFlashlight.performed += ctx => OnFlashLight(ctx);
        actionReload.performed += ctx => OnReload(ctx);
    }

    
    private void OnDisable()
    {
        actionSprint.Disable();
        actionFlashlight.Disable();
        actionReload.Disable();

        actionSprint.performed -= ctx => OnSprint(ctx);
        actionSprint.canceled -= ctx => OnSprint(ctx);
        actionFlashlight.performed -= ctx => OnFlashLight(ctx);
        actionReload.performed -= ctx => OnReload(ctx);
    }

    private void MovementPerformed(InputAction.CallbackContext context)
    {
        Debug.Log(context);
    }
    private void OnSprint(InputAction.CallbackContext context)
    {
        if(context.interaction is HoldInteraction)
        {
            SprintStart?.Invoke();
        }
    } 
    private void OnSprintEnd(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            SprintEnd?.Invoke();
        }
    }

    bool multiTapDelay;

    private void OnReload(InputAction.CallbackContext context)
    {
        if(context.interaction is MultiTapInteraction)
        {
            multiTapDelay = false;
            
            Reload?.Invoke();
        }
    }
    private void OnFlashLight(InputAction.CallbackContext context)
    {
        if (multiTapDelay) return;
        StartCoroutine(TapTimeAmount());
    }

    IEnumerator TapTimeAmount()
    {
        multiTapDelay = true;
        yield return new WaitForSeconds(.2f);
        if (multiTapDelay)
        {
            FlashLightChange?.Invoke();
        }
        multiTapDelay = false;
    }
}
