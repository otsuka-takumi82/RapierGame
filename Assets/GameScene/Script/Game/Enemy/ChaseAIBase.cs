using Cysharp.Threading.Tasks;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class ChaseAIBase : MonoBehaviour
{
    [SerializeField, Header("プレイヤーとの距離")] public float[] _distance;
    [HideInInspector] public NavMeshAgent _navAgent;
    [HideInInspector] public Vector3 _agentVelocity;
    [HideInInspector] public Player _player;
    [SerializeField]public float _knockBackTimeMax;
    public float _knockBackTime;
    UIView _ui;
    [HideInInspector]public Enemy _enemy;
    //CancellationTokenSource _cts;
    private void Awake()
    {
        _navAgent = GetComponent<NavMeshAgent>();
        _enemy = GetComponent<Enemy>();
        _player = FindFirstObjectByType<Player>();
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
        if (_enemy._isActive)
        {
            DownTime();
            StateChage();
        }
        else
        {
            DelAgent();
        }
    }
    private void FixedUpdate()
    {
        //if (_enemy._isActive)
        //{
        //    Move();
        //}
    }
    //public void Move()
    //{

    //    Vector3 direction = _player.transform.position.ChangeVector3(y: 0) - transform.position.ChangeVector3(y: 0);
    //    Quaternion targetPos = Quaternion.LookRotation(direction);
    //    float distance = (_player.transform.position - transform.position).magnitude;
    //    if (distance >= _distance)
    //    {
    //        //範囲外
    //        _enemy._isAttack[0] = false;
    //    }
    //    else
    //    {
    //        //範囲内
    //        _enemy._isAttack[0] = true;
    //    }
    //    if (!_enemy._isAttack[1])
    //    {
    //        transform.rotation = Quaternion.Slerp(transform.rotation, targetPos, 0.1f);
    //        transform.position = Vector3.MoveTowards(transform.position, _player.transform.position, _enemy._speed[0] / 100);
    //    }
    //}
    //public void NavMove()
    //{
    //    float distance = (_player.transform.position - transform.position).magnitude;
    //    if (distance >= _distance[0])
    //    {
    //        //範囲外
    //        //_enemy._isAttack[0] = false;
    //        SetAgent(_player.transform.position);
    //    }
    //    else
    //    {
    //        //範囲内
    //        //_enemy._isAttack[0] = true;
    //        if( _enemy._isAttack[0])
    //        {
    //            SetAgent(default);
    //            _enemy._chaseState = Enemy.ChaseState.CanAttack;
    //            GetComponent<AttackAIBase>()?.EnemyAttack();
    //            _enemy._isAttack[0] = false;
    //        }
    //    }
    //    if (distance >= _distance[1])
    //    {
    //        _enemy._chaseState = Enemy.ChaseState.Apart;
    //    }

    //    if (!_enemy._isAttack[1])
    //    {
    //        SetAgent(_player.transform.position);
    //    }
    //    else if( _enemy._isAttack[1])
    //    {
    //        SetAgent(default);
    //    }
    //}
    public void NavMove()
    {
        float distance = (_player.transform.position - transform.position).magnitude;
        if(_enemy._actionState != Enemy.ActionState.Down && 
            _enemy._actionState != Enemy.ActionState.None && 
            _enemy._actionState != Enemy.ActionState.Discove)
        {
            if (_enemy._chaseState == Enemy.ChaseState.GoAttack && _enemy._actionState == Enemy.ActionState.Chase)
            {
                //範囲外
                Out();
                SetAgent(_player.transform.position);
            }
            else if (_enemy._chaseState == Enemy.ChaseState.CanAttack && _enemy._actionState == Enemy.ActionState.Chase)
            {
                //範囲内   
                In();
                DelAgent();
                GetComponent<AttackAIBase>()?.EnemyAttack().Forget();
            }
            else if (_enemy._chaseState == Enemy.ChaseState.Apart)
            {
                //範囲外（長）
                Over();
                DelAgent();
            }
        }
        else if(_enemy._actionState != Enemy.ActionState.Down)
        {

        }
        else if(_enemy._actionState != Enemy.ActionState.Discove)
        {

        }
        else
        {

        }
        
    }
    public void StateChage()
    {
        float distance = (_player.transform.position - transform.position).magnitude;
        if (distance >= _distance[1])
        {
            _enemy._chaseState = Enemy.ChaseState.Apart;
            NavMove();
        }
        else if (distance >= _distance[0])
        {
            //攻撃範囲外
            _enemy._chaseState = Enemy.ChaseState.GoAttack;
            NavMove();
        }
        else if(distance < _distance[0])
        {
            //攻撃範囲内
            _enemy._chaseState = Enemy.ChaseState.CanAttack;
            NavMove();
        }
        
    }
    public void SetAgent(Vector3 chasePos)
    {
        if(_navAgent.enabled != false)
        {
            if (chasePos != null)
                _navAgent.SetDestination(chasePos);
        }
    }
    public void DelAgent()
    {
        if (_navAgent.enabled != false)
        {
            _navAgent.ResetPath();
        }
    }
    public void PauseReseum(bool paused)
    {
        if(_navAgent != null)
        {
            if (paused)
            {
                _agentVelocity = _navAgent.velocity;
                _navAgent.velocity = Vector3.zero;
            }
            else
            {
                _navAgent.velocity = _agentVelocity;
            }
        }
    }
    public virtual void Out()
    {

    }
    public virtual void In()
    {

    }
    public virtual void Over()
    {

    }
    public void DownTime()
    {
        if (_enemy._actionState == Enemy.ActionState.Down)
        {
            if (_knockBackTime < _knockBackTimeMax && !_enemy._isPaused)
            {
                _knockBackTime += Time.deltaTime;
            }
            else if (_knockBackTime >= _knockBackTimeMax)
            {
                GetComponent<AttackAIBase>()?.KnockBackExit();
                _enemy.StateReset();
                _knockBackTime = 0;
            }
        }
    }
}
