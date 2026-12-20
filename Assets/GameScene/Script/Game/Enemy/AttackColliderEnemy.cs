using System.Collections;
using UnityEngine;

public class AttackColliderEnemy : MonoBehaviour
{
    Enemy _enemy;
    AttackAIBase _ai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _enemy = transform.root.GetComponentInChildren<Enemy>();
        _ai = _enemy.GetComponent<AttackAIBase>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Parry"))
        {
            Debug.Log("Parry");
            _ai.KnockBackEnter();
        }
        if (other.gameObject.CompareTag("PlayerTag"))
        {
            other.GetComponent<Player>()?.ModifyHelth(-_enemy._damage[0], 1);
        }
    }
    
}
