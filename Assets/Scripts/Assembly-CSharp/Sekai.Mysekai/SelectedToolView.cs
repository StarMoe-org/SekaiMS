using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SelectedToolView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _selectedToolIconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedToolButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _rightArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _leftArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _toolCountText;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public global::System.Action OnClickSelectedToolButton { get; set; }

		public void Setup()
		{
			_selectedToolButton.RemoveAllAndAddListener(() =>
			{
				OnClickSelectedToolButton?.Invoke();
			});
		}

		public void UpdateContent(ToolDataModel itemData)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = itemData.MasterMysekaiTool;
			string mysekaiToolTransparentThumbnail = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnail(masterMysekaiTool.assetbundleName);
			string mysekaiToolTransparentThumbnailFileName = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(masterMysekaiTool.spriteName);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			_selectedToolIconLoader.LoadAsync(mysekaiToolTransparentThumbnail, mysekaiToolTransparentThumbnailFileName, null, cancellationTokenSource.Token).Forget();
			global::Sekai.UI.CustomTextMesh toolCountText = _toolCountText;
			object[] array = new object[1];
			object obj = itemData.ToolQuantity;
			if (obj != null)
			{
				array[0] = obj;
				toolCountText.text = global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_HARVEST_TOOL_QUANTITY", array);
			}
			else
			{
				array[0] = obj;
				toolCountText.text = global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_HARVEST_TOOL_QUANTITY", array);
			}
		}

		public void SetInteractable(bool interactable)
		{
			_selectedToolButton.interactable = interactable;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void ShowArrowImage()
		{
			_rightArrow.Show();
			_leftArrow.Show();
		}

		public void HideArrowImage()
		{
			_rightArrow.Hide();
			_leftArrow.Hide();
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			OnClickSelectedToolButton = null;
		}
	}
}
