using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private float _minDegree = 0f;
    [SerializeField] private float _maxDegree = 360f;
    
    private Quaternion _initialRotation;
    
    private void Awake()
    {
        _initialRotation = transform.rotation;
    }
    
    public Vector3 GetRandomDirection()
    {
        float degreeOffset = Random.Range(_minDegree, _maxDegree);
        SetRotation(degreeOffset);
        
        return transform.forward;
    }
    
    public void SetRotation(float degrees)
    {
        transform.rotation = _initialRotation * Quaternion.Euler(0f, degrees, 0f);
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }
}
