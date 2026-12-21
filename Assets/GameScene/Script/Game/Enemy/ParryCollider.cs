using UnityEngine;

public class ParryCollider : MonoBehaviour
{
    [SerializeField, Header("入ってなかったら入れる")]Enemy _enemy;
    [SerializeField, Header("入ってなかったら入れる")] AttackAIBase _ai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Parry"))
        {
            _ai.KnockBackEnter();
        }
    }
}
