using UnityEngine;
using UnityEngine.InputSystem;

namespace DunkShot
{
  public class GameController : MonoBehaviour, GameInputActions.IGameplayActions
  {
    public static GameController Instance { get; private set; }

    [SerializeField] private BallController ball;
    [SerializeField] private Transform hoop;
    [SerializeField] private float powerMultiplier = 12f;
    [SerializeField] private float maxPower = 30f;
    [SerializeField] private float minDrag = 0.1f;
    [SerializeField] private int trajectoryPoints = 30;
    [SerializeField] private float trajectoryStep = 0.03f;

    private GameInputActions _input;
    private Camera _cam;
    private bool _aiming;
    private Vector2 _pressWorldPos;
    private Vector2 _pointerWorld;
    private Vector3 _hoopRestPos;
    private Quaternion _hoopRestRot;

    private void Awake()
    {
      Instance = this;
      _cam = Camera.main;
    }

    private void OnEnable()
    {
      _input = new GameInputActions();
      _input.Gameplay.AddCallbacks(this);
      _input.Gameplay.Enable();
    }

    private void OnDisable()
    {
      _input?.Gameplay.RemoveCallbacks(this);
      _input?.Gameplay.Disable();
    }

    private void Start()
    {
      _hoopRestPos = hoop.position;
      _hoopRestRot = hoop.rotation;
      GameManager.Instance.SetState(GameState.IntroDrop);
    }

    private void Update()
    {
      if (GameManager.Instance == null) return;

      switch (GameManager.Instance.State)
      {
        case GameState.IntroDrop:
          if (ball.IsSettled())
            GameManager.Instance.SetState(GameState.Aiming);
          break;

        case GameState.Aiming:
          if (_aiming) UpdateAiming();
          break;

        case GameState.Shooting:
          if (ball.IsSettled())
            GameManager.Instance.SetState(GameState.GameOver);
          break;
      }
    }

    public void OnAim(InputAction.CallbackContext ctx)
    {
      if (!ctx.performed) return;
      _pointerWorld = _cam.ScreenToWorldPoint(ctx.ReadValue<Vector2>());
    }

    public void OnAimRelease(InputAction.CallbackContext ctx)
    {
      if (ctx.started)
      {
        if (GameManager.Instance.State != GameState.Aiming) return;

        Vector2 screenPos = _input.Gameplay.Aim.ReadValue<Vector2>();
        _pointerWorld = _cam.ScreenToWorldPoint(screenPos);
        _pressWorldPos = _pointerWorld;

        if (Vector2.Distance(_pointerWorld, ball.transform.position) > 1.5f) return;

        _aiming = true;
        ball.SetKinematic(true);
        ball.Stop();
      }
      else if (ctx.canceled && _aiming)
      {
        _aiming = false;
        ball.HideTrajectory();
        ResetHoop();

        Vector2 drag = _pointerWorld - _pressWorldPos;
        float dragDist = drag.magnitude;

        if (dragDist < minDrag)
        {
          ball.SetKinematic(false);
          return;
        }

        Vector2 launchDir = -drag / dragDist;
        float power = Mathf.Min(dragDist * powerMultiplier, maxPower);

        GameManager.Instance.SetState(GameState.Shooting);
        ball.SetKinematic(false);
        ball.Launch(launchDir * power);
      }
    }

    private void UpdateAiming()
    {
      Vector2 drag = _pointerWorld - _pressWorldPos;
      float dragDist = drag.magnitude;

      if (dragDist < minDrag)
      {
        ResetHoop();
        ball.HideTrajectory();
        return;
      }

      Vector2 launchDir = -drag / dragDist;

      // Rim opening is local +Y -> aim it along the launch direction,
      // pivoting around the ball so the hoop tilts in place.
      float targetAngle = Mathf.Atan2(launchDir.y, launchDir.x) * Mathf.Rad2Deg - 90f;
      float delta = Mathf.DeltaAngle(hoop.eulerAngles.z, targetAngle);
      hoop.RotateAround(ball.transform.position, Vector3.forward, delta);

      float power = Mathf.Min(dragDist * powerMultiplier, maxPower);
      Vector2 vel = launchDir * power;
      Vector2 gravity = Physics2D.gravity * ball.Rb.gravityScale;
      Vector2 pos = ball.transform.position;

      Vector3[] pts = new Vector3[trajectoryPoints];
      for (int i = 0; i < trajectoryPoints; i++)
      {
        pts[i] = pos;
        pos += vel * trajectoryStep;
        vel += gravity * trajectoryStep;
      }

      ball.ShowTrajectory(pts, trajectoryPoints);
    }

    private void ResetHoop()
    {
      hoop.SetPositionAndRotation(_hoopRestPos, _hoopRestRot);
    }

    public void OnBallScored()
    {
      if (GameManager.Instance.State != GameState.Shooting) return;
      Debug.Log("SCORED");
    }
  }
}
