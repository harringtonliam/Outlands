using RPG.EventBus;
using RPG.Movement;
using UnityEngine;

public class StartTurnEvent:IEvent
{
    public GameObject GameObject { get; private set; }

    public StartTurnEvent(GameObject gameObject)
    {
        GameObject = gameObject;
    }
}
