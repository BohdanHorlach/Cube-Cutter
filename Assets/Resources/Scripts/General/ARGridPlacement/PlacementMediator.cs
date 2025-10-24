using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;


namespace General.Placement
{
    public class PlacementMediator : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager _planeManager;
        [SerializeField] private ARInteractorSpawnTrigger _spawnTrigger;

        private Dictionary<TrackableId, PlacementGrid> _trackableIDGrid = new();
        private List<PlacementGrid> _grids = new();
        private ObjectSpawner _objectSpawner;

        public static PlacementMediator Instance { get; private set; }


        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(this);
        }


        private void Start()
        {
            _objectSpawner = _spawnTrigger.objectSpawner;
            _objectSpawner.objectSpawned += OnObjectSpawned;
        }


        private void OnEnable()
        {
            _planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }


        private void OnDisable()
        {
            _planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
            _objectSpawner.objectSpawned -= OnObjectSpawned;
        }


        private void AddGrid(ARPlane plane)
        {
            if (plane.TryGetComponent(out PlacementGrid grid))
            {
                _grids.Add(grid);
                _trackableIDGrid.Add(plane.trackableId, grid);
            }
        }


        private void RemoveGrid(KeyValuePair<TrackableId, ARPlane> plane)
        {
            if (_trackableIDGrid.TryGetValue(plane.Key, out PlacementGrid grid))
            {
                _grids.Remove(grid);
                _trackableIDGrid.Remove(plane.Key);
            }
        }


        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> changedEventArgs)
        {
            foreach (ARPlane plane in changedEventArgs.added)
                AddGrid(plane);

            foreach (KeyValuePair<TrackableId, ARPlane> item in changedEventArgs.removed)
                RemoveGrid(item);
        }


        private void OnObjectSpawned(GameObject gameObject)
        {
            ARPlane plane = _spawnTrigger.lastSpawnedPlane;

            if(_trackableIDGrid.TryGetValue(plane.trackableId, out PlacementGrid grid))
            {
                Pose? pose = Raycaster.Instance.GetTouchInputPose();

                Vector2Int cellIndex = grid.GetNearestCellIndex(pose?.position ?? gameObject.transform.position);
                GridAttachment attachment = gameObject.GetComponent<GridAttachment>();

                grid.SwitchShowState(_spawnTrigger.canTriggered, true);
                attachment.AttachToCell(cellIndex, grid);
            }
        }


        public void SwitchState(bool toShow, bool isForce = false)
        {
            foreach (var grid in _grids)
                grid.SwitchShowState(toShow, isForce);

            _spawnTrigger.canTriggered = toShow;
        }


        public PlacementGrid GetNearestPlane(Vector3 position)
        {
            PlacementGrid nearestPlane = null;
            float minDistance = float.MaxValue;

            foreach (PlacementGrid grid in _grids)
            {
                Vector3 cellPosition = grid.GetNearestCell(position);
                float distanceToCell = Vector3.Distance(cellPosition, position);

                if (distanceToCell < minDistance)
                {
                    nearestPlane = grid;
                    minDistance = distanceToCell;
                }
            }

            return nearestPlane;
        }
    }
}