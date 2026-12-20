using RPG.Control;
using RPG.EventBus;
using UnityEngine;
using RPG.Movement;

public class MovedGridPositionEvent : IEvent
{
    public Mover Mover { get; private set; }

    public MovedGridPositionEvent(Mover mover)
    {
        Mover = mover;
    }
    
}
