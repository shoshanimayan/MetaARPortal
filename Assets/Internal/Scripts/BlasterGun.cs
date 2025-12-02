using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using ScriptableObjects;

public class BlasterGun : MonoBehaviour
{
    [SerializeField] private GameObject _blastPrefab;
    [SerializeField] private GameObject _launchPoint;
    [SerializeField] private GameObject _triggerObject;
    [SerializeField] private float _launchForce = 700;
    [SerializeField] private int _blastPoolSize;
    [SerializeField] private OVRInput.Axis1D _triggerStateButton;
    [SerializeField] private OVRInput.RawButton _shootButton;
    [SerializeField] private AudioLibrary _library;
 
    private List<GameObject> _blasts;
    private int _blastIndex = 0;
    private float _triggerOrigX;
    private float _triggerTargetX=45f;

    private Vector3 _currentAngle;


    private void Awake()
    {
        _triggerOrigX = _triggerObject.transform.position.x;
        _currentAngle = _triggerObject.transform.eulerAngles;

        _blasts = new List<GameObject>();
        for (int i = 0; i < _blastPoolSize; i++)
        {
            var blast = Instantiate(_blastPrefab);
            blast.SetActive(false);
            _blasts.Add(blast);
        }

    }

    private void Update()
    {


        float percent = OVRInput.Get(_triggerStateButton);
        
        _currentAngle = new Vector3(
             Mathf.LerpAngle(_triggerOrigX, _triggerTargetX, percent),
             _currentAngle.y,
             _currentAngle.z);

        _triggerObject.transform.eulerAngles = _currentAngle;

        if (OVRInput.GetDown(_shootButton))
        {
            ShootBlaster();
        }
    }

    private void ShootBlaster()
    {
        if (_blasts.Count == 0)
        {
            return;        
        }

        if (_blastIndex >= _blastPoolSize)
        { 
            _blastIndex = 0;
        }
        Rigidbody rb = _blasts[_blastIndex].GetComponent<Rigidbody>();
        if (rb != null)
        {

            GameObject blast = _blasts[_blastIndex];
            blast.transform.position = _launchPoint.transform.position;
            blast.transform.forward = _launchPoint.transform.forward;
            rb.linearVelocity = Vector3.zero;
            blast.gameObject.SetActive(true);
            rb.AddRelativeForce(0f, 0f, _launchForce);
            _library.PlayAudioEvent("shoot", _launchPoint.transform.position);

        }
        _blastIndex++;
    }
}
