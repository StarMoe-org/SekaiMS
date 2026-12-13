using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class GestureLayer : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		private readonly float pinchThresholdAdjustValue = 2f;

		private readonly float duoDragThreshold = 0.75f;

		[global::UnityEngine.SerializeField]
		private float longTouchThreshold;

		private GestureType[] singleTapGestures;

		private GestureType[] doubleTapGestures;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> trackingTouchList;

		private GestureType trackingGesture;

		private GestureType lastGesture;

		private float rotationThreshold;

		private float pinchThreshold;

		private float dragThreshold;

		private float lastGesturedTime;

		private float TouchingTime;

		private float dragDelta;

		private float pinchDelta;

		private float rotationDelta;

		public float ConsecutiveTapThreshold { get; set; }

		public float LongTouchThreshold => longTouchThreshold;

		private void Start()
		{
			trackingTouchList.Capacity = 5;
			int num = global::System.Math.Min(global::UnityEngine.Screen.currentResolution.width, global::UnityEngine.Screen.currentResolution.height);
			float num2 = pinchThresholdAdjustValue;
			pinchThreshold = (float)num / 100f * num2;
			dragThreshold = (float)num / 100f;
		}

		private void OnDisable()
		{
			ClearTracking();
		}

		public void EnableGesture(bool enable)
		{
			enabled = enable;
		}

		private void Update()
		{
			GestureType gestureType = DetectLongTouchGesture();
			if (gestureType != GestureType.NONE)
			{
				BeginGesture(gestureType);
			}
			WheelAsPinch();
		}

		/// <summary>
		/// SekaiMS: a desktop has no second finger, so a mouse wheel notch over this layer (not over a list or a button) is
		/// a short pinch: each notch twenty drag thresholds of finger spread (about a fifth of a phone screen), wheel up
		/// zooms in as spreading does.
		/// </summary>
		private void WheelAsPinch()
		{
			float wheel = global::Sekai.MSPlayer.MSKeys.Wheel();
			if (wheel == 0f || trackingTouchList.Count > 0 || !global::Sekai.MSPlayer.MSKeys.PointerOn(gameObject))
			{
				return;
			}
			foreach (InputState state in new[] { InputState.BEGAN, InputState.UPDATE, InputState.END })
			{
				GestureEventData data = new GestureEventData(GestureType.PINCH, new global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData>());
				data.ChangeState(state);
				data.DeltaFloat = state == InputState.UPDATE ? wheel * dragThreshold * 20f : 0f;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.Gesture, data);
			}
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (isActiveAndEnabled)
			{
				if (GetTrackingTouchData(eventData.pointerId) != null)
				{
					ClearTracking();
				}
				TouchData item = new TouchData(eventData.pointerId, eventData.pressPosition);
				trackingTouchList.Add(item);
				GestureType gestureType = DetectTapGesture();
				if (gestureType != GestureType.NONE)
				{
					BeginGesture(gestureType);
				}
				else if (trackingGesture != GestureType.NONE)
				{
					OnGestureCancel();
					trackingGesture = GestureType.NONE;
					pinchDelta = 0f;
					rotationDelta = 0f;
					dragDelta = 0f;
				}
			}
		}

		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (isActiveAndEnabled && GetTrackingTouchData(eventData.pointerId) == null)
			{
				if (trackingGesture != GestureType.NONE)
				{
					OnGestureCancel();
					trackingGesture = GestureType.NONE;
					pinchDelta = 0f;
					rotationDelta = 0f;
					dragDelta = 0f;
				}
				TouchData item = new TouchData(eventData.pointerId, eventData.pressPosition);
				trackingTouchList.Add(item);
			}
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!isActiveAndEnabled)
			{
				return;
			}
			TouchData trackingTouchData = GetTrackingTouchData(eventData.pointerId);
			if (trackingTouchData == null)
			{
				return;
			}
			trackingTouchData.CurrentPosition = eventData.position;
			trackingTouchData.Delta = eventData.delta;
			GestureType gestureType = DetectMotionGesture();
			if (gestureType != GestureType.NONE)
			{
				if (gestureType != trackingGesture)
				{
					BeginGesture(gestureType);
				}
				pinchDelta = 0f;
				rotationDelta = 0f;
				dragDelta = 0f;
			}
			if (trackingGesture != GestureType.NONE)
			{
				OnGestureMoved();
			}
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			OnPointerUpInternal(eventData, eventData.dragging);
		}

		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			OnPointerUpInternal(eventData, dragging: false);
		}

		private void OnPointerUpInternal(global::UnityEngine.EventSystems.PointerEventData eventData, bool dragging)
		{
			if (!dragging)
			{
				TouchData trackingTouchData = GetTrackingTouchData(eventData.pointerId);
				if (trackingTouchData != null)
				{
					trackingTouchData.CurrentPosition = eventData.position;
					trackingTouchData.Delta = eventData.delta;
					EndGesture();
					trackingTouchList.Remove(trackingTouchData);
				}
			}
		}

		private void BeginGesture(GestureType gesture)
		{
			if (gesture == GestureType.NONE)
			{
				return;
			}
			GestureType gestureType = trackingGesture;
			if (gestureType != gesture)
			{
				if (gestureType != GestureType.NONE)
				{
					OnGestureCancel();
					pinchDelta = 0f;
					rotationDelta = 0f;
					dragDelta = 0f;
				}
				trackingGesture = gesture;
				OnGestureBegan();
			}
		}

		private void MoveGesture()
		{
			if (trackingGesture != GestureType.NONE)
			{
				OnGestureMoved();
			}
		}

		private void EndGesture()
		{
			if (trackingGesture != GestureType.NONE)
			{
				OnGestureEnd();
				GestureType gestureType = trackingGesture;
				trackingGesture = GestureType.NONE;
				lastGesture = gestureType;
				lastGesturedTime = global::UnityEngine.Time.realtimeSinceStartup;
				pinchDelta = 0f;
				rotationDelta = 0f;
				dragDelta = 0f;
			}
		}

		private void CanselGesture()
		{
			if (trackingGesture != GestureType.NONE)
			{
				OnGestureCancel();
				trackingGesture = GestureType.NONE;
				pinchDelta = 0f;
				rotationDelta = 0f;
				dragDelta = 0f;
			}
		}

		private TouchData GetTrackingTouchData(int id)
		{
			return trackingTouchList.Find((TouchData d) => d.PointerID == id);
		}

		private GestureType DetectTapGesture()
		{
			GestureType gestureType;
			foreach (TouchData trackingTouch in trackingTouchList)
			{
				global::UnityEngine.Vector2 currentPosition = trackingTouch.CurrentPosition;
				global::UnityEngine.Vector2 startPosition = trackingTouch.StartPosition;
				float num = dragThreshold;
				if (!((float)global::System.Math.Sqrt((currentPosition.x - startPosition.x) * (currentPosition.x - startPosition.x) + (currentPosition.y - startPosition.y) * (currentPosition.y - startPosition.y)) > num))
				{
					continue;
				}
				gestureType = GestureType.NONE;
				return gestureType;
			}
			switch (trackingGesture)
			{
			case GestureType.TAP:
				gestureType = GestureType.DUO_TAP;
				break;
			case GestureType.LONG_TOUCH:
				gestureType = GestureType.DUO_TAP;
				break;
			default:
			{
				int count = trackingTouchList.Count;
				if (count == 0)
				{
					gestureType = GestureType.NONE;
					break;
				}
				if (count > 1)
				{
					gestureType = GestureType.NONE;
					break;
				}
				GestureType[] array = singleTapGestures;
				if ((uint)(count + -1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				GestureType[] array2 = doubleTapGestures;
				if ((uint)(count + -1) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				gestureType = array[count + -1];
				if (lastGesture == gestureType)
				{
					GestureType gestureType2 = array2[count + -1];
					if (global::UnityEngine.Time.realtimeSinceStartup - lastGesturedTime < ConsecutiveTapThreshold)
					{
						gestureType = gestureType2;
					}
				}
				break;
			}
			}
			return gestureType;
		}

		private GestureType DetectMotionGesture()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list = trackingTouchList;
			if (list.Count == 2)
			{
				TouchData touchData = list.ElementAtOrDefault(0);
				TouchData touchData2 = trackingTouchList.ElementAtOrDefault(1);
				global::UnityEngine.Vector2 currentPosition = touchData2.CurrentPosition;
				global::UnityEngine.Vector2 currentPosition2 = touchData.CurrentPosition;
				global::UnityEngine.Vector2 delta = touchData2.Delta;
				global::UnityEngine.Vector2 delta2 = touchData.Delta;
				float num2;
				float num3;
				if ((float)global::System.Math.Sqrt(delta2.x * delta2.x + delta2.y * delta2.y) > 1E-05f)
				{
					float num = delta2.x / (float)global::System.Math.Sqrt(delta2.x * delta2.x + delta2.y * delta2.y);
					num2 = delta2.y / (float)global::System.Math.Sqrt(delta2.x * delta2.x + delta2.y * delta2.y);
					num3 = num;
				}
				else
				{
					global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
					float x = zero.x;
					num2 = zero.y;
					num3 = x;
				}
				global::UnityEngine.Vector2 delta3 = touchData2.Delta;
				float num5;
				float num6;
				if ((float)global::System.Math.Sqrt(delta3.x * delta3.x + delta3.y * delta3.y) > 1E-05f)
				{
					float num4 = delta3.x / (float)global::System.Math.Sqrt(delta3.x * delta3.x + delta3.y * delta3.y);
					num5 = delta3.y / (float)global::System.Math.Sqrt(delta3.x * delta3.x + delta3.y * delta3.y);
					num6 = num4;
				}
				else
				{
					global::UnityEngine.Vector2 zero2 = global::UnityEngine.Vector2.zero;
					float x2 = zero2.x;
					num5 = zero2.y;
					num6 = x2;
				}
				if (num3 * num6 + num2 * num5 > duoDragThreshold)
				{
					float num7 = dragDelta;
					float num8 = dragThreshold;
					dragDelta = (float)global::System.Math.Sqrt((currentPosition2.x + (currentPosition.x - currentPosition2.x) * 0.5f - (currentPosition2.x - delta2.x + (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * 0.5f)) * (currentPosition2.x + (currentPosition.x - currentPosition2.x) * 0.5f - (currentPosition2.x - delta2.x + (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * 0.5f)) + (currentPosition2.y + (currentPosition.y - currentPosition2.y) * 0.5f - (currentPosition2.y - delta2.y + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * 0.5f)) * (currentPosition2.y + (currentPosition.y - currentPosition2.y) * 0.5f - (currentPosition2.y - delta2.y + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * 0.5f))) + num7;
					if ((float)global::System.Math.Sqrt((currentPosition2.x + (currentPosition.x - currentPosition2.x) * 0.5f - (currentPosition2.x - delta2.x + (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * 0.5f)) * (currentPosition2.x + (currentPosition.x - currentPosition2.x) * 0.5f - (currentPosition2.x - delta2.x + (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * 0.5f)) + (currentPosition2.y + (currentPosition.y - currentPosition2.y) * 0.5f - (currentPosition2.y - delta2.y + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * 0.5f)) * (currentPosition2.y + (currentPosition.y - currentPosition2.y) * 0.5f - (currentPosition2.y - delta2.y + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * 0.5f))) + num7 > num8 + num8)
					{
						return GestureType.DUO_DRAG;
					}
				}
				float num9 = pinchDelta;
				float num10 = pinchThreshold;
				pinchDelta = (float)global::System.Math.Sqrt((currentPosition.x - currentPosition2.x) * (currentPosition.x - currentPosition2.x) + (currentPosition.y - currentPosition2.y) * (currentPosition.y - currentPosition2.y)) + (float)global::System.Math.Sqrt((currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * (currentPosition.y - delta.y - (currentPosition2.y - delta2.y))) + num9;
				if (global::System.Math.Abs((float)global::System.Math.Sqrt((currentPosition.x - currentPosition2.x) * (currentPosition.x - currentPosition2.x) + (currentPosition.y - currentPosition2.y) * (currentPosition.y - currentPosition2.y)) + (float)global::System.Math.Sqrt((currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * (currentPosition.y - delta.y - (currentPosition2.y - delta2.y))) + num9) > num10)
				{
					return GestureType.PINCH;
				}
				list = trackingTouchList;
			}
			if (list.Count == 1)
			{
				TouchData touchData3 = list.FirstOrDefault();
				float num11 = dragDelta;
				float x3 = touchData3.Delta.x;
				float y = touchData3.Delta.y;
				float num12 = dragThreshold;
				dragDelta = num11 + (float)global::System.Math.Sqrt(x3 * x3 + y * y);
				if (!(num11 + (float)global::System.Math.Sqrt(x3 * x3 + y * y) > num12))
				{
					return GestureType.NONE;
				}
				return GestureType.DRAG;
			}
			return GestureType.NONE;
		}

		private GestureType DetectLongTouchGesture()
		{
			if (trackingGesture == GestureType.TAP)
			{
				foreach (TouchData trackingTouch in trackingTouchList)
				{
					global::UnityEngine.Vector2 currentPosition = trackingTouch.CurrentPosition;
					global::UnityEngine.Vector2 startPosition = trackingTouch.StartPosition;
					float num = dragThreshold;
					if (!((float)global::System.Math.Sqrt((currentPosition.x - startPosition.x) * (currentPosition.x - startPosition.x) + (currentPosition.y - startPosition.y) * (currentPosition.y - startPosition.y)) > num))
					{
						continue;
					}
					return GestureType.NONE;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list = trackingTouchList;
				int count = list.Count;
				if (count == 0)
				{
					return GestureType.NONE;
				}
				if (count >= 2)
				{
					return GestureType.NONE;
				}
				TouchData touchData = list.Last();
				if (touchData.touchingTime < float.MaxValue)
				{
					touchData.UpdateTouchTime();
				}
				return (GestureType)((((trackingTouchList.Last().touchingTime > longTouchThreshold) ? 1 : 0) & 1) << 7);
			}
			return GestureType.NONE;
		}

		private void ClearTracking()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list = trackingTouchList;
			trackingGesture = GestureType.NONE;
			lastGesture = GestureType.NONE;
			lastGesturedTime = 0f;
			pinchDelta = 0f;
			rotationDelta = 0f;
			dragDelta = 0f;
			int count = list.Count;
			list.Clear();
		}

		private void ClearGestureParams()
		{
			pinchDelta = 0f;
			rotationDelta = 0f;
			dragDelta = 0f;
		}

		private GestureEventData CreateGestureData()
		{
			GestureEventData gestureEventData = new GestureEventData(trackingGesture, trackingTouchList);
			if (trackingGesture == GestureType.DRAG)
			{
				gestureEventData.DeltaVector2 = trackingTouchList.FirstOrDefault().Delta;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list = trackingTouchList;
			if (list.Count == 2)
			{
				TouchData touchData = list.ElementAtOrDefault(0);
				TouchData touchData2 = trackingTouchList.ElementAtOrDefault(1);
				global::UnityEngine.Vector2 currentPosition = touchData2.CurrentPosition;
				global::UnityEngine.Vector2 currentPosition2 = touchData.CurrentPosition;
				global::UnityEngine.Vector2 delta = touchData2.Delta;
				global::UnityEngine.Vector2 delta2 = touchData.Delta;
				switch (trackingGesture)
				{
				case GestureType.PINCH:
					gestureEventData.DeltaFloat = (float)global::System.Math.Sqrt((currentPosition.x - currentPosition2.x) * (currentPosition.x - currentPosition2.x) + (currentPosition.y - currentPosition2.y) * (currentPosition.y - currentPosition2.y)) - (float)global::System.Math.Sqrt((currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)));
					break;
				case GestureType.DUO_DRAG:
					gestureEventData.DeltaVector2 = new global::UnityEngine.Vector2
					{
						x = (currentPosition2.x + (currentPosition.x - currentPosition2.x) * 0.5f - (currentPosition2.x - delta2.x + (currentPosition.x - delta.x - (currentPosition2.x - delta2.x)) * 0.5f)) * 0.5f,
						y = (currentPosition2.y + (currentPosition.y - currentPosition2.y) * 0.5f - (currentPosition2.y - delta2.y + (currentPosition.y - delta.y - (currentPosition2.y - delta2.y)) * 0.5f)) * 0.5f
					};
					break;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list2 = trackingTouchList;
			if (list2.Count == 1)
			{
				if (trackingGesture != GestureType.PINCH)
				{
					return gestureEventData;
				}
				TouchData touchData3 = list2.FirstOrDefault();
				float x = touchData3.CurrentPosition.x;
				float y = touchData3.CurrentPosition.y;
				float x2 = touchData3.Delta.x;
				float y2 = touchData3.Delta.y;
				gestureEventData.DeltaFloat = (float)global::System.Math.Sqrt((-x - x) * (-x - x) + (-y - y) * (-y - y)) - (float)global::System.Math.Sqrt((x2 - x - (x - x2)) * (x2 - x - (x - x2)) + (y2 - y - (y - y2)) * (y2 - y - (y - y2)));
			}
			return gestureEventData;
		}

		private void OnGestureBegan()
		{
			GestureEventData gestureEventData = CreateGestureData();
			switch (gestureEventData.Gesture)
			{
			default:
				return;
			case GestureType.DUO_DRAG:
			{
				global::UnityEngine.Vector2 currentPosition2 = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				global::UnityEngine.Vector2 currentPosition3 = gestureEventData.TouchDataList.ElementAt(1).CurrentPosition;
				gestureEventData.ChangeState(InputState.BEGAN);
				gestureEventData.Position = new global::UnityEngine.Vector2
				{
					x = (currentPosition2.x + currentPosition3.x) * 0.5f,
					y = (currentPosition2.y + currentPosition3.y) * 0.5f
				};
				break;
			}
			case GestureType.DUO_TAP:
			case GestureType.PINCH:
				gestureEventData.ChangeState(InputState.BEGAN);
				break;
			case GestureType.TAP:
			case GestureType.DRAG:
			case GestureType.LONG_TOUCH:
			{
				global::UnityEngine.Vector2 currentPosition = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				gestureEventData.ChangeState(InputState.BEGAN);
				gestureEventData.Position = currentPosition;
				break;
			}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.Gesture, gestureEventData);
		}

		private void OnGestureMoved()
		{
			GestureEventData gestureEventData = CreateGestureData();
			GestureType gesture = gestureEventData.Gesture;
			gestureEventData.ChangeState(InputState.UPDATE);
			switch (gesture)
			{
			default:
				return;
			case GestureType.DRAG:
				gestureEventData.Position = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				break;
			case GestureType.DUO_DRAG:
			case GestureType.PINCH:
				break;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.Gesture, gestureEventData);
		}

		private void OnGestureEnd()
		{
			GestureEventData gestureEventData = CreateGestureData();
			switch (gestureEventData.Gesture)
			{
			default:
				return;
			case GestureType.DUO_DRAG:
			{
				global::UnityEngine.Vector2 currentPosition2 = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				global::UnityEngine.Vector2 currentPosition3 = gestureEventData.TouchDataList.ElementAt(1).CurrentPosition;
				gestureEventData.ChangeState(InputState.END);
				gestureEventData.Position = new global::UnityEngine.Vector2
				{
					x = (currentPosition2.x + currentPosition3.x) * 0.5f,
					y = (currentPosition2.y + currentPosition3.y) * 0.5f
				};
				break;
			}
			case GestureType.DUO_TAP:
			case GestureType.PINCH:
				gestureEventData.ChangeState(InputState.END);
				break;
			case GestureType.TAP:
			case GestureType.DOUBLE_TAP:
			case GestureType.DRAG:
			case GestureType.LONG_TOUCH:
			{
				global::UnityEngine.Vector2 currentPosition = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				gestureEventData.ChangeState(InputState.END);
				gestureEventData.Position = currentPosition;
				break;
			}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.Gesture, gestureEventData);
		}

		private void OnGestureCancel()
		{
			GestureEventData gestureEventData = CreateGestureData();
			global::UnityEngine.Vector2 position;
			switch (gestureEventData.Gesture)
			{
			default:
				return;
			case GestureType.DRAG:
				position = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				gestureEventData.ChangeState(InputState.END);
				break;
			case GestureType.DUO_DRAG:
			{
				global::UnityEngine.Vector2 currentPosition = gestureEventData.TouchDataList.FirstOrDefault().CurrentPosition;
				global::UnityEngine.Vector2 currentPosition2 = gestureEventData.TouchDataList.ElementAt(1).CurrentPosition;
				gestureEventData.ChangeState(InputState.END);
				position = new global::UnityEngine.Vector2
				{
					x = (currentPosition.x + currentPosition2.x) * 0.5f,
					y = (currentPosition.y + currentPosition2.y) * 0.5f
				};
				break;
			}
			}
			gestureEventData.Position = position;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.Gesture, gestureEventData);
		}

		public GestureLayer()
		{
			GestureType[] array = new GestureType[2];
			int num = array.Length;
			array[0] = GestureType.TAP;
			array[1] = GestureType.DUO_TAP;
			singleTapGestures = array;
			GestureType[] array2 = new GestureType[2];
			int num2 = array2.Length;
			array2[0] = GestureType.DOUBLE_TAP;
			array2[1] = GestureType.DUO_DOUBLE_TAP;
			doubleTapGestures = array2;
			ConsecutiveTapThreshold = 0.3f;
			trackingTouchList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData>();
		}
	}
}
