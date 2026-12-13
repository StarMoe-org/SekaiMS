using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DynamicJoystick : Joystick
{
	[global::UnityEngine.SerializeField]
	private float moveThreshold = 1f;

	public float MoveThreshold
	{
		get
		{
			return moveThreshold;
		}
		set
		{
			moveThreshold = global::System.Math.Abs(value);
		}
	}

	protected override void Start()
	{
		moveThreshold = global::System.Math.Abs(moveThreshold);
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

	protected override void HandleInput(float magnitude, global::UnityEngine.Vector2 normalised, global::UnityEngine.Vector2 radius, global::UnityEngine.Camera cam)
	{
		float num = moveThreshold;
		if (num < magnitude)
		{
			global::UnityEngine.RectTransform rectTransform = background;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = radius.x * (normalised.x * (magnitude - num)) + anchoredPosition.x,
				y = radius.y * (normalised.y * (magnitude - num)) + anchoredPosition.y
			};
		}
		base.HandleInput(magnitude, normalised, radius, cam);
	}
}
