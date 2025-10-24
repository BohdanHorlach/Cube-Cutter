using UnityEngine;


namespace General.Placement
{
    public class GridAttachment : MonoBehaviour
    {
        public Vector2Int CellIndex { get; private set; }


        public void AttachToCell(Vector2Int index, PlacementGrid grid)
        {
            CellIndex = index;

            transform.position = grid.GetCellWorldPosition(index);
            transform.rotation = Quaternion.identity;
        }
    }
}