using DG.Tweening;
using ScriptableObjects;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TargetManager : MonoBehaviour
{
    [SerializeField] private GameManagerScriptableObject _gameManagerScriptableObject;
    [SerializeField] private AudioLibrary _audioLibrary;
    [SerializeField] private GameObject _head;
    [SerializeField] private GameObject _endObject;
    [SerializeField] private GameObject _tutorialTarget;
    [SerializeField] private GameObject _holeTargetGroup;
    [SerializeField] private GameObject _wallTargetGroup;
    private GameObject[] _holeTargets;
    private GameObject[] _wallTargets;

    private void Awake()
    {
        _gameManagerScriptableObject.OnRoomReadyEvent.AddListener(SetUpTutorialWhenReady);
        _gameManagerScriptableObject.PhaseChangeEvent.AddListener(OnIncrementPhase);
        _gameManagerScriptableObject.SetScore(0);
        _gameManagerScriptableObject.SetPhase(0);
        _endObject.SetActive(false);
        List<GameObject> holeTargets = new List<GameObject> ();
        List<GameObject> wallTargets = new List<GameObject>();

        foreach (Transform child in _holeTargetGroup.transform)
        {
            holeTargets.Add(child.gameObject);
            child.GetComponentInChildren<Target>().SetAudioLibrary(_audioLibrary);

            child.gameObject.SetActive(false);
        }
        foreach (Transform child in _wallTargetGroup.transform)
        { 
            wallTargets.Add(child.gameObject);
            child.GetComponent<Target>().SetAudioLibrary(_audioLibrary);
            child.gameObject.SetActive(false);
        }
        _holeTargets = holeTargets.ToArray ();
        _wallTargets = wallTargets.ToArray ();

    }

    private void SetUpTutorialWhenReady()
    {
        _tutorialTarget.transform.position = _gameManagerScriptableObject.GetNewCenterPos();
        Vector3 targetPos = new Vector3(_head.transform.position.x, _tutorialTarget.transform.position.y, _head.transform.position.z);
        _tutorialTarget.transform.LookAt(targetPos);
        _tutorialTarget.transform.eulerAngles = new Vector3(90, _tutorialTarget.transform.eulerAngles.y + 180, _tutorialTarget.transform.eulerAngles.z);
    }

    private void PlaceOnFloor(Transform toPlace)
    { 

        toPlace.position = _gameManagerScriptableObject.GetNewSpawnPosFloor();
        Vector3 targetPos = new Vector3(_head.transform.position.x, toPlace.position.y, _head.transform.position.z);
        toPlace.LookAt(targetPos);
        toPlace.eulerAngles= new Vector3(toPlace.eulerAngles.x, toPlace.eulerAngles.y + 180, toPlace.eulerAngles.z);
        toPlace.gameObject.SetActive(true);
    
    }

    private void PlaceOutsideWall(Transform toPlace)
    {
        toPlace.transform.position = _gameManagerScriptableObject.GetNewSpawnPosOutside();
        Vector3 targetPos = new Vector3(_head.transform.position.x, toPlace.position.y, _head.transform.position.z);
        toPlace.LookAt(targetPos);
        toPlace.eulerAngles = new Vector3(90, toPlace.eulerAngles.y + 180, toPlace.eulerAngles.z);
        toPlace.gameObject.SetActive(true);
    }

    private void DisableHoleTargets() 
    {
        foreach (var target in _holeTargets)
        {
            target.SetActive(false);
        }
    
    }

    private void DisaableWallTargets() 
    {
        foreach (var target in _wallTargets)
        {
            target.SetActive(true);
        }
    }



    private void StartHoleTargets()
    {
        foreach (var target in _holeTargets)
        {
            PlaceOnFloor(target.transform);           
        }
    }

    private void StartWallTargets()
    {
        foreach (var target in _wallTargets)
        {
            PlaceOutsideWall(target.transform);
        }
    }

    private void EndGame()
    {
        PlayEndClip();
        _endObject.SetActive(true);
    }

    private void OnIncrementPhase(int phase)
    {

        Debug.Log($"debug {phase}");

        switch (phase)
        {
            case 1:
                StartHoleTargets();
                break;
            case 2:
                DG.Tweening.Sequence sequence = DOTween.Sequence().SetDelay(2).OnComplete(() => { StartWallTargets(); });
                 
                
                break;
            case 3:
                EndGame();
                break;
        
        }
    }

    private void PlayEndClip() {
        _audioLibrary.PlayAudioEvent("end", _head.transform.position);
    }
    
}
