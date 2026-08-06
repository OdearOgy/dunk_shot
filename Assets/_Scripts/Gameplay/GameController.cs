using UnityEngine;
using UnityEngine.InputSystem;

namespace DunkShot
{
  public class GameController : MonoBehaviour, GameInputActions.IGameplayActions
  {
    public static GameController Instance { get; private set; }

    [Header("Refs")]
    [SerializeField] private Ball ball;

    [Header("Slingshot")]
    [SerializeField] private float powerMultiplier = 18f;
    [SerializeField] private float maxDrag = 3f;
    [SerializeField] private float minDrag = 0.15f;

    [Header("Trajectory")]
    [SerializeField] private int trajectoryPoints = 30;
    [SerializeField] private float trajectoryStep = 0.03f;

    private GameInputActions _input;
    private Camera _cam;
    private bool _isPressing;
    private bool _isAiming;
    private Vector2 _anchorPos;
    private Vector2 _pointerWorldPos;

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
      GameManager.Instance.SetState(GameState.IntroDrop);
    }

    private void Update()
    {
      switch (GameManager.Instance.State)
      {
        case GameState.IntroDrop:
          if (ball.IsSettled())
            GameManager.Instance.SetState(GameState.Aiming);
          break;

        case GameState.Aiming:
          if (_isAiming)
            UpdateAiming();
          break;

        case GameState.Shooting:
          if (ball.IsSettled())
            GameManager.Instance.SetState(GameState.GameOver);
          break;
      }
    }

    // Called whenever pointer moves
    public void OnAim(InputAction.CallbackContext ctx)
    {
      if (!ctx.performed) return;

      Vector2 screenPos = ctx.ReadValue<Vector2>();
      _pointerWorldPos = _cam.ScreenToWorldPoint(screenPos);
    }

    // Called on press (started) and release (canceled)
    public void OnAimRelease(InputAction.CallbackContext ctx)
    {
      if (ctx.started)
      {
        _isPressing = true;
        TryStartAiming();
      }
      else if (ctx.canceled)
      {
        _isPressing = false;
        if (_isAiming)
          EndAiming();
      }
    }

    private void TryStartAiming()
    {
      if (GameManager.Instance.State != GameState.Aiming) return;

      // Must click on or very near the ball
      if (Vector2.Distance(_pointerWorldPos, ball.transform.position) > 1f)
        return;

      _isAiming = true;
      _anchorPos = ball.transform.position;
      ball.SetKinematic(true);
      ball.Stop();
    }

    private void UpdateAiming()
    {
      // Ball follows pointer, clamped by max drag distance from anchor
      Vector2 rawDrag = _pointerWorldPos - _anchorPos;
      if (rawDrag.magnitude > maxDrag)
        rawDrag = rawDrag.normalized * maxDrag;

      ball.MoveTo(_anchorPos + rawDrag);

      // Trajectory is opposite to drag direction (where ball will go)
      Vector2 launchVel = -rawDrag * powerMultiplier;
      DrawTrajectory(launchVel);
    }

    private void EndAiming()
    {
      _isAiming = false;
      ball.HideTrajectory();

      Vector2 drag = (Vector2)ball.transform.position - _anchorPos;

      // Cancel if dragged back to ball (too small)
      if (drag.magnitude < minDrag)
      {
        ball.MoveTo(_anchorPos);
        ball.SetKinematic(false);
        return;
      }

      // Launch opposite to drag
      GameManager.Instance.SetState(GameState.Shooting);
      ball.SetKinematic(false);
      ball.Launch(-drag * powerMultiplier);
    }

    private void DrawTrajectory(Vector2 launchVel)
    {
      Vector2 gravity = Physics2D.gravity * ball.Rb.gravityScale;
      Vector2 pos = ball.transform.position;
      Vector2 vel = launchVel;

      Vector3[] pts = new Vector3[trajectoryPoints];
      int count = 0;

      for (int i = 0; i < trajectoryPoints; i++)
      {
        pts[i] = pos;
        count++;

        pos += vel * trajectoryStep;
        vel += gravity * trajectoryStep;

        // Truncated: stop before apex
        if (vel.y <= 0) break;
      }

      ball.ShowTrajectory(pts, count);
    }

    public void OnBallScored()
    {
      if (GameManager.Instance.State != GameState.Shooting) return;
      Debug.Log("SCORED");
      // TODO: next hoop
    }
  }
}
