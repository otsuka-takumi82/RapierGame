using Cysharp.Threading.Tasks;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class StayAI : MonoBehaviour
{
    [SerializeField] private Transform _targetTransform; // 注視＆公転の中心
    [SerializeField] private float sideSpeed = 2f;
    public Enemy _enemy;
    public ChaseAI _chase;
    private float _currentAngle;
    private void Awake()
    {
        //_enemy = GetComponent<Enemy>();
        //_chase = GetComponent<ChaseAI>();
    }
    private void OnEnable()
    {
        _enemy = GetComponent<Enemy>();
        _chase = GetComponent<ChaseAI>();
        _targetTransform = FindFirstObjectByType<Player>().transform;
    }

    private void LateUpdate()
    {
        if (_targetTransform != null && !_enemy._isPaused)
        {
            Vector3 direction = _targetTransform.position.ChangeVector3(y: 0) - transform.position.ChangeVector3(y: 0);
            Quaternion targetPos = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetPos, 0.01f);
            //transform.LookAt(_targetTransform);
            transform.localPosition += Vector3.right * sideSpeed * Time.deltaTime;
            if(_enemy._chaseState == Enemy.ChaseState.Apart)
            {
                DyrahanAI dy = default;
                if(dy = GetComponent<DyrahanAI>())
                {
                    _enemy._attackState = Enemy.AttackState.Rush;
                    _enemy._enemyAnim.SetBool("Walk", false);
                    _enemy._enemyAnim.SetBool("Stay", false);
                    dy.Rush();
                }
                enabled = false;
            }
        }
    }
}
