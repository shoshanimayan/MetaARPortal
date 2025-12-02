using System.Linq;
using UnityEngine;
using UnityEngine.Events;



[CreateAssetMenu(fileName = "GameManagerScriptableObject", menuName = "Scriptable Objects/GameManagerScriptableObject")]

public class GameManagerScriptableObject : ScriptableObject
{

    [SerializeField] private int _phase = 0;
    [SerializeField] private int _score = 0;
    [SerializeField] private int[] _phaseChangeScores;
    [SerializeField] private GameObject _targetPrefab;
    [SerializeField] private GameObject _targetHolePrefab;
    private Vector3 _spanwPos;
    public UnityEvent<int> ScoreChangeEvent;
    public UnityEvent<int> PhaseChangeEvent;

    public UnityEvent GetFloorPosEvent;
    public UnityEvent GetOutsidePosEvent;
    public UnityEvent GetCenterPosEvent;
    public UnityEvent OnRoomReadyEvent;


    private void OnEnable()
    {
        if (ScoreChangeEvent == null)
        { 
            ScoreChangeEvent = new UnityEvent<int>();
        }
        if (PhaseChangeEvent == null)
        {
            PhaseChangeEvent = new UnityEvent<int>();
        }
    }

    public void IncrementScore()
    {
        _score ++;
       
        ScoreChangeEvent.Invoke(_score);
        if (_phaseChangeScores.Contains(_score))
        {
            _phase++;
            PhaseChangeEvent.Invoke(_phase);
        }
    }

    public int GetPhase() { return _phase; }
    public int GetScore() { return _score;}

    public void SetScore(int score)
    { 
        _score = score;
    }

    public void SetPhase(int phase) {
        _phase = phase;
    }



    public void SetSpawnPosition(Vector3 position) {
        _spanwPos = position;
    }

    public Vector3 GetNewSpawnPosFloor() {
        GetFloorPosEvent.Invoke();
        return _spanwPos;
    }

    public Vector3 GetNewSpawnPosOutside()
    {
        GetOutsidePosEvent.Invoke();
        return _spanwPos;
    }

    public Vector3 GetNewCenterPos() { 
        GetCenterPosEvent.Invoke();
        return _spanwPos;
    
    }

    public void OnRoomReady()
    { 
        OnRoomReadyEvent.Invoke();
    }

}
