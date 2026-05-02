using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class TrainController : MonoBehaviour
    {
        [Header("Track")]
        [SerializeField] private Transform trackCenter;
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float wagonSpacing = 2.4f;

        [Header("Cars")]
        [SerializeField] private int initialCars = 2;
        [SerializeField] private int maxCars = 5;
        [SerializeField] private Transform carsRoot;
        [SerializeField] private GameObject locomotiveCabinPrefab;
        [SerializeField] private GameObject carriagePrefab;

        [Header("Doors")]
        [SerializeField] private Transform frontDoorPoint;

        [Header("Snake Sway")]
        [SerializeField] private float swayAmplitudeDegrees = 2f;
        [SerializeField] private float swayFrequency = 2f;
        [SerializeField] private float swayReturnSpeed = 7f;

        private readonly List<Transform> _cars = new List<Transform>();
        private float[] _swayAngleDeg = System.Array.Empty<float>();
        private float _radius;
        private float _angle;
        private bool _isMoving;
        private int _moveDirectionSign = 1;
        private int _passengersInside;

        public bool IsMoving => _isMoving;
        public int CarCount => _cars.Count;
        public int MaxCars => maxCars;
        public int PassengersInside => _passengersInside;
        public Transform FrontDoorPoint => frontDoorPoint;

        public System.Action<int> OnPassengerCountChanged;
        public System.Action<int> OnCarCountChanged;

        private void Awake()
        {
            if (carsRoot == null)
            {
                carsRoot = transform;
            }

            if (trackCenter == null)
            {
                Debug.LogError("Track Center is not assigned.", this);
                enabled = false;
                return;
            }

            Vector3 delta = transform.position - trackCenter.position;
            _radius = new Vector2(delta.x, delta.z).magnitude;
            _angle = Mathf.Atan2(delta.z, delta.x);

            initialCars = Mathf.Clamp(initialCars, 2, maxCars);
            RebuildCars(initialCars);
        }

        private void Update()
        {
            if (_isMoving)
            {
                float angularSpeed = moveSpeed / Mathf.Max(0.01f, _radius);
                _angle += angularSpeed * Time.deltaTime * _moveDirectionSign;
            }

            UpdateSwayAngles();
            UpdateCarsAlongTrack();
        }

        public void SetMoving(bool value)
        {
            SetDrive(value, false);
        }

        public void SetDrive(bool moving, bool reverse)
        {
            _isMoving = moving;
            if (moving)
            {
                _moveDirectionSign = reverse ? -1 : 1;
            }
        }

        public bool TryAddCar()
        {
            if (_cars.Count >= maxCars)
            {
                return false;
            }

            RebuildCars(_cars.Count + 1);
            return true;
        }

        public void AddPassengerInside()
        {
            _passengersInside++;
            OnPassengerCountChanged?.Invoke(_passengersInside);
        }

        private void RebuildCars(int count)
        {
            for (int i = _cars.Count - 1; i >= 0; i--)
            {
                if (_cars[i] != null)
                {
                    Destroy(_cars[i].gameObject);
                }
            }

            _cars.Clear();

            _swayAngleDeg = new float[count];

            for (int i = 0; i < count; i++)
            {
                bool isEdgeCar = i == 0 || i == count - 1;
                GameObject prefab = isEdgeCar ? locomotiveCabinPrefab : carriagePrefab;
                if (prefab == null)
                {
                    Debug.LogError("Car prefab is missing.", this);
                    continue;
                }

                GameObject car = Instantiate(prefab, carsRoot);
                car.name = isEdgeCar ? $"CabinCar_{i + 1}" : $"Carriage_{i + 1}";
                _cars.Add(car.transform);
            }

            OnCarCountChanged?.Invoke(_cars.Count);
        }

        private void UpdateCarsAlongTrack()
        {
            if (_cars.Count == 0)
            {
                return;
            }

            float spacingAngle = wagonSpacing / Mathf.Max(0.01f, _radius);

            for (int i = 0; i < _cars.Count; i++)
            {
                float carAngle = _angle - spacingAngle * i;
                Vector3 pos = trackCenter.position + new Vector3(Mathf.Cos(carAngle), 0f, Mathf.Sin(carAngle)) * _radius;
                _cars[i].position = pos;

                Vector3 tangent = new Vector3(-Mathf.Sin(carAngle), 0f, Mathf.Cos(carAngle));
                if (tangent.sqrMagnitude > 0.0001f)
                {
                    Quaternion alongTrack = Quaternion.LookRotation(tangent, Vector3.up);
                    float roll = i < _swayAngleDeg.Length ? _swayAngleDeg[i] : 0f;
                    _cars[i].rotation = alongTrack;
                    _cars[i].Rotate(tangent.normalized, roll, Space.World);
                }
            }
        }

        private void UpdateSwayAngles()
        {
            for (int i = 0; i < _cars.Count; i++)
            {
                if (i >= _swayAngleDeg.Length)
                {
                    break;
                }

                float target = 0f;
                if (_isMoving)
                {
                    float sign = (i % 2 == 0) ? -1f : 1f;
                    target = sign * swayAmplitudeDegrees * Mathf.Sin(Time.time * swayFrequency);
                }

                _swayAngleDeg[i] = Mathf.Lerp(_swayAngleDeg[i], target, Time.deltaTime * swayReturnSpeed);
            }
        }

    }
}
