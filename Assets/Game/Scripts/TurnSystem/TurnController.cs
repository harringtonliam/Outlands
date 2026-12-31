using NUnit.Framework;
using RPG.Combat;
using RPG.Control;
using RPG.Core;
using RPG.EventBus;
using RPG.Modes;
using RPG.Movement;
using RPGCharacterAnims.Actions;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RPG.TurnSystem
{
    public class TurnController : MonoBehaviour
    {
        [SerializeField] private int InitiativeDice = 20;
        [SerializeField] private int InitiativeDiceNumber = 1;


        private List<Participent> participents;
        private int currentRound;
        private int currentTurn;

        private struct Participent
        {
            public Fighting fighting;
            public int initiativeScore; 
        }


        private void Awake()
        { 

            Bus<GameModeChangedEvent>.OnEvent += CheckForCombatGameMode;

        }


        private void OnDestroy()
        {
            Bus<GameModeChangedEvent>.OnEvent -= CheckForCombatGameMode;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }


        public Fighting GetCurrentParticipent()
        {
            if(participents == null) return null;
            return participents[currentTurn].fighting;
        }

        private void CheckForCombatGameMode(GameModeChangedEvent args)
        {
            if (args.ModeController.CurrentGameMode != GameModes.Combat) return;
            
            Debug.Log("StartOfCombat");
            currentRound = 1;
            currentTurn = 0;
            //Create List if all particients Get all player, neutral and enemey charactsers   (All Fighting Scripts ???)
            participents = new List<Participent>(); 
            Fighting[] fightings = FindObjectsByType<Fighting>();
            foreach (Fighting fighting in fightings)
            {
                Participent newParticipent = new Participent();
                newParticipent.fighting = fighting;
                newParticipent.initiativeScore = Dice.RollDice(InitiativeDice, InitiativeDiceNumber);
                participents.Add(newParticipent);
            }
            //Roll for initiative and sort perticpents into order of initiative
            participents.Sort((x, y) => x.initiativeScore.CompareTo(y.initiativeScore));  //Sort by initiative score
            //Start first combat round
            StartRound();
        }



        private void StartRound()
        {
            currentTurn = 0;
            //ANy actiosn that nned to be done at the start of the round
            //Move to start of list of participenst by initiative
            //Start the first persons turn
            StartTurn();
        }

        private void EndRound()
        {
            currentRound++;
            //apply any  damage that is applie over time
            //End any affects that have run out of time
            StartRound();
        }

        private void StartTurn()
        {
            //Reset all actions (e.g. novment) for particpent
            //Make parcipent selected palyer or actviate their AI for NPC/enemey
            Debug.Log("Starting turn " + participents[currentTurn].fighting.name);
            Bus<StartTurnEvent>.Raise(new StartTurnEvent(participents[currentTurn].fighting.gameObject));
            //TODO 31.12.2006  Remove this.  The event raised can handle setting the player selector
            if (participents[currentTurn].fighting.TryGetComponent<PlayerSelector>(out PlayerSelector playerSelector))
            {
                playerSelector.SetSelected(true);
            }
        }

        public void EndTurn()
        {
            //TODO: How does this know when a PCs/NPCs turn has ended? i.e they have used all their actions
            
            //WHen a players turn has ended try disabling there l=movement line rendered
            if (participents[currentTurn].fighting.TryGetComponent<LineRenderer>(out LineRenderer lineRenderer))
            {
                lineRenderer.enabled = false;
            }
            if (participents[currentTurn].fighting.TryGetComponent<PlayerSelector>(out PlayerSelector playerSelector))
            {
                var destinationIndicator = playerSelector.MovementDestinationIndicator;
                if (destinationIndicator != null)
                {
                    destinationIndicator.transform.position = playerSelector.transform.position;
                    destinationIndicator.gameObject.SetActive(false);
                    Bus<EndTurnEvent>.Raise(new EndTurnEvent(playerSelector.gameObject));
                }
            }

            //If that was the End Turn of the last participent end the round and return
            //Move down the list of participents one step and start their turn
            currentTurn++;
            if (currentTurn >= participents.Count)
            {
                EndRound();
            }
            StartTurn();

        }

       


    }

}

