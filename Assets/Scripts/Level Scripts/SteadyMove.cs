using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SteadyMove : MonoBehaviour
{
    [SerializeField] private float _velocity;
    [SerializeField] private Vector2 _direction;
    private Rigidbody2D _rb;
    private PlayerMove _player;
    [SerializeField] private Vector2 _platformVelocity = Vector2.zero;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _platformVelocity = _direction * _velocity;
    }

    void FixedUpdate()
    {

        _platformVelocity = _direction * _velocity;

        _rb.MovePosition(_rb.position + _platformVelocity * Time.fixedDeltaTime);


        if (_player != null)
        {
            _player.SetPlatformVelocity(_platformVelocity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Player is on top of the platform
            if (collision.contacts[0].normal.y <= -0.7f)
            {
                _player = collision.gameObject.GetComponent<PlayerMove>();
                _player.SetPlatformVelocity(_platformVelocity);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player" && _player is not null)
        {
            _player = null;
        }
    }
}
