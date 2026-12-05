using UnityEngine;

public class MoveEye : MonoBehaviour
{
    [SerializeField] Transform _player;
    float _theta;
    float _prevOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        _theta += Time.fixedDeltaTime;
        float currentOffset = Mathf.Sin(_theta);
        float deltaY = currentOffset - _prevOffset;
        _prevOffset = currentOffset;
        transform.position += new Vector3(0, deltaY, 0);
    }
}
