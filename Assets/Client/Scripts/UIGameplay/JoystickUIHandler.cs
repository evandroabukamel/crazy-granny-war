using UnityEngine;
using UnityEngine.EventSystems;

namespace Client.UIGameplay
{
    public class JoystickUIHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform knob;
        [SerializeField] private float joystickRange = 100f;

        [SerializeField] private JoystickInputMovement movementInputTarget;
        [SerializeField] private JoystickInputAim aimInputTarget;

        private Vector2 _input;

        public void OnPointerDown(PointerEventData eventData) => UpdateJoystick(eventData);
        public void OnDrag(PointerEventData eventData) => UpdateJoystick(eventData);

        public void OnPointerUp(PointerEventData eventData)
        {
            _input = Vector2.zero;
            knob.anchoredPosition = Vector2.zero;
            if (movementInputTarget != null)
                movementInputTarget.OnMovement(Vector2.zero);
            if (aimInputTarget != null)
                aimInputTarget.OnAim(Vector2.zero);
        }

        private void UpdateJoystick(PointerEventData eventData)
        {
            Vector2 pos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position,
                eventData.pressEventCamera, out pos);
            Vector2 clamped = Vector2.ClampMagnitude(pos, joystickRange);
            knob.anchoredPosition = clamped;
            _input = clamped / joystickRange;

            if (movementInputTarget != null)
                movementInputTarget.OnMovement(_input);
            if (aimInputTarget != null)
                aimInputTarget.OnAim(_input);
        }
    }
}
