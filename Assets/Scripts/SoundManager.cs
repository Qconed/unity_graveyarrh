using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource onDetectionSound;
    public AudioSource onRotateSound;
    
    // Signals subscribing and unsubscribing
    private void OnEnable()
    {
        SkeletonController.watchState += HandleSkeletonState;
        PlayerController.movingState += HandlePlayerMovement;
    }

    private void OnDisable()
    {
        SkeletonController.watchState -= HandleSkeletonState;
        PlayerController.movingState -= HandlePlayerMovement;
    }

    private void HandleSkeletonState(object sender, bool isWatching)
    {
        onRotateSound.Play();
    }
    
    private void HandlePlayerMovement(object sender, bool isMoving)
    {
        // play sound ?
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
