using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class CombatModeStartedEvent: IEvent
{
    public ModeController ModeController { get; private set; }

    public CombatModeStartedEvent(ModeController modeController)
    {
        ModeController = modeController;
    }
}