using System;
using System.Threading;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class BulkHarvestActionButton : global::Sekai.UI.CustomButton, global::System.IDisposable
	{
		public enum State
		{
			Hidden,
			Pressable,
			Locked,
			Unavailable
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cannotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _cannotBalloon;

		private const float CANNOT_BALLOON_SHOW_TIME_SEC = 2f;

		private const float CANNOT_BALLOON_FADE_TIME_SEC = 0.1f;

		private bool _isAvailable;

		private bool _isExecutable = true;

		private bool _isToolSelectorOpen;

		private global::System.Threading.CancellationTokenSource _cannotBalloonCts;

		private float _chargeTimeSec = 1f;

		private const float MIN_CHARGE_TIME_SEC = 0.01f;

		private int _pressPointerId = int.MinValue;

		private const int INVALID_POINTER_ID = int.MinValue;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		private global::System.Action _onLongPressStart;

		private global::System.Action _onLongPressComplete;

		private global::System.Action _onLongPressCancel;

		private bool _isPressing;

		private float _pressStartTime;

		public State CurrentState
		{
			get
			{
				if (_isAvailable)
				{
					if (_isExecutable)
					{
						return (!_isToolSelectorOpen) ? State.Pressable : State.Locked;
					}
					return State.Unavailable;
				}
				return State.Hidden;
			}
		}

		public bool IsPressing => _isPressing;

		public float PressProgress
		{
			get
			{
				if (!_isPressing)
				{
					return 0f;
				}
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				float pressStartTime = _pressStartTime;
				float chargeTimeSec = _chargeTimeSec;
				if ((realtimeSinceStartup - pressStartTime) / chargeTimeSec < 0f)
				{
					return 0f;
				}
				float num = (realtimeSinceStartup - pressStartTime) / chargeTimeSec;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))));
			}
		}

		public void SetAvailable(bool isAvailable)
		{
			_isAvailable = isAvailable;
			ApplyState();
		}

		public void SetExecutable(bool isExecutable)
		{
			_isExecutable = isExecutable;
			ApplyState();
		}

		public void SetToolSelectorOpen(bool isOpen)
		{
			_isToolSelectorOpen = isOpen;
			ApplyState();
		}

		private State GetState()
		{
			if (_isAvailable)
			{
				if (_isExecutable)
				{
					return (!_isToolSelectorOpen) ? State.Pressable : State.Locked;
				}
				return State.Unavailable;
			}
			return State.Hidden;
		}

		private void ApplyState()
		{
			int num;
			if (_isAvailable)
			{
				num = ((!_isExecutable) ? 3 : ((!_isToolSelectorOpen) ? 1 : 2));
				SetActive(isActive: true);
				enabled = num == 1;
				if (num == 1)
				{
					HideCover();
				}
				else
				{
					ShowCover();
				}
			}
			else
			{
				SetActive(isActive: false);
				num = 0;
			}
			if (_cannotButton != null)
			{
				_cannotButton.SetActive(num == 3);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowCannotBalloonAsync(string message)
		{
			if (_cannotBalloon == null)
			{
				return;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cannotBalloonCts);
			global::System.Threading.CancellationTokenSource currentCts = _cannotBalloonCts;
			global::System.Threading.CancellationToken cancellationToken = currentCts.Token;
			global::UnityEngine.CanvasGroup balloonCanvasGroup = _cannotBalloon.GetComponent<global::UnityEngine.CanvasGroup>();
			_cannotBalloon.MessageText = message;
			_cannotBalloon.Enable = true;
			try
			{
				balloonCanvasGroup.alpha = 0f;
				await balloonCanvasGroup.DOFade(1f, 0.1f).ToAwaiter(cancellationToken);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				await balloonCanvasGroup.DOFade(0f, 0.1f).ToAwaiter(cancellationToken);
			}
			finally
			{
				global::System.Threading.CancellationTokenSource cannotBalloonCts = _cannotBalloonCts;
				if (cannotBalloonCts == null)
				{
					_cannotBalloon.Enable = false;
				}
				else if (cannotBalloonCts == currentCts)
				{
					_cannotBalloon.Enable = false;
				}
			}
		}

		public void Setup(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			float bulkHarvestChargeTime = global::Sekai.ClientConfig.Mysekai.BulkHarvestChargeTime;
			float num = 0.01f;
			float num2 = bulkHarvestChargeTime;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			_chargeTimeSec = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2))))));
			string actionButtonIconFileName = global::Sekai.AssetBundleNames.GetActionButtonIconFileName(PlayerActionButtonType.BulkHarvest);
			bool flag = actionButtonIconFileName.IsNullOrEmpty();
			bool flag2 = _iconLoader != null;
			if (flag)
			{
				if (flag2)
				{
					_iconLoader.RawImage.gameObject.SetActive(value: false);
				}
			}
			else if (flag2)
			{
				_iconLoader.LoadAsync(global::Sekai.AssetBundleNames.GetMysekaiActionIconName(actionButtonIconFileName), actionButtonIconFileName, null, cancellationToken).Forget();
			}
		}

		public void RegisterActions(global::System.Action onLongPressStart, global::System.Action onLongPressComplete, global::System.Action onLongPressCancel, global::System.Action onClickCannotButton)
		{
			_onLongPressStart = onLongPressStart;
			_onLongPressComplete = onLongPressComplete;
			_onLongPressCancel = onLongPressCancel;
			if (_cannotButton != null)
			{
				_cannotButton.RemoveAllAndAddListener(() =>
				{
					onClickCannotButton?.Invoke();
				});
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			if (!_isPressing)
			{
				_isPressing = true;
				_pressPointerId = eventData.pointerId;
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				global::System.Action onLongPressStart = _onLongPressStart;
				_pressStartTime = realtimeSinceStartup;
				onLongPressStart?.Invoke();
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			if (_isPressing && eventData.pointerId == _pressPointerId)
			{
				EndPress();
			}
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (_isPressing && eventData.pointerId == _pressPointerId)
			{
				CancelPress();
			}
		}

		private bool IsPressPointer(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (_isPressing)
			{
				return eventData.pointerId == _pressPointerId;
			}
			return false;
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			CancelPress();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			ForceReleasePress();
			CancelPress();
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus)
			{
				if (!IsPressed())
				{
					ForceReleasePress();
					CancelPress();
					return;
				}
				InstantClearState();
			}
			ForceReleasePress();
			CancelPress();
		}

		private void ReleasePressByApplicationStateChanged()
		{
			ForceReleasePress();
			CancelPress();
		}

		private void EndPress()
		{
			if (!_isPressing)
			{
				return;
			}
			_isPressing = false;
			_pressPointerId = int.MinValue;
			global::System.Action action;
			if (!(global::UnityEngine.Time.realtimeSinceStartup - _pressStartTime >= _chargeTimeSec))
			{
				action = _onLongPressCancel;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				action = _onLongPressComplete;
				if (action == null)
				{
					return;
				}
			}
			action();
		}

		public void CancelPress()
		{
			if (_isPressing)
			{
				global::Sekai.UI.ButtonViewInteractionBase buttonViewInteractionBase = ButtonViewInteraction;
				_isPressing = false;
				_pressPointerId = int.MinValue;
				buttonViewInteractionBase?.OnReleased();
				_onLongPressCancel?.Invoke();
			}
		}

		public void Show()
		{
			SetActive(isActive: true);
		}

		public void Hide()
		{
			SetActive(isActive: false);
		}

		public void Dispose()
		{
			if (_iconLoader != null)
			{
				_iconLoader.Unload();
			}
			_onLongPressStart = null;
			_onLongPressComplete = null;
			_onLongPressCancel = null;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cannotBalloonCts);
			if (_cannotButton != null)
			{
				_cannotButton.RemoveAllListeners();
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			Dispose();
		}
	}
}
