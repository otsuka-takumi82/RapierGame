using UnityEngine;

public class NomalRoomManager : MonoBehaviour
{
    public static NomalRoomManager Instance { get;private set; }
    [SerializeField,Header("デュラハン霧")] GameObject _dyrahanFoggy;
    [SerializeField,Header("敵倒し必要量")] int _killNeedEnemy; 
    [SerializeField,Header("プレイヤースポーン位置")] Transform _playerSpawn;
    Player _player;
    [HideInInspector] public event System.Action _gameStart;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _player = FindFirstObjectByType<Player>();
    }
    private void Start()
    {
        GameStartInvoke();
    }
    private void OnEnable()
    {
        _gameStart += GameStart;
    }
    private void OnDisable()
    {
        _gameStart -= GameStart;
    }
    public void GameStart()
    {

    }
    public void GameStartInvoke()
    {
        _gameStart.Invoke();
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SpawnFoggy()
    {
        _dyrahanFoggy.SetActive(true);
    }
    public bool TrySpawnFoggy(int killNum)
    {
        if(killNum >= _killNeedEnemy)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void PlayerSpawn()
    {
        if(!_player.gameObject.activeSelf)
        {
            _player.gameObject.SetActive(true);
            CharacterController ctrCtr = _player.gameObject.GetComponent<CharacterController>();
            ctrCtr.enabled = false;
            _player.transform.position = _playerSpawn.position;
            ctrCtr.enabled = true;
        }
    }
}
