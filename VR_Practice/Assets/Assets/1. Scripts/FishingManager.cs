using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishingManager : MonoBehaviour
{
    [SerializeField] private Bobber _bobber;
    [SerializeField] private Transform _bobberEdge;
    [SerializeField] private List<FishController> _fishes;
    [SerializeField] private float _getFishTime;

    private float _endTime;
    private bool _isSetTime;
    private bool _isCaculatingTime;
    private FishController _currentFish;

    // ---------- Event Method ----------
    
    private void Update()
    {
        CaculateTime();

        if (!_bobber.IsOnWater)
        {
            _isCaculatingTime = false;
        }
        
        if (_isCaculatingTime && Time.time >= _endTime)
        {
            GetFish();
            _isCaculatingTime = false;
        }
    }
    
    // ---------- Private Method ----------

    private void CaculateTime()
    {
        if (_bobber.IsOnWater && !_isSetTime)
        {
            _endTime = Time.time + _getFishTime;
            _isSetTime = true;
            _isCaculatingTime = true;
        }
    }

    private void GetFish()
    {
        int rand = Random.Range(0, _fishes.Count);
        _currentFish = _fishes[rand];
        FishController fish = Instantiate(_fishes[rand], _bobberEdge);
        fish.transform.position = _bobberEdge.position;
        fish.transform.forward = Vector3.up;

        _isSetTime = false;
    }
}
