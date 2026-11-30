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
        _enemy._isAttack[0] = false;
        if (_attackState != AttackState.Stay)
        {
            if (_attackState == AttackState.Attack1)
            {
                _attackEvents[0].Invoke();
                _attackState = AttackState.Attack2;
            }
            else if (_attackState == AttackState.Attack2)
            {
                _attackEvents[1].Invoke();
                _attackState = AttackState.Stay;
            }

            _enemy._isAttack[1] = true;
            await UniTask.WaitForSeconds(1, cancellationToken: _cts.Token);
            _enemy._isAttack[1] = false;
            EnemyAttack().Forget();
            _enemy._isAttack[0] = true;
        }
    }
    //アニメーションで呼ばれる攻撃のメソッド
    public override void Attack()
    {
        if (_enemy._isAttack[0])
        {
            //var ct = this.GetCancellationTokenOnDestroy();
            AttackCol(_cts.Token, 0).Forget();
        }
    }
    public void AttackOne()
    {
        if (_enemy._isAttack[0])
        {
            //var ct = this.GetCancellationTokenOnDestroy();
            AttackCol(_cts.Token, 1).Forget();
        }
    }
    public void AttackTwo()
    {
        if (_enemy._isAttack[0])
        {
            AttackCol(_cts.Token, 2).Forget();
        }
    }
}
