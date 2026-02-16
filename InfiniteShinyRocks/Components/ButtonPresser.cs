using System;
using UnityEngine;

namespace InfiniteShinyRocks.Components;

public class ButtonPresser : MonoBehaviour
{
    private const float  DebounceTime = 0.5f;
    public        Action OnPress;
    private       float  touchTime;

    private void Awake() => gameObject.SetLayer(UnityLayer.GorillaInteractable);

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Button Collided with: " + other.gameObject.name);
        
        if (Time.time - touchTime < DebounceTime)
            return;

        GorillaTriggerColliderHandIndicator hand = other.GetComponentInParent<GorillaTriggerColliderHandIndicator>();

        if (hand == null)
            return;

        bool isLeft = hand.isLeftHand;

        touchTime = Time.time;

        OnPress?.Invoke();

        GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(67, isLeft, 0.3f);
        GorillaTagger.Instance.StartVibration(isLeft, 0.2f, 0.2f);
    }
}