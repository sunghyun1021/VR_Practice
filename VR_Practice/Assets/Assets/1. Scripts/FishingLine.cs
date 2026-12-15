using System;
using UnityEngine;

public class FishingLine : MonoBehaviour
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private Transform _rodTip;
    [SerializeField] private Transform _bobber;

    private void Awake()
    {
        _lineRenderer.positionCount = 2;
    }

    private void LateUpdate()
    {
        _lineRenderer.SetPosition(0, _rodTip.position);
        _lineRenderer.SetPosition(1, _bobber.position);
    }
}
