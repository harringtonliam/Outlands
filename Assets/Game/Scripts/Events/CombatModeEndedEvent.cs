using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class CombatModeEndedEvent: IEvent
{
    public ModeController ModeController { get; private set; }

    public CombatModeEndedEvent(ModeController modeController)
    {
        ModeController = modeController;
    }
}
