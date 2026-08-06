using UnityEngine;

namespace DunkShot
{
  public class Ball : MonoBehaviour
  {
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private float settledThreshold = 0.15f;
    [SerializeField] private float restingThreshold = 0.05f;

    public Rigidbody2D Rb => rb;

    public void SetKinematic(bool kinematic)
    {
      rb.bodyType = kinematic ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
    }

    public void ResetPhysics()
    {
      rb.linearVelocity = Vector2.zero;
      rb.angularVelocity = 0f;
    }

    public void Launch(Vector2 velocity)
    {
      rb.linearVelocity = velocity;
    }

    public void SetPosition(Vector2 pos)
    {
      transform.position = pos;
    }

    public void SetRotation(float zAngle)
    {
      transform.rotation = Quaternion.Euler(0, 0, zAngle);
    }

    public bool IsSettled()
    {
      return rb.linearVelocity.magnitude < settledThreshold
          && Mathf.Abs(rb.angularVelocity) < settledThreshold;
    }

    public bool IsResting()
    {
      return rb.linearVelocity.magnitude < restingThreshold
          && Mathf.Abs(rb.angularVelocity) < restingThreshold;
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

    public void SpawnLaunchCircle(GameObject prefab)
    {
      if (prefab != null)
      {
        GameObject circle = Instantiate(prefab, transform.position, Quaternion.identity);
        Destroy(circle, 0.6f);
      }
    }

    private void FixedUpdate()
    {
      // Rotate ball while flying based on speed
      if (!IsSettled() && rb.linearVelocity.magnitude > 0.1f)
      {
        rb.angularVelocity = -rb.linearVelocity.magnitude * 10f;
      }
    }
  }
}
