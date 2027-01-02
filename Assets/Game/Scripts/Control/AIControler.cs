using RPG.Attributes;
using RPG.Buildings;
using RPG.Combat;
using RPG.Core;
using RPG.EventBus;
using RPG.FurnitureControl;
using RPG.GameTime;
using RPG.Modes;
using RPG.Movement;
using System;
using System.Collections;
using UnityEngine;

namespace RPG.Control
{
    public class AIControler : MonoBehaviour
    {
        [SerializeField] AIRelationship aIRelationship = AIRelationship.Hostile;
        [SerializeField] float chaseDistance = 5f;
        [SerializeField] float suspicionTime = 2f;
        [SerializeField] float aggrevationCoolDownTime = 2f;
        [SerializeField] PatrolPath patrolPath;
        [SerializeField] float waypointTolerance = 1f;
        [SerializeField] float waypointPauseTime = 2f;
        [Range(0f, 1f)]
        [SerializeField] float patrolSpeedFraction = 0.2f;
        [SerializeField] float shoutDistance = 5f;
        [SerializeField] GameObject combatTargetGameObject;
        [SerializeField] GameObject destination;
        [SerializeField] GameObject defaultWorkDestintation;
        [SerializeField] int startHourOfWorkDay = 9;
        [SerializeField] int endHourOfWorkDay = 18;
        [SerializeField] HouseSettings homeHouse;
        [SerializeField] int homeHouseIndex = 0;
        

        private Mover mover;
        private Vector3 guardPosition;
        private float timeSinceLastSawPlayer = Mathf.Infinity;
        private float timeSinceAggrevated = Mathf.Infinity;
        private float timeAtWaypoint = Mathf.Infinity;
        private float timeWithDestination = Mathf.Infinity;
        private int currentWaypointIndex = 0;
        private FurnitureController furnitureController;
        private GameTimeContoller gameTimeController;
        private DestinationSettings.DestintationInfo cachedDestinationInfo;
        private bool isAlreadyAtDesitination = false;

        private bool isMyTurn = false;
        private bool hasMovedThisTurn = false;

        public AIRelationship AIRelationship
        {
            get{ return aIRelationship;}
        }

        private void Awake()
        {
            Bus<StartTurnEvent>.OnEvent += StartOfTurn;
            mover = GetComponent<Mover>();
            if (aIRelationship == AIRelationship.Hostile)
            {
                IsAggrevated();
            }
        }



        private void OnDestroy()
        {
            Bus<StartTurnEvent>.OnEvent -= StartOfTurn;
        }

        // Start is called before the first frame update
        void Start()
        {
            gameTimeController = FindFirstObjectByType<GameTimeContoller>();

            furnitureController = GetComponent<FurnitureController>();

            guardPosition = transform.position;

            isAlreadyAtDesitination = false;
        }

        // Update is called once per frame
        void Update()
        {
            timeSinceLastSawPlayer += Time.deltaTime;
            timeSinceAggrevated += Time.deltaTime;
            timeWithDestination += Time.deltaTime;



            if (GetComponent<Health>().IsDead) return;

            if (InteractWithCombat()) return;
            if (InteractWithMovement()) return;
            //TODO:  31.12.2026 for now don't allow these during combat while turn based movment is developed
            if (ModeController.Instance.CurrentGameMode == GameModes.Combat) return;

            if (InteractWithSuspicion()) return;
            if (InteractWithPatrolPath()) return;
            if (InteractWithDestination()) return;
            if (InteractWithWorkDestination()) return;
            if (InteractWithHomeHouse()) return;
            if (InteractWithGuardPosition()) return;
        }



        public void Aggrevate()
        {
            timeSinceAggrevated = 0;
        }

        public void SetChaseDistance(float newChaseDistance)
        {
            chaseDistance = newChaseDistance;
        }

        public void SetPatrolPath(PatrolPath newPatrolPath)
        {
            patrolPath = newPatrolPath;
            currentWaypointIndex = 0;
        }

        public void SetDesitination(GameObject newDesitination)
        {
            destination = newDesitination;
        }

        public void SetCombatTarget(GameObject target)
        {
            combatTargetGameObject = target;
        }

        private bool InteractWithPatrolPath()
        {
            if (patrolPath == null) return false;

            timeAtWaypoint += Time.deltaTime;

            if (AtWaypoint())
            {
                timeAtWaypoint = 0;
                CycleWaypoint();
            }

            if (currentWaypointIndex < 0)
            {
                patrolPath = null;
                return false;
            }

            GetOffFurnitureIfNeeded();

            if (timeAtWaypoint > waypointPauseTime)
            {
                mover.StartMovementAction(GetCurrentWaypoint(), patrolSpeedFraction);
            }

            return true;
        }

        private bool AtWaypoint()
        {
            float distanceToWayPoint = Vector3.Distance(transform.position, GetCurrentWaypoint());
            if (distanceToWayPoint <= waypointTolerance)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        private bool AtPosition(Vector3 positionToCheck)
        {
            return AtPosition(positionToCheck, waypointTolerance);
        }

        private bool AtPosition(Vector3 positionToCheck, float positionTolerance)
        {
            float distanceToPosition = Vector3.Distance(transform.position, positionToCheck);
            if (distanceToPosition <= positionTolerance)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsDestiationFurniture(Transform destination)
        {
            if (destination == null) return false;

            if (destination.GetComponent<Furniture>() != null)
            {
                return true;
            }
            if (destination.parent != null && destination.parent.GetComponent<Furniture>() != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void GetOffFurnitureIfNeeded()
        {
            if (furnitureController.IsOnFurniture)
            {
                furnitureController.GetOffFurniture();
            }
        }

        private void CycleWaypoint()
        {
            currentWaypointIndex = patrolPath.GetNextIndex(currentWaypointIndex);
        }

        private Vector3 GetCurrentWaypoint()
        {
            return patrolPath.GetWaypoint(currentWaypointIndex);
        }

        
        private bool InteractWithSuspicion()
        {
            if (timeSinceLastSawPlayer < suspicionTime )
            {
                ActionScheduler actionSchduler = GetComponent<ActionScheduler>();
                actionSchduler.CancelCurrentAction();
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool InteractWithDestination()
        {
            if(destination == null) return false;
            DestinationProcessing(destination.gameObject);

            return true;
        }

        private bool InteractWithWorkDestination()
        {
            if (defaultWorkDestintation == null) { return false; }
            if (gameTimeController.CurrentLocalHour < startHourOfWorkDay || gameTimeController.CurrentLocalHour >= endHourOfWorkDay) return false;
            DestinationProcessing(defaultWorkDestintation);

            return true;
        }

        private void DestinationProcessing(GameObject desination)
        {
            GameObject objectToGoTo = desination;
            Vector3 positionToGoTo = objectToGoTo.transform.position;
            var positionTolerance = waypointTolerance;

            DestinationSettings destinationSettings = desination.GetComponent<DestinationSettings>();
            if (destinationSettings != null)
            {
                positionTolerance = destinationSettings.DistanceTolerance;
                if (timeWithDestination >= destinationSettings.RandomDestiationLifeTime)
                {
                    isAlreadyAtDesitination = false;
                    timeWithDestination = 0f;
                    cachedDestinationInfo = destinationSettings.GetDestinationPosition();
                }
                objectToGoTo = cachedDestinationInfo.destinationInfoObject;
                positionToGoTo = cachedDestinationInfo.destinattionInfoPostition;
            }


            //Debug.Log("positionToGoTo  " + gameObject.name + " " + positionToGoTo.x + " " + positionToGoTo.z);
            if (AtPosition(positionToGoTo, positionTolerance))
            {
                if(!isAlreadyAtDesitination)
                {
                    timeWithDestination = 0f;
                    isAlreadyAtDesitination = true;
                }
                bool isItFurniture = InteractWithFurniture(objectToGoTo);
                if(!isItFurniture)
                {
                    StartCoroutine(RotateToFaceDestination());
                }
            }
            else
            {
                GetOffFurnitureIfNeeded();
                mover.StartMovementAction(positionToGoTo, patrolSpeedFraction);
            }
        }

        private IEnumerator RotateToFaceDestination()
        {
            yield return new WaitForSeconds(1f);
            if (cachedDestinationInfo.destinationInfoObject != null)
            {
                mover.Cancel();
                this.transform.rotation = cachedDestinationInfo.destinationInfoObject.transform.rotation;
            }
        }

        private bool InteractWithHomeHouse()
        {
            if (homeHouse == null) return false;
            var positionToGoTo = homeHouse.DayTimeDestinations[homeHouseIndex];
            if (homeHouse.IsNightTime())
            {
                positionToGoTo = homeHouse.NightTimeDestinations[homeHouseIndex];
            }


            if (AtPosition(positionToGoTo.transform.position))
            {
                bool isItFurniture = InteractWithFurniture(positionToGoTo);
            }
            else
            {
                GetOffFurnitureIfNeeded();
                mover.StartMovementAction(positionToGoTo.transform.position, patrolSpeedFraction);
            }
            return true;
        }

        

        private bool InteractWithFurniture(GameObject destination)
        {
            if(destination == null) return false;
            if (!AtPosition(destination.transform.position)) return false;
            if(!IsDestiationFurniture(destination.transform)) return false;
            if(furnitureController.IsInteractingWithFurniture()) return false;
            var furniture = destination.GetComponent<Furniture>();
            mover.Cancel();
            furnitureController.OccupyFurniture(furniture);
            return true;
        }

        private bool InteractWithGuardPosition()
        {

            GetOffFurnitureIfNeeded();

            mover.StartMovementAction(guardPosition, patrolSpeedFraction);
            return true;
        }

        private bool InteractWithMovement()
        {
            if (ModeController.Instance.CurrentGameMode != GameModes.Combat) return false;
            if (!isMyTurn) return false;

            if (GetComponent<ActionScheduler>().GetCurrentAction() != null) return false;

            IsAggrevated();
            var target = mover.CalcTargetMoverCanMoveTo(combatTargetGameObject.transform.position);
            mover.StartMovementAction(target, 1.0f);
            return true;
        }
        
        private bool InteractWithCombat()
        {
            IsAggrevated(); //To set the combat target;

            Fighting fighter = GetComponent<Fighting>();
            if (combatTargetGameObject == null)
            {
                fighter.Cancel();
                return false;
            }
            if (IsAggrevated() && fighter.CanAttack(combatTargetGameObject))
            {
                GetOffFurnitureIfNeeded();
                timeSinceLastSawPlayer = 0;
                fighter.Attack(combatTargetGameObject);
                AggrevateNearbyEnemies();
                CheckForEndOfTurn();
                return true;
            }
            else
            {
                fighter.Cancel();
                return false;
            }
        }

        private void CheckForEndOfTurn()
        {
            throw new NotImplementedException();
        }

        private void AggrevateNearbyEnemies()
        {
            if (aIRelationship != AIRelationship.Hostile) return;

            RaycastHit[] hits = Physics.SphereCastAll(transform.position, shoutDistance, Vector3.up, 0f);
            foreach (var hit in hits)
            {

                AIControler ai = hit.transform.GetComponent<AIControler>();
                if (ai != null && ai != this)
                {
                    ai.Aggrevate();
                }
            }

        }

        private bool IsAggrevated()
        {
            if (timeSinceAggrevated < aggrevationCoolDownTime)
            {
                //aggrevated
                return true;
            }
            return DistanceToCombatTarget() <= chaseDistance;
        }

        private float DistanceToCombatTarget()
        {
            float shortestDistancetToTarget = Mathf.Infinity;
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            foreach (var player in players)
            {
                float distance = Vector3.Distance(player.transform.position, transform.position);
                if (distance < shortestDistancetToTarget)
                {
                    shortestDistancetToTarget = distance;
                    combatTargetGameObject = player;
                }
            }
            return shortestDistancetToTarget;
        }


        private void StartOfTurn(StartTurnEvent args)
        {
            if(args.GameObject == gameObject)
            {
                GetComponent<ActionScheduler>().CancelCurrentAction();
                isMyTurn = true;
                hasMovedThisTurn = false;
            }
            else
            {
                isMyTurn= false;
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, chaseDistance);
        }
    }
}
