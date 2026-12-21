using UnityEngine;
using UnityEngine.Events;
using System.Threading;
using Cysharp.Threading.Tasks;

public class AttackAIBase : MonoBehaviour
{
    [SerializeField, Header("攻撃時")] public UnityEvent[] _attackEvents;
    [SerializeField, Header("ノックバック時の処理")] public UnityEvent _knockBackEvents;
    [SerializeField, Header("ダメージ判定")] public GameObject[] _attackCollider;
    [SerializeField, Header("パリィ可能判定")] public GameObject _parryCollider;
    [HideInInspector]public Player _player;
    [HideInInspector] public Animator _anim;
    UIView _ui;
    [HideInInspector] public Enemy _enemy;
    [HideInInspector] public CancellationTokenSource _cts;
    /// <summary>
    /// インデックス0は攻撃できるか1は攻撃してるか
    /// </summary>
    private void Awake()
    {
        //_enemy = GetComponent<Enemy>();
        //_player = FindFirstObjectByType<Player>();
        //_ui = FindFirstObjectByType<UIManager>();
        //_anim = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        _enemy = GetComponent<Enemy>();
        _player = FindFirstObjectByType<Player>();
        _anim = GetComponent<Animator>();
        _enemy._death += Death;
        WakeUp();
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnDestroy()
    {
        NewMesods.StopAsync(ref _cts);
    }
    private void OnDisable()
    {
        _enemy._death -= Death;
        _enemy._wakeUp -= WakeUp;
        NewMesods.StopAsync(ref _cts);
    }
    //コライダーのつけ消し
    public virtual async UniTask AttackCol(CancellationToken ct, int num = 0)
    {
        _attackCollider[num].SetActive(true);
        await UniTask.WaitForFixedUpdate(ct);
        _attackCollider[num].SetActive(false);
    }
    public virtual async UniTask ParryCol(CancellationToken ct)
    {
        _parryCollider.SetActive(true);
        await UniTask.WaitForFixedUpdate(ct);
        _parryCollider.SetActive(false);
    }
    //攻撃の頻度
    public virtual async UniTask EnemyAttack()
    {
        Debug.Log("オーバライドしろ");
    }
    //攻撃自体のメソッド
    public virtual void Attack()
    {
        Debug.Log("オーバライドしろ");
    }
    public virtual void Death()
    {
        Debug.Log("オーバライドしろ");
    }
    public virtual void WakeUp()
    {
        Debug.Log("オーバライドしろ");
    }
    public virtual void KnockBackEnter()
    {
        Debug.Log("オーバライドしろ");
    }
    public virtual void KnockBackExit()
    {
        Debug.Log("オーバライドしろ");
    }
}
