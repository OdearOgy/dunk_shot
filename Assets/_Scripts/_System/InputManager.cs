using UnityEngine;
using UnityEngine.InputSystem;

namespace DunkShot
{
  [DefaultExecutionOrder(-90)]
  public class InputManager : MonoBehaviour
  {
        public static InputManager Instance { get; private set; }
        private GameInputActions input;

        public Vector2 PointerScreenPos { get; private set; }
        public bool IsPressed { get; private set; }

        public System.Action<Vector2> OnPress;
        public System.Action<Vector2> OnDrag;
        public System.Action<Vector2> OnRelease;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            input = new GameInputActions();
        }

        private void OnEnable()
        {
            input.Gameplay.Aim.performed += HandleAim;
            input.Gameplay.AimRelease.started += HandlePress;
            input.Gameplay.AimRelease.canceled += HandleRelease;
            input.Enable();
        }

        private void OnDisable()
        {
            input.Gameplay.Aim.performed -= HandleAim;
            input.Gameplay.AimRelease.started -= HandlePress;
            input.Gameplay.AimRelease.canceled -= HandleRelease;
            input.Disable();
        }

        private void HandleAim(InputAction.CallbackContext ctx)
        {
            PointerScreenPos = ctx.ReadValue<Vector2>();
            if (IsPressed)
            {
                OnDrag?.Invoke(PointerScreenPos);
            }
        }

        private void HandlePress(InputAction.CallbackContext ctx)
        {
            IsPressed = true;
            OnPress?.Invoke(PointerScreenPos);
        }

        private void HandleRelease(InputAction.CallbackContext ctx)
        {
            IsPressed = false;
            OnRelease?.Invoke(PointerScreenPos);
        }
    }
}
