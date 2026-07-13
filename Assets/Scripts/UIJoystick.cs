using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform joystickBackground;
    [SerializeField] private RectTransform joystickHandle;
    [SerializeField] private float maxRadius = 100f;

    private Vector2 inputDirection;
    public Vector2 Direction => inputDirection;

    void Start()
    {
        // Reset posisi awal
        joystickHandle.anchoredPosition = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Hitung posisi drag relatif ke joystick background
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint
        );

        // Batasi gerakan handle dalam radius
        inputDirection = Vector2.ClampMagnitude(localPoint, maxRadius);
        joystickHandle.anchoredPosition = inputDirection;

        // Normalisasi arah (-1 sampai 1)
        inputDirection /= maxRadius;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData); // Langsung update saat disentuh
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Reset ke posisi awal saat dilepas
        inputDirection = Vector2.zero;
        joystickHandle.anchoredPosition = Vector2.zero;
    }
}