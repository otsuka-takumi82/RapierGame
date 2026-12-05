using UnityEngine;
using UnityEngine.AI;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] public float _power;
    [SerializeField] public float _jump;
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
            Debug.Log("Rush");
            transform.LookAt(_player.transform.position);
            _rb.AddForce((transform.forward * _power) + (Vector3.up * _jump), ForceMode.Impulse);
        }
    }
}
