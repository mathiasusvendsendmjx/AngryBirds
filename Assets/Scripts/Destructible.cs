using System;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    public HitStrength requiredHitStrength = HitStrength.Any;
    public float health = 3f;
    public GameObject explosionPrefab;
    public bool logDamageEvents;
    
    public event Action Dead;

    public enum HitStrength
    {
        Any = 0,
        Weak = 1,
        Normal = 3,
        Strong = 8
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        float impactStrenght = other.relativeVelocity.magnitude;
        if (impactStrenght >= (float)requiredHitStrength)
        {
            TakeDamage(impactStrenght);
        }
        else
        {
            if (logDamageEvents) Debug.Log($"Hit strength {impactStrenght} was not sufficient to damage {gameObject.name} (minimum needed: {requiredHitStrength}).");
        }
    }

    public void TakeDamage(float impactStrenght)
    {
        health -= impactStrenght;
        if (logDamageEvents) Debug.Log($"{gameObject.name} took {impactStrenght} damage (new health: {health}).");
        if(health <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
    {
        if(explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        
        Dead?.Invoke();
        Destroy(gameObject);
    }
}