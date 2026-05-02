using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class PassengerStation : MonoBehaviour
    {
        [Header("Spawn")]
        [SerializeField] private List<GameObject> passengerPrefabs = new List<GameObject>();
        [SerializeField] private Transform spawnAreaCenter;
        [SerializeField] private Vector2 spawnAreaSize = new Vector2(3f, 2f);
        [SerializeField] private float spawnInterval = 2f;
        [SerializeField] private int maxPassengers = 10;

        [Header("Boarding")]
        [SerializeField] private float trainStopDistance = 3f;
        [SerializeField] private float boardingTick = 0.12f;

        private readonly List<PassengerAgent> _waitingPassengers = new List<PassengerAgent>();
        private float _spawnTimer;
        private float _boardingTimer;

        public int WaitingCount => _waitingPassengers.Count;

        private void Update()
        {
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= spawnInterval)
            {
                _spawnTimer = 0f;
                TrySpawnPassenger();
            }
        }

        public void HandleBoarding(TrainController train)
        {
            if (train == null || train.IsMoving || _waitingPassengers.Count == 0)
            {
                return;
            }

            float dist = Vector3.Distance(train.transform.position, transform.position);
            if (dist > trainStopDistance)
            {
                return;
            }

            _boardingTimer += Time.deltaTime;
            if (_boardingTimer < boardingTick)
            {
                return;
            }
            _boardingTimer = 0f;

            PassengerAgent passenger = _waitingPassengers[0];
            _waitingPassengers.RemoveAt(0);

            if (passenger != null)
            {
                passenger.MoveTo(train.FrontDoorPoint, (agent) =>
                {
                    train.AddPassengerInside();
                    Destroy(agent.gameObject);
                });
            }
        }

        private void TrySpawnPassenger()
        {
            if (_waitingPassengers.Count >= maxPassengers || passengerPrefabs.Count == 0)
            {
                return;
            }

            GameObject prefab = passengerPrefabs[Random.Range(0, passengerPrefabs.Count)];
            Vector3 center = spawnAreaCenter != null ? spawnAreaCenter.position : transform.position;

            Vector3 randomOffset = new Vector3(
                Random.Range(-spawnAreaSize.x * 0.5f, spawnAreaSize.x * 0.5f),
                0f,
                Random.Range(-spawnAreaSize.y * 0.5f, spawnAreaSize.y * 0.5f)
            );

            GameObject go = Instantiate(prefab, center + randomOffset, Quaternion.identity);
            PassengerAgent agent = go.GetComponent<PassengerAgent>();
            if (agent == null)
            {
                agent = go.AddComponent<PassengerAgent>();
            }

            _waitingPassengers.Add(agent);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = spawnAreaCenter != null ? spawnAreaCenter.position : transform.position;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center + Vector3.up * 0.05f, new Vector3(spawnAreaSize.x, 0.1f, spawnAreaSize.y));

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, trainStopDistance);
        }
    }
}
