using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using UnityEngine.AI;
using Cysharp.Threading.Tasks;
using System.Threading;

public class Enemy : MonoBehaviour, IHelthSystem
{
    #region
    /// <summary>攻撃の種類 </summary>
    public enum AttackState
    {
        None,
        Attack1,
        Stay,
        Attack2,
        Attack3,
        Attack4,
        Attack5,
    　　Rush,
      Round
    }
    /// <summary>距離のState </summary>
    public enum DistanceState
    {
        /// <summary>発見：✕　無</summary>
        None,
        /// <summary>発見：✕　探している</summary>
        Exproer,
        /// <summary> 発見：◯　見つかってるけど離れてる</summary>
        Apart,
        /// <summary>発見：◯　攻撃するために近づく </summary>
        GoAttack,
        /// <summary>発見：◯　見つかって攻撃できる</summary>
        CanAttack,
        /// <summary> 発見：◯　攻撃している </summary>
        DoAttack,
        /// <summary>発見：◯　攻撃している</summary>
    }
    /// <summary>何をしてるか</summary>
    public enum ActionState
    {
        /// <summary>発見：✕　無</summary>
        None,
        /// <summary>発見：✕　探している</summary>
        Discove,
        /// <summary>発見：◯　ダウンしている </summary>
        Down,
        /// <summary>発見：◯　追跡している</summary>
        Chase,
        /// <summary>発見：◯　攻撃している</summary>
        isAttack,
    }
    public enum FormState
    {
        Nomal,
        TwoForm
    }
    #endregion 敵が攻撃時なにするか
    [SerializeField, Header("最大HP")] public float _maxHp;
    [SerializeField, Header("名前")] public string _name;
    [HideInInspector] public float _currentHp;
    [SerializeField, Header("ダメージ")] public float[] _damage;
    [SerializeField, Header("スピード")] public float[] _speed;
    [HideInInspector] public float _currentSpeed;
    [SerializeField, Header("弱点")] public GameObject _weakPoints;
    [SerializeField, Header("弱点場所")] public Transform[] _weakPosition;
    Animator _anim;
    [SerializeField, Header("敵HP画像 ")] public Image _hpImage;
    [SerializeField, Header("名札")] public Text _nameText;
    [SerializeField, Header("敵HPオブジェクト ")] public GameObject _hpObject;
    [SerializeField] public Animator _enemyAnim;
    [SerializeField,Header("攻撃のステート")]public AttackState _attackState = AttackState.Attack1;
    [SerializeField, Header("距離のステート")] public DistanceState _distanceState = DistanceState.None;
    [SerializeField, Header("今の動きのステート")] public ActionState _actionState = ActionState.Chase;
    [SerializeField, Header("形態のステート")] public FormState _formState = FormState.Nomal;
    Transform _defaultPos;
    [HideInInspector]public System.Action _death = default;
    [HideInInspector] public System.Action _wakeUp = default;
    UIView _ui;
    [HideInInspector] public Player _player;
    GameManager _gameManager;
    int _weakPosIndex;
     public bool _isActive;
    public bool _downReturn;
    public bool _throw = true;
    [HideInInspector]public bool _isPaused;
    //public bool _isPaused = false;
    [HideInInspector] public float _animSpeedSave;
    NavMeshAgent _agent;
    public ResultUIControler _resultUI;
    private void Awake()
    {
        _defaultPos = transform;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    private void OnEnable()
    {
        _resultUI = FindFirstObjectByType<ResultUIControler>();
        _player = FindFirstObjectByType<Player>();
        if(_ui ==null)
            _ui = FindFirstObjectByType<UIView>();

        _anim = GetComponent<Animator>();
        if (TryGetComponent<NavMeshAgent>(out NavMeshAgent agent))
        {
            _agent = agent;
        }
        GameManager.Instance._pauseReseum += PauseReseum;
        _death += Death;
        _player._death += PlayerDeath;
        //_wakeUp += WakeUp;
        //_wakeUp.Invoke();
    }
    private void OnDisable()
    {
        _currentHp = _maxHp;
        //_wakeUp -= WakeUp;
        if (GameManager.Instance != null)
            GameManager.Instance._pauseReseum -= PauseReseum;
        _death -= Death;
        _player._death -= PlayerDeath;
    }

    // Update is called once per frame
    void Update()
    {
        if(_agent != null)
        {
            _currentSpeed = _agent.velocity.magnitude;
        }
        _enemyAnim.SetFloat("Speed",_currentSpeed);
        
    }
    
    public void ModifyHelth(float amount, float pile = 1)
    {
        _currentHp = Mathf.Clamp(_currentHp + amount * pile, 0, _maxHp);
        if(_ui != null)
        {
            _ui.HP(_hpImage, _currentHp, _maxHp);
        }
        else
        {
            _ui = FindFirstObjectByType<UIView>();
            _ui.HP(_hpImage, _currentHp, _maxHp);
        }
        if (_currentHp <= _maxHp / 2 && _formState != FormState.TwoForm)
        {
            //HP半分以下の処理
            _formState = FormState.TwoForm;
        }
        if (_currentHp <= 0)
        {
            //敵倒した処理
            _death.Invoke();
            gameObject.SetActive(false);
        }
    }
    public void WeakPointsDestroy()
    {
        _weakPosIndex = RandomRun();
        _weakPoints.transform.position = _weakPosition[_weakPosIndex].position;
        
    }
    public int RandomRun()
    {
        int random = Random.Range(0, _weakPosition.Length);
        if (random == _weakPosIndex)
        {
            return RandomRun();
        }
        return random;
    }
    public void Death()
    {
        transform.position = _defaultPos.position;
        _player._enemyDisabled.Value++;
        if(NomalRoomManager.Instance.TrySpawnFoggy(_player._enemyDisabled.Value))
        {
            NomalRoomManager.Instance.SpawnFoggy();
        }
    }
    public void PlayerDeath()
    {
        transform.position = _defaultPos.position;
        if (NomalRoomManager.Instance.TrySpawnFoggy(_player._enemyDisabled.Value))
        {
            NomalRoomManager.Instance.SpawnFoggy();
        }
    }
    public void WakeUp()
    {

    }
    public void PauseReseum(bool paused)
    {
        if(paused)
        {
            _isPaused = true;
            _animSpeedSave = _anim.speed;
            _anim.speed = 0;
            _enemyAnim.speed = 0;
        }
        else
        {
            _isPaused = false;
            _anim.speed = _animSpeedSave;
            _enemyAnim.speed = _animSpeedSave;
        }
    }
    public void StateReset()
    {
        _attackState = Enemy.AttackState.Attack1;
        _distanceState = Enemy.DistanceState.None;
        _actionState = Enemy.ActionState.Chase;
    }
    public void TextInName()
    {
        _nameText.text = _name;
    }
}
