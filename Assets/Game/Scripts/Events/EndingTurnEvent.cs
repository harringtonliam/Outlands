using RPG.EventBus;
using RPG.Movement;
using UnityEngine;

//Used by a game object to signify its own turn is ending.  Teh Turn controller will then move on to the next turn
public class EndingTurnEvent:IEvent
{
    public GameObject GameObject { get; private set; }

    public EndingTurnEvent(GameObject gameObject)
    {
        GameObject = gameObject;
    }
}
