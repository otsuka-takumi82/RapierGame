using UnityEngine;

public class ParryCollider : MonoBehaviour
{
    Enemy _enemy;
    AttackAIBase _ai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _enemy = transform.root.GetComponentInChildren<Enemy>();
        _ai = _enemy.GetComponent<AttackAIBase>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Parry"))
        {
            Debug.Log("Parry");
            _ai.KnockBackEnter();
        }
    }
}
