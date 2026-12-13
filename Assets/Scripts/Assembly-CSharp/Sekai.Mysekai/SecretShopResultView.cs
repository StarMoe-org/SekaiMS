using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class SecretShopResultView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string BOX_LEFT_LID_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_boxlid_L";

		private const string BOX_RIGHT_LID_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_boxlid_R";

		private const string BOX_BACK_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_box_back";

		private const string BOX_FRONT_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_box_front";

		private const string BOX_CLOSE_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_box_close";

		private const string BOX_TOP_TAPE_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_tape_top";

		private const string BOX_SIDE_TAPE_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_tape_side";

		private const string BOX_FLASH_TEXTURE_NAME = "tex_mysekai_secret_shop_flash";

		private const string BLUEPRINT_TEXTURE_NAME = "tex_mysekai_secret_shop_secretshop_blueprint";

		private const string MESSAGE_SPRITE_NAME_PRIFIX = "tex_mysekai_secret_shop_txt_thankyou_secretshop_";

		private const string ADD_MATERIAL_NAME = "mat_mysekai_secret_shop_pt_add";

		private const string ALPHA_BLEND_MATERIAL_NAME = "mat_mysekai_secret_shop_pt_alb";

		[global::UnityEngine.SerializeField]
		private SecretShopHeaderView _headerView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxLeftLidRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxRightLidRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxBackRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxFrontRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _boxCloseRawImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxTopTapeRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxSideTapeRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _boxFlashRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _bluePrintRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _resourceThumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _messageImages;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystemRenderer[] _addParticleSystemRenderers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystemRenderer[] _albParticleSystemRenderers;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _pickupTitleText;

		public void Setup()
		{
			_headerView.Setup();
			_boxLeftLidRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_boxlid_L");
			_boxRightLidRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_boxlid_R");
			_boxBackRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_box_back");
			_boxFrontRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_box_front");
			global::Sekai.UI.CustomRawImage[] boxCloseRawImages = _boxCloseRawImages;
			if (boxCloseRawImages.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					boxCloseRawImages[(nint)num].texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_box_close");
					if (num2 + 1 >= boxCloseRawImages.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_boxTopTapeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_tape_top");
			_boxSideTapeRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_tape_side");
			_boxFlashRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_flash");
			_bluePrintRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_secretshop_blueprint");
			global::Sekai.UI.CustomImage[] messageImages = _messageImages;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < messageImages.Length)
			{
				messageImages[(nint)num4].sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", string.Format("{0}{1}", "tex_mysekai_secret_shop_txt_thankyou_secretshop_", num3));
				messageImages = _messageImages;
				num3++;
				num4++;
			}
			global::UnityEngine.ParticleSystemRenderer[] addParticleSystemRenderers = _addParticleSystemRenderers;
			if (addParticleSystemRenderers.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					addParticleSystemRenderers[(nint)num5].material = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Material>("mysekai/ui/mysekai_secret_shop", "mat_mysekai_secret_shop_pt_add");
					if (num6 + 1 >= addParticleSystemRenderers.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::UnityEngine.ParticleSystemRenderer[] albParticleSystemRenderers = _albParticleSystemRenderers;
			if (albParticleSystemRenderers.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				albParticleSystemRenderers[(nint)num7].material = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Material>("mysekai/ui/mysekai_secret_shop", "mat_mysekai_secret_shop_pt_alb");
				if (num8 + 1 >= albParticleSystemRenderers.Length)
				{
					break;
				}
				num7 = (uint)(num8 + 1);
				num8++;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask RefreshAsync(SecretShopResultViewModel viewModel, global::System.Threading.CancellationToken cancellationToken)
		{
			if (viewModel == null)
			{
				return;
			}
			_pickupTitleText.SetText(viewModel.PickupTitle);
			int num;
			bool useThumbnail;
			if (viewModel.IsResourceItem)
			{
				bool flag = string.IsNullOrEmpty(viewModel.ThumbnailBundleName);
				bool flag2 = !flag;
				num = ((!flag) ? 1 : 0) & 1;
				useThumbnail = flag2;
			}
			else
			{
				useThumbnail = false;
				num = 0;
			}
			SwitchThumbnailVisual(useThumbnail);
			global::Sekai.UI.UITextureLoader resourceThumbnailLoader = _resourceThumbnailLoader;
			if (num != 0)
			{
				resourceThumbnailLoader.Unload();
				_resourceThumbnailLoader.SetLoadOption(doCache: true, showIndicator: true);
				if (!(await _resourceThumbnailLoader.LoadAsync(viewModel.ThumbnailBundleName, viewModel.ThumbnailAssetName, null, cancellationToken)).Item1)
				{
					SwitchThumbnailVisual(useThumbnail: false);
				}
			}
			else
			{
				resourceThumbnailLoader.Unload();
				_resourceThumbnailLoader.ClearTexture();
			}
		}

		private void SwitchThumbnailVisual(bool useThumbnail)
		{
			_bluePrintRawImage.enabled = !useThumbnail;
			_resourceThumbnailLoader.RawImage.enabled = useThumbnail;
		}

		public void Dispose()
		{
			_headerView.Dispose();
			_boxLeftLidRawImage.texture = null;
			_boxRightLidRawImage.texture = null;
			_boxBackRawImage.texture = null;
			_boxFrontRawImage.texture = null;
			_boxCloseRawImages.ForEach((global::Sekai.UI.CustomRawImage x) =>
			{
				x.texture = null;
			});
			_boxTopTapeRawImage.texture = null;
			_boxSideTapeRawImage.texture = null;
			_boxFlashRawImage.texture = null;
			_bluePrintRawImage.texture = null;
			_messageImages.ForEach((global::Sekai.UI.CustomImage x) =>
			{
				x.sprite = null;
			});
			_resourceThumbnailLoader.Unload();
			_resourceThumbnailLoader.ClearTexture();
		}
	}
}
