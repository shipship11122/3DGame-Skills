using UnityEngine;

public class LinearMover : MonoBehaviour
{
    private Vector3 _direction;
    private float _speed;

    public void Initialize(Vector3 direction, float speed)
    {
        _direction = direction.normalized;
        _speed = speed;
    }

    void Update()
    {
        transform.position += _direction * (_speed * Time.deltaTime);
    }
}