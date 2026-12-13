using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	[global::UnityEngine.RequireComponent(typeof(MysekaiActionInternalButton))]
	public class MysekaiActionButtonBase : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		public global::Sekai.Mysekai.PlayerActionButtonType _type;

		[global::UnityEngine.SerializeField]
		protected MysekaiActionInternalButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private bool _isResetJoyStick;

		private global::System.Threading.CancellationTokenSource _iconLoadCts;

		private global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> _disableActionButtonTypes;

		public MysekaiActionInternalButton Button => _button;

		public global::Sekai.Mysekai.PlayerActionButtonType Type => _type;

		protected global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> _onShowButtonStack { get; private set; }

		public virtual void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			_onShowButtonStack = onShowButtonStack;
			string actionButtonIconFileName = global::Sekai.AssetBundleNames.GetActionButtonIconFileName(_type);
			bool flag = actionButtonIconFileName.IsNullOrEmpty();
			global::Sekai.UI.UITextureLoader iconLoader = _iconLoader;
			if (flag)
			{
				iconLoader.RawImage.gameObject.SetActive(value: false);
				return;
			}
			iconLoader.LoadAsync(global::Sekai.AssetBundleNames.GetMysekaiActionIconName(actionButtonIconFileName), actionButtonIconFileName, null, cancellationToken).Forget();
			RemoveAllAndAddListener(onAction);
			_button.enabled = GetButtonEnable();
		}

		public virtual void RemoveAllAndAddListener(global::System.Action action)
		{
			_button.RemoveAllAndAddListener(() =>
			{
				if (IsResetJoyStick())
				{
					global::Sekai.Mysekai.MysekaiUtility.ForceResetJoyStick();
				}
				action();
			});
		}

		private bool IsResetJoyStick()
		{
			bool isResetJoyStick = _isResetJoyStick;
			if (!isResetJoyStick)
			{
				global::Sekai.Mysekai.PlayerActionButtonType type = _type;
				if ((uint)type < 27u && ((117432303u >> (int)type) & 1) != 0)
				{
					return ((117366766u >> (int)type) & 1) != 0;
				}
				global::CP.LogUtility.LogError($"IsResetJoyStickの判定タイプが未追加です：{type}");
				return isResetJoyStick;
			}
			return isResetJoyStick;
		}

		public virtual void ChangeEnableView(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> disableActionButtonTypes = null)
		{
			_disableActionButtonTypes = disableActionButtonTypes;
			_button.enabled = GetButtonEnable();
		}

		protected virtual bool GetButtonEnable()
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> disableActionButtonTypes = _disableActionButtonTypes;
			if (disableActionButtonTypes != null)
			{
				return !disableActionButtonTypes.Contains(_type);
			}
			return true;
		}

		public void Dispose()
		{
			if (!(_iconLoader == null))
			{
				global::Sekai.UI.UITextureLoader iconLoader = _iconLoader;
				if (iconLoader.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading)
				{
					DisposeIconLoadCts();
				}
				else
				{
					iconLoader.Unload();
				}
			}
		}

		private void DisposeIconLoadCts()
		{
			global::System.Threading.CancellationTokenSource iconLoadCts = _iconLoadCts;
			if (iconLoadCts != null)
			{
				if (!iconLoadCts.IsCancellationRequested)
				{
					_iconLoadCts.Cancel();
				}
				_iconLoadCts.Dispose();
				_iconLoadCts = null;
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public virtual void ShowObject(bool flag)
		{
			_button.gameObject.SetActive(flag);
		}
	}
}
