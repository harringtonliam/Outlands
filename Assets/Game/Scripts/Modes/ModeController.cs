using RPG.EventBus;
using RPG.Events;
using RPG.MovementGrid;
using UnityEngine;
using UnityEngine;

namespace RPG.Modes
{
    
    //Used to swutch game between modes
    //Normal mode, combat mode, vechile combat mode, space combat mode etc
    public class ModeController : MonoBehaviour
    {

        public static ModeController Instance { get; private set; }
        public GameModes CurrentGameMode { get; private set; }


        void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("There is more than one ModeController! " + transform + " + " + Instance);
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            CurrentGameMode = GameModes.Normal;
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
            {
                if (CurrentGameMode != GameModes.Combat)
                {
                    CurrentGameMode = GameModes.Combat;
                    GameModeChanged();
                }
                else
                {
                    CurrentGameMode = GameModes.Normal;
                    GameModeChanged();
                }
                
            }
                  
        }

        public void GameModeChanged()
        {
            Bus<GameModeChangedEvent>.Raise(new GameModeChangedEvent(this));
        }

    }

}

public enum GameModes
{
    Normal,
    Combat
}
