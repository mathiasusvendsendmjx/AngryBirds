using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int birds = 3;
    
    public InputHandling inputHandling;
    public Transform birdPosition;
    public GameObject birdPrefab;
    public TrailDrawer trailDrawer;
    public UI userInterface;
    
    private Rigidbody2D _currentBird;
    private int _pigNumber;
    private float _timeLastBirdShot;
    
    private const float ShotMaxTime = 6f;
    
    private Phase _currentPhase = Phase.Aiming;

    private enum Phase
    {
        Aiming,
        InFlight,
        Over,
    }

    private void Start()
    {
        inputHandling.ShotPerformed += OnShotPerformed;
        SetupPigs();
        BeginPhase(Phase.Aiming);
    }

    private void SetupPigs()
    {
        Pig[] allPigs = FindObjectsByType<Pig>();
        foreach (Pig pig in allPigs)
        {
            pig.Dead += OnPigDead;
        }
        _pigNumber = allPigs.Length;
    }

    private void OnPigDead()
    {
        _pigNumber--;
        if (_pigNumber == 0 &&
            _currentPhase == Phase.Aiming)
        {
            // Game won while aiming
            BeginPhase(Phase.Over);
        }
    }

    private void OnShotPerformed() => BeginPhase(Phase.InFlight);

    private void BeginPhase(Phase newPhase)
    {
        switch (newPhase)
        {
            case Phase.Aiming:
                birds--;
                _currentBird = Instantiate(birdPrefab, birdPosition.position, Quaternion.identity).GetComponent<Rigidbody2D>();
                inputHandling.enabled = true;
                break;
            
            case Phase.InFlight:
                inputHandling.enabled = false;
                _timeLastBirdShot = Time.time;
                if(trailDrawer != null)
                {
                    trailDrawer.ClearTrail();
                    
                    Bird birdScript = _currentBird.GetComponent<Bird>();
                    birdScript.WentToSleep += OnBirdStopped;
                    birdScript.Dead += OnBirdDead;
                    trailDrawer.StartDrawingTrail(birdScript);
                }

                break;
            
            case Phase.Over:
                if(trailDrawer != null) trailDrawer.ClearTrail();
                if(_pigNumber == 0) userInterface.ShowClearedUI();
                else userInterface.ShowFailedUI();
                break;
        }
        
        _currentPhase = newPhase;
    }

    private void OnBirdStopped()
    {
        EndShot(true);
    }

    private void OnBirdDead()
    {
        EndShot(false);
    }

    private void Update()
    {
        switch (_currentPhase)
        {
            case Phase.InFlight:
                if (Time.time > _timeLastBirdShot + ShotMaxTime)
                {
                    EndShot(true);
                }
                break;
        }
    }

    private void EndShot(bool destroyBird)
    {
        if(trailDrawer != null)
        {
            trailDrawer.StopDrawing();
        }

        Bird birdScript = _currentBird.GetComponent<Bird>();
        birdScript.WentToSleep -= OnBirdStopped;
        birdScript.Dead -= OnBirdDead;
        
        if(destroyBird) Destroy(_currentBird.gameObject);

        if (IsLevelOver()) BeginPhase(Phase.Over);
        else BeginPhase(Phase.Aiming);
    }

    private bool IsLevelOver()
    {
        return birds == 0 || _pigNumber == 0;
    }

    private void OnDisable()
    {
        inputHandling.ShotPerformed -= OnShotPerformed;
    }
}
