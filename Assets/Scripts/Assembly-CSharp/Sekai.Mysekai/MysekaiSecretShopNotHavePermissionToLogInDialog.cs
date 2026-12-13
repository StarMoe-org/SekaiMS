using System;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopNotHavePermissionToLogInDialog : global::Sekai.Common2ButtonDialog
	{
		private const string WINDOW_SPRITE_NAME = "tex_mysekai_secret_shop_bg_secretshop_window_r30";

		private const string LOCK_ICON_TEXTURE_NAME = "tex_mysekai_secret_shop_icon_passlock_wh";

		private const string ERROR_ICON_TEXTURE_NAME = "icon_error_wh";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _windowImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _lockIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _errorIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenScale _cancleButtonTweenScale;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenScale _okButtonTweenScale;

		public void Setup()
		{
			global::UnityEngine.Sprite sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_bg_secretshop_window_r30");
			string paramName;
			if (!(sprite == null))
			{
				global::UnityEngine.Texture2D texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_icon_passlock_wh");
				if (!(sprite == null))
				{
					global::UnityEngine.Texture2D texture2 = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "icon_error_wh");
					if (!(sprite == null))
					{
						_windowImage.sprite = sprite;
						_windowImage.type = global::UnityEngine.UI.Image.Type.Sliced;
						_lockIconImage.texture = texture;
						_errorIconImage.texture = texture2;
						return;
					}
					paramName = "AssetBundle:mysekai/ui/mysekai_secret_shopからicon_error_whを取得できませんでした.";
				}
				else
				{
					paramName = "AssetBundle:mysekai/ui/mysekai_secret_shopからtex_mysekai_secret_shop_icon_passlock_whを取得できませんでした.";
				}
			}
			else
			{
				paramName = "AssetBundle:mysekai/ui/mysekai_secret_shopからtex_mysekai_secret_shop_bg_secretshop_window_r30を取得できませんでした.";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		protected override void OnClickOK()
		{
			PlayButtonScale(_okButtonTweenScale, base.OnClickOK).Forget();
		}

		protected override void OnClickCancel()
		{
			PlayButtonScale(_cancleButtonTweenScale, base.OnClickCancel).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayButtonScale(global::Sekai.TweenScale tc, global::System.Action onFinish)
		{
			tc.Play(global::Sekai.TweenBase.PlayDirection.Forward);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(tc.Duration));
			onFinish();
		}
	}
}
