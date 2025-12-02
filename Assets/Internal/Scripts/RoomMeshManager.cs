using Meta.XR.MRUtilityKit;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEditor;

public class RoomMeshManager : MonoBehaviour
{
    [SerializeField]private Transform _roomMesh;

    [SerializeField] private MRUK _mRUK;
    [SerializeField] private GameManagerScriptableObject _gameManagerScriptableObject;
    [SerializeField] private MRUKAnchor.SceneLabels _spawnLabelsIn;
    [SerializeField] private MRUKAnchor.SceneLabels _spawnLabelsOut;

    private List<Transform> _partsToEffect;
    private List<Transform> _wallParts;
    private MRUKRoom _room;

    private int _trys =1000;


    private void Awake()
    {
        _gameManagerScriptableObject.PhaseChangeEvent.AddListener(PhaseChangeListener);
        _mRUK.RoomCreatedEvent.AddListener(StartMeshProcess);

        _gameManagerScriptableObject.GetFloorPosEvent.AddListener(()=> { _gameManagerScriptableObject.SetSpawnPosition(GetRoomFloorPosition()); });
        _gameManagerScriptableObject.GetOutsidePosEvent.AddListener(() => { _gameManagerScriptableObject.SetSpawnPosition(GetOutsideRoomPosition()); });
        _gameManagerScriptableObject.GetCenterPosEvent.AddListener(() => { _gameManagerScriptableObject.SetSpawnPosition(GetRoomCenter()); });

    }

    private void StartMeshProcess(MRUKRoom room)
    {
        _room = room;
        _gameManagerScriptableObject.OnRoomReady();
        _roomMesh =  _mRUK.GetCurrentRoom().transform;
        _partsToEffect = new List<Transform>();
        _wallParts = new List<Transform>();
        foreach (Transform part in _roomMesh) 
        {
            if (NameCheck(part.name))
            { 
                _partsToEffect.Add(part);
            }
        }
    }

    private Vector3 GetRoomCenter()
    {
        return _room.GetRoomBounds().center;
    
    }

    private Vector3 GetRoomFloorPosition()
    {
        Vector3 outputPos= Vector3.zero;
        Vector3 outputNorm;
        bool posFound = false;
        int trys = 0;
        while (trys < _trys || posFound!= true) {
            trys++;
            posFound =_room.GenerateRandomPositionOnSurface(MRUK.SurfaceType.FACING_UP, .05f, new LabelFilter(_spawnLabelsIn), out outputPos, out outputNorm);
            posFound = _room.IsPositionInRoom(outputPos);
        }
        return outputPos;
    }

    private Vector3 GetOutsideRoomPosition() {

        Vector3 outputPos= Vector3.zero;
        Vector3 outputNorm= Vector3.zero;
        bool posFound = false;
        int trys = 0;
        while (trys < _trys || posFound != true)
        {
            posFound = _room.GenerateRandomPositionOnSurface(MRUK.SurfaceType.VERTICAL, .03f, new LabelFilter(_spawnLabelsOut), out outputPos, out outputNorm);
            trys++;
        }
        if (posFound)
        {
            Vector3 RandomPosOffSet = (outputPos + outputNorm * -0.5f)+ (Vector3.up*1.5f);
            
            return RandomPosOffSet;
        }
        return Vector3.zero;


    }

    private bool NameCheck(string name) {
        return (name =="WALL_FACE" || name =="WINDOW_FRAME" || name =="DOOR_FRAME"|| name =="WALL_ART");
    
    }

  

    private void SetupWallPart(Transform t)
    {
        t.GetComponentInChildren<Collider>().enabled = false;
        t.GetComponentInChildren<MeshRenderer>().enabled = true;
        t.localScale = Vector3.zero;
        _wallParts.Add(t);
    }

    private void ScalePart(Transform t) 
    {
        t.DOScale(Vector3.one, 1f);
        
    }



    private void PhaseChangeListener(int phase)
    {

        if (_partsToEffect == null)
            return;
        if (phase == 2)
        {
           

            foreach (Transform part in _partsToEffect)
            {
               
               SetupWallPart(part);
               
            }
            foreach (Transform part in _wallParts)
            { 
                ScalePart(part);
            }
        }
    
    }
}
