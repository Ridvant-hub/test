using UnityEngine;
using UnityEngine.UI;

namespace Core
{
    public class GameUIController : MonoBehaviour
    {
        [SerializeField] private TrainController train;
        [SerializeField] private Text passengersText;
        [SerializeField] private Text wagonsText;
        [SerializeField] private Button addWagonButton;

        private void Awake()
        {
            if (train == null)
            {
                train = FindObjectOfType<TrainController>();
            }

            if (addWagonButton != null)
            {
                addWagonButton.onClick.AddListener(OnAddWagonClicked);
            }

            if (train != null)
            {
                train.OnPassengerCountChanged += UpdatePassengersUI;
                train.OnCarCountChanged += UpdateCarsUI;
                UpdatePassengersUI(train.PassengersInside);
                UpdateCarsUI(train.CarCount);
            }
        }

        private void OnDestroy()
        {
            if (addWagonButton != null)
            {
                addWagonButton.onClick.RemoveListener(OnAddWagonClicked);
            }

            if (train != null)
            {
                train.OnPassengerCountChanged -= UpdatePassengersUI;
                train.OnCarCountChanged -= UpdateCarsUI;
            }
        }

        private void OnAddWagonClicked()
        {
            if (train == null)
            {
                return;
            }

            train.TryAddCar();
        }

        private void UpdatePassengersUI(int count)
        {
            if (passengersText != null)
            {
                passengersText.text = $"Passengers: {count}";
            }
        }

        private void UpdateCarsUI(int count)
        {
            if (wagonsText != null)
            {
                int maxCars = train != null ? train.MaxCars : 5;
                wagonsText.text = $"Wagons: {count}/{maxCars}";
            }

            if (addWagonButton != null)
            {
                addWagonButton.interactable = train != null && count < train.MaxCars;
            }
        }
    }
}
