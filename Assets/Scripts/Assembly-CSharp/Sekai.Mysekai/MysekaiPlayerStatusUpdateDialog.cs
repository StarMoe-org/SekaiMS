using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class MysekaiPlayerStatusUpdateDialog : global::Sekai.SubWindowDialog
	{
		public struct ViewData
		{
			public readonly bool ShowsDiff;

			public string ImageAssetBundleName { get; private set; }

			public string ImageResourceName { get; private set; }

			public string Description { get; private set; }

			public string BeforeValueText { get; private set; }

			public string AfterValueText { get; private set; }

			public ViewData(string imageAssetBundleName, string imageResourceName, string description, string beforeValueText, string afterValueText)
			{
				ImageAssetBundleName = imageAssetBundleName;
				ImageResourceName = imageResourceName;
				Description = description;
				BeforeValueText = beforeValueText;
				AfterValueText = afterValueText;
				ShowsDiff = !string.IsNullOrEmpty(beforeValueText) && !string.IsNullOrEmpty(afterValueText);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _description;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeValueText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterValueText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup _contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup _changesLayout;

		public void Setup(ViewData viewData)
		{
			_thumbnailLoader.Load(viewData.ImageAssetBundleName, viewData.ImageResourceName);
			_description.text = viewData.Description;
			SetupDiff(viewData);
			_contentLayoutGroup.spacing = (viewData.ShowsDiff ? 16f : 24f);
		}

		private void SetupDiff(ViewData viewData)
		{
			global::UnityEngine.GameObject gameObject = _changesLayout.gameObject;
			if (!viewData.ShowsDiff)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(value: true);
			global::Sekai.UI.CustomTextMesh afterValueText = _afterValueText;
			_beforeValueText.text = (afterValueText.text = string.Empty);
			_beforeValueText.text = viewData.BeforeValueText;
			_afterValueText.text = viewData.AfterValueText;
			global::UnityEngine.Transform transform = _changesLayout.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_blueprint");
			base.Open();
		}
	}
}
