using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class SecretShopContentListView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string FRAME_TITLE_TEXTURE_NAME = "tex_mysekai_secret_shop_txt_secretshop_line";

		[global::UnityEngine.SerializeField]
		private SecretShopHeaderView _headerView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _frameTitleRawImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _secretShopListContent;

		[global::UnityEngine.SerializeField]
		private SecretShopListItemView _secretShopListItemViewPrefab;

		public void Setup()
		{
			_headerView.Setup();
			_frameTitleRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_txt_secretshop_line");
		}

		public void BuildListContent(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SecretShopListItemViewModel> listItemViewModels)
		{
			foreach (SecretShopListItemViewModel listItemViewModel in listItemViewModels)
			{
				UnityEngine.Object.Instantiate(_secretShopListItemViewPrefab, _secretShopListContent).Setup(listItemViewModel);
			}
		}

		public void Clear()
		{
			_secretShopListContent.DestroyAllChildren();
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			_headerView.Dispose();
			_frameTitleRawImage.texture = null;
			_secretShopListContent.DestroyAllChildren();
		}
	}
}
