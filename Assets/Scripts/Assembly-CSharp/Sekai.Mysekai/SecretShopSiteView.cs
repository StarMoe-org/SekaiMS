using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class SecretShopSiteView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string BG_TEXTURE_NAME = "tex_mysekai_secret_shop_bg_secretshop_marble";

		private const string FX_BG_PARTICLE_NAME = "fx_bg_particle";

		private const string WINDOW_SPRITE_NAME = "tex_mysekai_secret_shop_frame_gauge_r18_dbl_α50";

		private const string STAR_ICON_TEXTURE_NAME = "tex_mysekai_secret_shop_icon_fav_wh";

		private const string TAB_SPRITE_NAME = "tex_mysekai_secret_shop_bg_secretshop_windowtab";

		private const string DAILY_TYPE_TEXTURE_NAME = "label_secretshop_daily";

		private const string WEEKLY_TYPE_TEXTURE_NAME = "label_secretshop_weekly";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _bgRawImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bgParticleRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _windowImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _starIconRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _dailyTypeRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _weekylyTypeRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _tabImages;

		public void Setup()
		{
			_bgRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_marble");
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_secret_shop", "fx_bg_particle"), _bgParticleRoot);
			_windowImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_frame_gauge_r18_dbl_α50");
			_windowImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			_starIconRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_icon_fav_wh");
			global::Sekai.UI.CustomImage[] tabImages = _tabImages;
			if (tabImages.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UI.CustomImage customImage = tabImages[(nint)num];
					customImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_windowtab");
					customImage.type = global::UnityEngine.UI.Image.Type.Sliced;
					if (num2 + 1 >= tabImages.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_dailyTypeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "label_secretshop_daily");
			_weekylyTypeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "label_secretshop_weekly");
		}

		public void Dispose()
		{
			_bgRawImage.texture = null;
			_bgParticleRoot.DestroyAllChildren();
			_windowImage.sprite = null;
			_starIconRawImage.texture = null;
			_tabImages.ForEach((global::Sekai.UI.CustomImage x) =>
			{
				x.sprite = null;
			});
		}
	}
}
