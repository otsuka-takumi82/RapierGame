using UnityEngine;
using UnityEngine.PlayerLoop;
using static UnityEditor.Experimental.GraphView.GraphView;

public class MoveEye : MonoBehaviour
{
    public enum EyeState
    {
        InHed,
        OutHed,
        Move
    }
    [SerializeField] Transform _player;
    [SerializeField] Transform _ray;
    [SerializeField] Transform[] _randomPos;
    [SerializeField] float _distance;
    [SerializeField] float _speed;
    public EyeState _eyeState = EyeState.InHed;
    float _theta;
    float _prevOffset;
    bool _isChanging;
    int _posIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void Update()
    {
        if(_eyeState == EyeState.OutHed)
        {
            RayCastFloor();
        }
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        if (_eyeState == EyeState.Move)
        {
            Move();
        }
        EyeUpDown();
    }
    public void RayCastFloor()
    {
        Ray ray = new Ray(_ray.position, -_ray.up);
        RaycastHit hit;
        Debug.DrawRay(ray.origin, ray.direction * _distance, Color.red);
        if (Physics.Raycast(ray, out hit, _distance))
        {
            if(hit.collider.gameObject.CompareTag("Floor"))
            {
                GetComponent<Rigidbody>().isKinematic = true;
                _eyeState = EyeState.Move;
            }
        }
    }
    public void EyeUpDown()
    {
        _theta += Time.fixedDeltaTime;
        float currentOffset = Mathf.Sin(_theta);
        float deltaY = currentOffset - _prevOffset;
        _prevOffset = currentOffset;
        transform.position += new Vector3(0, deltaY, 0);
    }
    public void Move()
    {
        float distance = (_randomPos[_posIndex].position - transform.position).magnitude;
        if(distance > 3)
        {
            //範囲外
            MoveTowards();
            if (!_isChanging)_isChanging = true;
        }
        else
        {
            //範囲内
            if(_isChanging)
            {
                _posIndex = Random.Range(0, _randomPos.Length);
                MoveTowards();
                _isChanging = false;
            }
        }
        
    }
    public void MoveTowards()
    {
        Vector3 lookPos = _randomPos[_posIndex].position - transform.position;
        Vector3 basePos = _randomPos[_posIndex].position;
        lookPos.y = 0;
        basePos.y = transform.position.y;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookPos * -1), 0.01f);
        transform.position = Vector3.MoveTowards(transform.position, basePos, Time.fixedDeltaTime * _speed);
    }
}
