using UnityEngine;
using TMPro;
using UnityEngine.UI;
using RPG.TurnSystem;


namespace RPG.UI.TurnControl
{
    public class TurnContollerUI : MonoBehaviour
    {
        [SerializeField] Button endTurnButton;
        [SerializeField] TurnController turnController;

 
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            endTurnButton.onClick.AddListener(EndTurnButtonClick);
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void EndTurnButtonClick()
        {
            turnController.EndTurn();
        }
    }

}


