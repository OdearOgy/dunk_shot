using UnityEngine;
using UnityEngine.InputSystem;

namespace DunkShot
{
    public class GameController : MonoBehaviour, GameInputActions.IGameplayActions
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

        private GameInputActions _input;
        private Camera _cam;
        private bool _isDragging;
        private Vector2 _dragStartScreenPos;
        private Vector2 _hoopPosition;
        private float _currentSwingAngle;
        private Vector2 _pointerPos;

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

        private void OnEnable()
        {
            _input = new GameInputActions();
            _input.Gameplay.AddCallbacks(this);
            _input.Gameplay.Enable();
        }

        private void OnDisable()
        {
            _input.Gameplay.RemoveCallbacks(this);
            _input.Gameplay.Disable();
        }

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("[GameController] GameManager.Instance is null!");
                return;
            }

            GameManager.Instance.SetState(GameState.IntroDrop);
            _hoopPosition = currentHoop.position;
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;

            switch (GameManager.Instance.State)
            {
                case GameState.IntroDrop:
                    if (ball.IsSettled())
                    {
                        ball.SetKinematic(true);
                        ball.ResetPhysics();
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

        // Input callback: pointer position (called on every pointer move)
        public void OnAim(InputAction.CallbackContext context)
        {
            if (!context.performed) return;

            _pointerPos = context.ReadValue<Vector2>();

            if (_isDragging)
            {
                HandleDrag(_pointerPos);
            }
        }

        // Input callback: press/release (button action)
        public void OnAimRelease(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                HandlePress(_pointerPos);
            }
            else if (context.canceled)
            {
                HandleRelease(_pointerPos);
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
                _currentSwingAngle = 0f;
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
