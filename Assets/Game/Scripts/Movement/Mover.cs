using RPG.Attributes;
using RPG.Control;
using RPG.Core;
using RPG.MovementGrid;
using RPG.Saving;
using RPG.Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

namespace RPG.Movement
{
    public class Mover : MonoBehaviour, IAction, ISaveable
    {
        [SerializeField] float maxSpeed = 6f;
        [SerializeField] float maxPathLength = 40f;
        [SerializeField] private int maxGridMoveDistance = 2;
        [SerializeField] AudioSource footStepSound;


        NavMeshAgent navMeshAgent;
        Health health;
        private GridPosition currentGridPosition;
 
        private List<GridPosition> validGridPositions;
         private PlayerSelector playerSelector;
        private int numberOfGridSquaresLeftToMove;

        // Start is called before the first frame update
        void Start()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            health = GetComponent<Health>();
            playerSelector = GetComponent<PlayerSelector>();
            health.deathUpdated += SetNavMeshAgent;
            SetNavMeshAgent();
            currentGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
            LevelGrid.Instance.SetUnitAtGridPosition(currentGridPosition, this);
        }

        private void OnDisable()
        {
            try
            {
                health.deathUpdated -= SetNavMeshAgent;
            }
            catch (Exception ex)
            {
                Debug.Log("Movement Ondisable " + ex.Message);
            }
        }


       
 
        // Update is called once per frame
        void Update()
        {
            UpdateAnimator();
            GridPosition newGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
            if(newGridPosition != currentGridPosition)
            {
                LevelGrid.Instance.UnitMovedGridPosition(this, currentGridPosition, newGridPosition);
                currentGridPosition = newGridPosition;
                numberOfGridSquaresLeftToMove--;
            }

            //TODO:  A way of showing how many sqaures are left to move without referencing play selector
            //if (navMeshAgent.remainingDistance < 0.25f && playerSelector != null && playerSelector.IsSelected)
            //{
            //    ShowValidGridDestinations();
            //}
        }

        private void SetNavMeshAgent()
        {
            navMeshAgent.enabled = !health.IsDead;
        }

        private void PlayerSelected()
        {
            //ShowValidGridDestinations();
        }



        private void UpdateAnimator()
        {
            //Global Velocity
            Vector3 velocity = navMeshAgent.velocity;
            //local character velocity 
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            //forward speed
            float speed = localVelocity.z;

            GetComponent<Animator>().SetFloat("forwardSpeed", speed);
        }

        public bool CanMoveTo(Vector3 destination)
        {
            NavMeshPath navMeshPath = new NavMeshPath();
            bool hasPath = NavMesh.CalculatePath(transform.position, destination, NavMesh.AllAreas, navMeshPath);
            if (!hasPath) return false;
            if (navMeshPath.status != NavMeshPathStatus.PathComplete) return false;
            if (GetPathLength(navMeshPath) > maxPathLength) return false;
            return true;
        }

        //During combat valid movement destinations are defined by the GridSystem
        public  bool CanMoveToInCombat(Vector3 destination)
        {
            //if the game is not in combat mode this does not mater so return true
            if (!isInCombat()) return true;

            //Get the destination grid postion
            GridPosition gridPosition = LevelGrid.Instance.GetGridPosition(destination);
            Debug.Log("CanMoveToInCombat gridPositon " + gridPosition.ToString());
            bool isValidGridPosition = IsValidActionGridPosition(gridPosition);
            Debug.Log("CanMoveToInCombat isValidGridPosition " + isValidGridPosition.ToString());
            return isValidGridPosition;
        }



        public void StartMovementAction(Vector3 destination, float speedFraction)
        {

            GetComponent<ActionScheduler>().StartAction(this);
            MoveTo(destination, speedFraction);
        }

        public void MoveTo(Vector3 destination, float speedFraction)
        {
            navMeshAgent.destination = destination;
            float currentMaxSpeed = maxSpeed;
            if (GetComponent<Encumberance>().IsEncumbered())
            {
                currentMaxSpeed = maxSpeed / 2;
            }
            navMeshAgent.speed = currentMaxSpeed * Mathf.Clamp01(speedFraction);
            navMeshAgent.isStopped = false;
        }


        public bool IsValidActionGridPosition(GridPosition gridPosition)
        {
            //TODO: 27/11/2026 Using validGridPositions.contains causes a stack overflow.  foreach works for some reason
            bool isValid = false;
            List<GridPosition> validGridPositions = GetValidActionGridPositionList();
            Debug.Log("Mover IsValidActionGridPosotion " + validGridPositions.Count + " " +gridPosition.ToString());
            foreach (GridPosition validGridPosition in validGridPositions)
            {
                if(validGridPosition != null && gridPosition == validGridPosition) 
                {
                    Debug.Log("Mover IsValidActionGridPosotion match found "); 
                    isValid = true;
                }
            }
            return isValid; 
        }

        public void ShowValidGridDestinations()
        {
            validGridPositions = GetValidActionGridPositionList();
            GridSystemVisual gridSystemVisual = FindAnyObjectByType<GridSystemVisual>();
            if (gridSystemVisual == null) return ;
            gridSystemVisual.HideAllGridPositions();
            gridSystemVisual.ShowGridPositionList(validGridPositions);
        }


        public List<GridPosition> GetValidActionGridPositionList()
        {
            List<GridPosition> gridPositions = new List<GridPosition>();

            for (int x = -maxGridMoveDistance; x <= maxGridMoveDistance; x++)
            {
                for (int z = -maxGridMoveDistance; z<= maxGridMoveDistance; z++)
                {
                    GridPosition offsetGridPosition  = new GridPosition(x, z);
                    GridPosition testGridPosition =  currentGridPosition + offsetGridPosition;
                    if(!LevelGrid.Instance.IsValidGridPosition(testGridPosition))
                    {
                        continue;
                    }
                    if (currentGridPosition == testGridPosition)
                    {
                        continue;
                    }

                    if(LevelGrid.Instance.IsGridPositionOccupied(testGridPosition))
                    {
                        continue;
                    }
                        
                    gridPositions.Add(testGridPosition);
                }
            }

            return gridPositions;
        }

        //AnimationEvents
        public void FootR()
        {
            PlayFootStepSound();
        }
        public void FootL()
        {
            PlayFootStepSound();
        }

        private void PlayFootStepSound()
        {
            if (footStepSound != null)
            {
                footStepSound.Play();
            }
        }

        public void Cancel()
        {
            if(navMeshAgent.enabled  && !navMeshAgent.isStopped)
            {
                navMeshAgent.isStopped = true;
            }
        }


        public object CaptureState()
        {
            //can also do this usinga struct
            Dictionary<string, object> data = new Dictionary<string, object>();
            data["position"] = new SerializableVector3(transform.position);
            data["rotation"] = new SerializableVector3(transform.eulerAngles);
            return data;
        }
        public void RestoreState(object state)
        {
            Dictionary<string, object> data = (Dictionary<string, object>)state;
            GetComponent<NavMeshAgent>().enabled = false;
            transform.position = ((SerializableVector3)data["position"]).ToVector();
            transform.eulerAngles = ((SerializableVector3)data["rotation"]).ToVector();
            GetComponent<NavMeshAgent>().enabled = true;

        }

        private float GetPathLength(NavMeshPath navMeshPath)
        {
            float totalPathLength = 0f;

            if (navMeshPath.corners.Length < 2)
            {
                return totalPathLength;
            }

            for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
            {
                float distance = Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i + 1]);
                totalPathLength += distance;
            }

            return totalPathLength;
        }

        private bool isInCombat()
        {
            //TODO: return true for now
            return true;
        }


    }
}
    
