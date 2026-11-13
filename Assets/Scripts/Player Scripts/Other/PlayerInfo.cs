using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInfo : MonoBehaviour
{
    private Vector3 _respawnPoint = Vector3.zero;
    private Hook _hookPoint = null;
    
    public Vector3 respawnPoint => _respawnPoint;
    public Hook hookPoint => _hookPoint;

    [SerializeField] private string[] _nonLevels;
    public string lastLevelScene = "";

    public static PlayerInfo Instance { get; private set; }
    private CinemachineVirtualCamera _camera;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    void Start()
    {
        _respawnPoint = transform.position;
        _camera = Camera.main.GetComponentInChildren<CinemachineVirtualCamera>();

        if (_camera is not null) _camera.Follow = transform.Find("Look Target");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _camera = Camera.main.GetComponentInChildren<CinemachineVirtualCamera>();
        if (_camera is not null) _camera.Follow = transform.Find("Look Target");
    }

    public void UpdateRespawn(Vector3 newPoint)
    {
        _respawnPoint = newPoint;
    }

    public void UpdateHook(Hook newPoint)
    {
        if (newPoint is null) {_hookPoint = null; return; }
        if (_hookPoint is null) { _hookPoint = newPoint; return; }
        if (Vector3.Distance(transform.position, _hookPoint.transform.position) 
            > Vector3.Distance(transform.position, newPoint.transform.position))
            _hookPoint = newPoint;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
