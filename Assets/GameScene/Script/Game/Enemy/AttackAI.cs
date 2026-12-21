using UnityEngine;
using UnityEngine.Events;
using System.Threading;
using Cysharp.Threading.Tasks;

public class AttackAI : AttackAIBase
{
    public override async UniTask EnemyAttack()
    {
        if(_enemy._chaseState == Enemy.ChaseState.CanAttack)
        {
            _enemy._actionState = Enemy.ActionState.isAttack;
            _enemy.transform.LookAt(_player.transform.position);
            if (_enemy._attackState == Enemy.AttackState.Attack1)
            {
                _attackEvents[0].Invoke();
                _enemy._attackState = Enemy.AttackState.Attack2;
            }
            else if (_enemy._attackState == Enemy.AttackState.Attack2)
            {
                _attackEvents[1].Invoke();
                _enemy._attackState = Enemy.AttackState.Attack1;
            }
        }
    }
    public override void Attack()
    {
        AttackCol(_cts.Token, 0).Forget();
    }
    public void AttackOne()
    {
        AttackCol(_cts.Token, 1).Forget();
    }
    public void ComboAttack()
    {
        _enemy._actionState = Enemy.ActionState.Chase;
        _enemy._chaseState = Enemy.ChaseState.GoAttack;
        EnemyAttack().Forget();
    }
    public override void WakeUp()
    {
        _enemy.TextInName();
        _enemy.ModifyHelth(0);
    }
    public override void Death()
    {
        _enemy.StateReset();
    }
    public override void KnockBackEnter()
    {
        _anim.SetBool("KnockBack",true);
        _enemy._enemyAnim.SetBool("KnockBack",true);
        _enemy._actionState = Enemy.ActionState.Down;
        _enemy._chaseState = Enemy.ChaseState.None;
    }
    public override void KnockBackExit()
    {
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
