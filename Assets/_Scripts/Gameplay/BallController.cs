using UnityEngine;

namespace DunkShot
{
  public class BallController : MonoBehaviour
  {
    [Header("Input")]
    [SerializeField] private float inputRadius = 1f;
    [SerializeField] private float maxDragDistance = 3f;
    [SerializeField] private float powerMultiplier = 15f;

    [Header("Trajectory Preview")]
    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private int maxTrajectoryPoints = 30;
    [SerializeField] private float trajectoryStepTime = 0.03f;

    [Header("Rotation")]
    [SerializeField] private float rotationMultiplier = 10f;

    [Header("Launch VFX")]
    [SerializeField] private GameObject launchCirclePrefab;

    private Camera _mainCamera;
    private Rigidbody2D _rb;
    private Vector2 _dragStartPos;
    private Vector2 _dragCurrentPos;
    private bool _isDragging;
    private bool _canAim;

    private void Awake()
    {
      _mainCamera = Camera.main;
      _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
      _canAim = false;
    }

    private void Update()
    {
      if (!_canAim)
      {
        if (_rb.linearVelocity.magnitude < 0.15f && Mathf.Abs(_rb.angularVelocity) < 0.15f)
        {
          _canAim = true;
        }
        return;
      }

      HandleAimingInput();
    }

    private void FixedUpdate()
    {
      if (!_canAim) return;

      if (_rb.linearVelocity.magnitude > 0.1f)
      {
        _rb.angularVelocity = -_rb.linearVelocity.magnitude * rotationMultiplier;
      }
    }

    private void HandleAimingInput()
    {
      Vector2 mouseWorld = _mainCamera.ScreenToWorldPoint(Input.mousePosition);

      if (Input.GetMouseButtonDown(0))
      {
        float dist = Vector2.Distance(mouseWorld, _rb.position);
        if (dist <= inputRadius)
        {
          _isDragging = true;
          _dragStartPos = _rb.position;
          _dragCurrentPos = mouseWorld;
        }
      }

      if (_isDragging && Input.GetMouseButton(0))
      {
        Vector2 rawDrag = mouseWorld - _dragStartPos;

        if (rawDrag.magnitude > maxDragDistance)
        {
          rawDrag = rawDrag.normalized * maxDragDistance;
        }

        _dragCurrentPos = _dragStartPos + rawDrag;

        if (rawDrag.magnitude < 0.1f)
        {
          trajectoryLine.positionCount = 0;
          return;
        }

        DrawTrajectory(rawDrag);
      }

      if (_isDragging && Input.GetMouseButtonUp(0))
      {
        _isDragging = false;
        trajectoryLine.positionCount = 0;

        Vector2 dragVector = _dragCurrentPos - _dragStartPos;

        if (dragVector.magnitude < 0.1f)
        {
          return;
        }

        Launch(dragVector);
      }
    }

    private void DrawTrajectory(Vector2 dragVector)
    {
      Vector2 gravity = Physics2D.gravity * _rb.gravityScale;

      Vector2 launchVelocity = -dragVector * powerMultiplier;

      Vector2 pos = _rb.position;
      Vector2 vel = launchVelocity;

      Vector3[] points = new Vector3[maxTrajectoryPoints];
      int pointCount = 0;

      for (int i = 0; i < maxTrajectoryPoints; i++)
      {
        points[i] = pos;
        pointCount++;

        pos += vel * trajectoryStepTime;
        vel += gravity * trajectoryStepTime;

        if (vel.y <= 0)
        {
          break;
        }
      }

      trajectoryLine.positionCount = pointCount;
      for (int i = 0; i < pointCount; i++)
      {
        trajectoryLine.SetPosition(i, points[i]);
      }
    }

    private void Launch(Vector2 dragVector)
    {
      _canAim = false;

      Vector2 launchVelocity = -dragVector * powerMultiplier;
      _rb.linearVelocity = launchVelocity;

      if (launchCirclePrefab != null)
      {
        GameObject circle = Instantiate(launchCirclePrefab, _rb.position, Quaternion.identity);
        Destroy(circle, 0.6f);
      }
    }


    public void ResetToAimingState()
    {
      _rb.linearVelocity = Vector2.zero;
      _rb.angularVelocity = 0f;
      _canAim = true;
    }
  }
}
