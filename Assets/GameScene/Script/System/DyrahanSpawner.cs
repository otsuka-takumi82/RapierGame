using UnityEngine;

public class DyrahanSpawner : MonoBehaviour
{
    [SerializeField,Header("デュラハン")]
    GameObject _dyrahan;
    public void SetDyrahan()
    {
        _dyrahan.SetActive(true);
    }
}
