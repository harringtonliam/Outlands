using RPG.EventBus;
using RPG.Movement;
using UnityEngine;

public class MoverReachedDestinationEvent : IEvent
{
    public Mover Mover { get; private set; }

    public MoverReachedDestinationEvent(Mover mover)
    {
        Mover = mover;
    }

}