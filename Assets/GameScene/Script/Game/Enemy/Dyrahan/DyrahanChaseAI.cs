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
            Debug.Log("throw");
            _enemy._attackState = Enemy.AttackState.Attack3;
            GetComponent<AttackAIBase>()?.EnemyAttack().Forget();
            _enemy._throw = false;
        }
    }
}
