using RPG.Attributes;
using RPG.Control;
using RPG.Core;
using RPG.EventBus;
using RPG.Modes;
using RPG.MovementGrid;
using RPG.Saving;
using RPG.Stats;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

namespace RPG.Movement
{
    public class Mover : MonoBehaviour, IAction, ISaveable
    {
        [SerializeField] float maxSpeed = 6f;
        [SerializeField] float maxPathLength = 40f;
        [SerializeField] float maxCombatPathLength = 10f;
        [SerializeField] private int maxGridMoveDistance = 2;
        [SerializeField] AudioSource footStepSound;
        


        public int NumberOfGridSquaresLeftToMove { get; private set; }
        public float RemainingCombatPathLength { get; private set; }
        public float MaxCombatPathLength { get { return maxCombatPathLength; }  }

        NavMeshAgent navMeshAgent;
        Health health;

        private Vector3 currentDestination;
        private float pathLengthToCurrentDestination;
        private PlayerSelector playerSelector;
        private bool isAtDestination;



        private void Awake()
        {
            Bus<StartTurnEvent>.OnEvent += StartOfTurn;
        }

        private void OnDestroy()
        {
            Bus<StartTurnEvent>.OnEvent -= StartOfTurn;
        }

        private void StartOfTurn(StartTurnEvent args)
        {
            if (args.GameObject == this.gameObject)
            {
                RemainingCombatPathLength = CombatPathLenght();
            }
        }

        // Start is called before the first frame update
        void Start()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            health = GetComponent<Health>();
            playerSelector = GetComponent<PlayerSelector>();
            health.deathUpdated += SetNavMeshAgent;
            SetNavMeshAgent();
            currentDestination = transform.position;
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
            if(!isAtDestination && Vector3.Distance(transform.position, currentDestination) < 0.1f)
            {
                //reached destination
                isAtDestination = true;
                GetComponent<ActionScheduler>().CancelCurrentAction();
                RemainingCombatPathLength = Mathf.Clamp(RemainingCombatPathLength - pathLengthToCurrentDestination, 0f, maxCombatPathLength);
                Bus<MoverReachedDestinationEvent>.Raise(new MoverReachedDestinationEvent(this));
            }
            //if(ModeController.Instance.CurrentGameMode == GameModes.Combat && !navMeshAgent.isStopped)
            //{
            //    MoveTo(navMeshAgent.destination, 1.0f);
            //}

        }

        private void SetNavMeshAgent()
        {
            navMeshAgent.enabled = !health.IsDead;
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
            float maxPathLenghtToCheck = maxPathLength;
            if (ModeController.Instance.CurrentGameMode == GameModes.Combat)
            {
                maxPathLenghtToCheck = RemainingCombatPathLength;
            }
            if (GetPathLength(navMeshPath) > maxPathLenghtToCheck) return false;
            return true;
        }


        /// <summary>
        ///     Takes the desired movemnt target and then works out how far along the navmesh path
        ///     the mover can to move to in one combat turn
        /// </summary>
        /// <param name="target">the desired movement target</param>
        /// <returns>
        ///     the position on the navmesh path the mover can move to 
        /// </returns>
        public Vector3 CalcTargetMoverCanMoveTo(Vector3 target)
        {
            if (ModeController.Instance.CurrentGameMode != GameModes.Combat)
                return target;
            //calculate the navmesh path
            NavMeshPath navMeshPath = new NavMeshPath();
            bool hasPath = NavMesh.CalculatePath(transform.position, target, NavMesh.AllAreas, navMeshPath);
            if (!hasPath) return target;
            float pathLengthSoFar = 0f;
            //Then find how far along the path the unit can travel and return that target
            for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
            {
                float pathSectionLength = Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i + 1]);
                pathLengthSoFar += pathSectionLength;
                if (pathLengthSoFar >= RemainingCombatPathLength)
                {
                    float distanceExceededBy = pathLengthSoFar - RemainingCombatPathLength;
                    float distanceToTravelAlongLastLength = pathSectionLength - distanceExceededBy;
                    Vector3 directionOfSection = (navMeshPath.corners[i + 1] - navMeshPath.corners[i]).normalized;
                    target = navMeshPath.corners[i] + (directionOfSection * distanceToTravelAlongLastLength);
                    break;
                }
            }
            return target;
        }


        public void StartMovementAction(Vector3 destination, float speedFraction)
        {
            currentDestination = destination;
            NavMeshPath navMeshPath = new NavMeshPath();
            NavMesh.CalculatePath(transform.position, destination, NavMesh.AllAreas, navMeshPath);
            pathLengthToCurrentDestination = GetPathLength(navMeshPath);
            isAtDestination = false;
            GetComponent<ActionScheduler>().StartAction(this);
            MoveTo(destination, speedFraction);
        }

        public void MoveTo(Vector3 destination, float speedFraction)
        {
            Debug.Log("Mover moveto" + gameObject.name + " " + destination.ToString());
            navMeshAgent.destination = destination;
            float currentMaxSpeed = maxSpeed;
            if (GetComponent<Encumberance>().IsEncumbered())
            {
                currentMaxSpeed = maxSpeed / 2;
            }
            navMeshAgent.speed = currentMaxSpeed * Mathf.Clamp01(speedFraction);
            navMeshAgent.isStopped = false;
        }


        //public bool IsValidActionGridPosition(GridPosition gridPosition)
        //{
        //    //TODO: 27/11/2026 Using validGridPositions.contains causes a stack overflow.  foreach works for some reason
        //    bool isValid = false;
        //    List<GridPosition> validGridPositions = GetValidActionGridPositionList();
        //    Debug.Log("Mover IsValidActionGridPosotion " + validGridPositions.Count + " " +gridPosition.ToString());
        //    foreach (GridPosition validGridPosition in validGridPositions)
        //    {
        //        if(validGridPosition != null && gridPosition == validGridPosition) 
        //        {
        //            Debug.Log("Mover IsValidActionGridPosotion match found "); 
        //            isValid = true;
        //        }
        //    }
        //    return isValid; 
        //}

        //public void ShowValidGridDestinations()
        //{
        //    validGridPositions = GetValidActionGridPositionList();
        //    GridSystemVisual gridSystemVisual = FindAnyObjectByType<GridSystemVisual>();
        //    if (gridSystemVisual == null) return ;
        //    gridSystemVisual.HideAllGridPositions();
        //    gridSystemVisual.ShowGridPositionList(validGridPositions);
        //}


        //public List<GridPosition> GetValidActionGridPositionList()
        //{
        //    List<GridPosition> gridPositions = new List<GridPosition>();


        //    for (int x = -NumberOfGridSquaresLeftToMove; x <= NumberOfGridSquaresLeftToMove; x++)
        //    {
        //        for (int z = -NumberOfGridSquaresLeftToMove; z<= NumberOfGridSquaresLeftToMove; z++)
        //        {
        //            GridPosition offsetGridPosition  = new GridPosition(x, z);
        //            GridPosition testGridPosition =  currentGridPosition + offsetGridPosition;
        //            if(!LevelGrid.Instance.IsValidGridPosition(testGridPosition))
        //            {
        //                continue;
        //            }
        //            if (currentGridPosition == testGridPosition)
        //            {
        //                continue;
        //            }

        //            if(LevelGrid.Instance.IsGridPositionOccupied(testGridPosition))
        //            {
        //                continue;
        //            }
                        
        //            gridPositions.Add(testGridPosition);
        //        }
        //    }
        //    Debug.Log("Mover gridPositionList size of list= " + gridPositions.Count);
        //    return gridPositions;
        //}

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

        private float CombatPathLenght()
        {
            //TODO: calculate the remaining path lenght for combat.  Need to check for health
            float combatPathLenght = maxCombatPathLength;
            if (GetComponent<Encumberance>().IsEncumbered())
            {
                combatPathLenght = combatPathLenght / 2;
            }

            return combatPathLenght;
        }

        



    }
}
    
