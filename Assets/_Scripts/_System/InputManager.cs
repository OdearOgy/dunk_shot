using UnityEngine;
using UnityEngine.InputSystem;


namespace DunkShot
{
  public class InputManager : MonoBehaviour
  {
    public static InputManager Instance { get; private set; }
    private GameInputActions input;

    public System.Action OnAim;
    public System.Action OnAimRelease;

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
      input.Gameplay.AimRelease.performed += HandleAimRelease;
      input.Enable();
    }

    private void OnDisable()
    {
      input.Gameplay.Aim.performed -= HandleAim;
      input.Gameplay.AimRelease.performed -= HandleAimRelease;
      input.Disable();
    }

    private void HandleAim(InputAction.CallbackContext ctx)
    {
      OnAim?.Invoke();
    }

    private void HandleAimRelease(InputAction.CallbackContext ctx)
    {
      OnAimRelease?.Invoke();
    }
  }
}
