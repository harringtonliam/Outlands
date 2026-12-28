using System.IO;
using UnityEngine;
using UnityEngine.AI;

namespace RPG.Movement
{
    [RequireComponent(typeof(LineRenderer))]
    public class DrawNavMeshPath : MonoBehaviour
    {
        [SerializeField] DrawNavMeshPathConfig config;
        [SerializeField] GameObject navMeshPathEndPointPrefab;

        private LineRenderer lineRenderer;
        private GameObject navMeshPathEndPoint;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            lineRenderer = GetComponent<LineRenderer>();
            navMeshPathEndPoint = GameObject.Instantiate(navMeshPathEndPointPrefab, this.transform.position, Quaternion.identity);
            navMeshPathEndPoint.transform.parent = this.transform;
            HideNavMeshPath();
        }

        public void ShowNavMeshPath(NavMeshPath navMeshPath, float maxCombatPathLength, float remainingCombatPathLength)
        {

            float navMeshPathLength = 0f;
            for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
            {
                navMeshPathLength += Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i + 1]);
            }
            config.GetNavMeshPathColor(navMeshPathLength, maxCombatPathLength, remainingCombatPathLength, out Color startColor, out Color endColor);

            lineRenderer.enabled = true;
            lineRenderer.startColor = startColor;
            lineRenderer.endColor = endColor;

            //// Set the number of vertices
            lineRenderer.positionCount = navMeshPath.corners.Length;
            for (int j = 0; j < navMeshPath.corners.Length; j++)
            {
                lineRenderer.SetPosition(j, navMeshPath.corners[j]);
            }
            navMeshPathEndPoint.transform.position = navMeshPath.corners[navMeshPath.corners.Length - 1];
            navMeshPathEndPoint.SetActive(true);
        }


        public void HideNavMeshPath()
        {
            lineRenderer.enabled = false;
            navMeshPathEndPoint.SetActive(false);
        }
        
    }

}
