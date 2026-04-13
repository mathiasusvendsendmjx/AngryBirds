using UnityEngine;

public class Destroyer : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.rigidbody.TryGetComponent(out Destructible destructible))
        {
            destructible.Die();
        }
    }
}
