using UnityEngine;
using UnityEngine.Serialization;

public enum GameState {Playing, Victory}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; set; }
    public float pushBackForce = 10f;
    
    private static GameState _currentState = GameState.Playing;
    private bool _isRedLight = false;
    private bool _hasKnockback = false;
    private bool _isPlayerMoving = false;
    [FormerlySerializedAs("VictoryScreen")] public GameObject victoryScreen;
    public AudioSource onDetectionSound;

    public void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    // Signals subscribing and unsubscribing
    private void OnEnable()
    {
        SkeletonController.watchState += HandleSkeletonState;
        PlayerController.movingState += HandlePlayerMovement;
        PlayerController.knockbackState += HandleKnockBackState;
    }

    private void OnDisable()
    {
        SkeletonController.watchState -= HandleSkeletonState;
        PlayerController.movingState -= HandlePlayerMovement;
        PlayerController.knockbackState -= HandleKnockBackState;
    }
    
    // on signal event functions
    private void HandleSkeletonState(object sender, bool isWatching)
    {
        Debug.Log($"do something on skeleton update: {isWatching}");
        _isRedLight = isWatching;
        PunishMovement();
    }

    private void HandleKnockBackState(object sender, bool hasKnockback)
    {
        _hasKnockback = hasKnockback;
    }
    
    private void HandlePlayerMovement(object sender, bool isMoving)
    {
        Debug.Log($" Player is moving ? {isMoving}");
        _isPlayerMoving = isMoving;
    }

    private void PunishMovement()
    {
        if (_isPlayerMoving && _isRedLight && _currentState == GameState.Playing 
            && ! _hasKnockback)
        {
            // fly player backwards
            PlayerController.Instance.AddForce(Vector3.back,pushBackForce);
            onDetectionSound.Play();
        }
    }
    
    public void ChangeState(GameState newState)
    {
        _currentState = newState;
        
        // handling the newState
        switch(_currentState)
        {
            case GameState.Victory: 
                victoryScreen.SetActive(true);
                Debug.Log("YOU WON");
                break;
            case GameState.Playing: 
                victoryScreen.SetActive(false);
                Debug.Log("Setting Back Everything");
                break;
        }
    }
        
    // Update is called once per frame
    void Update()
    {
        PunishMovement();
    }
}
