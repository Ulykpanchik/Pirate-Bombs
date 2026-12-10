using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Small "squish" when a button is pressed and a slight grow on hover, so taps feel responsive.
/// Uses unscaled time because menus are open while Time.timeScale = 0.
/// </summary>
public sealed class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    public float pressedScale = 0.94f, hoverScale = 1.03f, speed = 18f;
    Selectable selectable;
    bool pressed, hovered;
    Vector3 baseScale = Vector3.one;

    void Awake() { selectable = GetComponent<Selectable>(); baseScale = transform.localScale; }
    void OnDisable() { pressed = hovered = false; transform.localScale = baseScale; }

    public void OnPointerDown(PointerEventData e) { if (Interactable) pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }
    public void OnPointerEnter(PointerEventData e) { hovered = true; }
    public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; }

    bool Interactable => selectable == null || selectable.IsInteractable();

    void Update()
    {
        float target = !Interactable ? 1f : pressed ? pressedScale : hovered ? hoverScale : 1f;
        float current = transform.localScale.x / Mathf.Max(0.0001f, baseScale.x);
        if (Mathf.Abs(current - target) < 0.001f) return;
        float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = baseScale * next;
    }
}
