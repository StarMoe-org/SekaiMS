using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiCommon : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector _leftHalfViewClickDetector;

		[global::UnityEngine.SerializeField]
		private GestureLayer _gestureLayer;

		[global::UnityEngine.SerializeField]
		private CustomJoyStick _joyStick;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _gestureLayerCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _joyStickCanvasGroup;

		public float LongTouchThreshold => _gestureLayer.LongTouchThreshold;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotMode);
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotMode);
		}

		protected override void OnExitScene()
		{
		}

		public void SetEnable(bool isEnable)
		{
			gameObject.SetActive(isEnable);
		}

		public void SetClickDetectorActive(bool isActive)
		{
			_leftHalfViewClickDetector.enabled = isActive;
		}

		public void EnableGestureLayer(bool isActive)
		{
			_gestureLayer.EnableGesture(isActive);
		}

		public void EnableJoyStick(bool isEnable)
		{
			if (_joyStick != null)
			{
				_joyStick.gameObject.SetActive(isEnable);
			}
		}

		public void ForceResetJoyStick()
		{
			if (_joyStick != null)
			{
				_joyStick.ForcePointerUp();
			}
		}

		private void OnUIScreenShotMode(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is OnUIScreenShotModeEventData)
			{
				OnUIScreenShotModeEventData onUIScreenShotModeEventData = eventData as OnUIScreenShotModeEventData;
				_joyStickCanvasGroup.ignoreParentGroups = !onUIScreenShotModeEventData.ShowUI;
				_gestureLayerCanvasGroup.ignoreParentGroups = !onUIScreenShotModeEventData.ShowUI;
			}
		}
	}
}
