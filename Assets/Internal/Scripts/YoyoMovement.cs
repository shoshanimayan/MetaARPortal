using UnityEngine;
using DG.Tweening;
public class YoyoMovement : MonoBehaviour
{
    [SerializeField] private float _distance;
    [SerializeField] private float _duration;
    [SerializeField] private bool _moveY = true;
    


    private void Awake()
    {
        TweenParams tParms = new TweenParams().SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        if (_moveY)
        {
            transform.DOMoveY(_distance, _duration).SetAs(tParms).SetId("yoyo");
        }
        else
        {
            transform.DOMoveX(_distance, _duration).SetAs(tParms).SetId("yoyo");

        }
        
    }
}
