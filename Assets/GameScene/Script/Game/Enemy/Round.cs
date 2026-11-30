using UnityEngine;

public class OrbitByAngleXZ : MonoBehaviour
{
    public Transform _centerTransform;
    public float _radius;
    public float _speed;
    private float angle;

    private void Update()
    {
        angle += Time.deltaTime * _speed;

        float x = _centerTransform.position.x + Mathf.Cos(angle) * _radius;
        float y = _centerTransform.position.y + Mathf.Sin(angle) * _radius;
        float z = transform.position.z;

        transform.position = new Vector3(x, y, z);
    }
}