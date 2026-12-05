using Cysharp.Threading.Tasks;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class StayAI : MonoBehaviour
{
    [SerializeField] private Transform targetTransform; // 注視＆公転の中心
    [SerializeField] private float sideSpeed = 2f;
    public Enemy _enemy;
    public ChaseAI _chase;
    private float _currentAngle;
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        _chase = GetComponent<ChaseAI>();
    }

    private void LateUpdate()
    {
        if (targetTransform != null)
        {
            // 3. 位置を確定したあとに targetTransform を注視する
            transform.LookAt(targetTransform);
            transform.localPosition += Vector3.right * sideSpeed * Time.deltaTime;
            if(_enemy._chaseState == Enemy.ChaseState.Apart)
            {
                DyrahanAI dy = default;
                if(dy = GetComponent<DyrahanAI>())
                {
                    _enemy._attackState = Enemy.AttackState.Rush;
                    dy.Rush();
                }
                enabled = false;
            }
        }
    }
}
