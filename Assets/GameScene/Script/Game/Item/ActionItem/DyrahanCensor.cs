using System;
using UnityEngine;

public class DyrahanCensor : Censor
{
    [SerializeField] Transform _eyePos;
    public override void WatchPlayer()
    {
        _en._isActive = true;
        if(transform.parent.parent != _en.transform)
        {
            transform.parent.transform.position = _eyePos.position;
            Vector3 eyedir = _eyePos.transform.forward;
            eyedir.y = 0;
            Rigidbody rb = transform.parent.GetComponent<Rigidbody>();
            transform.parent.transform.rotation = Quaternion.LookRotation(eyedir);
            transform.parent.SetParent(_en.transform, true);
            transform.parent.GetComponent<MoveEye>()._eyeState = MoveEye.EyeState.InHed;
        }
        
    }
}
