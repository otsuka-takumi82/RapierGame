using Cysharp.Threading.Tasks;
using UnityEngine;

public class DyrahanChaseAI : ChaseAIBase
{
    public override void Out()
    {
        _enemy._enemyAnim.SetBool("Walk", true);
    }
    public override void In()
    {
        _enemy._enemyAnim.SetBool("Walk", false);
        if (!_enemy._throw)
            _enemy._throw = true;
    }
    public override void Over()
    {
        _enemy._enemyAnim.SetBool("Walk", true);
        if (_enemy._throw && _enemy._actionState == Enemy.ActionState.Chase)
        {
            _enemy._attackState = Enemy.AttackState.Attack3;
            GetComponent<AttackAIBase>()?.EnemyAttack().Forget();
            _enemy._throw = false;
        }
    }
    public override void DownTime()
    {
        if (_enemy._actionState == Enemy.ActionState.Down)
        {
            if (_knockBackTime < _knockBackTimeMax && !_enemy._isPaused)
            {
                _knockBackTime += Time.deltaTime;
            }
            else if(_knockBackTime >= _knockBackTimeMax)
            {
                Debug.Log("ku.kuru");
                GetComponent<AttackAIBase>()?.KnockBackExit();
                _enemy.StateReset();
                _knockBackTime = 0;
            }
        }
    }
}
