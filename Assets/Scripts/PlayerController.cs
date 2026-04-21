
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static EventHandler<bool> movingState;
    public static EventHandler<bool> knockbackState;

    private bool _wasMoving;
    private CharacterController _charcontrol;
    private Vector3 _impact = new Vector3(0f,0f,-250f); // create additional vector for knockback, null at beginning
    public float damping = 5.0f; // rate at which impact decelerates
    public float movementThreshold = 0.1f;

    public static PlayerController Instance { get; private set; }
    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    void Start()
    {
        _charcontrol = GetComponent<CharacterController>();
    }

    void Update()
    {
        NotifyMovement();
        ApplyImpact();
    }

    // notify of movement changes
    void NotifyMovement()
    {
        bool isMovingNow = _charcontrol.velocity.magnitude > movementThreshold;
        if (_wasMoving != isMovingNow)
        {
            _wasMoving = isMovingNow;
            movingState?.Invoke(this,isMovingNow);
        }
    }
    
    // apply a force to the character controller movement as an additonal velocity
    public void AddForce(Vector3 direction, float magnitude)
    {
        knockbackState?.Invoke(this,true); // notify of knocback
        direction.Normalize();
        _impact = direction * magnitude;
    }

    void ApplyImpact()
    {
        // apply external forces (for knockback)
        if (_impact.magnitude < 0.2f)
        {
            _impact = Vector3.zero; // when no longer strong enough impact to budge, reset to zero 
            knockbackState?.Invoke(this,false); // notify of end of knocback
            
        }

        // damp the impact progressively (percentage by percentage)
        _impact = Vector3.Lerp(_impact, Vector3.zero, damping * Time.deltaTime); // take the impact value form impact to zero every "damping" frames
    }
    
    public Vector3 GetImpact() => _impact;
}
