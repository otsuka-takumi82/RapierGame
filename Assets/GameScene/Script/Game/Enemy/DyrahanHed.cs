using UnityEngine;

public class DyrahanHed : MonoBehaviour
{
    [SerializeField] Transform _dyraHand;
    [SerializeField] public float _power;
    [SerializeField] public float _jump;
    GameObject _dyraHed;
    MoveEye _eye;
    public void SetHed()
    {
        _dyraHed = FindChildrenWithTag("Eye");
        _eye = _dyraHed.GetComponent<MoveEye>();
        _dyraHed.transform.SetParent(_dyraHand);
    }
    public void ThrowHed()
    {
        Vector3 eyedir = _dyraHed.transform.forward;
        eyedir.y = 0;
        Rigidbody rb = _dyraHed.GetComponent<Rigidbody>();
        Player player = FindFirstObjectByType<Player>();
        _dyraHed.transform.SetParent(null, true);
        _dyraHed.transform.rotation = Quaternion.LookRotation(eyedir);
        transform.LookAt(player.transform.position);
        rb.isKinematic = false;
        rb.AddForce((transform.forward * _power) + (Vector3.up * _jump), ForceMode.Impulse);
        _eye._eyeState = MoveEye.EyeState.OutHed;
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
