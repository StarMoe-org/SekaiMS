using System.Threading;
using Cysharp.Threading.Tasks;
using FancyScrollView;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.FancyScrollView.ScrollRect;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ToolSelectorCell : global::FancyScrollView.FancyCell<global::Sekai.Mysekai.ToolDataModel, global::Sekai.FancyScrollView.ScrollRect.Context>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _toolCount;

		private float _currentPosition;

		private readonly int _animatorHashScroll = global::UnityEngine.Animator.StringToHash("scroll");

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _toolIconLoader;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private void Start()
		{
			_button.RemoveAllAndAddListener(() =>
			{
				Context.OnCellClicked?.Invoke(Index);
			});
		}

		public override void UpdateContent(ToolDataModel itemData)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = itemData.MasterMysekaiTool;
			string mysekaiToolTransparentThumbnail = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnail(masterMysekaiTool.assetbundleName);
			string mysekaiToolTransparentThumbnailFileName = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(masterMysekaiTool.spriteName);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			_toolIconLoader.LoadAsync(mysekaiToolTransparentThumbnail, mysekaiToolTransparentThumbnailFileName, null, cancellationTokenSource.Token).Forget();
			_toolCount.text = string.Format(global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_HARVEST_TOOL_QUANTITY"), itemData.ToolQuantity);
		}

		public override void UpdatePosition(float position)
		{
			global::UnityEngine.Animator animator = _animator;
			_currentPosition = position;
			if (animator.isActiveAndEnabled)
			{
				_animator.Play(_animatorHashScroll, -1, position);
			}
			_animator.speed = 0f;
		}

		private void OnEnable()
		{
			UpdatePosition(_currentPosition);
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}
	}
}
