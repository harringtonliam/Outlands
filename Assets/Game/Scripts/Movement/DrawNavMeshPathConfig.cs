using System;
using System.IO.Hashing;
using Unity.VisualScripting;
using UnityEngine;

namespace RPG.Movement
{
    [CreateAssetMenu(fileName = "DrawNavMeshPathConfig", menuName = "Movement/DrawNavMeshPathConfig")]
    public class DrawNavMeshPathConfig : ScriptableObject
    {
        [SerializeField] NavMeshPathColor[] navMeshPathColors;
        [SerializeField] Color defaultColor;

        public bool GetNavMeshPathColor(float navMeshPathLenght, float maxCombatPathLenght, float remainingCombatPathLength, out Color startColor, out Color endColor)
        {
            startColor = defaultColor; 
            endColor = defaultColor;
            float percentageOfMovementAtTheStart = Mathf.Clamp((remainingCombatPathLength /maxCombatPathLenght) * 100, 0f, 100f);
            Debug.Log("GetNavMeshPathColor percentageOfMovementAtTheStart=" + percentageOfMovementAtTheStart);
            
            float percentageOfMovementAtTheEnd = Mathf.Clamp(((remainingCombatPathLength - navMeshPathLenght) / maxCombatPathLenght) *100, 0f, 100f);
            Debug.Log("GetNavMeshPathColor percentageOfMovementAtTheEnd=" + percentageOfMovementAtTheEnd);
            Array.Sort(navMeshPathColors, (x1, x2) => x1.percentageOfMovementLower.CompareTo(x2.percentageOfMovementLower));
            Array.Reverse(navMeshPathColors);
            //Find StartColor
            foreach (NavMeshPathColor navMeshPathColor in navMeshPathColors)
            {
                if(percentageOfMovementAtTheStart >= navMeshPathColor.percentageOfMovementLower)
                {
                    startColor = navMeshPathColor.pathColor; 
                    break;    
                }
            }
            //FindEndColor
            foreach (NavMeshPathColor navMeshPathColor in navMeshPathColors)
            {
                if (percentageOfMovementAtTheEnd >= navMeshPathColor.percentageOfMovementLower)
                {
                    endColor = navMeshPathColor.pathColor; 
                    break;
                }
            }

            return true;
        }
    }

    public enum PathColourType
    {
        StartPathColor,
        EndPathColour
    }

    [Serializable]
    public struct NavMeshPathColor
    {
        public float percentageOfMovementLower;
        public Color pathColor;
    }
}


