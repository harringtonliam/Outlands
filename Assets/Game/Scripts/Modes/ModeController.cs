using UnityEngine;
using RPG.EventBus;
using RPG.Events;
using UnityEngine;

namespace RPG.Modes
{
    
    //Used to swutch game between modes
    //Normal mode, combat mode, vechile combat mode, space combat mode etc
    public class ModeController : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.C)) 
                {
                    StartCombatMode();
                }
        }


        public void StartCombatMode()
        {
            Bus<CombatModeStartedEvent>.Raise(new CombatModeStartedEvent(this));
        }

        public void EndComnatMode()
        {
            Bus<CombatModeEndedEvent>.Raise(new CombatModeEndedEvent(this));
        }
    }

}
