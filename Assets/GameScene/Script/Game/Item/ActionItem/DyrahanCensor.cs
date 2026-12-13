using System;
using UnityEngine;

public class DyrahanCensor : Censor
{
    [SerializeField] Transform _eyePos; 
    MoveEye _moveEye;
    private void Awake()
    {
        _moveEye = transform.parent.GetComponent<MoveEye>();
    }
    public override void WatchPlayer()
    {
        if(_moveEye._eyeState != MoveEye.EyeState.Round && _moveEye._eyeState != MoveEye.EyeState.DisRound)
        {
            _en._isActive = true;
            if (transform.parent.parent != _en.transform)
            {
                transform.parent.transform.position = _eyePos.position;
                Vector3 eyedir = _eyePos.transform.forward;
                eyedir.y = 0;
                Rigidbody rb = transform.parent.GetComponent<Rigidbody>();
                transform.parent.transform.rotation = Quaternion.LookRotation(eyedir);
                if(_moveEye._eyeState != MoveEye.EyeState.OutHed)
                {
                    transform.parent.SetParent(_en.transform, true);
                    if(transform.parent.TryGetComponent<Eye>(out Eye eye))
                    {
                        if(eye.enabled)
                        {
                            eye.enabled = false;
                        }
                    }
                    transform.parent.GetComponent<MoveEye>()._eyeState = MoveEye.EyeState.InHed;
                }
            }
        }
        
    }
}
