using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class SecretShopHeaderView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string SHOP_ICON_TEXTURE_NAME = "tex_mysekai_secret_shop_icon_shop_h46_wh";

		private const string TITLE_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_title_txt";

		private const string CURSOR_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_title_cursor";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _shopIconRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _titleRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _cursorRawImage;

		public void Setup()
		{
			_shopIconRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_icon_shop_h46_wh");
			_titleRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_title_txt");
			_cursorRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_title_cursor");
		}

		public void Dispose()
		{
			_shopIconRawImage.texture = null;
			_titleRawImage.texture = null;
			_cursorRawImage.texture = null;
		}
	}
}
