using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSnap : MonoBehaviour
{
    private Rigidbody2D _rb;
    private PlayerMove _playerMove;
    [SerializeField] private float _boostamnt;
    [SerializeField] private float _snapLimit = 0.688f;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _playerMove = GetComponent<PlayerMove>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {

        if (collision.contactCount <= 0) return;
        
        Vector2 collisionPoint = collision.contacts[0].point;

        //Platform snapping
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor Collision") &&
            collision.gameObject.tag != "Moving Platform")
        {
            if (collisionPoint.y > transform.position.y) return;

            // Negative Values WILL break this, ensure levels are never in negative coordinates
            float pointDiff = transform.position.y - collisionPoint.y;
            if (pointDiff < _snapLimit && _playerMove.currentState == PlayerMove.state.midair && _rb.velocity.y <= 0)
            {
                transform.position = new Vector2(transform.position.x, collisionPoint.y + _boostamnt);
                _rb.velocity = new Vector2(_rb.velocity.x, 0);
            }
        }
    }
}
