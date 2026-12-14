using UnityEngine;
using UnityEngine.AI;

public class EnemySpecialAttacks : MonoBehaviour
{
    [SerializeField] public float _power;
    [SerializeField] public float _jump;
    Vector3 _rbVelocitySave;
    Rigidbody _rb;
    Player _player;
    Enemy _enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _player = FindFirstObjectByType<Player>();
        _rb = GetComponent<Rigidbody>();
        _enemy = GetComponent<Enemy>();
    }
    private void OnEnable()
    {
        GameManager.Instance._pauseReseum += PauseReseum;
    }
    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance._pauseReseum -= PauseReseum;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Rush()
    {
        if (TryGetComponent(out NavMeshAgent agent))
            agent.enabled = false;
        if ( _player != null )
        {
            transform.LookAt(_player.transform.position);
            _rb.AddForce((transform.forward * _power) + (Vector3.up * _jump), ForceMode.Impulse);
        }
    }
    public void PauseReseum(bool paused)
    {
        if (_rb != null)
        {
            if (paused)
            {
                _rbVelocitySave = _rb.linearVelocity;
                _rb.Sleep();
            }
            else
            {
                _rb.WakeUp();
                _rb.linearVelocity = _rbVelocitySave;
            }
        }
    }
}
