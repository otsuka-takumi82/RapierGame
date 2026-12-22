using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using static UnityEditor.Experimental.GraphView.GraphView;

public class MoveEye : MonoBehaviour
{
    public enum EyeState
    {
        InHed,
        OutHed,
        Move,
        Round,
        DisRound
    }
    [SerializeField] Enemy _enemy;
    [SerializeField] Transform _eyePos;
    [SerializeField] GameObject _fire;
    [SerializeField] GameObject _censor;
    [SerializeField] Transform _ray;
    [SerializeField] Transform[] _randomPos;
    [SerializeField] float _distance;
    [SerializeField] float _speed;
    [SerializeField] float _spreadSpeed;
    [SerializeField] float _roundSpeed;
    [SerializeField] float _upDown;
    float _round = 0;
    [SerializeField] float _fastRound;
    public EyeState _eyeState = EyeState.InHed;
    float _theta;
    Vector3 _rbVelocitySave;
    float _prevOffset;
    float[] _prevOffsetRound = new float[2];
    bool _isChanging;
    int _posIndex = 0;
    Rigidbody _rb;
    Player _player;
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
    private void OnEnable()
    {
        if( _player == null )
            _player = FindFirstObjectByType<Player>();
        if(_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
        GameManager.Instance._pauseReseum += PauseReseum;
        Transform dyraPoints = GameObject.FindGameObjectWithTag("DyrahanPoints").transform;
        for(int i = 0; i < dyraPoints.childCount; i++)
        {
            _randomPos[i] = dyraPoints.GetChild(i).transform;
        }
        _randomPos[_randomPos.Length - 1] = _player.transform;
    }
    private void OnDisable()
    {
        _eyeState = EyeState.InHed;
        if (GameManager.Instance != null)
            GameManager.Instance._pauseReseum -= PauseReseum;
    }
    // Update is called once per frame
    private void FixedUpdate()
    {
        if(!_enemy._isPaused)
        {
            if (_eyeState == EyeState.Move)
            {
                Move();
            }
            else if (_eyeState == EyeState.Round)
            {
                EyeRound();
                RoundAdd();
            }
            else if (_eyeState == EyeState.DisRound)
            {
                EyeRound();
                RoundMinus();
            }
            EyeUpDown();
        }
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
                _fire.SetActive(false);
                _censor.SetActive(true);
                GetComponent<Rigidbody>().isKinematic = true; 
                _eyeState = EyeState.Move;
            }
        }
    }
    public void EyeUpDown()
    {
        _theta += Time.fixedDeltaTime;
        float currentOffset = Mathf.Sin(_theta) * _upDown;
        float deltaY = currentOffset - _prevOffset;
        _prevOffset = currentOffset;
        transform.position += new Vector3(0, deltaY, 0);
    }
    public void EyeRound()
    {
        _theta += Time.fixedDeltaTime * _roundSpeed;
        float currentOffset = Mathf.Sin(_theta) * _round;
        float currentOffset2 = Mathf.Cos(_theta) * _round;
        float deltaX = currentOffset - _prevOffsetRound[0];
        float deltaZ = currentOffset2 - _prevOffsetRound[1];
        _prevOffsetRound[0] = currentOffset;
        _prevOffsetRound[1] = currentOffset2;
        transform.position += new Vector3(deltaX,0, deltaZ);
    }
    public void RoundAdd()
    {
        if(_round < _fastRound)
        {
            _round += Time.fixedDeltaTime * _spreadSpeed;
        }
        else
        {
            _eyeState = EyeState.DisRound;
        }
    }
    public void RoundMinus()
    {
        if(_round > 0)
        {
            _round -= Time.fixedDeltaTime * _spreadSpeed;
        }
        else
        {
            _fire.SetActive(false);
            _censor.SetActive(true);
            _prevOffsetRound.Select(x => x = 0);
            SetHed();
            _eyeState = EyeState.InHed;
        }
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
    public void SetHed()
    {
        if (transform.parent != _enemy.transform)
        {
            if (TryGetComponent<Eye>(out Eye eye))
            {
                if (eye.enabled)
                {
                    eye.enabled = false;
                }
            }
            transform.position = _eyePos.position;
            Vector3 eyedir = _eyePos.transform.forward;
            eyedir.y = 0;
            Rigidbody rb = GetComponent<Rigidbody>();
            transform.rotation = Quaternion.LookRotation(eyedir);
            transform.SetParent(_enemy.transform, true);
        }

    }
    public void PauseReseum(bool paused)
    {
        if (_rb != null && !_rb.isKinematic)
        {
            if (paused)
            {
                _rbVelocitySave = _rb.linearVelocity;
                _rb.Sleep();
            }
            else
            {
                _rb.WakeUp();
                _rb.linearVelocity = _rbVelocitySave;
            }
        }
    }
}
