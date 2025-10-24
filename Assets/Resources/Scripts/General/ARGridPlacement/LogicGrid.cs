using UnityEngine;
using UnityEngine.XR.ARFoundation;


namespace General.Placement
{
    public class LogicGrid
    {
        private const float CELL_HALF = 0.5f;

        private Vector3[,] _cellCenters;
        private ARPlane _plane;
        private Vector2 _planeSize;
        private Vector2 _actualCellSize;
        private Vector2Int _gridSize;


        public LogicGrid(ARPlane plane)
        {
            _plane = plane;
        }


        public void UpdateGrid(Vector2 planeSize, int columns, int rows, float cellSize)
        {
            _actualCellSize.x = planeSize.x / columns;
            _actualCellSize.y = planeSize.y / rows;

            _cellCenters = new Vector3[columns, rows];
            _gridSize = new Vector2Int(columns, rows);
            _planeSize = planeSize;

            Vector3 gridOriginLocal = Vector3.zero - new Vector3(_planeSize.x * CELL_HALF, 0, _planeSize.y * CELL_HALF);

            for (int x = 0; x < columns; x++)
            {
                for (int z = 0; z < rows; z++)
                {
                    Vector3 localCenter = gridOriginLocal + new Vector3(
                        x * _actualCellSize.x + _actualCellSize.x * CELL_HALF,
                        0f,
                        z * _actualCellSize.y + _actualCellSize.y * CELL_HALF
                    );

                    Vector3 worldCenter = _plane.transform.TransformPoint(localCenter);
                    Vector3 offset = new(-CELL_HALF * cellSize, 0, -CELL_HALF * cellSize);
                    _cellCenters[x, z] = worldCenter + offset;
                }
            }
        }


        public Vector2Int GetNearestCellIndex(Vector3 worldPosition)
        {
            Vector3 localPos = _plane.transform.InverseTransformPoint(worldPosition);
            Vector3 gridOriginLocal = new Vector3(-_planeSize.x * CELL_HALF, 0, -_planeSize.y * CELL_HALF);
            Vector3 localFromOrigin = localPos - gridOriginLocal;

            int x = Mathf.Clamp(Mathf.FloorToInt(localFromOrigin.x / _actualCellSize.x), 0, _gridSize.x - 1);
            int z = Mathf.Clamp(Mathf.FloorToInt(localFromOrigin.z / _actualCellSize.x), 0, _gridSize.y - 1);

            return new Vector2Int(x, z);
        }


        public Vector3 GetNearestCell(Vector3 worldPosition)
        {
            Vector2Int index = GetNearestCellIndex(worldPosition);
            Vector3 cell = _cellCenters[index.x, index.y];

            return cell;
        }


        public Vector3 GetCellWorldPosition(Vector2Int index)
        {
            return _cellCenters[index.x, index.y];
        }


        public void Vizualize()
        {
            if (_cellCenters == null)
                return;

            foreach (var center in _cellCenters)
            {
                Debug.DrawRay(center, Vector3.up * 0.3f, Color.red);
            }
        }
    }
}