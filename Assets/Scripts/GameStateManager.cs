using UnityEngine;

public enum GameState {Playing, Victory}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; set; }
    
    private static GameState _currentState = GameState.Playing;
    public GameObject VictoryScreen;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    public void ChangeState(GameState newState)
    {
        _currentState = newState;
        
        // hanlding the newState
        switch(_currentState)
        {
            case GameState.Victory: 
                VictoryScreen.SetActive(true);
                Debug.Log("YOU WON");
                break;
            case GameState.Playing: 
                VictoryScreen.SetActive(false);
                Debug.Log("Setting Back Everything");
                break;
        }
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
