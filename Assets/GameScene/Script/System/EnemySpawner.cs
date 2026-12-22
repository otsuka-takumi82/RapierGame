using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField,Header("呼び出す敵")] GameObject[] _enemies;
    NomalRoomManager _roomManager;
    private void Start()
    {
        SpawnAllEnemy();
    }
    private void OnEnable()
    {
        if(_roomManager == null)
        {
            _roomManager = FindFirstObjectByType<NomalRoomManager>();
        }
        _roomManager._gameStart += SpawnAllEnemy;
    }
    private void OnDisable()
    {
        _roomManager._gameStart -= SpawnAllEnemy;
    }
    public void SpawnAllEnemy()
    {
        for(int i = 0;i < _enemies.Length; i++)
        {
            if (!_enemies[i].activeSelf)
            {
                _enemies[i].SetActive(true);
            }
        }
    }
}
