using System;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.ActionButton;
using Sekai.Scripts.UI.Dialog;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiSketchView : global::UnityEngine.MonoBehaviour
	{
		private const string MYSEKAI_SKETCH_BUNDLE_NAME = "txt_sketch_line";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _sketchLogoImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase _sketchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _sketchButtonCover;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _whiteBluePrintCount;

		[global::UnityEngine.SerializeField]
		internal MysekaiSketchFixtureSelectorIcon _sketchSelectorIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _screenCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton screenButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiDashActionButton _dashButton;

		[global::UnityEngine.SerializeField]
		private SelectFixtureHeadUpDisplayView _selectFixtureHeadUpDisplayView;

		private bool _isEnableSketch;

		private bool _hasBluePrint;

		private global::DG.Tweening.Tweener _fadeTweener;

		public SelectFixtureHeadUpDisplayView SelectFixtureHeadUpDisplayView => _selectFixtureHeadUpDisplayView;

		public void Setup(global::System.Action<global::Sekai.UserResource> onClickSketchButton, global::System.Action onClickLeftButton, global::System.Action onClickRightButton, global::System.Action onSketchingTapScreen)
		{
			_sketchButton.Button.SetActive(isActive: false);
			_sketchButton.Setup(null, () =>
			{
				MysekaiSketchFixtureSelectorIcon sketchSelectorIcon = _sketchSelectorIcon;
				onClickSketchButton(sketchSelectorIcon.TargetResource);
			});
			_sketchButtonCover.RemoveAllAndAddListener(() =>
			{
				MysekaiSketchFixtureSelectorIcon sketchSelectorIcon = _sketchSelectorIcon;
				onClickSketchButton(sketchSelectorIcon.TargetResource);
			});
			_sketchSelectorIcon.Setup(onClickLeftButton, onClickRightButton);
			screenButton.RemoveAllAndAddListener(onSketchingTapScreen);
			screenButton.SetActive(isActive: false);
			_dashButton.Setup(null, null);
			_infoButton.RemoveAllAndAddListener(() =>
			{
				
			});
		}

		public void SetWhiteBluePrintCount(int count)
		{
			_whiteBluePrintCount.SetText(((int)count).ToString());
		}

		public void LoadSketchLogoImage()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_sketch");
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Texture2D texture2D = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>("txt_sketch_line");
				if (texture2D != null)
				{
					_sketchLogoImage.texture = texture2D;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("スケッチモードロゴ名：txt_sketch_line is null");
			}
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/ui/mysekai_sketch");
			global::DG.Tweening.DOTween.Kill(_fadeTweener);
		}

		public void ChangeTarget(FixtureController target)
		{
			_isEnableSketch = SketchUtility.IsFixtureCanSketch(target.FixtureId, out var outBlueprint);
			bool hasBluePrint = SketchUtility.HasTargetBluePrint(outBlueprint?.id ?? 0);
			MysekaiSketchFixtureSelectorIcon sketchSelectorIcon = _sketchSelectorIcon;
			_hasBluePrint = hasBluePrint;
			sketchSelectorIcon.SetFixtureThumbnailIcon(target, _isEnableSketch, hasBluePrint);
			SetEnableSketchButton(_isEnableSketch && !_hasBluePrint);
		}

		public void SetActiveChangeTargetButton(bool isActive)
		{
			_sketchSelectorIcon.SetActiveChangeTargetButton(isActive);
		}

		public void OpenSketchResultSubWindowDialog(string description, global::System.Action callBack = null)
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.Scripts.UI.Dialog.PresetSubWindowDialog>(null, callBack, allowCloseExternal: true, global::Sekai.DialogType.PresetSubWindowDialog).Setup(description);
		}

		public void ShowSketch()
		{
			_sketchButton.Button.SetActive(isActive: true);
			_sketchSelectorIcon.SetSketchSelectorIconVisible(isVisible: true);
		}

		public void HideSketch()
		{
			_sketchButton.Button.SetActive(isActive: false);
			_sketchSelectorIcon.SetSketchSelectorIconVisible(isVisible: false);
		}

		public void SetEnableSketchButton(bool enable)
		{
			_sketchButton.enabled = enable;
			_sketchButtonCover.SetActive(!enable);
		}

		public void ScreenFade(float toAlpha, float duration)
		{
			int num = global::DG.Tweening.DOTween.Kill(_fadeTweener);
			_fadeTweener = _screenCanvasGroup.DOFade(toAlpha, duration);
		}

		public void SetActiveScreenButton(bool isActive)
		{
			screenButton.SetActive(isActive);
		}
	}
}
