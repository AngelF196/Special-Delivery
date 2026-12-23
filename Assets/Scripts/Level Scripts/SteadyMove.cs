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
    private Vector2 _previousPosition;
    private Vector2 _platformVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _previousPosition = _rb.position;
    }

    private void FixedUpdate()
    {
        // Measure how fast the platform actually moved
        Vector2 currentPosition = _rb.position;
        _platformVelocity = (currentPosition - _previousPosition)
                            / Time.fixedDeltaTime;
        _previousPosition = currentPosition;

        // Request the next movement
        _rb.MovePosition(_rb.position + _direction * _velocity
                         * Time.fixedDeltaTime);

        if (_player != null)
        {
            _player.SetPlatformVelocity(_platformVelocity);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Player is on top of the platform or on its side
            if (collision.contacts[0].normal.y <= -0.7f ||
                Mathf.Abs(collision.contacts[0].normal.x) == 1)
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
