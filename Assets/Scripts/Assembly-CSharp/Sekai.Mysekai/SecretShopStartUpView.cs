using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class SecretShopStartUpView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string BG_TEXTURE_NAME = "tex_mysekai_secret_shop_bg_secretshop_desktop";

		private const string WINDOW_SPRITE_NAME = "tex_mysekai_secret_shop_bg_secretshop_window_r30";

		private const string PLAYER_ICON_TEXTURE_NAME = "tex_mysekai_secret_shop_icon_playeracount_gr";

		private const string KEY_ICON_TEXTURE_NAME = "tex_mysekai_secret_shop_icon_passlock_wh";

		private const string FLASH_TEXTURE_NAME = "tex_mysekai_secret_shop_flash";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _bgRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _windowImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _playerIconRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _keyIconRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _flashRawImages;

		public void Setup()
		{
			_bgRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_desktop");
			_bgRawImage.gameObject.SetActive(value: true);
			_windowImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_window_r30");
			_windowImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			_playerIconRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_icon_playeracount_gr");
			_keyIconRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_icon_passlock_wh");
			global::Sekai.UI.CustomRawImage[] flashRawImages = _flashRawImages;
			if (flashRawImages.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				flashRawImages[(nint)num].texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_flash");
				if (num2 + 1 >= flashRawImages.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Dispose()
		{
			_bgRawImage.texture = null;
			_windowImage.sprite = null;
			_playerIconRawImage.texture = null;
			_keyIconRawImage.texture = null;
			_flashRawImages.ForEach((global::Sekai.UI.CustomRawImage x) =>
			{
				x.texture = null;
			});
		}
	}
}
