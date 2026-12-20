using RPG.EventBus;
using RPG.Modes;
using UnityEngine;

public class GameModeChangedEvent: IEvent
{
    public ModeController ModeController { get; private set; }

    public GameModeChangedEvent(ModeController modeController)
    {
        ModeController = modeController;
    }
}