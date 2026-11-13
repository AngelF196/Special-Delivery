using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hookshot : MonoBehaviour
{
    private PlayerInfo playerInfo;
    private PlayerInput playerInput;
    private PlayerBoost playerBoost;
    private PlayerMove playerMove;
    private Rigidbody2D rb;

    [SerializeField] private bool moving = false;
    [SerializeField] private float time = 0;
    private void Start()
    {
        playerInfo = GetComponent<PlayerInfo>();
        playerInput = GetComponent<PlayerInput>();
        playerBoost = GetComponent<PlayerBoost>();
        playerMove = GetComponent<PlayerMove>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (playerInput.saysTest)
        {
            Hookshoot();
            playerInput.Consume(PlayerInput.Action.test);
        }
        if (moving) 
        { 
            time -= Time.deltaTime;
            if (time <= 0) Hookstop();
        }
    }

    private void Hookshoot()
    {
        if (playerInfo.hookPoint is null || playerInfo.hookPoint.GetEnabled() == false) return;
        if (playerInfo.hookPoint.transform.position == Vector3.zero) return;

        Vector2 DistDiff = new Vector2(playerInfo.hookPoint.transform.position.x - transform.position.x,
            playerInfo.hookPoint.transform.position.y - transform.position.y);

        float distance = Mathf.Sqrt((DistDiff.x*DistDiff.x)+(DistDiff.y*DistDiff.y));
        float angle = Mathf.Atan2(DistDiff.y, DistDiff.x);

        Debug.Log($"Angle in Degrees: {angle}, Distance: {distance}");

        //float snappedAngle = Mathf.Round(angle/(Mathf.PI/4)) * Mathf.PI/4;
        //Debug.Log($"Closest angle: {snappedAngle}");
        HookMove(angle, distance);
    }

    private void HookMove(float snappedAngle, float distance)
    {
        playerMove.UpdateState(PlayerMove.state.shooting, false);
        StartCoroutine(playerInfo.hookPoint.CoolDown());
        int speed = Mathf.RoundToInt(playerBoost.CurrentMaxSpeed());
        time = distance / speed;

        Vector2 direction = new Vector2(Mathf.Cos(snappedAngle), Mathf.Sin(snappedAngle));
        moving = true;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.velocity = direction * speed;
    }

    private void Hookstop()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
        moving = false;
        playerMove.UpdateState(PlayerMove.state.midair, false);
    }
}
