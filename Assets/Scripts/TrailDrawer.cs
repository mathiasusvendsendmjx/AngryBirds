using UnityEngine;

public class TrailDrawer : MonoBehaviour
{
    public GameObject dotPrefab;

    private bool _isDrawing;
    private Bird _trackedBird;
    private Transform _dotsContainer;
    private Vector2 _lastDotPosition;
    
    private const float SegmentLength = 0.5f;

    public void StartDrawingTrail(Bird bird)
    {
        _isDrawing = true;
        _trackedBird = bird;
        _trackedBird.Collided += StopDrawing;
        if(_dotsContainer != null) Destroy(_dotsContainer.gameObject);
        _dotsContainer = new GameObject("DotsContainer").transform;
    }

    private void LateUpdate()
    {
        if (!_isDrawing) return;
            
        Vector2 birdPosition = _trackedBird.transform.position;
        if ((_lastDotPosition - birdPosition).magnitude > SegmentLength)
        {
            Instantiate(dotPrefab, birdPosition, Quaternion.identity, new InstantiateParameters { parent = _dotsContainer});
            _lastDotPosition = birdPosition;
        }
    }

    public void StopDrawing()
    {
        if(!_isDrawing) return;
         
        _isDrawing = false;
        _trackedBird.Collided -= StopDrawing;
        _trackedBird = null;
    }

    public void ClearTrail()
    {
        if(_dotsContainer != null) Destroy(_dotsContainer.gameObject);
    }
}