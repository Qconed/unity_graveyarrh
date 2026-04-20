using System;
using UnityEngine;

// Define the Game winning condi
public class Goal : MonoBehaviour
{
    private GameStateManager _gameStateManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameStateManager = GameStateManager.Instance;
    }

    // Update is called once per frame
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
            _gameStateManager.ChangeState(GameState.Victory);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
            _gameStateManager.ChangeState(GameState.Playing);
    }
}
