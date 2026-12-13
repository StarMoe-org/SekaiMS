using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.Mysekai.ActionButton
{
	public class MysekaiActionInternalButton : global::UnityEngine.UI.Button
	{
		protected enum DisableActionType
		{
			None,
			Grayout
		}

		private const float PRESS_SCALE_RATIO = 0.95f;

		private const float LONG_PRESS_SEC = 0.4f;

		private static readonly global::System.Lazy<global::UnityEngine.Color> DisableColor = new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.COLOR_DISABLE_ALPHA_50);

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.SeType se = global::Sekai.UI.SeType.MysekaiSelect;

		[global::UnityEngine.SerializeField]
		protected string otherSeName;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.InputManager.IntervalUseType interval = global::Sekai.InputManager.IntervalUseType.Use;

		[global::UnityEngine.SerializeField]
		private bool enableLongPress;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ButtonViewInteractionBase buttonViewInteraction;

		[global::UnityEngine.SerializeField]
		protected DisableActionType disableActionType = DisableActionType.Grayout;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic coverImage;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> optionalCoverImages;

		[global::UnityEngine.SerializeField]
		protected float pressScale = 0.95f;

		public global::System.Action OnLongPressEvent;

		public global::System.Action OnHoldPressEvent;

		public global::System.Action OnPressInteractionOverride;

		public global::System.Action OnReleaseInteractionOverride;

		private global::Sekai.InputManager.ControlState controlState;

		private global::DG.Tweening.Tweener pressTween;

		private global::UnityEngine.Coroutine longPressCheckCoroutine;

		private bool executedLongPress;

		private float longPressStartTime;

		private global::UnityEngine.Vector3 _baseScale;

		public global::Sekai.UI.SeType SE
		{
			get
			{
				return se;
			}
			set
			{
				se = value;
			}
		}

		public global::UnityEngine.UI.Graphic CoverImage
		{
			get
			{
				return coverImage;
			}
			set
			{
				coverImage = value;
			}
		}

		public bool EnableLongPress
		{
			get
			{
				return enableLongPress;
			}
			set
			{
				enableLongPress = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_baseScale = transform.localScale;
			global::Sekai.UI.CustomSelectableDefine.SetDefalutValue(this);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState != global::Sekai.InputManager.ControlState.ClickCheck)
			{
				return;
			}
			if (enableLongPress)
			{
				if (!executedLongPress)
				{
					if (!global::Sekai.UI.CustomSelectableDefine.CheckPointerClickAction(this, interval, se, otherSeName))
					{
						executedLongPress = false;
						StopLongPressCoroutine();
						return;
					}
					base.OnPointerClick(eventData);
				}
				executedLongPress = false;
				StopLongPressCoroutine();
			}
			else if (global::Sekai.UI.CustomSelectableDefine.CheckPointerClickAction(this, interval, se, otherSeName))
			{
				base.OnPointerClick(eventData);
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				return;
			}
			base.OnPointerDown(eventData);
			if (IsInteractable())
			{
				controlState = global::Sekai.InputManager.ControlState.Press;
				PlayPressEffect();
				if (enableLongPress)
				{
					executedLongPress = false;
					StartLongPressCoroutine();
				}
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				base.OnPointerUp(eventData);
				if (controlState == global::Sekai.InputManager.ControlState.Press)
				{
					PlayReleaseEffect();
				}
				controlState = global::Sekai.InputManager.ControlState.ClickCheck;
			}
			executedLongPress = false;
			StopLongPressCoroutine();
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				PlayReleaseEffect();
				bool flag = enableLongPress;
				controlState = global::Sekai.InputManager.ControlState.NoControl;
				if (flag)
				{
					executedLongPress = false;
					StopLongPressCoroutine();
				}
			}
		}

		public void ResetScale()
		{
			KillPressTween();
			transform.localScale = _baseScale;
		}

		public void ScalePointerDown()
		{
			KillPressTween();
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnPressed();
			}
		}

		public void SetPressScaleRatio(float ratio)
		{
			pressScale = ratio;
		}

		public void SetInterval(global::Sekai.InputManager.IntervalUseType intervalType)
		{
			interval = intervalType;
		}

		public void ChangeOtherSE(string seName)
		{
			se = global::Sekai.UI.SeType.Other;
			otherSeName = seName;
		}

		public void SetInteraction(global::Sekai.UI.ButtonViewInteractionBase buttonViewInteraction)
		{
			this.buttonViewInteraction = buttonViewInteraction;
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void ShowCover()
		{
			if (disableActionType != DisableActionType.Grayout || coverImage == null)
			{
				return;
			}
			coverImage.color = DisableColor.Value;
			if (!coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: true);
			}
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: true);
				item.color = DisableColor.Value;
			}
		}

		public void HideCover()
		{
			if (coverImage != null && coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: false);
			}
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: false);
			}
		}

		protected virtual void CustomPointerDown()
		{
		}

		protected virtual void CustomPointerUp()
		{
		}

		protected virtual void KillPressTween()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			HideCover();
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnButtonViewEnabled();
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (disableActionType == DisableActionType.Grayout)
			{
				ShowCover();
			}
			if (buttonViewInteraction != null)
			{
				buttonViewInteraction.OnButtonViewDisabled();
			}
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				PlayReleaseEffect();
				controlState = global::Sekai.InputManager.ControlState.NoControl;
			}
		}

		private void PlayPressEffect()
		{
			global::System.Action onPressInteractionOverride = OnPressInteractionOverride;
			if (onPressInteractionOverride != null)
			{
				onPressInteractionOverride();
			}
			else if (!(buttonViewInteraction == null))
			{
				buttonViewInteraction.OnPressed();
			}
		}

		private void PlayReleaseEffect()
		{
			global::System.Action onReleaseInteractionOverride = OnReleaseInteractionOverride;
			if (onReleaseInteractionOverride != null)
			{
				onReleaseInteractionOverride();
			}
			else if (!(buttonViewInteraction == null))
			{
				buttonViewInteraction.OnReleased();
			}
		}

		private void OnFinishedControlSelectable()
		{
			if (controlState == global::Sekai.InputManager.ControlState.Press)
			{
				PlayReleaseEffect();
			}
			controlState = global::Sekai.InputManager.ControlState.NoControl;
		}

		private void StartLongPressCoroutine()
		{
			StopLongPressCoroutine();
			longPressStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			longPressCheckCoroutine = StartCoroutine(LongPressCoroutine());
		}

		private void StopLongPressCoroutine()
		{
			global::UnityEngine.Coroutine coroutine = longPressCheckCoroutine;
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				longPressCheckCoroutine = null;
			}
		}

		private global::System.Collections.IEnumerator LongPressCoroutine()
		{
			while (global::UnityEngine.Time.realtimeSinceStartup - longPressStartTime < 0.4f)
			{
				yield return null;
			}
			if (OnHoldPressEvent != null)
			{
				float duration = 0.25f;
				while (true)
				{
					OnHoldPress();
					yield return global::CP.SystemUtility.WaitForSeconds(duration);
					duration = 0.1f;
				}
			}
			OnLongPress();
		}

		private void OnLongPress()
		{
			bool flag = enableLongPress;
			executedLongPress = true;
			if (flag)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				global::CP.SystemUtility.SafeCallback(OnLongPressEvent);
			}
		}

		private void OnHoldPress()
		{
			bool flag = enableLongPress;
			executedLongPress = true;
			if (flag)
			{
				global::Sekai.UI.CustomSelectableDefine.PlaySE(se, otherSeName);
				global::CP.SystemUtility.SafeCallback(OnHoldPressEvent);
			}
		}
	}
}
