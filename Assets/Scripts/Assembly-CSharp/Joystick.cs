using System;
using Beebyte.Obfuscator;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IPointerUpHandler
{
	public float Limit = 1f;

	[global::UnityEngine.SerializeField]
	private float handleRange = 1f;

	[global::UnityEngine.SerializeField]
	private float deadZone;

	[global::UnityEngine.SerializeField]
	private AxisOptions axisOptions;

	[global::UnityEngine.SerializeField]
	private bool snapX;

	[global::UnityEngine.SerializeField]
	private bool snapY;

	[global::UnityEngine.SerializeField]
	protected global::UnityEngine.RectTransform background;

	[global::UnityEngine.SerializeField]
	private global::UnityEngine.RectTransform handle;

	private global::UnityEngine.RectTransform baseRect;

	private global::UnityEngine.Canvas canvas;

	private global::UnityEngine.Camera cam;

	private global::UnityEngine.Vector2 input = global::UnityEngine.Vector2.zero;

	public float Horizontal
	{
		get
		{
			bool flag = snapX;
			float x = input.x;
			if (flag)
			{
				return SnapFloat(x, AxisOptions.Horizontal);
			}
			return x;
		}
	}

	public float Vertical
	{
		get
		{
			bool flag = snapY;
			float y = input.y;
			if (flag)
			{
				return SnapFloat(y, AxisOptions.Vertical);
			}
			return y;
		}
	}

	public global::UnityEngine.Vector2 Direction
	{
		get
		{
			bool flag = snapX;
			float num = input.x;
			if (flag)
			{
				num = SnapFloat(num, AxisOptions.Horizontal);
			}
			bool flag2 = snapY;
			float num2 = input.y;
			if (flag2)
			{
				num2 = SnapFloat(num2, AxisOptions.Vertical);
			}
			return new global::UnityEngine.Vector2
			{
				x = num,
				y = num2
			};
		}
	}

	public float HandleRange
	{
		get
		{
			return handleRange;
		}
		set
		{
			handleRange = global::System.Math.Abs(value);
		}
	}

	public float DeadZone
	{
		get
		{
			return deadZone;
		}
		set
		{
			deadZone = global::System.Math.Abs(value);
		}
	}

	public AxisOptions AxisOptions
	{
		get
		{
			return AxisOptions;
		}
		set
		{
			axisOptions = value;
		}
	}

	public bool SnapX
	{
		get
		{
			return snapX;
		}
		set
		{
			snapX = value;
		}
	}

	public bool SnapY
	{
		get
		{
			return snapY;
		}
		set
		{
			snapY = value;
		}
	}

	protected virtual void Start()
	{
		float value = handleRange;
		float value2 = deadZone;
		handleRange = global::System.Math.Abs(value);
		deadZone = global::System.Math.Abs(value2);
		baseRect = GetComponent<global::UnityEngine.RectTransform>();
		canvas = GetComponentInParent<global::UnityEngine.Canvas>();
		if (canvas == null)
		{
			global::UnityEngine.Debug.LogError("The Joystick is not placed inside a canvas");
		}
		background.pivot = new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		};
		handle.anchorMin = new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		};
		handle.anchorMax = new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		};
		handle.pivot = new global::UnityEngine.Vector2
		{
			x = 0.5f,
			y = 0.5f
		};
		handle.anchoredPosition = global::UnityEngine.Vector2.zero;
		cam = null;
		if (canvas.renderMode == global::UnityEngine.RenderMode.ScreenSpaceCamera)
		{
			cam = canvas.worldCamera;
		}
	}

	public virtual void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		OnDrag(eventData);
	}

	[global::Beebyte.Obfuscator.SkipAttribute]
	public virtual void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		global::UnityEngine.Vector2 vector = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(cam, background.position);
		global::UnityEngine.Vector2 sizeDelta = background.sizeDelta;
		global::UnityEngine.Canvas canvas = this.canvas;
		float y = eventData.position.y;
		float x = eventData.position.x;
		float scaleFactor = canvas.scaleFactor;
		AxisOptions axisOptions = this.axisOptions;
		input = new global::UnityEngine.Vector2
		{
			x = (x - vector.x) / (sizeDelta.x * 0.5f * scaleFactor),
			y = (y - vector.y) / (sizeDelta.y * 0.5f * scaleFactor)
		};
		switch (axisOptions)
		{
		case AxisOptions.Horizontal:
			input.y = 0f;
			break;
		case AxisOptions.Vertical:
			input.x = 0f;
			break;
		}
		float x2 = input.x;
		float y2 = input.y;
		float x3 = input.x;
		float y3 = input.y;
		float y4;
		float x4;
		if ((float)global::System.Math.Sqrt(x3 * x3 + y3 * y3) > 1E-05f)
		{
			float num = x3 / (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3);
			y4 = y3 / (float)global::System.Math.Sqrt(x3 * x3 + y3 * y3);
			x4 = num;
		}
		else
		{
			x4 = global::UnityEngine.Vector2.zero.x;
			y4 = global::UnityEngine.Vector2.zero.y;
		}
		HandleInput(cam: cam, magnitude: (float)global::System.Math.Sqrt(x2 * x2 + y2 * y2), normalized: new global::UnityEngine.Vector2
		{
			x = x4,
			y = y4
		}, radius: new global::UnityEngine.Vector2
		{
			x = sizeDelta.x * 0.5f,
			y = sizeDelta.y * 0.5f
		});
		global::UnityEngine.RectTransform rectTransform = handle;
		float x5 = input.x;
		float y5 = input.y;
		float num2 = handleRange;
		rectTransform.anchoredPosition = new global::UnityEngine.Vector2
		{
			x = num2 * (sizeDelta.x * 0.5f * x5),
			y = num2 * (sizeDelta.y * 0.5f * y5)
		};
	}

	protected virtual void HandleInput(float magnitude, global::UnityEngine.Vector2 normalized, global::UnityEngine.Vector2 radius, global::UnityEngine.Camera cam)
	{
		if (deadZone < magnitude)
		{
			float limit = Limit;
			if (limit < magnitude)
			{
				float num = normalized.x * limit;
				float y = normalized.y * limit;
				float x = num;
				input = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
		}
		else
		{
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			input = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}
	}

	private void FormatInput()
	{
		switch (axisOptions)
		{
		case AxisOptions.Horizontal:
			input.y = 0f;
			break;
		case AxisOptions.Vertical:
			input.x = 0f;
			break;
		}
	}

	private float SnapFloat(float value, AxisOptions snapAxis)
	{
		if (value != 0f)
		{
			if (axisOptions != AxisOptions.Both)
			{
				if (value > 0f)
				{
					return 1f;
				}
				return (value < 0f) ? (-1f) : 0f;
			}
			float x = input.x;
			float y = input.y;
			float x2 = global::UnityEngine.Vector2.up.x;
			float y2 = global::UnityEngine.Vector2.up.y;
			float num;
			if ((float)global::System.Math.Sqrt((x * x + y * y) * (x2 * x2 + y2 * y2)) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((x * x2 + y * y2) / (float)global::System.Math.Sqrt((x * x + y * y) * (x2 * x2 + y2 * y2)) < -1f))
				{
					float num2 = (x * x2 + y * y2) / (float)global::System.Math.Sqrt((x * x + y * y) * (x2 * x2 + y2 * y2));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			switch (snapAxis)
			{
			default:
				return value;
			case AxisOptions.Horizontal:
				if (num < 22.5f)
				{
					return 0f;
				}
				if (!(num > 157.5f))
				{
					break;
				}
				return 0f;
			case AxisOptions.Vertical:
				if (!(num > 67.5f) || !(num < 112.5f))
				{
					break;
				}
				return 0f;
			}
			return (!(value > 0f)) ? (-1f) : 1f;
		}
		return value;
	}

	public virtual void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
	{
		global::UnityEngine.RectTransform rectTransform = handle;
		input = global::UnityEngine.Vector2.zero;
		rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
	}

	protected global::UnityEngine.Vector2 ScreenPointToAnchoredPosition(global::UnityEngine.Vector2 screenPosition)
	{
		float y;
		float x;
		if (global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, screenPosition, cam, out var localPoint))
		{
			global::UnityEngine.Vector2 pivot = baseRect.pivot;
			global::UnityEngine.Vector2 sizeDelta = baseRect.sizeDelta;
			global::UnityEngine.Vector2 anchorMax = background.anchorMax;
			global::UnityEngine.Vector2 sizeDelta2 = baseRect.sizeDelta;
			float num = pivot.x * sizeDelta.x + (localPoint.x - anchorMax.x * sizeDelta2.x);
			y = pivot.y * sizeDelta.y + (localPoint.y - anchorMax.y * sizeDelta2.y);
			x = num;
		}
		else
		{
			x = global::UnityEngine.Vector2.zero.x;
			y = global::UnityEngine.Vector2.zero.y;
		}
		return new global::UnityEngine.Vector2
		{
			x = x,
			y = y
		};
	}
}
