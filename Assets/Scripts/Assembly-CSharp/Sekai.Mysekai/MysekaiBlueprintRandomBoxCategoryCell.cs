using System;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBlueprintRandomBoxCategoryCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public enum SizeType
		{
			Small,
			Large
		}

		private const float SMALL_SIZE = 48f;

		private const float LARGE_SIZE = 64f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _layoutElement;

		public void Setup(string iconAssetBundleFileName, SizeType sizeType)
		{
			string mysekaiCategoryIconName = global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName(iconAssetBundleFileName);
			_iconLoader.Load(mysekaiCategoryIconName, iconAssetBundleFileName);
			switch (sizeType)
			{
			case SizeType.Small:
				_layoutElement.preferredWidth = 48f;
				_layoutElement.preferredHeight = 48f;
				break;
			case SizeType.Large:
				_layoutElement.preferredWidth = 64f;
				_layoutElement.preferredHeight = 64f;
				break;
			}
		}

		public void Dispose()
		{
			_iconLoader.Unload();
		}
	}
}
