using UnityEngine;

namespace Core
{
    public class TrainGameLoop : MonoBehaviour
    {
        [SerializeField] private TrainController train;
        [SerializeField] private PassengerStation station;

        private void Reset()
        {
            train = FindObjectOfType<TrainController>();
            station = FindObjectOfType<PassengerStation>();
        }

        private void Update()
        {
            if (train == null || station == null)
            {
                return;
            }

            station.HandleBoarding(train);
        }
    }
}
