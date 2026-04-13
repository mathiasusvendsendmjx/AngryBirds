using System;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal otherPortal;
    
    private List<Transform> _objectsToIgnore = new List<Transform>();

    public void Ignore(Transform objectToIgnore)
    {
        _objectsToIgnore.Add(objectToIgnore);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Transform otherTransform = other.attachedRigidbody.transform;
        if (_objectsToIgnore.Contains(otherTransform)) return;
        
        if (otherPortal != null)
        {
            otherPortal.Ignore(otherTransform);
            otherTransform.position = otherPortal.transform.position;
        }
        else
        {
            Debug.LogWarning("This portal has no corresponding exit Portal.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Transform otherTransform = other.attachedRigidbody.transform;
        if(_objectsToIgnore.Contains(otherTransform))
        {
            _objectsToIgnore.Remove(otherTransform);
        }
    }
}
