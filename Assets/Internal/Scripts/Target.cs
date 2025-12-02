using ScriptableObjects;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
public class Target : MonoBehaviour
{
    [SerializeField] private UnityEvent _targetHitEvent;

    [SerializeField] private GameManagerScriptableObject _gameManagerScriptableObject;


    [SerializeField] private int _disablePhase;

    private AudioLibrary _audioLibrary;

    private bool _wasHit = false;

    private void Awake()
    {
        _gameManagerScriptableObject.PhaseChangeEvent.AddListener( OnIncrementPhase);
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.collider.gameObject.tag == "blast" && _wasHit == false)
        {
            _wasHit = true;
            if (_audioLibrary)
            {
                _audioLibrary.PlayAudioEvent("hit", transform.position);
            }
            _gameManagerScriptableObject.IncrementScore();
            _targetHitEvent.Invoke();

        }
    }


    private void OnIncrementPhase(int phase)
    {
        if (phase == _disablePhase)
        { 
            gameObject.SetActive(false);
        }
    }

    public void HideObject() 
    {
        gameObject.SetActive(false);
    }

    public void HideObjectAndParent()
    { 
        transform.parent.gameObject.SetActive(false);
    }

    public void SetAudioLibrary(AudioLibrary audioLibrary)
    {
        _audioLibrary = audioLibrary;
    }

   
    
}
