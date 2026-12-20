using NUnit.Framework;
using RPG.Control;
using RPG.EventBus;
using RPG.Movement;
using System.Collections.Generic;
using UnityEngine;


namespace RPG.MovementGrid
{
    public class GridSystemVisual : MonoBehaviour
    {

        [SerializeField] private Transform gridSystemVisualSinglePrefab;

        private GridSystemVisualSingle[,] gridSystemVisualSingleArray;

        private void Awake()
        {
            Bus<PlayerSelectedEvent>.OnEvent += UpdateGridVisualOnSelection;
            Bus<MovedGridPositionEvent>.OnEvent += UpdateGridVisualOnMove;
        }

        private void OnDestroy()
        {
            Bus<PlayerSelectedEvent>.OnEvent -= UpdateGridVisualOnSelection;
            Bus<MovedGridPositionEvent>.OnEvent -= UpdateGridVisualOnMove;
        }

        void Start()
        {
            if(gridSystemVisualSingleArray == null)
            {
                BuildGridsSystemVisualArray();
            }
        }

        

        public void HideAllGridPositions()
        {
            if (gridSystemVisualSingleArray == null)
            {
                BuildGridsSystemVisualArray();
            }
            for (int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
            {
                for (int z = 0; z < LevelGrid.Instance.GetHeight(); z++)
                {
                    gridSystemVisualSingleArray[x, z].Hide();
                }

            }
        }

        public void ShowGridPositionList(List<GridPosition> gridPositionList)
        {
            if (gridSystemVisualSingleArray == null)
            {
                BuildGridsSystemVisualArray();
            }
            foreach (GridPosition gridPosition in gridPositionList)
            {
                gridSystemVisualSingleArray[gridPosition.x, gridPosition.z].Show();
            }
        }

        private void UpdateGridVisualOnSelection(PlayerSelectedEvent args)
        {
            HideAllGridPositions();

            ////TODO:Get Selected unit
            //PlayerSelector selectedPlayer = args.PlayerSelector;
            ////TODO: get Seleced unit valid grid position list
            //if(selectedPlayer.IsSelected && selectedPlayer.TryGetComponent<Mover>(out Mover selectedPlayerMover))
            //{
            //    var selectedPlayGridPostionList = selectedPlayerMover.GetValidActionGridPositionList();
            //    //TODO: Call grid position list
            //    ShowGridPositionList(selectedPlayGridPostionList);
            //}
        }

        private void UpdateGridVisualOnMove(MovedGridPositionEvent args)
        {
            HideAllGridPositions();

            ////TODO:Get Selected unit
            //Mover mover = args.Mover;
            ////TODO: get Seleced unit valid grid position list
            //var selectedPlayGridPostionList = mover.GetValidActionGridPositionList();
            ////TODO: Call grid position list
            //ShowGridPositionList(selectedPlayGridPostionList);
        }

        private void BuildGridsSystemVisualArray()
        {
            gridSystemVisualSingleArray = new GridSystemVisualSingle[LevelGrid.Instance.GetWidth(), LevelGrid.Instance.GetHeight()];
            for (int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
            {
                for (int z = 0; z < LevelGrid.Instance.GetHeight(); z++)
                {
                    GridPosition gridPosition = new GridPosition(x, z);
                    Transform gridSystemVisualSingleTransform = Instantiate(gridSystemVisualSinglePrefab, LevelGrid.Instance.GetWorldPosition(gridPosition), Quaternion.identity);
                    gridSystemVisualSingleArray[x, z] = gridSystemVisualSingleTransform.GetComponent<GridSystemVisualSingle>();
                }

            }
        }

    }
}
