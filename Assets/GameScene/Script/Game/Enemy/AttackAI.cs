using UnityEngine;
using UnityEngine.Events;
using System.Threading;
using Cysharp.Threading.Tasks;

public class AttackAI : AttackAIBase
{
    public override async UniTask EnemyAttack()
    {
            //await UniTask.WaitUntil(() => _enemy._isAttack[0], cancellationToken: ct);
            _attackEvents[0].Invoke();
            //_enemy._isAttack[1] = true;
            await UniTask.WaitForSeconds(2f, cancellationToken: _cts.Token);
            //_enemy._isAttack[1] = false;
    }
    public override void Attack()
    {
        //↓_enemy._isAttack[0]
        if (true)
        {
            //var ct = this.GetCancellationTokenOnDestroy();
            AttackCol(_cts.Token).Forget();
        }
    }
}
