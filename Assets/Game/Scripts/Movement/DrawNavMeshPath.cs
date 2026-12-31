using RPG.EventBus;
using System;
using System.IO;
using Unity.U2D.Physics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

namespace RPG.Movement
{
    [RequireComponent(typeof(LineRenderer))]
    public class DrawNavMeshPath : MonoBehaviour
    {
        [SerializeField] DrawNavMeshPathConfig config;
        [SerializeField] GameObject navMeshPathEndPointPrefab;

        private LineRenderer lineRenderer;
        private GameObject navMeshPathEndPoint;

        private DecalProjector decalProjector;


        private void Awake()
        {
            Bus<EndTurnEvent>.OnEvent += EndOfTurn;
        }

        private void OnDestroy()
        {
            Bus<EndTurnEvent>.OnEvent -= EndOfTurn;
        }



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            lineRenderer = GetComponent<LineRenderer>();
            navMeshPathEndPoint = GameObject.Instantiate(navMeshPathEndPointPrefab, this.transform.position, Quaternion.identity);
            navMeshPathEndPoint.transform.parent = this.transform;
            decalProjector = navMeshPathEndPoint.GetComponentInChildren<DecalProjector>();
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
            float alpha = 1.0f;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { new GradientColorKey(startColor, 0.0f), new GradientColorKey(endColor, 1.0f) },
                new GradientAlphaKey[] { new GradientAlphaKey(alpha, 0.0f), new GradientAlphaKey(alpha, 1.0f)}
                );
            lineRenderer.colorGradient = gradient;
            if(decalProjector != null)  
            {
                Material decalMaterial = decalProjector.material;
                decalMaterial.color = endColor;
            }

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

        private void EndOfTurn(EndTurnEvent args)
        {
            if (args.GameObject == this.gameObject)
            {
                HideNavMeshPath();
            }
        }
    }

}
