using UnityEngine;
using TMPro;
using UnityEngine.UI;
using RPG.TurnSystem;
using RPG.Control;
using RPG.Movement;
using RPG.Core;



namespace RPG.UI.TurnControl
{
    public class TurnContollerUI : MonoBehaviour
    {
        [SerializeField] Button endTurnButton;
        [SerializeField] TextMeshProUGUI movementLeft;
        [SerializeField] TextMeshProUGUI currentAction;
        [SerializeField] TurnController turnController;

 
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            endTurnButton.onClick.AddListener(EndTurnButtonClick);
        }

        // Update is called once per frame
        void Update()
        {
            var participent = turnController.GetCurrentParticipent();
            if (participent == null) return;
            if(participent.TryGetComponent<Mover>(out Mover mover))
            {
                movementLeft.text = mover.RemainingCombatPathLength.ToString("0.00");
            }
            if(participent.TryGetComponent<ActionScheduler>(out ActionScheduler actionScheduler))
            {
                currentAction.text = actionScheduler.GetCurrentActionString();
            }
        }

        private void EndTurnButtonClick()
        {
            turnController.EndTurn();
        }
    }

}


