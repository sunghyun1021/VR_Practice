using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FishingRodController : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable _grabable;
    [SerializeField] private Transform _rightHand;

    private Rigidbody _rigidbody;
    private bool _isGrab;
    
    // ---------- Event Method ----------

    private void Awake() => CacheComponents();

    private void OnEnable() => BindGrabableEvents();
    
    private void OnDisable() => UnbindGrabableEvents();

    private void Update()
    {
        MoveToHand();
    }

    // ---------- Private Method ----------

    private void MoveToHand()
    {
        if (!_isGrab) return;
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    private void BindGrabableEvents()
    {
        _grabable.selectEntered.AddListener(OnSelectEntered);
    }
    
    private void UnbindGrabableEvents()
    {
        _grabable.selectEntered.RemoveListener(OnSelectEntered);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        _rigidbody.isKinematic = true;
        _isGrab = !_isGrab;

        if (!_isGrab)
        {
            //Transform hand = args.interactableObject.GetAttachTransform(_grabable);
        }
    }
}
