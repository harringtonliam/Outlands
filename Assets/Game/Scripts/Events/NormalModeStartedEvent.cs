using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class NormalModeStartedEvent : IEvent
{
    public ModeController ModeController { get; private set; }

    public NormalModeStartedEvent(ModeController modeController)
    {
        ModeController = modeController;
    }
}