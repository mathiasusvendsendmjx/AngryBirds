using System;
using UnityEngine;

public class Bird : Destructible
{
    public event Action Collided;
    public event Action WentToSleep;
    
    private Vector2 _initialPosition;
    private Rigidbody2D _rigidbody2D;
    private bool _hasCollided;
    private bool _hasGoneToSleep;

    private const float MaxDistance = 1f;
    private const float ForceMultiplier = 1.7f;

    private void Start()
    {
        _initialPosition = transform.position; 
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D _)
    {
        if (!_hasCollided)
        {
            Collided?.Invoke();
            _hasCollided = true;
        }
    }

    public void OnDragStart()
    {
        // Do nothing...
    }

    public void OnDrag(Vector2 worldPos)
    {
        Vector2 dragVector = worldPos-_initialPosition;
        if (dragVector.magnitude > MaxDistance)
        {
            worldPos = _initialPosition + dragVector.normalized * MaxDistance;
        }
        transform.position = worldPos;
    }

    public void OnDragEnd()
    {
        _rigidbody2D.gravityScale = 1f;
        Vector2 force = _initialPosition - (Vector2)transform.position;
        _rigidbody2D.AddForce(force * ForceMultiplier, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (!_hasGoneToSleep &&
            _rigidbody2D.IsSleeping())
        {
            WentToSleep?.Invoke();
            _hasGoneToSleep = true;
        }
    }
}