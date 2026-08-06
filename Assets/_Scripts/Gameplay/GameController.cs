using UnityEngine;
using UnityEngine.InputSystem;

namespace DunkShot
{
    public class GameController : MonoBehaviour, GameInputActions.IGameplayActions
    {
        public static GameController Instance { get; private set; }

        [Header("Refs")]
        [SerializeField] private BallController ball;
        [SerializeField] private Transform hoop;

        [Header("Launch")]
        [SerializeField] private float powerMultiplier = 15f;
        [SerializeField] private float maxDrag = 10f;

        [Header("Trajectory")]
        [SerializeField] private int trajectoryPoints = 30;
        [SerializeField] private float trajectoryStep = 0.03f;

        private GameInputActions _input;
        private Camera _cam;
        private bool _aiming;
        private Vector2 _dragStart;
        private Vector2 _pointerPos;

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
            _pointerPos = _cam.ScreenToWorldPoint(ctx.ReadValue<Vector2>());
        }

        public void OnAimRelease(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                if (GameManager.Instance.State != GameState.Aiming) return;

                // Read pointer position directly from aim action
                Vector2 screenPos = _input.Gameplay.Aim.ReadValue<Vector2>();
                _pointerPos = _cam.ScreenToWorldPoint(screenPos);

                if (Vector2.Distance(_pointerPos, ball.transform.position) > 1.5f) return;

                _aiming = true;
                _dragStart = ball.transform.position;
                ball.SetKinematic(true);
                ball.Stop();
            }
            else if (ctx.canceled && _aiming)
            {
                _aiming = false;
                ball.HideTrajectory();

                Vector2 drag = _pointerPos - _dragStart;
                if (drag.magnitude < 0.1f)
                {
                    ball.SetKinematic(false);
                    return;
                }

                GameManager.Instance.SetState(GameState.Shooting);
                ball.SetKinematic(false);

                Vector2 dir = (_pointerPos - (Vector2)hoop.position).normalized;
                float power = Mathf.Min(drag.magnitude, maxDrag) * powerMultiplier;
                ball.Launch(dir * power);
            }
        }

        private void UpdateAiming()
        {
            // Ball follows pointer
            ball.MoveTo(_pointerPos);

            // Hoop rotates to face ball
            Vector2 dir = _pointerPos - (Vector2)hoop.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            hoop.rotation = Quaternion.Euler(0, 0, angle);

            // Draw full trajectory
            DrawTrajectory();
        }

        private void DrawTrajectory()
        {
            Vector2 drag = _pointerPos - _dragStart;
            float power = Mathf.Min(drag.magnitude, maxDrag) * powerMultiplier;
            Vector2 dir = (_pointerPos - (Vector2)hoop.position).normalized;

            Vector2 vel = dir * power;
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

        public void OnBallScored()
        {
            if (GameManager.Instance.State != GameState.Shooting) return;
            Debug.Log("SCORED");
        }
    }
}
