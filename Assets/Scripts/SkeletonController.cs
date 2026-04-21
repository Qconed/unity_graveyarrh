using System;
using System.Collections;
using UnityEngine;

public class SkeletonController : MonoBehaviour
{
    public static EventHandler<bool> watchState;
    private static readonly int IsWatchingHash = Animator.StringToHash("isWatching"); // looking up via string names is inefficient, better to look via hashes
    private Animator _animator;
    private bool _isWatching = false;

    public float watchTime = 1.2f; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>(); // from gameobject, grab the animator component
        watchState?.Invoke(this, _isWatching); // check if any listening with ? , then send and take the updated value. "this" is the sender
        StartCoroutine(ToggleKeepWatchRoutine());
    }

    // coroutine to constantly switch between watching and idle
    IEnumerator ToggleKeepWatchRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(watchTime); // set a timer the compiler will automatically come back to (like an oven)

            _isWatching = !_isWatching;
            _animator.SetBool(IsWatchingHash,_isWatching);
            watchState?.Invoke(this,_isWatching); // signal the change to others
        }
    }

    // Update is called once per frame
    // void Update()
    // {
    // if (Keyboard.current.spaceKey.wasPressedThisFrame) // if space key is pressed
    //         _animator.SetBool("isWatching", !_animator.GetBool("isWatching"));
    //     
    // }
}
