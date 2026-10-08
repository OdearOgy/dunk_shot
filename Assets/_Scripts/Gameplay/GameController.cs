using UnityEngine;

namespace DunkShot
{
  public class GameController : MonoBehaviour
  {
    public static GameController Instance { get; private set; }

    [SerializeField] private BallController ball;
    [SerializeField] private Transform hoop;
    [SerializeField] private Transform hoopPivot;
    [SerializeField] private float hoopAimOffset = 0f;
    [SerializeField] private float powerMultiplier = 12f;
    [SerializeField] private float maxPower = 30f;
    [SerializeField] private float minDrag = 0.1f;
    [SerializeField] private float pressRadius = 1.5f;
    [SerializeField] private int trajectoryPoints = 100;
    [SerializeField] private int maxTrajectoryBounces = 3;
    [SerializeField] private float trajectoryBounciness = 0.55f;
    [SerializeField] private LayerMask trajectoryCollisionMask;

    private Camera _cam;
    private bool _aiming;
    private Vector2 _pressWorldPos;
    private Vector2 _pointerWorld;
    private Quaternion _hoopRestRot;
    private Vector3 _hoopPivotWorld;
    private float _ballRadius;
    private float _bounciness;

    private void Awake()
    {
      Instance = this;
      _cam = Camera.main;

      if (InputManager.Instance != null)
      {
        InputManager.Instance.OnPress += HandlePress;
        InputManager.Instance.OnDrag += HandleDrag;
        InputManager.Instance.OnRelease += HandleRelease;
      }
    }

    private void OnDestroy()
    {
      if (InputManager.Instance != null)
      {
        InputManager.Instance.OnPress -= HandlePress;
        InputManager.Instance.OnDrag -= HandleDrag;
        InputManager.Instance.OnRelease -= HandleRelease;
      }
    }

    private void Start()
    {
      _hoopRestRot = hoop.rotation;
      _hoopPivotWorld = hoopPivot != null ? hoopPivot.position : GetHoopTopCenter();
      ball.transform.SetParent(hoop, true);

      CircleCollider2D ballCol = ball.GetComponent<CircleCollider2D>();
      _ballRadius = ballCol.radius * Mathf.Max(ball.transform.lossyScale.x, ball.transform.lossyScale.y);
      _bounciness = ball.Rb.sharedMaterial != null ? ball.Rb.sharedMaterial.bounciness : trajectoryBounciness;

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

    private void HandlePress(Vector2 screenPos)
    {
      if (GameManager.Instance == null || GameManager.Instance.State != GameState.Aiming) return;

      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);
      _pressWorldPos = _pointerWorld;

      if (Vector2.Distance(_pointerWorld, ball.transform.position) > pressRadius) return;

      _aiming = true;
      ball.SetKinematic(true);
      ball.Stop();
    }

    private void HandleDrag(Vector2 screenPos)
    {
      if (!_aiming) return;
      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);
    }

    private void HandleRelease(Vector2 screenPos)
    {
      if (!_aiming) return;
      _aiming = false;
      ball.HideTrajectory();

      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);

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

    private void UpdateAiming()
    {
      Vector2 drag = _pointerWorld - _pressWorldPos;
      float dragDist = drag.magnitude;

      if (dragDist < minDrag)
      {
        ball.HideTrajectory();
        return;
      }

      Vector2 launchDir = -drag / dragDist;

      float aimAngle = Mathf.Atan2(launchDir.y, launchDir.x) * Mathf.Rad2Deg - 90f + hoopAimOffset;
      float targetZ = _hoopRestRot.eulerAngles.z + aimAngle;
      float hoopDelta = Mathf.DeltaAngle(hoop.eulerAngles.z, targetZ);
      hoop.RotateAround(_hoopPivotWorld, Vector3.forward, hoopDelta);

      float power = Mathf.Min(dragDist * powerMultiplier, maxPower);
      Vector2 vel = launchDir * power;
      Vector2 gravity = Physics2D.gravity * ball.Rb.gravityScale;
      float damping = ball.Rb.linearDamping;
      float step = Time.fixedDeltaTime;

      Vector2 pos = ball.Rb.position;
      Vector3[] pts = new Vector3[trajectoryPoints];
      pts[0] = new Vector3(pos.x, pos.y, 0f);
      int count = 1;
      int bounces = 0;

      bool rising = launchDir.y > 0f;

      for (int i = 1; i < trajectoryPoints; i++)
      {
        Vector2 nextVel = vel + gravity * step;
        if (damping > 0f)
          nextVel *= 1f / (1f + damping * step);

        Vector2 delta = nextVel * step;

        RaycastHit2D hit = Physics2D.CircleCast(
          pos,
          _ballRadius,
          delta.normalized,
          delta.magnitude,
          trajectoryCollisionMask);

        bool blocked = hit.collider != null
                    && hit.collider.gameObject != ball.gameObject
                    && hit.fraction > 0.001f
                    && hit.fraction <= 1f
                    && Vector2.Dot(nextVel, hit.normal) < 0f;

        if (blocked)
        {
          Vector2 hitPoint = hit.centroid;
          pts[count++] = new Vector3(hitPoint.x, hitPoint.y, 0f);

          if (bounces >= maxTrajectoryBounces)
            break;

          Vector2 vNormal = Vector2.Dot(nextVel, hit.normal) * hit.normal;
          Vector2 vTangent = nextVel - vNormal;
          vel = vTangent - vNormal * _bounciness;
          pos = hitPoint + hit.normal * 0.01f;
          bounces++;
        }
        else
        {
          pos += delta;
          pts[count++] = new Vector3(pos.x, pos.y, 0f);
          vel = nextVel;
        }

        if (rising && vel.y <= 0f)
          break;

        if (bounces > 0 && vel.magnitude < 0.5f)
          break;
      }

      ball.ShowTrajectory(pts, count);
    }

    private Vector3 GetHoopTopCenter()
    {
      Renderer[] renderers = hoop.GetComponentsInChildren<Renderer>();
      bool has = false;
      Bounds bounds = default;
      for (int i = 0; i < renderers.Length; i++)
      {
        Transform t = renderers[i].transform;
        if (t == ball.transform || t.IsChildOf(ball.transform))
          continue;

        if (!has)
        {
          bounds = renderers[i].bounds;
          has = true;
        }
        else
        {
          bounds.Encapsulate(renderers[i].bounds);
        }
      }

      if (!has)
        return hoop.position;

      return new Vector3(bounds.center.x, bounds.max.y, hoop.position.z);
    }

    public void OnBallScored()
    {
      if (GameManager.Instance.State != GameState.Shooting) return;
      Debug.Log("SCORED");
    }
  }
}
