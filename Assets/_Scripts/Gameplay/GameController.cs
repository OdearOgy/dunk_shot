using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DunkShot
{
  public class GameController : MonoBehaviour
  {
    public static GameController Instance { get; private set; }

    [SerializeField] private BallController ball;
    [SerializeField] private Transform hoop;
    [SerializeField] private float powerMultiplier = 20f;
    [SerializeField] private float maxPower = 170f;
    [SerializeField] private float minDrag = 0.2f;
    [SerializeField] private float maxDrag = 2.5f;
    [SerializeField] private float pressRadius = 1.5f;
    [SerializeField] private int trajectoryPoints = 100;
    [SerializeField] private float trajectoryDotSpacingPerDrag = 0.2f;
    [SerializeField] private float maxTrajectoryDotSpacing = 0.8f;
    [SerializeField] private int maxTrajectoryBounces = 3;
    [SerializeField] private float trajectoryBounciness = 0.55f;
    [SerializeField] private LayerMask trajectoryCollisionMask;

    [Header("Hoop layout")]
    [SerializeField] private float hoopVerticalSpacing = 2.8f;
    [SerializeField] private float hoopHorizontalOffset = 1.2f;
    [SerializeField] private float firstHoopY = -1.5f;
    [SerializeField] private float hoopAimOffset = 0f;

    [Header("Ball drop")]
    [SerializeField] private float captureTimeout = 1.6f;

    [Header("Ball speed")]
    [Tooltip("Air-time multiplier. 1 = unchanged. Higher values make the ball float longer without changing its reach.")]
    [SerializeField] private float airTimeScale = 1.4f;

    [Header("Camera")]
    [SerializeField] private float cameraLerp = 6f;
    [Tooltip("Hoop index from which the camera starts following the ball.")]
    [SerializeField] private int cameraFollowStartIndex = 3;
    [Tooltip("Smoothing used while following the ball. Lower = more delay.")]
    [SerializeField] private float cameraFollowLerp = 4f;

    private Camera _cam;
    private Transform _boundaries;
    private Transform _floor;
    private Collider2D _floorCollider;
    private Transform _template;
    private HudController _hud;

    private readonly List<HoopController> _hoops = new List<HoopController>();

    private bool _aiming;
    private Vector2 _pressWorldPos;
    private Vector2 _pointerWorld;
    private Vector2 _aimPivot;
    private float _ballRadius;
    private float _bounciness;

    private int _currentIndex;
    private float _shotTimer;
    private float _dropTimer;

    private readonly ScoreSystem _scores = new ScoreSystem();

    private float _camBaseY;
    private float _worldBaseY;
    private float _cameraY;
    private float _targetCameraY;
    private float _baseTargetCameraY;
    private Vector3 _ballSpawnPos;
    private float _speedScale = 1f;
    private bool _followingBall;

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
      GameObject floorGo = GameObject.FindGameObjectWithTag("BOUNDARIES_FLOOR");
      if (floorGo != null)
      {
        _floor = floorGo.transform;
        _floorCollider = floorGo.GetComponent<Collider2D>();
        _boundaries = _floor.parent;
      }

      if (_boundaries != null)
        _worldBaseY = _boundaries.position.y;

      if (_cam != null)
        _camBaseY = _cam.transform.position.y;

      _ballSpawnPos = ball.transform.position;

      CircleCollider2D ballCol = ball.GetComponent<CircleCollider2D>();
      _ballRadius = ballCol.radius * Mathf.Max(ball.transform.lossyScale.x, ball.transform.lossyScale.y);
      _bounciness = ball.Rb.sharedMaterial != null ? ball.Rb.sharedMaterial.bounciness : trajectoryBounciness;

      ApplyAirTimeScale();

      _template = Instantiate(hoop.gameObject).transform;
      _template.name = "HoopTemplate";
      _template.gameObject.SetActive(false);
      if (_template.GetComponent<HoopController>() == null)
        _template.gameObject.AddComponent<HoopController>();

      hoop.gameObject.SetActive(false);

      _hud = GetComponent<HudController>();
      if (_hud == null)
        _hud = gameObject.AddComponent<HudController>();

      _scores.Load();
      StartRun();
    }

    private void ApplyAirTimeScale()
    {
      float scale = Mathf.Max(0.01f, airTimeScale);
      _speedScale = 1f / scale;
      ball.Rb.gravityScale = ball.Rb.gravityScale / (scale * scale);
    }

    private void StartRun()
    {
      StopAllCoroutines();
      ball.transform.SetParent(null, true);

      for (int i = 0; i < _hoops.Count; i++)
      {
        if (_hoops[i] != null)
          Destroy(_hoops[i].gameObject);
      }
      _hoops.Clear();

      _scores.ResetRun();
      _currentIndex = 0;
      _aiming = false;
      _shotTimer = 0f;

      _hud.SetScore(_scores.Score);
      _hud.SetBest(_scores.Best);
      _hud.SetStreak(0);
      _hud.HideGameOver();

      CreateHoop(0, false, false);
      CreateHoop(1, true, true);

      _baseTargetCameraY = _hoops[_currentIndex].MouthWorld.y - firstHoopY;
      _targetCameraY = _baseTargetCameraY;
      _cameraY = _targetCameraY;
      ApplyCamera(_cameraY);

      BeginDrop();
    }

    private Vector2 DesiredMouth(int index)
    {
      int side = (index % 2 == 0) ? -1 : 1;
      return new Vector2(side * hoopHorizontalOffset, firstHoopY + index * hoopVerticalSpacing);
    }

    private HoopController CreateHoop(int index, bool isTarget, bool playPop)
    {
      GameObject go = Instantiate(_template.gameObject);
      go.name = "Hoop_" + index;
      go.SetActive(true);

      HoopController hc = go.GetComponent<HoopController>();
      if (hc == null)
        hc = go.AddComponent<HoopController>();

      Vector2 desired = DesiredMouth(index);
      Vector2 mouthOffset = hc.MouthWorld - (Vector2)go.transform.position;
      go.transform.position = desired - mouthOffset;

      hc.Configure(index, isTarget, this);

      while (_hoops.Count <= index)
        _hoops.Add(null);
      _hoops[index] = hc;

      if (playPop)
        hc.PlaySpawnPop();

      return hc;
    }

    private void AttachBallToCurrent()
    {
      if (_currentIndex < 0 || _currentIndex >= _hoops.Count || _hoops[_currentIndex] == null)
        return;

      ball.transform.SetParent(_hoops[_currentIndex].transform, true);
    }

    private void BeginDrop()
    {
      ResetCurrentHoopRotation();

      AttachBallToCurrent();

      ball.SetKinematic(true);
      ball.Stop();
      ball.HideTrajectory();
      ball.MoveTo(_ballSpawnPos);
      ball.SetKinematic(false);

      _dropTimer = 0f;
      GameManager.Instance?.SetState(GameState.IntroDrop);
    }

    private void CaptureBall()
    {
      ResetCurrentHoopRotation();

      HoopController current = _hoops[_currentIndex];
      AttachBallToCurrent();
      ball.SetKinematic(true);
      ball.Stop();
      ball.MoveTo(current.RestPoint);
    }

    private void ResetCurrentHoopRotation()
    {
      HoopController current = _hoops[_currentIndex];
      if (current != null)
        current.ResetAim();
    }

    private void ApplyCamera(float y)
    {
      if (_cam != null)
      {
        Vector3 p = _cam.transform.position;
        _cam.transform.position = new Vector3(p.x, _camBaseY + y, p.z);
      }

      if (_boundaries != null)
      {
        Vector3 p = _boundaries.position;
        _boundaries.position = new Vector3(p.x, _worldBaseY + y, p.z);
      }
    }

    private void LateUpdate()
    {
      UpdateCameraTarget();

      float lerp = _followingBall ? cameraFollowLerp : cameraLerp;

      if (Mathf.Abs(_cameraY - _targetCameraY) > 0.001f)
      {
        _cameraY = Mathf.Lerp(_cameraY, _targetCameraY, 1f - Mathf.Exp(-lerp * Time.deltaTime));
        ApplyCamera(_cameraY);
      }
    }

    private void UpdateCameraTarget()
    {
      GameState state = GameManager.Instance != null ? GameManager.Instance.State : GameState.Aiming;
      bool ballInMotion = state == GameState.Shooting
                       || state == GameState.Scoring
                       || state == GameState.IntroDrop;

      _followingBall = ballInMotion && _currentIndex >= cameraFollowStartIndex;

      if (_followingBall)
      {
        float ballDelta = ball.Rb.position.y - firstHoopY;
        _targetCameraY = Mathf.Max(ballDelta, _baseTargetCameraY);
      }
      else
      {
        _targetCameraY = _baseTargetCameraY;
      }
    }

    private void Update()
    {
      if (GameManager.Instance == null)
        return;

      switch (GameManager.Instance.State)
      {
        case GameState.IntroDrop:
          UpdateDrop();
          break;

        case GameState.Aiming:
          if (_aiming)
            UpdateAiming();
          break;

        case GameState.Shooting:
          CheckShot();
          break;
      }
    }

    private void UpdateDrop()
    {
      _dropTimer += Time.deltaTime;

      bool reachedHoop = ball.Rb.position.y <= _hoops[_currentIndex].MouthWorld.y
                      && ball.Rb.linearVelocity.y < 0f;

      if (reachedHoop || _dropTimer >= captureTimeout)
      {
        CaptureBall();
        GameManager.Instance.SetState(GameState.Aiming);
      }
    }

    private void CheckShot()
    {
      _shotTimer += Time.deltaTime;

      bool reachedFloor = _floorCollider != null
                        && ball.Rb.position.y - _ballRadius <= _floorCollider.bounds.max.y + 0.05f;

      if (reachedFloor)
      {
        ball.Stop();
        ball.SetKinematic(true);
        OnMiss();
        return;
      }

      if (ball.IsSettled() && ball.Rb.position.y <= _hoops[_currentIndex].MouthWorld.y)
      {
        ResetCurrentHoopRotation();
        _baseTargetCameraY = _hoops[_currentIndex].MouthWorld.y - firstHoopY;
        ball.Stop();
        ball.SetKinematic(true);
        GameManager.Instance.SetState(GameState.Aiming);
      }
    }

    private void OnMiss()
    {
      _scores.RegisterMiss();
      _hud.SetStreak(0);

      if (_currentIndex == 0)
      {
        BeginDrop();
        return;
      }

      GameManager.Instance.SetState(GameState.GameOver);
      SoundManager.Instance?.PlayGameOver();
      _hud.ShowGameOver(_scores.Score, _scores.Best);
    }

    public void OnBallScored(HoopController scoredHoop)
    {
      if (GameManager.Instance == null || GameManager.Instance.State != GameState.Shooting)
        return;

      if (scoredHoop == null || scoredHoop.Index != _currentIndex + 1)
        return;

      GameManager.Instance.SetState(GameState.Scoring);
      StartCoroutine(ScoreRoutine());
    }

    private IEnumerator ScoreRoutine()
    {
      ball.HideTrajectory();

      ScoreResult result = _scores.RegisterMake(ball.TouchedRim, ball.BounceCount);
      Debug.Log($"[Score] rim={ball.TouchedRim} bounces={ball.BounceCount} -> perfect={result.Perfect} +{result.Points} total={result.Total}");

      SoundManager.Instance?.PlayScoreSwish();

      if (result.Perfect)
        SoundManager.Instance?.PlayPerfectStreak(result.PerfectStreak);
      else if (result.BounceCount > 0)
        SoundManager.Instance?.PlayScoreBounce();
      else
        SoundManager.Instance?.PlayScoreSimple();

      _hud.SetScore(result.Total);
      _hud.SetBest(_scores.Best);
      _hud.SetStreak(result.PerfectStreak);
      ShowScoreFeedback(result);

      if (result.NewBest)
        _hud.PlayBestCelebration();

      int scoredIndex = _currentIndex + 1;
      HoopController oldCurrent = _hoops[_currentIndex];

      _currentIndex = scoredIndex;
      HoopController newCurrent = _hoops[_currentIndex];

      ball.transform.SetParent(newCurrent.transform, true);
      newCurrent.SetTarget(false);

      if (oldCurrent != null)
      {
        oldCurrent.GrayOut();
        oldCurrent.Despawn();
      }

      CreateHoop(_currentIndex + 1, true, true);

      _baseTargetCameraY = _hoops[_currentIndex].MouthWorld.y - firstHoopY;

      float timer = 0f;
      while (timer < captureTimeout)
      {
        bool reachedHoop = ball.Rb.position.y <= _hoops[_currentIndex].MouthWorld.y
                        && ball.Rb.linearVelocity.y < 0f;
        if (reachedHoop)
          break;

        timer += Time.deltaTime;
        yield return null;
      }

      CaptureBall();

      if (GameManager.Instance != null && GameManager.Instance.State == GameState.Scoring)
        GameManager.Instance.SetState(GameState.Aiming);
    }

    private void ShowScoreFeedback(ScoreResult result)
    {
      Color gold = new Color(1f, 0.85f, 0.3f, 1f);
      Color orange = new Color(1f, 0.55f, 0.2f, 1f);

      if (result.Perfect && result.BounceCount > 0)
      {
        _hud.ShowFeedback("PERFECT x" + result.PerfectStreak + " + BOUNCES " + result.BounceCount + "  +" + result.Points, gold);
      }
      else if (result.Perfect)
      {
        string label = result.PerfectStreak > 1 ? "PERFECT x" + result.PerfectStreak : "PERFECT";
        _hud.ShowFeedback(label + "  +" + result.Points, gold);
      }
      else if (result.BounceCount > 0)
      {
        _hud.ShowFeedback("BOUNCES " + result.BounceCount + "  +" + result.Points, orange);
      }
      else
      {
        _hud.ShowFeedback("+" + result.Points, Color.white);
      }
    }

    private void HandlePress(Vector2 screenPos)
    {
      if (GameManager.Instance == null)
        return;

      if (GameManager.Instance.State == GameState.GameOver)
      {
        StartRun();
        return;
      }

      if (GameManager.Instance.State != GameState.Aiming)
        return;

      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);
      _pressWorldPos = _pointerWorld;

      if (Vector2.Distance(_pointerWorld, ball.transform.position) > pressRadius)
        return;

      _aiming = true;
      _aimPivot = _hoops[_currentIndex].MouthWorld;
      ball.SetKinematic(true);
      ball.Stop();
    }

    private void HandleDrag(Vector2 screenPos)
    {
      if (!_aiming)
        return;

      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);
    }

    private void HandleRelease(Vector2 screenPos)
    {
      if (!_aiming)
        return;

      _aiming = false;
      ball.HideTrajectory();

      _pointerWorld = _cam.ScreenToWorldPoint(screenPos);

      Vector2 drag = _pointerWorld - _pressWorldPos;
      float rawDrag = drag.magnitude;

      if (rawDrag < minDrag)
      {
        ResetCurrentHoopRotation();
        ball.SetKinematic(false);
        return;
      }

      Vector2 launchDir = -drag / rawDrag;
      float dragDist = Mathf.Min(rawDrag, maxDrag);
      float power = Mathf.Min(dragDist * powerMultiplier, maxPower);

      _shotTimer = 0f;
      ball.ResetContacts();
      ball.IgnoreHoop(_currentIndex >= 0 && _currentIndex < _hoops.Count ? _hoops[_currentIndex] : null);
      GameManager.Instance.SetState(GameState.Shooting);
      ball.SetKinematic(false);
      SoundManager.Instance?.PlayRelease(Mathf.Clamp01(power / maxPower));
      ball.Launch(launchDir * power * _speedScale);
    }

    private void UpdateAiming()
    {
      Vector2 drag = _pointerWorld - _pressWorldPos;
      float rawDrag = drag.magnitude;

      if (rawDrag < minDrag)
      {
        ball.HideTrajectory();
        return;
      }

      Vector2 launchDir = -drag / rawDrag;
      float dragDist = Mathf.Min(rawDrag, maxDrag);

      HoopController current = _hoops[_currentIndex];
      if (current != null)
      {
        float aimAngle = Mathf.Atan2(launchDir.y, launchDir.x) * Mathf.Rad2Deg - 90f + hoopAimOffset;
        current.AimAt(aimAngle, _aimPivot);
      }

      float power = Mathf.Min(dragDist * powerMultiplier, maxPower);
      Vector2 vel = launchDir * power * _speedScale;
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

      float pathLength = 0f;
      for (int i = 1; i < count; i++)
        pathLength += Vector2.Distance(pts[i - 1], pts[i]);

      int dotCount = Mathf.Max(2, ball.TrajectoryDotCount);
      float spacing = Mathf.Min(dragDist * trajectoryDotSpacingPerDrag, maxTrajectoryDotSpacing);
      spacing = Mathf.Min(spacing, pathLength / (dotCount - 1));
      spacing = Mathf.Max(spacing, 0.02f);

      ball.ShowTrajectory(pts, count, spacing);
    }
  }
}
