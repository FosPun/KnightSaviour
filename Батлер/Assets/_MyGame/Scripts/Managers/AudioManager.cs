using System;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;


public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    private GameManager _gameManager;
    
    private GameObject _player;
    private PlayerController _playerController;
    private Unit _unitPlayer;
    
    
    [SerializeField] private AudioSource winSound;
    [SerializeField] private AudioSource loseSound;
    [SerializeField] private AudioSource fightSound;
    [SerializeField] private AudioSource pickUpSound;
    [SerializeField] private AudioSource trapSound;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

    }
    

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeManager();
    }

    private void InitializeManager()
    {
        _gameManager = FindFirstObjectByType<GameManager>();
        _player = GameObject.FindGameObjectWithTag("Player");
        if (_player != null)
        {
            _playerController = _player.GetComponent<PlayerController>();
            _unitPlayer = _player.GetComponent<Unit>();
            
            _playerController.OnLevelEnd += PlayWinSound;
            _playerController.OnEnemyTrigger += PlayFightSound;
            _playerController.OnPickUp += PlayPickUpSound;
            _playerController.OnTrap += PlayTrapSound;
            _unitPlayer.OnDead += PlayLoseSound;
        }

    }

    private void PlayWinSound()
    {
        winSound.Play();
    }

    private void PlayFightSound()
    {
        fightSound.Play();
    }

    private void PlayPickUpSound()
    {
        pickUpSound.Play();
    }
    private void PlayLoseSound()
    {
        loseSound.Play();
    }

    private void PlayTrapSound()
    {
        trapSound.Play();
    }
    private void OnDisable()
    {
        Debug.Log("отписка");
        SceneManager.sceneLoaded -= OnSceneLoaded;
        
        if (_player != null)
        {
            _playerController.OnLevelEnd -= PlayWinSound;
            _playerController.OnEnemyTrigger -= PlayFightSound;
            _playerController.OnPickUp -= PlayPickUpSound;
            _playerController.OnTrap -= PlayTrapSound;
            _unitPlayer.OnDead -= PlayLoseSound;
        }
    }
}
