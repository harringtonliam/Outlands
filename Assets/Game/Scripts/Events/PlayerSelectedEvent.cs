using RPG.Control;
using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class PlayerSelectedEvent : IEvent
{
    public PlayerSelector PlayerSelector { get; private set; }

    public PlayerSelectedEvent(PlayerSelector playerSelector)
    {
        PlayerSelector = playerSelector;
    }
}
