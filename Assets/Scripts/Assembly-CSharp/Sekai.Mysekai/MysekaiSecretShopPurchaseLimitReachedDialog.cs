using System;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopPurchaseLimitReachedDialog : global::Sekai.SubWindowDialog
	{
		private const string WINDOW_SPRITE_NAME = "tex_mysekai_secret_shop_bg_secretshop_window_r30";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _windowImage;

		public void Setup()
		{
			global::UnityEngine.Sprite sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_window_r30");
			if (!(sprite == null))
			{
				_windowImage.sprite = sprite;
				_windowImage.type = global::UnityEngine.UI.Image.Type.Sliced;
				return;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_secret_shopからtex_mysekai_secret_shop_bg_secretshop_window_r30を取得できませんでした.");
		}
	}
}
