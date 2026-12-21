using UnityEngine;

public class WarpWall : MonoBehaviour
{
    //コピペ用
    public enum BossState
    { 
        Dyrahan,
        Yunicorn
    }
    [SerializeField, Header("どのボスをスポーンさせるか")]
    BossState _bossState = BossState.Dyrahan;
    [SerializeField, Header("どこにスポーンさせるか")]
    DyrahanSpawner _dyrahanSpawner;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PlayerTag"))
        {
            CharacterController chrCtr = other.GetComponent<CharacterController>();
            chrCtr.enabled = false;
            other.gameObject.transform.position = _dyrahanSpawner.transform.position;
            chrCtr.enabled = true;
            _dyrahanSpawner.SetDyrahan();
        }
    }
}
