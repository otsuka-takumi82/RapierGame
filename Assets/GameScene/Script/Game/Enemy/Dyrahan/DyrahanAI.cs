using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DyrahanAI : AttackAIBase
{
    [SerializeField]StayAI _sty;
    [SerializeField]GameObject _eye;
    bool _returnState;
    private void Awake()
    {
    }
    //攻撃の頻度
    public override async UniTask EnemyAttack()
    {
        //await UniTask.WaitUntil(() => _enemy._isAttack[0], cancellationToken: _cts.Token);
        _enemy._enemyAnim.SetBool("Walk", false);
        _anim.SetBool("Stay", false);
        _enemy._actionState = Enemy.ActionState.isAttack;
        if (_enemy._attackState != Enemy.AttackState.Stay && _enemy._attackState != Enemy.AttackState.Attack3)
        {
            _enemy.transform.LookAt(_player.transform.position);
            if (_enemy._attackState == Enemy.AttackState.Attack1)
            {
                _attackEvents[0].Invoke();
                _enemy._attackState = Enemy.AttackState.Attack2;
            }
            else if (_enemy._attackState == Enemy.AttackState.Attack2)
            {
                _attackEvents[1].Invoke();
                int random = Random.Range(0, 3);
                if(random == 0)
                {
                    _enemy._attackState = Enemy.AttackState.Round;
                }
                else if(random == 1)
                {
                    _enemy._attackState = Enemy.AttackState.Stay;
                }
                else if(random == 2)
                {
                    _enemy._attackState = Enemy.AttackState.Attack4;
                }
            }
            else if (_enemy._attackState == Enemy.AttackState.Round)
            {
                _attackEvents[4].Invoke();
                _enemy._attackState = Enemy.AttackState.Stay;
            }
            else if(_enemy._attackState == Enemy.AttackState.Attack4)
            {
                //逆攻撃
                _attackEvents[5].Invoke();
                _enemy._attackState = Enemy.AttackState.Attack5;
            }
            else if(_enemy._attackState == Enemy.AttackState.Attack5)
            {
                //縦攻撃
                _attackEvents[6].Invoke();
                _enemy._attackState = Enemy.AttackState.Stay;
            }
            //await UniTask.WaitForSeconds(waitNum, cancellationToken: _cts.Token);
            //_enemy._actionState = Enemy.ActionState.Chase;
            //_enemy._chaseState = Enemy.ChaseState.GoAttack;
            //EnemyAttack().Forget();
        }
        else if (_enemy._attackState == Enemy.AttackState.Attack3)
        {
            //投げ
            _attackEvents[3].Invoke();
            //await UniTask.WaitForSeconds(3, cancellationToken: _cts.Token);
            //_enemy._actionState = Enemy.ActionState.Chase;
            //_enemy._chaseState = Enemy.ChaseState.GoAttack;
            //_enemy._attackState = Enemy.AttackState.Attack1;
        }
        else if (_enemy._attackState == Enemy.AttackState.Stay)
        {
            //待機
            _enemy._enemyAnim.SetBool("Stay", true);
            _anim.SetBool("Stay", true);
            _sty.enabled = true;
            //await UniTask.WaitForSeconds(3, cancellationToken: _cts.Token);
            //if (TryGetComponent(out NavMeshAgent agent))
            //{
            //    if (agent.enabled == false)
            //        agent.enabled = true;
            //}
            //_enemy._actionState = Enemy.ActionState.Chase;
            //_enemy._chaseState = Enemy.ChaseState.GoAttack;
            //_sty.enabled = false;
            //_enemy._attackState = Enemy.AttackState.Attack1;
            //_enemy._enemyAnim.SetBool("Stay", false);
        }
    }
    //アニメーションで呼ばれる攻撃のメソッド
    #region
    public override void Attack()
    {
        AttackCol(_cts.Token, 0).Forget();
    }
    public void AttackOne()
    {
        AttackCol(_cts.Token, 1).Forget();
    }
    public void AttackTwo()
    {
        //if (_enemy._isAttack[0])
            AttackCol(_cts.Token, 2).Forget();
    }
    public void AttackRush()
    {
        //if (_enemy._isAttack[0])
            AttackCol(_cts.Token, 3).Forget();
    }
    public void AttackRound()
    {
        //if (_enemy._isAttack[0])
            AttackCol(_cts.Token, 4).Forget();
    }
    public void Rush()
    {
        if (_enemy._attackState == Enemy.AttackState.Rush)
        {
            _attackEvents[2].Invoke();
            _enemy._attackState = Enemy.AttackState.Attack1;
        }
    }
    #endregion
    //アニメーション攻撃処理
    #region
    public void ComboAttack()
    {
        _enemy._actionState = Enemy.ActionState.Chase;
        _enemy._chaseState = Enemy.ChaseState.GoAttack;
        EnemyAttack().Forget();
    }
    public void ComboThrow()
    {
        _enemy._actionState = Enemy.ActionState.Chase;
        _enemy._chaseState = Enemy.ChaseState.GoAttack;
        _enemy._attackState = Enemy.AttackState.Attack1;
    }
    public void ComboStay()
    {
        if (TryGetComponent(out NavMeshAgent agent))
        {
            if (agent.enabled == false)
                agent.enabled = true;
        }
        _enemy._actionState = Enemy.ActionState.Chase;
        _enemy._chaseState = Enemy.ChaseState.GoAttack;
        _sty.enabled = false;
        _enemy._attackState = Enemy.AttackState.Attack1;
        _enemy._enemyAnim.SetBool("Stay", false);
        _anim.SetBool("Stay", false);
    }
    #endregion
    public override void Death()
    {
        _eye.transform.SetParent(transform, true);
        _enemy.StateReset();
        _enemy._hpObject.SetActive(false);
    }
    public override void WakeUp()
    {
        //再出現時の処理
        if(_enemy._hpImage == null)
        {
            GameObject canvas = GameObject.FindGameObjectWithTag("Canvas");
            _enemy._hpObject = Instantiate(_enemy._hpObject, canvas.transform);
            ViewBossHpImage viewBossHp = _enemy._hpObject.GetComponent<ViewBossHpImage>();
            _enemy._nameText = viewBossHp._bossName;
            _enemy.TextInName();
            _enemy._hpImage = viewBossHp._hpImage;
        }
        else
        {
            if(!_enemy._hpObject.activeSelf)
            {
                _enemy._hpObject.gameObject.SetActive(true);
            }
        }
        _enemy.ModifyHelth(0);
    }
    public override void KnockBackEnter()
    {
        _anim.SetBool("KnockBack", true);
        _enemy._enemyAnim.SetBool("KnockBack", true);
        _enemy._actionState = Enemy.ActionState.Down;

    }
    public override void KnockBackExit()
    {
        Debug.Log("復帰");
        _anim.SetBool("KnockBack", false);
        _enemy._enemyAnim.SetBool("KnockBack", false);
        _enemy._actionState = Enemy.ActionState.Chase;
        _enemy._chaseState = Enemy.ChaseState.GoAttack;
    }
    public void Parry()
    {
        ParryCol(_cts.Token).Forget();
    }
}
