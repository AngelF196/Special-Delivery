using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager GMInstance {get; private set;}
    
    // [SerializeField] private DialogueController _dialogueController;
    // [SerializeField] private GameObject _player;
    // Fuck the above references, use the Locator instead
    [SerializeField] private BGM _musicManager;
    [SerializeField] private InputActionAsset _playerInputActions;
    private InputActionMap _playerMap;
    private InputActionMap _uiMap;

    public enum SceneTransition
    {
        none, slide, circle  // I dunno, these are random names I just came up with
    }

    // Event
    public UnityEvent<SceneTransition, Vector2> sceneTransition;

    // Ensures that the game manager is a singleton
    void Awake()
    {
        if (GMInstance != null && GMInstance != this)
        {
            Destroy(gameObject);
            return;
        }
        GMInstance = this;

        if (_playerInputActions != null)
        {
            _playerMap = _playerInputActions.FindActionMap("Player");
            _uiMap = _playerInputActions.FindActionMap("UI");
        }
    }

    void Start()
    {
        // I'll figure out something to fill in here, if at all possible
    }

    void Update()
    {
        // Same with down here, I'll think of something. Though if I find them unnecessary, both these empty methods shall be executed
        // (as in erased from this script)
    }

    public void LoadScene(string sceneName, SceneTransition transition = SceneTransition.none, Vector2 position = default)
    {
        if (transition != SceneTransition.none) {
            sceneTransition.Invoke(transition, position);
        }
        SceneManager.LoadScene(sceneName);
    }

    public void EnteredConversation()
    {
        // _playerMap.Disable();
        // _uiMap.Enable();
        // Such a stupid fix, why did this work and not disabling the player input map?
        Locator.Instance.PlayerMove.enabled = false;
        Debug.Log("enteredConversation event invoked");
    }

    public void ExitedConversation()
    {
        // _playerMap.Enable();
        // _uiMap.Disable();
        // I guess I'll just disable player movement until the conversation's finished
        Locator.Instance.PlayerMove.enabled = true;
        Debug.Log("endedConversation event invoked");
    }

    // Event method added to the gamePausedEvent event
    public void GamePaused()
    {
        _musicManager.PauseTransition();
        _playerMap.Disable();
        _uiMap.Enable();

        Time.timeScale = 0.0f;

        Debug.Log("game paused");
    }

    // Event method added to the gameResumedEvent event
    public void GameResumed()
    {
        _musicManager.GameTransition();
        _playerMap.Enable();
        _uiMap.Disable();
        
        Time.timeScale = 1.0f;
        
        Debug.Log("game resumed");
    }
}
