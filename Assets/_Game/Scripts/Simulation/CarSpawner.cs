using System.Collections;
using UnityEngine;
using SimGame.Infrastructure;

namespace SimGame.Simulation
{
    /// <summary>
    /// Spawns a configurable number of cars and assigns each a random path
    /// from the RoadNetwork. Cars are staggered over time using a coroutine
    /// so they don't all appear on the same frame (which would cause a hitch).
    ///
    /// Place this component on the "VEHICLES" empty GameObject in your scene.
    /// </summary>
    public class CarSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject _carPrefab;
        [SerializeField] private RoadNetwork _roadNetwork;

        [Header("Spawn Settings")]
        [SerializeField] private int _spawnCount = 10;

        // How many seconds to wait between each car spawn.
        // At 0.2s and 50 cars, all cars are spawned within 10 seconds.
        [SerializeField] private float _spawnInterval = 0.2f;

        // Optional: vary car speeds a little so they don't clump together.
        [SerializeField] private float _minSpeed = 6f;
        [SerializeField] private float _maxSpeed = 12f;

        private void Start()
        {
            if (_carPrefab == null)
            {
                Debug.LogError("[CarSpawner] Car prefab not assigned!", this);
                return;
            }
            if (_roadNetwork == null)
            {
                Debug.LogError("[CarSpawner] RoadNetwork not assigned!", this);
                return;
            }

            // StartCoroutine launches a generator function (IEnumerator).
            // Unity calls it once per frame, resuming after each "yield return".
            StartCoroutine(SpawnCarsWithDelay());
        }

        /// <summary>
        /// Coroutine that spawns cars one at a time with a small delay between each.
        ///
        /// IEnumerator is C#'s generator type — like JS's `function*`.
        /// "yield return new WaitForSeconds(x)" suspends execution for x seconds,
        /// then resumes on the next frame after x seconds have passed.
        /// </summary>
        private IEnumerator SpawnCarsWithDelay()
        {
            for (int i = 0; i < _spawnCount; i++)
            {
                SpawnSingleCar(i);
                yield return new WaitForSeconds(_spawnInterval);
            }

            Debug.Log($"[CarSpawner] Spawned {_spawnCount} cars.");
        }

        private void SpawnSingleCar(int index)
        {
            WaypointPath path = _roadNetwork.GetRandomPath();
            if (path == null || path.Count == 0) return;

            // Instantiate creates a new GameObject from a prefab.
            // The three arguments are: prefab, position, rotation.
            GameObject carGO = Instantiate(
                _carPrefab,
                path.GetWaypoint(0).Position,
                Quaternion.identity,
                transform  // parent — keeps the Hierarchy tidy
            );

            carGO.name = $"Car_{index:D3}";

            // GetComponent<T> retrieves a component of type T from the GameObject.
            // If it returns null the prefab is missing the script — log an error and bail.
            var controller = carGO.GetComponent<CarController>();
            if (controller == null)
            {
                Debug.LogError($"[CarSpawner] Car prefab is missing a CarController component!", this);
                Destroy(carGO);
                return;
            }

            // Randomise speed so cars don't clump together in a convoy.
            controller.SetSpeed(Random.Range(_minSpeed, _maxSpeed));
            controller.AssignPath(path);

            // Register with TrafficManager.
            if (TrafficManager.Instance != null)
                TrafficManager.Instance.RegisterAgent(controller);
        }
    }
}
