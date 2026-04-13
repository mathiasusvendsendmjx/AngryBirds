using System;
using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    public float lifetime = 1f;
    
    private float _spawnTime;

    private void Start()
    {
        _spawnTime = Time.time;
    }

    private void Update()
    {
        if (Time.time >= _spawnTime + lifetime)
        {
            Destroy(gameObject);
        }
    }
}