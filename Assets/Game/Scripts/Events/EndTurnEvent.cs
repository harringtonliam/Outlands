using RPG.EventBus;
using RPG.Movement;
using UnityEngine;

public class EndTurnEvent:IEvent
{
    public GameObject GameObject { get; private set; }

    public EndTurnEvent(GameObject gameObject)
    {
        GameObject = gameObject;
    }
}
