using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField,Header("呼び出す敵")] GameObject[] _enemies;
    private void Start()
    {
        SpawnAllEnemy();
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
