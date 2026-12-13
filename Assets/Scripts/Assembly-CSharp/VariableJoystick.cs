using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class VariableJoystick : Joystick
{
	[global::UnityEngine.SerializeField]
	private float moveThreshold = 1f;

	[global::UnityEngine.SerializeField]
	private JoystickType joystickType;

	private global::UnityEngine.Vector2 fixedPosition = global::UnityEngine.Vector2.zero;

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

	public void SetMode(JoystickType joystickType)
	{
		global::UnityEngine.RectTransform rectTransform = background;
		this.joystickType = joystickType;
		global::UnityEngine.GameObject gameObject;
		bool active;
		if (joystickType != JoystickType.Fixed)
		{
			gameObject = rectTransform.gameObject;
			active = false;
		}
		else
		{
			rectTransform.anchoredPosition = fixedPosition;
			gameObject = background.gameObject;
			active = true;
		}
		gameObject.SetActive(active);
	}

	protected override void Start()
	{
		base.Start();
		global::UnityEngine.Vector2 anchoredPosition = background.anchoredPosition;
		JoystickType mode = joystickType;
		fixedPosition = anchoredPosition;
		SetMode(mode);
	}

	public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		if (joystickType != JoystickType.Fixed)
		{
			global::UnityEngine.Vector2 position = eventData.position;
			background.anchoredPosition = ScreenPointToAnchoredPosition(position);
			background.gameObject.SetActive(value: true);
		}
		OnDrag(eventData);
	}

	public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		if (joystickType != JoystickType.Fixed)
		{
			background.gameObject.SetActive(value: false);
		}
		base.OnPointerUp(eventData);
	}

	protected override void HandleInput(float magnitude, global::UnityEngine.Vector2 normalised, global::UnityEngine.Vector2 radius, global::UnityEngine.Camera cam)
	{
		if (joystickType == JoystickType.Dynamic)
		{
			float num = moveThreshold;
			if (!(num < magnitude))
			{
				base.HandleInput(magnitude, normalised, radius, cam);
				return;
			}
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
