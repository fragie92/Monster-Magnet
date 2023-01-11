using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class CameraManager : MonoBehaviour
{
    private Vector2 _delta;
    private float _xRotation;
    private bool _isRotating;
    private bool _isBusy;
    public static float currentCamAngle = 45;

    [SerializeField] private float _rotationSpeed = .5f;


    void Awake()
    {
        _xRotation = transform.rotation.eulerAngles.x;
    }

    void LateUpdate()
    {
        currentCamAngle = transform.rotation.eulerAngles.y;

        if (_isRotating)
        {
            transform.Rotate(new Vector3(_xRotation, _delta.x * _rotationSpeed, 0.0f));
            transform.rotation = Quaternion.Euler(_xRotation, transform.rotation.eulerAngles.y, 0.0f);
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        _delta = context.ReadValue<Vector2>();
    }

    public void OnRotate(InputAction.CallbackContext context)
    {
        if (_isBusy) return;

        _isRotating = context.started || context.performed;

        if (context.canceled) 
        {
            _isBusy = true;
            SnappedRotation();
        } 
         
    }

    private void SnappedRotation()
    {
        transform.DORotate(SnappedVector(), 0.5f)
            .SetEase(Ease.OutBounce)
            .OnComplete(() =>
            {
                _isBusy = false;
            });
        
        
    }

    public Vector3 SnappedVector() 
    {
        var _endValue = 0.0f;
        var _currentY = Mathf.Ceil(transform.rotation.eulerAngles.y);

        _endValue = _currentY switch
        {
            >= 0 and <= 90 => 45.0f,
            >= 91 and <= 180 => 135.0f,
            >= 181 and <= 270 => 225.0f,
            _ => 315.0f
        };

        return new Vector3(_xRotation, _endValue, 0.0f);
    }

}
