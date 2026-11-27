using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


namespace RPG.MovementGrid
{
    public class GridSystemVisual : MonoBehaviour
    {

        [SerializeField] private Transform gridSystemVisualSinglePrefab;

        private GridSystemVisualSingle[,] gridSystemVisualSingleArray;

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

        private void UpdateGridVisual()
        {
            HideAllGridPositions();

            //TODO:Get Selected unit
            //TODO: get Seleced unit valid grid position list
            //TODO: Call grid position list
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
