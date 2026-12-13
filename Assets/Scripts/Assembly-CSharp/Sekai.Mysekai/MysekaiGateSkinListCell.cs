using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinListCell : global::UnityEngine.MonoBehaviour, IMysekaiGateListCell<MysekaiGateSkinListCell.ViewData>
	{
		public class ViewData : IMysekaiGateListCellData
		{
			private bool _ShowsNotSetupInfo;

			public int MysekaiGateSkinId { get; }

			public bool IsSetting { get; }

			public bool IsSelected { get; }

			public bool IsLocked { get; }

			public bool IsAbleToRelease { get; }

			public bool ShowsNotSetupInfo => _ShowsNotSetupInfo;

			public global::System.Action OnSelected { get; }

			public string ThumbnailAssetBundleName { get; }

			public string ThumbnailFileName { get; }

			private global::System.Func<global::System.Threading.CancellationToken, global::Cysharp.Threading.Tasks.UniTask> OnReleased { get; set; }

			public ViewData(int mysekaiGateSkinId, bool isSetting, bool isSelected, bool isLocked, bool isAbleToRelease, bool isAbleToSetup, global::System.Action onSelected, string thumbnailAssetBundleName, string thumbnailFileName)
			{
				MysekaiGateSkinId = mysekaiGateSkinId;
				IsSetting = isSetting;
				IsSelected = isSelected;
				IsLocked = isLocked;
				IsAbleToRelease = isAbleToRelease;
				_ShowsNotSetupInfo = !isLocked && !isAbleToSetup;
				OnSelected = onSelected;
				ThumbnailAssetBundleName = thumbnailAssetBundleName;
				ThumbnailFileName = thumbnailFileName;
			}

			public void InvokeOnSelected()
			{
				OnSelected?.Invoke();
			}

			public void SetupOnReleased(global::System.Func<global::System.Threading.CancellationToken, global::Cysharp.Threading.Tasks.UniTask> onReleased)
			{
				OnReleased = onReleased;
			}

			public async global::Cysharp.Threading.Tasks.UniTask InvokeOnReleasedAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
			{
				await OnReleased(cancellationToken);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inSetupObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _badgeImage;

		[global::UnityEngine.SerializeField]
		private MysekaiGateSkinReleaseEffect _skinReleaseEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsIconInfoView _notSetupInfoView;

		public void Setup(int index, ViewData viewData)
		{
			_textureLoader.Load(viewData.ThumbnailAssetBundleName, viewData.ThumbnailFileName);
			_inSetupObj.SetActive(viewData.IsSetting);
			_selectedObj.SetActive(viewData.IsSelected);
			_badgeImage.SetActive(viewData.IsAbleToRelease);
			if (viewData.IsLocked)
			{
				viewData.SetupOnReleased(PlaySkinReleaseEffectAsync);
				_skinReleaseEffect.Show();
			}
			else
			{
				_skinReleaseEffect.Hide();
			}
			global::Sekai.UI.UIPartsIconInfoView notSetupInfoView = _notSetupInfoView;
			if (viewData.ShowsNotSetupInfo)
			{
				notSetupInfoView.Show();
			}
			else
			{
				notSetupInfoView.Hide();
			}
			_button.RemoveAllAndAddListener(viewData.InvokeOnSelected);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlaySkinReleaseEffectAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			_skinReleaseEffect.Show();
			await _skinReleaseEffect.PlayAsync(cancellationToken);
			_skinReleaseEffect.Hide();
		}
	}
}
