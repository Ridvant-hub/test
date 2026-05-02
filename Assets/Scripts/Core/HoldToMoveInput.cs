using UnityEngine;
using UnityEngine.EventSystems;

namespace Core
{
    public class HoldToMoveInput : MonoBehaviour
    {
        [SerializeField] private TrainController train;
        [SerializeField] private bool ignoreInputOverUI = true;

        private void Reset()
        {
            train = FindObjectOfType<TrainController>();
        }

        private void Update()
        {
            if (train == null)
            {
                return;
            }

            bool moving = false;
            bool reverse = false;

            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (ignoreInputOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId))
                {
                    moving = false;
                }
                else if (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    moving = true;
                    reverse = false;
                }
            }
            else
            {
                bool left = Input.GetMouseButton(0);
                bool right = Input.GetMouseButton(1);

                bool uiBlocks = ignoreInputOverUI && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

                if (!uiBlocks && (left || right))
                {
                    moving = true;
                    reverse = right && !left;
                }
            }

            train.SetDrive(moving, reverse);
        }
    }
}
