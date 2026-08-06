using UnityEngine;

namespace DunkShot
{
  public class HoopTrigger : MonoBehaviour
  {
    private void OnTriggerEnter2D(Collider2D other)
    {
      if (!other.CompareTag("BALL")) return;

      Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
      if (rb == null) return;

      // Ball must be moving downward through the net
      if (rb.linearVelocity.y < -0.1f)
      {
        GameController.Instance?.OnBallScored();
      }
    }
  }
}
