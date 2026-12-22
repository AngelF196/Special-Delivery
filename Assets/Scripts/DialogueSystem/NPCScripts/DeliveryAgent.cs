using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryAgent : BaseNPC, ITalkable
{
    [SerializeField] private Conversation _conversation;

    public Conversation currentConversation => _conversation;
    public override void Interact()
    {
        Talk(_conversation);
    }

    public void Talk(Conversation conversation)
    {
        _dialogueController.DisplayNextLine(_conversation);
    }
}
