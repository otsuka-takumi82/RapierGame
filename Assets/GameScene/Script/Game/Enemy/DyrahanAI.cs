using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class DyrahanAI : AttackAIBase
{
    //攻撃の頻度
    public override async UniTask EnemyAttack()
    {
        //await UniTask.WaitUntil(() => _enemy._isAttack[0], cancellationToken: _cts.Token);
        _enemy._enemyAnim.SetBool("Walk", false);
        Debug.Log(false);
        _enemy._actionState = Enemy.ActionState.isAttack;
        float waitNum = 2;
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
                else
                {
                    _enemy._attackState = Enemy.AttackState.Stay;
                }
            }
            else if (_enemy._attackState == Enemy.AttackState.Round)
            {
                _attackEvents[4].Invoke();
                waitNum = 5;
                _enemy._attackState = Enemy.AttackState.Stay;
            }
            await UniTask.WaitForSeconds(waitNum, cancellationToken: _cts.Token);
            _enemy._actionState = Enemy.ActionState.Chase;
            _enemy._chaseState = Enemy.ChaseState.GoAttack;
            EnemyAttack().Forget();
        }
        else if (_enemy._attackState == Enemy.AttackState.Attack3)
        {
            _attackEvents[3].Invoke();
            await UniTask.WaitForSeconds(3, cancellationToken: _cts.Token);
            _enemy._actionState = Enemy.ActionState.Chase;
            _enemy._chaseState = Enemy.ChaseState.GoAttack;
            _enemy._attackState = Enemy.AttackState.Attack1;
        }
        else if (_enemy._attackState == Enemy.AttackState.Stay)
        {
            _enemy._enemyAnim.SetBool("Stay", true);
            StayAI sty = GetComponent<StayAI>();
            sty.enabled = true;
            await UniTask.WaitForSeconds(3, cancellationToken: _cts.Token);
            if (TryGetComponent(out NavMeshAgent agent))
            {
                if (agent.enabled == false)
                    agent.enabled = true;
            }
            _enemy._actionState = Enemy.ActionState.Chase;
            _enemy._chaseState = Enemy.ChaseState.GoAttack;
            sty.enabled = false;
            _enemy._attackState = Enemy.AttackState.Attack1;
            _enemy._enemyAnim.SetBool("Stay", false);
        }
    }
    //アニメーションで呼ばれる攻撃のメソッド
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
}
