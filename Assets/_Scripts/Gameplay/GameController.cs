using UnityEngine;

namespace DunkShot
{
  public class GameController : MonoBehaviour
  {
    public static GameController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Ball ball;
    [SerializeField] private Transform currentHoop;
    [SerializeField] private GameObject launchCirclePrefab;

    [Header("Aiming")]
    [SerializeField] private float ballHangDistance = 1.2f;
    [SerializeField] private float maxSwingAngle = 75f;
    [SerializeField] private float rotationMultiplier = 2.5f;
    [SerializeField] private float powerMultiplier = 20f;
    [SerializeField] private float inputRadius = 1.5f;

    [Header("Trajectory Preview")]
    [SerializeField] private int trajectoryPoints = 30;
    [SerializeField] private float trajectoryStep = 0.03f;

    private Camera _cam;
    private bool _isDragging;
    private Vector2 _dragStartScreenPos;
    private Vector2 _hoopPosition;
    private float _currentSwingAngle;

    private void Awake()
    {
      if (Instance != null)
      {
        Destroy(gameObject);
        return;
      }
      Instance = this;
      _cam = Camera.main;
    }

    private void Start()
    {
      if (GameManager.Instance == null)
      {
        Debug.LogError("[GameController] GameManager.Instance is null!");
        return;
      }

      if (InputManager.Instance == null)
      {
        Debug.LogError("[GameController] InputManager.Instance is null!");
        return;
      }

      InputManager.Instance.OnPress += HandlePress;
      InputManager.Instance.OnDrag += HandleDrag;
      InputManager.Instance.OnRelease += HandleRelease;

      GameManager.Instance.SetState(GameState.IntroDrop);
      _hoopPosition = currentHoop.position;

      // Place ball hanging from hoop
      ball.SetKinematic(true);
      ball.ResetPhysics();
      // ball.SetPosition(_hoopPosition + Vector2.down * ballHangDistance);
      ball.SetRotation(0f);

      // Drop the ball for intro
      ball.SetKinematic(false);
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

    private void Update()
    {
      if (GameManager.Instance == null) return;

      switch (GameManager.Instance.State)
      {
        case GameState.IntroDrop:
          if (ball.IsSettled())
          {
            GameManager.Instance.SetState(GameState.Aiming);
          }
          break;

        case GameState.Aiming:
          if (_isDragging)
          {
            DrawTrajectory();
          }
          break;

        case GameState.Shooting:
          if (ball.IsResting())
          {
            GameManager.Instance.SetState(GameState.GameOver);
          }
          break;
      }
    }

    private void HandlePress(Vector2 screenPos)
    {
      if (GameManager.Instance.State != GameState.Aiming) return;

      Vector2 worldPos = _cam.ScreenToWorldPoint(screenPos);
      float dist = Vector2.Distance(worldPos, ball.transform.position);

      if (dist <= inputRadius)
      {
        _isDragging = true;
        _dragStartScreenPos = screenPos;
      }
    }

    private void HandleDrag(Vector2 screenPos)
    {
      if (!_isDragging) return;

      Vector2 dragDelta = screenPos - _dragStartScreenPos;

      // Horizontal screen drag rotates the hoop / swings the ball
      float angleDelta = -dragDelta.x * rotationMultiplier * Time.deltaTime;
      _currentSwingAngle += angleDelta;
      _currentSwingAngle = Mathf.Clamp(_currentSwingAngle, -maxSwingAngle, maxSwingAngle);

      // Ball position follows pendulum arc around hoop
      Vector2 ballOffset = Quaternion.Euler(0, 0, _currentSwingAngle) * Vector2.down * ballHangDistance;
      ball.SetPosition(_hoopPosition + ballOffset);
      ball.SetRotation(_currentSwingAngle);

      // Hoop rotates slightly with the swing
      currentHoop.rotation = Quaternion.Euler(0, 0, _currentSwingAngle * 0.25f);
    }

    private void HandleRelease(Vector2 screenPos)
    {
      if (!_isDragging) return;
      _isDragging = false;
      ball.HideTrajectory();

      GameManager.Instance.SetState(GameState.Shooting);
      ball.SetKinematic(false);

      // Slingshot: launch opposite to ball offset (back through the hoop)
      Vector2 ballOffset = (Vector2)ball.transform.position - _hoopPosition;
      Vector2 launchDir = -ballOffset.normalized;
      float power = ballOffset.magnitude * powerMultiplier;

      ball.Launch(launchDir * power);
      ball.SpawnLaunchCircle(launchCirclePrefab);

      _currentSwingAngle = 0f;
    }

    private void DrawTrajectory()
    {
      Vector2 ballOffset = (Vector2)ball.transform.position - _hoopPosition;
      Vector2 launchDir = -ballOffset.normalized;
      float power = ballOffset.magnitude * powerMultiplier;

      Vector2 gravity = Physics2D.gravity * ball.Rb.gravityScale;
      Vector2 vel = launchDir * power;
      Vector2 pos = ball.transform.position;

      Vector3[] points = new Vector3[trajectoryPoints];
      int count = 0;

      for (int i = 0; i < trajectoryPoints; i++)
      {
        points[i] = pos;
        count++;

        pos += vel * trajectoryStep;
        vel += gravity * trajectoryStep;

        // Truncated: stop before apex
        if (vel.y <= 0)
          break;
      }

      ball.ShowTrajectory(points, count);
    }

    public void OnBallScored()
    {
      if (GameManager.Instance.State != GameState.Shooting) return;
      GameManager.Instance.SetState(GameState.Scoring);
      Debug.Log("[GameController] Ball scored!");
      // TODO: add score, spawn next hoop, reset ball to aiming
    }

    public void OnBallMissed()
    {
      if (GameManager.Instance.State == GameState.Shooting)
      {
        GameManager.Instance.SetState(GameState.GameOver);
      }
    }
  }
}
