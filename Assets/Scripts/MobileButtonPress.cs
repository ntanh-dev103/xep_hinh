using UnityEngine;
using UnityEngine.EventSystems;

public enum MobileButtonType
{
    Left,
    Right,
    Rotate,
    Down,
    HardDrop,
    Hold,
    Pause,
    Restart
}

public class MobileButtonPress : MonoBehaviour, IPointerDownHandler
{
    public MobileButtonType buttonType;

    public void OnPointerDown(PointerEventData eventData)
    {
        MobileInputController inputController = FindFirstObjectByType<MobileInputController>();

        if (inputController == null)
        {
            Debug.LogError("Không tìm th?y MobileInputController.");
            return;
        }

        switch (buttonType)
        {
            case MobileButtonType.Left:
                inputController.OnLeftButton();
                break;

            case MobileButtonType.Right:
                inputController.OnRightButton();
                break;

            case MobileButtonType.Rotate:
                inputController.OnRotateButton();
                break;

            case MobileButtonType.Down:
                inputController.OnDownButton();
                break;

            case MobileButtonType.HardDrop:
                inputController.OnHardDropButton();
                break;

            case MobileButtonType.Hold:
                inputController.OnHoldButton();
                break;

            case MobileButtonType.Pause:
                inputController.OnPauseButton();
                break;

            case MobileButtonType.Restart:
                inputController.OnRestartButton();
                break;
        }
    }
}