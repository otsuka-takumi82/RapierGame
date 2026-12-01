using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class StayAI : MonoBehaviour
{
    [SerializeField] private Transform targetTransform; // 注視＆公転の中心
    [SerializeField] private float sideSpeed = 2f;

    private float _currentAngle;

    private void LateUpdate()
    {
        if (targetTransform == null) return;
        // 3. 位置を確定したあとに targetTransform を注視する
        transform.LookAt(targetTransform);
        transform.position += Vector3.right * sideSpeed * Time.deltaTime;
    }
}
