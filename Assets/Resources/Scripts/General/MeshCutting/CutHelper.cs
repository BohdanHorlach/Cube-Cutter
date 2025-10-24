using EzySlice;
using System.Collections.Generic;
using UnityEngine;


namespace General.MeshCutting
{
    public class CutHelper : MonoBehaviour
    {
        [SerializeField] private GameObject _origin;
        [SerializeField] private List<RenderData> _renderers;

        private Vector3 _minCutPoint = Vector3.zero; //for visualize on debugging
        private Vector3 _maxCutPoint = Vector3.zero; //for visualize on debugging


        private CutHelper CreateSecondObject()
        {
            GameObject secondObject = Instantiate(_origin, _origin.transform.parent);
            secondObject.transform.position = _origin.transform.position;
            secondObject.transform.rotation = _origin.transform.rotation;
            secondObject.transform.localScale = Vector3.one;

            return secondObject.GetComponent<CutHelper>();
        }


        private void DisableRenderData(int index)
        {
            _renderers[index].Renderer.enabled = false;

            if(_renderers[index].Collider != null)
                _renderers[index].Collider.enabled = false;
        }


        private void ApplyHull(SlicedHull hull, RenderData upper, RenderData lower)
        {
            upper.Mesh.mesh = hull.upperHull;
            lower.Mesh.mesh = hull.lowerHull;

            if (upper.Collider != null)
            {
                upper.Collider.sharedMesh = hull.upperHull;
                lower.Collider.sharedMesh = hull.lowerHull;
            }
        }


        private void KeepOnlyOneSide(Vector3 cutPosition, Vector3 normal, CutHelper origin, CutHelper second, int index)
        {
            UnityEngine.Plane plane = new UnityEngine.Plane(normal, cutPosition);
            Vector3 originCenter = origin._renderers[index].Renderer.bounds.center;

            bool isAbove = plane.GetSide(originCenter);

            if (isAbove)
                second.DisableRenderData(index);
            else
                origin.DisableRenderData(index);
        }


        private void UpdateMinMaxCutPoint(List<Vector3> cutPoints, Transform renderer)
        {
            if (cutPoints == null || cutPoints.Count == 0)
                return;

            Vector3 min = cutPoints[0];
            Vector3 max = cutPoints[0];

            foreach (var p in cutPoints)
            {
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }

            _minCutPoint = renderer.TransformPoint(min);
            _maxCutPoint = renderer.TransformPoint(max);
        }


        private List<Vector3> GetMinMaxCutPoints(List<Vector3> cutPoints)
        {
            UpdateMinMaxCutPoint(cutPoints, _renderers[0].Renderer.transform);

            return new List<Vector3>() { _maxCutPoint, _minCutPoint };
        }


        private void DestroyUnvisibleObject(CutHelper origin, CutHelper secontCut)
        {
            Renderer mainRenderer = origin._renderers[0].Renderer;

            if (mainRenderer.enabled == false)
                Destroy(origin.gameObject);
            else
                Destroy(secontCut.gameObject);
        }


        public List<Vector3> CutMesh(Vector3 cutPosition, Vector3 normal)
        {
            CutHelper secondCut = CreateSecondObject();
            List<Vector3> cutPoints = null;

            for (int i = 0; i < _renderers.Count; i++) 
            {
                if (_renderers[i].Renderer.enabled == false)
                    continue;

                GameObject visualize = _renderers[i].Renderer.gameObject;
                Material material = _renderers[i].Renderer.sharedMaterial;
                List<Vector3> cutPointBuffer = new();
                SlicedHull hull = visualize.Slice(cutPosition, normal, out cutPointBuffer, material);

                if (cutPoints == null || cutPoints.Count == 0)
                    cutPoints = cutPointBuffer;

                if (hull != null)
                    ApplyHull(hull, _renderers[i], secondCut._renderers[i]);
                else
                    KeepOnlyOneSide(cutPosition, normal, this, secondCut, i);
            }

            if (cutPoints != null)
                return GetMinMaxCutPoints(cutPoints);

            DestroyUnvisibleObject(this, secondCut);
            return null;
        }


        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_maxCutPoint, 0.01f);

            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_minCutPoint, 0.01f);
        }
    }
}