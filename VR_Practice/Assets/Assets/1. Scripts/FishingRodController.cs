using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FishingRodController : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable _grabable;
    [SerializeField] private Transform _head;
    [SerializeField] private float _throwSpeed;
    [SerializeField] private Bobber _bobber;

    private Transform _grabControllerTransform;
    private bool _isGrab;
    private bool _canThrow;
    private bool _isCharged;
    private Vector3 _prevPos;
    private Vector3 _velocity;
    
    // ---------- Event Method ----------

    private void Awake() => CacheComponents();

    private void OnEnable() => BindGrabableEvents();
    
    private void OnDisable() => UnbindGrabableEvents();

    private void Update()
    {
        CheckVelocity();
        CheckThrow();
    }

    // ---------- Private Method ----------

    private void CheckVelocity()
    {
        if (!_isGrab) return;
        
        Vector3 _currentPos = _grabControllerTransform.position;
        _velocity = (_currentPos - _prevPos) / Time.deltaTime;
        _prevPos = _currentPos;
    }
    
    private void CheckThrow()
    {
        if(!_isGrab) return;
        
        Vector3 forward = _head.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 toController = _grabControllerTransform.position - _head.position;
        float depth = Vector3.Dot(toController, _head.forward);

        if (depth < 0.1f)
        {
            _isCharged = true;
        }

        float currentSpeed = Vector3.Dot(_velocity, forward);

        if (_isCharged && currentSpeed > _throwSpeed)
        {
            _bobber.Throw(_velocity);
        }
        
        _isCharged = false;
    }
    
    private void CacheComponents()
    {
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
        _isGrab = !_isGrab;

        _grabControllerTransform = args.interactorObject.transform;

        Debug.Log($"현재 Grab상태 : {_isGrab}");
    }
}
