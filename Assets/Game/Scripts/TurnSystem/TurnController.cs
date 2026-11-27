using UnityEngine;
using RPG.Combat;
using RPG.Core;
using System.Collections.Generic;
using NUnit.Framework;
using System.Linq;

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

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }


        private void StartOfCombat()
        {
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

        public void EndOfCombat()
        {
            //Set conditions for end of combat rounds
            //All enemies defeated
            //All players defeated
            //Some external event?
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

        }

        private void EndTurn()
        {
            //TODO: How does this know when a PCs/NPCs trun has ended? i.e they have used all their actions

            //If that was the End Turn of the last participent end the round and return
            //Move down the list of participents one step and start their turn
            currentTurn++;
            if (currentTurn >= participents.Count)
            {
                EndRound();
            }

        }

       


    }

}

