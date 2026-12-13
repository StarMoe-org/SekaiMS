using System;
using System.Threading;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class DeliveryActionButton : global::Sekai.UI.CustomButton, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		private global::System.Action _onTapStart;

		private global::System.Action _onTapEnd;

		private bool _isTapping;

		public void Setup(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			string actionButtonIconFileName = global::Sekai.AssetBundleNames.GetActionButtonIconFileName(PlayerActionButtonType.Delivery);
			bool flag = actionButtonIconFileName.IsNullOrEmpty();
			global::Sekai.UI.UITextureLoader iconLoader = _iconLoader;
			if (flag)
			{
				iconLoader.RawImage.gameObject.SetActive(value: false);
			}
			else
			{
				iconLoader.LoadAsync(global::Sekai.AssetBundleNames.GetMysekaiActionIconName(actionButtonIconFileName), actionButtonIconFileName, null, cancellationToken).Forget();
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			_onTapStart?.Invoke();
			_isTapping = true;
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			if (_isTapping)
			{
				_onTapEnd?.Invoke();
				_isTapping = false;
			}
		}

		public override void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerExit(eventData);
			if (_isTapping)
			{
				_onTapEnd?.Invoke();
				_isTapping = false;
			}
		}

		public void RegisterDeliveryStartAction(global::System.Action onTapStart)
		{
			_onTapStart = null;
			_onTapStart = onTapStart;
		}

		public void RegisterDeliveryEndAction(global::System.Action onTapEnd)
		{
			_onTapEnd = null;
			_onTapEnd = onTapEnd;
		}

		public void Dispose()
		{
			_iconLoader.Unload();
			_onTapStart = null;
			_onTapEnd = null;
		}

		protected override void OnDestroy()
		{
			Dispose();
		}
	}
}
