using UnityEngine;
using UnityEngine.Serialization;

public enum GameState {Playing, Victory}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; set; }
    
    private static GameState _currentState = GameState.Playing;
    [FormerlySerializedAs("VictoryScreen")] public GameObject victoryScreen;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void OnEnable()
    {
        SkeletonController.watchState += HandleSkeletonState;
    }

    private void OnDisable()
    {
        SkeletonController.watchState -= HandleSkeletonState;
    }

    private void HandleSkeletonState(object sender, bool isWatching)
    {
        Debug.Log("do something on skeleton update");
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
        
    }
}
