using UnityEngine;

public class DyrahanHed : MonoBehaviour
{
    [SerializeField] Transform _dyraHand;
    [SerializeField] public float _power;
    [SerializeField] public float _jump;
    GameObject _dyraHed;
    public void SetHed()
    {
        _dyraHed = FindChildrenWithTag("Eye");
        _dyraHed.transform.SetParent(_dyraHand);
    }
    public void ThrowHed()
    {
        Rigidbody rb = _dyraHed.GetComponent<Rigidbody>();
        Player player = FindFirstObjectByType<Player>();
        transform.LookAt(player.transform.position);
        rb.isKinematic = false;
        rb.AddForce((transform.forward * _power) + (Vector3.up * _jump), ForceMode.Impulse);
    }
    public GameObject FindChildrenWithTag(string tagName)
    {
        foreach(Transform children in transform)
        {
            if(children.CompareTag(tagName))
            {
                return children.gameObject;
            }
        }
        return null;
    }
}
