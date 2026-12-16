using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bobber : MonoBehaviour
{
    [SerializeField] private InputActionReference _returnAction;
    [SerializeField] private LayerMask _waterLayer;
    [SerializeField] private float _throwSpeed;
    [SerializeField] private float _returnSpeed;
    [SerializeField] private Transform _returnPoint;
    [SerializeField] private Transform _bobberBody;
    
    private Rigidbody _rigidbody;
    private Vector3 _onWaterPosition;
    private IEnumerator _returnRoutine;
    private HashSet<GameObject> _waterCollisions = new();
    private bool _isOnWater;
    private bool _isThrown;
    
    public bool IsOnWater => _isOnWater;
    
    // ---------- Event Method ----------

    private void Awake()
    {
        CacheComponents();
        SetReturnPoint();
    }

    private void OnEnable() => BindReturnAction();
    
    private void OnDisable() => UnbindReturnAction();
    
    private void Update()
    {
        transform.up = Vector3.up;
        
        if (_isOnWater)
        {
            transform.position = _onWaterPosition;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"1 << _waterLayer.value : {_waterLayer.value} , collision.gameObject.layer : {1 << collision.gameObject.layer}");
        if ((_waterLayer.value & (1 << collision.gameObject.layer)) == 0)
        {
            Debug.Log("Layer에서 걸림");
            return;
        }
        
        if (_waterCollisions.Contains(collision.gameObject))
        {
            Debug.Log("Hash에서 걸림");
            return;
        }
        
        Debug.Log("넘어옴");
        _waterCollisions.Add(collision.gameObject);
        _isOnWater = true;
        Debug.Log($"물에 닿음 _isOnWater : {_isOnWater}");
        
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.isKinematic = true;
        _rigidbody.useGravity = false;
        
        transform.rotation = Quaternion.Euler(0, 0, 0);
        
        _onWaterPosition = transform.position;
        _bobberBody.up = Vector3.up;
    }

    // ---------- Private Method ----------

    private IEnumerator ReturnRoutine()
    {
        _isOnWater = false;
        _rigidbody.isKinematic = false;
        
        Debug.Log("Return 코루틴 들어옴");
        
        while (Vector3.Distance(transform.position, _returnPoint.position) > 1f)
        {
            transform.position =
                Vector3.MoveTowards(transform.position, _returnPoint.position, _returnSpeed * Time.deltaTime);
            yield return null;
        }
        
        transform.position = _returnPoint.position;
        
        
        _isThrown = false;
        _returnRoutine = null;
        _waterCollisions.Clear();
    }
    
    private void BindReturnAction()
    {
        _returnAction.action.Enable();
        _returnAction.action.performed += Return;
    }
    
    private void UnbindReturnAction()
    {
        _returnAction.action.Disable();
        _returnAction.action.performed -= Return;
    }

    private void Return(InputAction.CallbackContext context)
    {
        if (_returnRoutine == null && _isOnWater)
        {
            _returnRoutine = ReturnRoutine();

            StartCoroutine(_returnRoutine);
        }
    }
    
    private void SetReturnPoint()
    {
        _rigidbody.isKinematic = true;
        _rigidbody.useGravity = false;
        transform.position = _returnPoint.position;
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    
    // ---------- Public Method ----------

    public void Throw(Vector3 direction)
    {
        Debug.Log($"isThrown {_isThrown}");
        if (_isThrown) return;
        
        _isThrown = true;
        _rigidbody.isKinematic = false;
        _rigidbody.useGravity = true;
        _rigidbody.AddForce(direction.normalized * _throwSpeed, ForceMode.Impulse);
    }
}
