using UnityEngine;

namespace DunkShot
{
    public class BallController : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private LineRenderer trajectoryLine;

        public Rigidbody2D Rb => rb;

        public void SetKinematic(bool on)
        {
            rb.bodyType = on ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
        }

        public void Stop()
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        public void Launch(Vector2 velocity)
        {
            rb.linearVelocity = velocity;
        }

        public void MoveTo(Vector2 pos)
        {
            rb.position = pos;
        }

        public bool IsSettled()
        {
            return rb.linearVelocity.magnitude < 0.15f
                && Mathf.Abs(rb.angularVelocity) < 0.15f;
        }

        public void ShowTrajectory(Vector3[] points, int count)
        {
            trajectoryLine.positionCount = count;
            for (int i = 0; i < count; i++)
                trajectoryLine.SetPosition(i, points[i]);
        }

        public void HideTrajectory()
        {
            trajectoryLine.positionCount = 0;
        }

        private void FixedUpdate()
        {
            // Rotate ball while flying
            if (rb.linearVelocity.magnitude > 0.1f)
                rb.angularVelocity = -rb.linearVelocity.magnitude * 10f;
        }
    }
}
