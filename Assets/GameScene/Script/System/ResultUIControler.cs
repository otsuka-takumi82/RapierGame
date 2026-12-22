using System;
using UnityEngine;

public sealed class ResultUIControler : MonoBehaviour
{
    public enum ResultState
    {
        Nomal,
        GameClear,
        GameOver
    }

    [SerializeField, Header("クリアUIのルート（空オブジェクト）")]
    private GameObject _gameClearRoot;

    [SerializeField, Header("ゲームオーバーUIのルート（空オブジェクト）")]
    private GameObject _gameOverRoot;

    public ResultState CurrentState { get; private set; } = ResultState.Nomal;
    public event Action<ResultState> OnResultShown;

    private void Awake()
    {
        HideAll();
    }

    private void OnDestroy()
    {
    }

    public void ShowGameClear()
    {
        ShowResult(ResultState.GameClear);
    }

    public void ShowGameOver()
    {
        ShowResult(ResultState.GameOver);
    }

    public void HideAll()
    {
        if (CurrentState == ResultState.Nomal)
        {
            ApplyActiveState(ResultState.Nomal);
            return;
        }
        TransitionTo(ResultState.Nomal);
        ResetActive();
    }

    private void ShowResult(ResultState targetState)
    {
        if (targetState == ResultState.Nomal)
        {
            HideAll();
            return;
        }

        // すでにどちらかのリザルトが出ている場合は二重発火・上書きを防ぐ
        if (CurrentState != ResultState.Nomal)
        {
            return;
        }

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        TransitionTo(targetState);
        ApplyActiveState(targetState);
        OnResultShown?.Invoke(targetState);
    }

    private void TransitionTo(ResultState nextState)
    {
        CurrentState = nextState;
    }

    private void ApplyActiveState(ResultState state)
    {
        SetActiveSafe(_gameClearRoot, state == ResultState.GameClear);
        SetActiveSafe(_gameOverRoot, state == ResultState.GameOver);
    }

    private void SetActiveSafe(GameObject target, bool isActive)
    {
        if (target == null)
        {
            return;
        }

        if (target.activeSelf != isActive)
        {
            target.SetActive(isActive);
        }
    }
    public void ResetActive()
    {
        if (CurrentState == ResultState.Nomal)
        {
            _gameClearRoot.SetActive(false);
            _gameOverRoot.SetActive(false);
        }
    }

}
