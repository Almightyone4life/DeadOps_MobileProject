using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("Depedencies")]
    [SerializeField] private Unit _playerUnitPrefab;
    [SerializeField] private Transform _playerUnitSpawnLocation;
    [SerializeField] private UnitSpawner _unitSpawner;
    [SerializeField] private InputBroadcaster _input;
    [SerializeField] private float _timeToWin = 30;
    [SerializeField] AudioClip _winSFX;
    public float ElapsedTime { get; private set; }

    public bool HasWon { get; private set; }

    public UnityEvent OnWin;
    public UnityEvent OnLose;

    public Unit PlayerUnitPrefab => _playerUnitPrefab;
    public Transform PlayerUnitSpawnLocation => _playerUnitSpawnLocation;
    public UnitSpawner UnitSpawner => _unitSpawner;
    public InputBroadcaster Input => _input;

    private void Start()
    {
        //reset elapsed time
        ElapsedTime = 0;
        HasWon = false;
    }

    public void ReloadLevel()
    {
        int currentScceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScceneIndex);
    }

    private void Update()
    {
        ElapsedTime += Time.deltaTime;

        // Check if the player has won
        if (ElapsedTime >= _timeToWin
            && HasWon == false)
        {
            // Player has won, you can trigger a win event or load a win scene here
            EnterWinState();
        }
    }

    public void EnterWinState()
    {
        // Implement your win state logic here
        HasWon = true;
        AudioSource audioSource = AudioHelper.PlayClip2D(_winSFX, 1);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        Debug.Log("Win!");
        OnWin?.Invoke();
    }

    public void EnterLoseState()
    {
        // Implement your lose state logic here
        Debug.Log("Lose!");
        OnLose?.Invoke();
    }
}
