using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class DyrahanAI : AttackAIBase
{
    //攻撃の頻度
    public override async UniTask EnemyAttack()
    {
        //await UniTask.WaitUntil(() => _enemy._isAttack[0], cancellationToken: _cts.Token);
        Debug.Log("hol");
        if (_enemy._attackState != Enemy.AttackState.Stay)
        {
            if (_enemy._attackState == Enemy.AttackState.Attack1)
            {
                _attackEvents[0].Invoke();
                _enemy._attackState = Enemy.AttackState.Attack2;
            }
            else if (_enemy._attackState == Enemy.AttackState.Attack2)
            {
                _attackEvents[1].Invoke();
                _enemy._attackState = Enemy.AttackState.Stay;
            }
            _enemy._isAttack[1] = true;
            await UniTask.WaitForSeconds(1, cancellationToken: _cts.Token);
            _enemy._isAttack[1] = false;
            EnemyAttack().Forget();
        }
        else
        {
            StayAI sty = GetComponent<StayAI>();
            _enemy._isAttack[1] = true;
            sty.enabled = true;
            await UniTask.WaitForSeconds(3, cancellationToken: _cts.Token);
            sty.enabled = false;
            _enemy._attackState = Enemy.AttackState.Attack1;
            _enemy._isAttack[1] = false;
            _enemy._isAttack[0] = true;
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
        if (_enemy._isAttack[0])
        {
            AttackCol(_cts.Token, 2).Forget();
        }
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
