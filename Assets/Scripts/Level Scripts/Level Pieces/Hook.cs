using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Hook : MonoBehaviour
{
    private PlayerInfo playerInfo;
    [SerializeField] private SpriteRenderer _sr;
    private bool isEnabled = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.parent.gameObject.tag.ToString() == "Player")
        {
            playerInfo = collision.transform.parent.gameObject.GetComponent<PlayerInfo>();
            playerInfo.UpdateHook(this);
        }

    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.parent.gameObject.tag.ToString() == "Player")
        {
            playerInfo.UpdateHook(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.parent.gameObject.tag.ToString() == "Player")
        {
            playerInfo.UpdateHook(null);
            playerInfo = null;
        }
    }

    public IEnumerator CoolDown()
    {
        isEnabled = false;
        _sr.color = Color.gray;
        yield return new WaitForSeconds(3);
        isEnabled = true;
        _sr.color = Color.white;
    }

    public bool GetEnabled()
    {
        return isEnabled;
    }
}
