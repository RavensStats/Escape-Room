using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


namespace CharacterScript
{
    [RequireComponent(typeof(CharacterController))]

    public class FPSController : MonoBehaviour
    {
        public float walkingSpeed = 7.5f;
        public float runningSpeed = 11.5f;
        public float jumpSpeed = 8.0f;
        public float gravity = 20.0f;
        public Camera playerCamera;
        public float mouseSensitivity = 0.15f;
        public float lookXLimit = 45.0f;
        public bool requireRightMouseForLook = true;
        public bool showCursorInGame = true;
        public bool confineCursorWhenVisible = true;
        public Transform yawTarget;

        CharacterController characterController;
        Vector3 moveDirection = Vector3.zero;
        float rotationX = 0;
        CursorLockMode currentCursorLockMode;
        bool currentCursorVisible;
        bool wasRightMouseHeldLastFrame;

        [HideInInspector]
        public bool canMove = true;

        void Awake()
        {
            // Script is on the player; camera is a child.
            if (playerCamera == null)
                playerCamera = GetComponentInChildren<Camera>();

            // Always yaw the player object itself.
            yawTarget = transform;
        }

        void OnValidate()
        {
            if (playerCamera == null)
                playerCamera = GetComponentInChildren<Camera>();

            yawTarget = transform;
        }

        void Start()
        {
            characterController = GetComponent<CharacterController>();

            ApplyCursorState(false);
        }

        void ApplyCursorState(bool isRightMouseHeld)
        {
            if (!showCursorInGame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                return;
            }

            bool lockForLook = requireRightMouseForLook && isRightMouseHeld;
            CursorLockMode desiredLockMode;
            if (lockForLook)
            {
                desiredLockMode = CursorLockMode.Locked;
            }
            else
            {
                #if UNITY_EDITOR
                desiredLockMode = CursorLockMode.None;
                #else
                desiredLockMode = confineCursorWhenVisible ? CursorLockMode.Confined : CursorLockMode.None;
                #endif
            }

            bool desiredVisible = !lockForLook;

            if (currentCursorLockMode != desiredLockMode)
            {
                Cursor.lockState = desiredLockMode;
                currentCursorLockMode = desiredLockMode;
            }

            if (currentCursorVisible != desiredVisible)
            {
                Cursor.visible = desiredVisible;
                currentCursorVisible = desiredVisible;
            }
        }

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            Vector2 moveInput = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveInput.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveInput.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput.x -= 1f;
            }
            moveInput = Vector2.ClampMagnitude(moveInput, 1f);

            // We are grounded, so recalculate move direction based on axes
            Vector3 movementFrameForward = yawTarget != null ? yawTarget.forward : transform.forward;
            Vector3 movementFrameRight = yawTarget != null ? yawTarget.right : transform.right;
            movementFrameForward.y = 0f;
            movementFrameRight.y = 0f;
            movementFrameForward.Normalize();
            movementFrameRight.Normalize();

            // Press Left Shift to run
            bool isRunning = keyboard != null && keyboard.leftShiftKey.isPressed;
            float curSpeedX = canMove ? (isRunning ? runningSpeed : walkingSpeed) * moveInput.y : 0;
            float curSpeedY = canMove ? (isRunning ? runningSpeed : walkingSpeed) * moveInput.x : 0;
            float movementDirectionY = moveDirection.y;
            moveDirection = (movementFrameForward * curSpeedX) + (movementFrameRight * curSpeedY);

            bool jumpPressed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
            if (jumpPressed && canMove && characterController.isGrounded)
            {
                moveDirection.y = jumpSpeed;
            }
            else
            {
                moveDirection.y = movementDirectionY;
            }

            // Apply gravity. Gravity is multiplied by deltaTime twice (once here, and once below
            // when the moveDirection is multiplied by deltaTime). This is because gravity should be applied
            // as an acceleration (ms^-2)
            if (!characterController.isGrounded)
            {
                moveDirection.y -= gravity * Time.deltaTime;
            }

            // Move the controller
            characterController.Move(moveDirection * Time.deltaTime);

            // Player and Camera rotation
            bool isRightMouseHeld = mouse != null && mouse.rightButton.isPressed;
            ApplyCursorState(isRightMouseHeld);

            // Skip mouse delta on the frame cursor-lock first activates; delta is unreliable that frame.
            bool justStartedLooking = isRightMouseHeld && !wasRightMouseHeldLastFrame;
            wasRightMouseHeldLastFrame = isRightMouseHeld;

            bool canLook = canMove && (!requireRightMouseForLook || isRightMouseHeld) && !justStartedLooking;
            if (canLook && playerCamera != null && yawTarget != null)
            {
                Vector2 mouseDelta = mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
                float lookDeltaX = mouseDelta.x * mouseSensitivity;
                float lookDeltaY = mouseDelta.y * mouseSensitivity;

                rotationX += -lookDeltaY;
                rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
                playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
                yawTarget.rotation *= Quaternion.Euler(0, lookDeltaX, 0);
            }
        }
    }
}