using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick
{
	protected override void Start()
	{
		base.Start();
		background.gameObject.SetActive(value: false);
	}

	public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		global::UnityEngine.Vector2 position = eventData.position;
		background.anchoredPosition = ScreenPointToAnchoredPosition(position);
		background.gameObject.SetActive(value: true);
		OnDrag(eventData);
	}

	public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		background.gameObject.SetActive(value: false);
		base.OnPointerUp(eventData);
	}
}
