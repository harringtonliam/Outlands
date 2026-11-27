
using RPG.Movement;
using RPGCharacterAnims.Actions;
using UnityEngine;
using System.Collections.Generic;

namespace RPG.MovementGrid
{
    public class LevelGrid : MonoBehaviour
    {
        public static LevelGrid Instance { get; private set;  }

        [SerializeField] private Transform gridDebugObjectPrefab;
        private GridSystem gridSystem;

        void Awake()
        {
            if(Instance != null)
            {
                Debug.LogError("There is more than one LevelGrid! " + transform + " + " + Instance);
                Destroy(gameObject);
                return;
            }
            Instance = this;

            gridSystem = new GridSystem(10, 10, 2f);
            gridSystem.CreateDebugObjects(gridDebugObjectPrefab);
        }


        public void SetUnitAtGridPosition(GridPosition gridPosition, Mover mover)
        {
            GridObject gridObject = gridSystem.GetGridObject(gridPosition);
            gridObject.AddMover(mover);
        }

        public List<Mover> GetUnitsAtGridPosition(GridPosition gridPosition)
        {
            GridObject gridObject = gridSystem.GetGridObject(gridPosition);
            return gridObject.GetMovers();
        }

        public void ClearUnitAtGridPosition(GridPosition gridPosition, Mover mover)
        {
            GridObject gridObject = gridSystem.GetGridObject(gridPosition);
            gridObject.RemoveMover(mover);
        }

        public void UnitMovedGridPosition(Mover mover, GridPosition fromGridPostion, GridPosition toGridPostion)
        {
            LevelGrid.Instance.ClearUnitAtGridPosition(fromGridPostion, mover);
            LevelGrid.Instance.SetUnitAtGridPosition(toGridPostion, mover);
        }

        public GridPosition GetGridPosition(Vector3 worldPosition) => gridSystem.GetGridPosition(worldPosition);

        public Vector3 GetWorldPosition(GridPosition gridPosition) => gridSystem.GetWorldPosition(gridPosition);

        public bool IsValidGridPosition(GridPosition gridPosition) => gridSystem.IsValidGridPosition(gridPosition);

        public int GetWidth() => gridSystem.GetWidth();
        public int GetHeight() => gridSystem.GetHeight();


        public bool IsGridPositionOccupied(GridPosition gridPosition)
        {
            GridObject gridObject = gridSystem.GetGridObject(gridPosition);
            return gridObject.IsOccupied();

        }
    }

}


