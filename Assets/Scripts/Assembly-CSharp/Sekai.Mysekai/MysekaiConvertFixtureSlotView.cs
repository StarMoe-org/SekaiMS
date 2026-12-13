using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFixtureSlotView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _blahImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _highlightImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _maskImages;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _slotNumberText;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiConvertItem _convertItem;

		public void Setup(int slotId, IMysekaiConvertItemModel convertItemModel)
		{
			SetupImage();
			SetupSlotNumber(slotId);
			_convertItem.Setup(convertItemModel);
		}

		public void SetupEmpty(int slotId)
		{
			SetupImage();
			SetupSlotNumber(slotId);
			_convertItem.SetupEmpty();
		}

		private void SetupImage()
		{
			_baseImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "img_convert_bg");
			global::Sekai.UI.CustomImage[] blahImages = _blahImages;
			if (blahImages.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					blahImages[(nint)num].sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "blah_circle_wh");
					if (num2 + 1 >= blahImages.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.UI.CustomRawImage[] highlightImages = _highlightImages;
			if (highlightImages.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					highlightImages[(nint)num3].texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "img_convert_highlight");
					if (num4 + 1 >= highlightImages.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			global::Sekai.UI.CustomRawImage[] maskImages = _maskImages;
			if (maskImages.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					maskImages[(nint)num5].texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("mysekai/ui/mysekai_convert_furniture", "mask_convert_label");
					if (num6 + 1 >= maskImages.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
				_frameImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "img_convert_frame");
			}
			else
			{
				_frameImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "img_convert_frame");
			}
		}

		private void SetupSlotNumber(int slotId)
		{
			string value = string.Format(global::Sekai.WordingManager.Get("FORMAT_MYSEKAI_CONVERT_SLOT_NO"), slotId);
			_slotNumberText.SetText(value);
		}

		public void Dispose()
		{
			DisposeImage();
			_convertItem.Dispose();
		}

		private void DisposeImage()
		{
			_baseImage.sprite = null;
			global::Sekai.UI.CustomImage[] blahImages = _blahImages;
			if (blahImages.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					blahImages[(nint)num].sprite = null;
					if (num2 + 1 >= blahImages.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_frameImage.sprite = null;
			global::Sekai.UI.CustomRawImage[] highlightImages = _highlightImages;
			if (highlightImages.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					highlightImages[(nint)num3].texture = null;
					if (num4 + 1 >= highlightImages.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			global::Sekai.UI.CustomRawImage[] maskImages = _maskImages;
			if (maskImages.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				maskImages[(nint)num5].texture = null;
				if (num6 + 1 >= maskImages.Length)
				{
					break;
				}
				num5 = (uint)(num6 + 1);
				num6++;
			}
		}
	}
}
