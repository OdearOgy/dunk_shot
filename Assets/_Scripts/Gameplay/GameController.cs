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
    [SerializeField] private LayerMask trajectoryCollisionMask;
    [SerializeField] private int maxTrajectoryBounces = 5;

    private GameInputActions _input;
    private Camera _cam;
    private bool _aiming;
    private Vector2 _pressWorldPos;
    private Vector2 _pointerWorld;
    private Vector3 _hoopRestPos;
    private Quaternion _hoopRestRot;
    private float _ballRadius;
    private float _bounciness;
    private Collider2D _leftWall;
    private Collider2D _rightWall;
    private Collider2D _floor;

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

      CircleCollider2D ballCol = ball.GetComponent<CircleCollider2D>();
      _ballRadius = ballCol.radius * Mathf.Max(ball.transform.lossyScale.x, ball.transform.lossyScale.y);
      _bounciness = ball.Rb.sharedMaterial != null ? ball.Rb.sharedMaterial.bounciness : 0.45f;
      _leftWall = FindBoundary("BOUNDARIES_LEFT");
      _rightWall = FindBoundary("BOUNDARIES_RIGHT");
      _floor = FindBoundary("BOUNDARIES_FLOOR");

      GameManager.Instance.SetState(GameState.IntroDrop);
    }

    private static Collider2D FindBoundary(string tag)
    {
      GameObject go = GameObject.FindGameObjectWithTag(tag);
      return go != null ? go.GetComponent<Collider2D>() : null;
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

      float targetAngle = Mathf.Atan2(launchDir.y, launchDir.x) * Mathf.Rad2Deg - 90f;
      float delta = Mathf.DeltaAngle(hoop.eulerAngles.z, targetAngle);
      hoop.RotateAround(ball.transform.position, Vector3.forward, delta);

      float power = Mathf.Min(dragDist * powerMultiplier, maxPower);
      Vector2 vel = launchDir * power;
      Vector2 gravity = Physics2D.gravity * ball.Rb.gravityScale;
      Vector2 pos = ball.transform.position;

      Vector3[] pts = new Vector3[trajectoryPoints];
      pts[0] = ball.transform.position;
      int pointCount = 1;

      int bounceCount = 0;
      for (int i = 1; i < trajectoryPoints; i++)
      {
        Vector2 stepVel = vel * trajectoryStep;
        Vector2 nextPos = pos + stepVel;

        RaycastHit2D hit = Physics2D.CircleCast(
          pos,
          _ballRadius,
          stepVel.normalized,
          stepVel.magnitude,
          trajectoryCollisionMask);

        bool validHit = hit.collider != null
                     && hit.collider.gameObject != ball.gameObject
                     && hit.fraction > 0.001f
                     && hit.fraction <= 1f;

        Vector2 normal = validHit ? hit.normal : Vector2.zero;
        if (validHit && Vector2.Dot(stepVel, normal) > 0f)
          normal = -normal;

        float vn = validHit ? Vector2.Dot(vel, normal) : 0f;
        bool approaching = validHit && vn < 0f;

        if (approaching)
        {
          Vector2 hitPoint = hit.centroid;
          pts[pointCount++] = hitPoint;

          if (bounceCount >= maxTrajectoryBounces)
            break;

          Vector2 vNormal = vn * normal;
          Vector2 vTangent = vel - vNormal;
          vel = vTangent - vNormal * _bounciness;

          pos = hitPoint + normal * 0.01f;
          bounceCount++;
        }
        else
        {
          pos = nextPos;
          pts[pointCount++] = pos;
        }

        vel += gravity * trajectoryStep;

        if (vel.magnitude < 0.3f && pos.y <= ball.transform.position.y)
          break;
      }

      ball.ShowTrajectory(pts, pointCount);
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
