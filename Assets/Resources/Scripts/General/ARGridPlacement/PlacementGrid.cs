using General.Interaction;
using UnityEngine;
using UnityEngine.XR.ARFoundation;


namespace General.Placement
{
    public class PlacementGrid : MonoBehaviour, IGlobalScaleChanger
    {
        [SerializeField] private ARPlane _plane;
        [SerializeField] private MeshFilter _meshFilter;
        [SerializeField] private GridVisualizer _visualizer;
        [SerializeField] private float _cellSize = 0.3f;

        private LogicGrid _logicGrid;


        private void Awake()
        {
            _logicGrid = new LogicGrid(_plane);
            _visualizer.Initialize();
        }


        private void Start()
        {
            GlobalScaler.Instance.AddScaler(this);
        }


        private void OnDestroy()
        {
            GlobalScaler.Instance.RemoveScaler(this);
        }


        private void OnEnable()
        {
            _visualizer.Enable();
            _plane.boundaryChanged += OnUpdatePlane;
        }


        private void OnDisable()
        {
            _visualizer.Disable();
            _plane.boundaryChanged -= OnUpdatePlane;
        }


        private void UpdateGrid(ARPlane plane)
        {
            Vector2 size = plane.size;
            int columns = Mathf.Max(1, Mathf.RoundToInt(size.x / _cellSize));
            int rows = Mathf.Max(1, Mathf.RoundToInt(size.y / _cellSize));

            _logicGrid.UpdateGrid(size, columns, rows, _cellSize);
            _visualizer.UpdateVizualize(size, columns, rows);
        }


        private void OnUpdatePlane(ARPlaneBoundaryChangedEventArgs changedEventArgs)
        {
            ARPlane plane = changedEventArgs.plane;
            
            if (!ARPlaneMeshGenerator.TryGenerateMesh(_meshFilter.mesh, plane.boundary))
                return;

            UpdateGrid(plane);
        }


        public Vector3 GetNearestCell(Vector3 position)
        {
            return _logicGrid.GetNearestCell(position);
        }


        public Vector2Int GetNearestCellIndex(Vector3 position)
        {
            return _logicGrid.GetNearestCellIndex(position);
        }


        public Vector3 GetCellWorldPosition(Vector2Int index)
        {
            return _logicGrid.GetCellWorldPosition(index);
        }


        public void SwitchShowState(bool toShow, bool isForce)
        {
            _visualizer.SwitchShowState(toShow, isForce);
        }


        public void SetScale(float factor)
        {
            _cellSize += factor * _cellSize;
            UpdateGrid(_plane);
        }


        private void OnDrawGizmos()
        {
            _logicGrid.Vizualize();
        }
    }
}