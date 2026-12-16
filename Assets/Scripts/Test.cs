using UnityEngine;
using PrimeTween;
public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Tween.PositionX(gameObject.transform, endValue: gameObject.transform.position.x + 1, duration: 1f, cycles: -1, cycleMode: CycleMode.Yoyo, ease: Ease.InOutQuad);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
