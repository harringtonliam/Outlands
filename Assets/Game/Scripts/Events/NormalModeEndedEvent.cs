using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class NormalModeEndedEvent : IEvent
{
    public ModeController ModeController { get; private set; }

    public NormalModeEndedEvent(ModeController modeController)
    {
        ModeController = modeController;
    }
}
