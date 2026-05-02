using System;
using UnityEngine;

namespace Core
{
    public class PassengerAgent : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2.8f;
        private bool _isMoving;
        private Transform _target;
        private Action<PassengerAgent> _onReached;

        public void MoveTo(Transform target, Action<PassengerAgent> onReached)
        {
            _target = target;
            _onReached = onReached;
            _isMoving = true;
        }

        private void Update()
        {
            if (!_isMoving || _target == null)
            {
                return;
            }

            Vector3 dir = _target.position - transform.position;
            dir.y = 0f;
            float dist = dir.magnitude;

            if (dist <= 0.05f)
            {
                _isMoving = false;
                _onReached?.Invoke(this);
                return;
            }

            Vector3 step = dir.normalized * (moveSpeed * Time.deltaTime);
            transform.position += step;

            if (step.sqrMagnitude > 0.00001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(step.normalized, Vector3.up),
                    Time.deltaTime * 10f
                );
            }
        }
    }
}
