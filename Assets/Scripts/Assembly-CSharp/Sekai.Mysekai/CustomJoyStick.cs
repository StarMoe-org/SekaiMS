using System;
using CP;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class CustomJoyStick : Joystick
	{
		private float _defaultLayerSizeX = 0.35f;

		private float _defaultLayerSizeY = 0.5f;

		private float _layerSizeX;

		private float _layerSizeY;

		private readonly JoyStickEventData _joyStickEventData = new JoyStickEventData();

		private bool _isAllowedToMove = true;

		private bool _shouldShowUI = true;

		private int? _handlingPointerId;

		protected override void Start()
		{
			base.Start();
			HideUI();
			UpdateLayerSize();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeGameState, OnChangeGameState);
		}

		private void OnChangeGameState(MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is ChangeGameStateEventData))
			{
				return;
			}
			GameStateType nextState = (dataBase as ChangeGameStateEventData).NextState;
			if ((uint)nextState <= 12u)
			{
				global::UnityEngine.GameObject gameObject;
				bool active;
				float defaultLayerSizeX;
				float defaultLayerSizeY;
				switch (nextState)
				{
				case GameStateType.PhotoShot:
					ResetStateByCurrentPos();
					goto default;
				case GameStateType.Edit:
				case GameStateType.Talk:
				case GameStateType.CutScene:
				case GameStateType.LearnSiteEnvironment:
				case GameStateType.SiteMove:
				case GameStateType.LevelUpMyRoomSite:
				case GameStateType.Delivery:
					ResetStateByCurrentPos();
					_isAllowedToMove = false;
					gameObject = base.gameObject;
					active = false;
					goto IL_016e;
				default:
					_isAllowedToMove = true;
					gameObject = base.gameObject;
					active = true;
					goto IL_016e;
				case GameStateType.SomeCharacterTalk:
					break;
					IL_016e:
					gameObject.SetActive(active);
					defaultLayerSizeX = _defaultLayerSizeX;
					defaultLayerSizeY = _defaultLayerSizeY;
					_layerSizeX = defaultLayerSizeX;
					_layerSizeY = defaultLayerSizeY;
					UpdateLayerSize();
					_shouldShowUI = nextState != GameStateType.PhotoShot;
					return;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private void UpdateLayerSize(GameStateType gameStateType)
		{
			float defaultLayerSizeX = _defaultLayerSizeX;
			float defaultLayerSizeY = _defaultLayerSizeY;
			_layerSizeX = defaultLayerSizeX;
			_layerSizeY = defaultLayerSizeY;
			UpdateLayerSize();
		}

		private void SetLayerSizeToDefault()
		{
			float defaultLayerSizeX = _defaultLayerSizeX;
			float defaultLayerSizeY = _defaultLayerSizeY;
			_layerSizeX = defaultLayerSizeX;
			_layerSizeY = defaultLayerSizeY;
		}

		private void SetLayerSizeToScreenLeftHalf()
		{
			_layerSizeX = 0.5f;
			_layerSizeY = 1f;
		}

		private void UpdateLayerSize()
		{
			global::UnityEngine.Vector2 contentSize = global::Sekai.ScreenManager.Instance.ContentSize;
			float layerSizeX = _layerSizeX;
			float layerSizeY = _layerSizeY;
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform)
			{
				(transform as global::UnityEngine.RectTransform).offsetMax = new global::UnityEngine.Vector2
				{
					x = (1f - layerSizeX) * -contentSize.x,
					y = (1f - layerSizeY) * -contentSize.y
				};
			}
		}

		private void UpdateUI(GameStateType gameStateType)
		{
			_shouldShowUI = gameStateType != GameStateType.PhotoShot;
		}

		private void ShowUI()
		{
			background.gameObject.SetActive(value: true);
		}

		private void HideUI()
		{
			background.gameObject.SetActive(value: false);
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!((int?)_handlingPointerId).HasValue)
			{
				int pointerId = eventData.pointerId;
				int? num = null;
				num = pointerId;
				global::UnityEngine.RectTransform rectTransform = background;
				_handlingPointerId = num;
				rectTransform.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
				if (_shouldShowUI)
				{
					ShowUI();
				}
				base.OnPointerDown(eventData);
				PublishJoyStickEventData(InputState.BEGAN, eventData.pressPosition, global::UnityEngine.Vector2.zero);
			}
		}

		public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (((int?)_handlingPointerId).HasValue && _handlingPointerId.Value == eventData.pointerId)
			{
				base.OnDrag(eventData);
				PublishJoyStickEventData(InputState.UPDATE, eventData.pressPosition, Direction);
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (((int?)_handlingPointerId).HasValue && _handlingPointerId.Value == eventData.pointerId)
			{
				_handlingPointerId = null;
				base.OnPointerUp(eventData);
				HideUI();
				PublishEndStateJoyStickEventData(eventData.pressPosition);
			}
		}

		public void ForcePointerUp()
		{
			_handlingPointerId = null;
			HideUI();
			ResetStateByCurrentPos();
		}

		private void PublishEndStateJoyStickEventData(global::UnityEngine.Vector2 pos)
		{
			PublishJoyStickEventData(InputState.END, pos, global::UnityEngine.Vector2.zero);
		}

		private void ResetStateByCurrentPos()
		{
			PublishEndStateJoyStickEventData(_joyStickEventData.Position);
		}

		public void PublishJoyStickEventData(InputState state, global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 dir)
		{
			if (_isAllowedToMove)
			{
				JoyStickEventData joyStickEventData = _joyStickEventData;
				joyStickEventData.ChangeState(state);
				joyStickEventData.Position = pos;
				_joyStickEventData.Direction = dir;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.JoyStick, _joyStickEventData);
			}
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeGameState, OnChangeGameState);
		}
	}
}
