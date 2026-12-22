using UnityEngine;

public class NomalRoomManager : MonoBehaviour
{
    public static NomalRoomManager Instance { get;private set; }
    [SerializeField,Header("デュラハン霧")] GameObject _dyrahanFoggy;
    [SerializeField,Header("敵倒し必要量")] int _killNeedEnemy; 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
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
}
