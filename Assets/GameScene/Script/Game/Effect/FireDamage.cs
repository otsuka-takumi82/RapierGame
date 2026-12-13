using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class FireDamage : MonoBehaviour
{
    [SerializeField, Header("ダメージ")] float _damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerTag"))
        {
            Player pl = other.gameObject.GetComponent<Player>();
            pl?.ModifyHelth(-20f);
        }
    }
}
