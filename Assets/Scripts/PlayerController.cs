
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static EventHandler<bool> movingState;

    private bool _wasMoving; //
    private CharacterController _controller;
    public float movementThreshold = 0.1f;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // notify of movement changes
        bool isMovingNow = _controller.velocity.magnitude > movementThreshold;
        if (_wasMoving != isMovingNow)
        {
            _wasMoving = isMovingNow;
            movingState?.Invoke(this,isMovingNow);
        }
    }
}
