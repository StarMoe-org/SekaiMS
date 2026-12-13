using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CraftResultSubWindowDialog : global::Sekai.SubWindowDialog
	{
		public class CraftResultData
		{
			public readonly string BalloonText;

			public readonly global::UnityEngine.Texture Image;

			public readonly int StartTotalExp;

			public readonly int AfterTotalExp;

			public readonly bool IsObtainedExp;

			public readonly int CraftCount;

			public readonly bool IsFirstCraft;

			public CraftResultData(string balloonText, global::UnityEngine.Texture image, int startTotalExp, int afterTotalExp, int craftCount, bool isFirstCraft)
			{
				BalloonText = balloonText;
				Image = image;
				StartTotalExp = startTotalExp;
				AfterTotalExp = afterTotalExp;
				CraftCount = craftCount;
				IsObtainedExp = afterTotalExp - startTotalExp > 0;
				IsFirstCraft = isFirstCraft;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage itemImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rankGaugeViewRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh craftCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh mysekaiRankExpText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon firstCraftBonusBalloon;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiRankGauge _mysekaiRankGauge;

		private CraftResultData _craftResultData;

		public void Setup(CraftResultData craftResultData, float previewScale)
		{
			_craftResultData = craftResultData;
			balloon.Initialize();
			button.RemoveAllAndAddListener(OnClick);
			SetupItemImage(craftResultData, previewScale);
			SetupCraftCount(craftResultData);
			SetupFirstCraftBonus(craftResultData);
			SetupMysekaiRankExp();
			SetupMysekaiRankGauge();
		}

		private void SetupMysekaiRankExp()
		{
			CraftResultData craftResultData = _craftResultData;
			int startTotalExp = craftResultData.StartTotalExp;
			int afterTotalExp = craftResultData.AfterTotalExp;
			mysekaiRankExpText.text = (afterTotalExp - startTotalExp).ToString();
		}

		private void SetupItemImage(CraftResultData craftResultData, float previewScale)
		{
			itemImage.texture = craftResultData.Image;
			global::UnityEngine.RectTransform rectTransform = itemImage.rectTransform;
			global::UnityEngine.Vector3 vector = CalcScale();
			rectTransform.localScale = new global::UnityEngine.Vector3
			{
				x = vector.x / previewScale,
				y = vector.y / previewScale,
				z = vector.z / previewScale
			};
			itemImage.SetNativeSize();
			itemImage.enabled = true;
		}

		private void SetupCraftCount(CraftResultData craftResultData)
		{
			int craftCount = craftResultData.CraftCount;
			global::Sekai.UI.CustomTextMesh customTextMesh = craftCountText;
			if (craftCount < 2)
			{
				customTextMesh.gameObject.SetActive(value: false);
				return;
			}
			customTextMesh.text = global::Sekai.WordingManager.GetFormat("WORD_MULTIPLY_FORMAT", craftResultData.CraftCount);
			craftCountText.gameObject.SetActive(value: true);
		}

		private void SetupFirstCraftBonus(CraftResultData craftResultData)
		{
			firstCraftBonusBalloon.Enable = craftResultData.IsFirstCraft;
			if (craftResultData.IsFirstCraft)
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRankObtainedExp(global::Sekai.MysekaiRankObtainedExpType.craft_mysekai_fixture_first_bonus)?.quantity ?? 0;
				global::Sekai.UIPartsBalloon uIPartsBalloon = firstCraftBonusBalloon;
				object[] array = new object[1];
				object obj = num;
				if (obj != null)
				{
					array[0] = obj;
					uIPartsBalloon.MessageText = global::Sekai.WordingManager.GetFormat("WORD_FIRST_CRAFT_BONUS", array);
				}
				else
				{
					array[0] = obj;
					uIPartsBalloon.MessageText = global::Sekai.WordingManager.GetFormat("WORD_FIRST_CRAFT_BONUS", array);
				}
			}
		}

		private global::UnityEngine.Vector3 CalcScale()
		{
			global::UnityEngine.Vector2 baseSize = GetBaseSize();
			float itemImageHeight = GetItemImageHeight();
			float itemImageWidth = GetItemImageWidth();
			float num = ((!(itemImageHeight / itemImageWidth > 1f)) ? (baseSize.y / itemImageHeight) : (baseSize.x / itemImageWidth));
			return new global::UnityEngine.Vector3
			{
				x = num,
				y = num,
				z = 1f
			};
		}

		private global::UnityEngine.Vector2 GetBaseSize()
		{
			if (itemImage == null)
			{
				return global::UnityEngine.Vector2.zero;
			}
			return itemImage.rectTransform.sizeDelta;
		}

		private float GetItemImageHeight()
		{
			if (itemImage == null)
			{
				return 0f;
			}
			if (itemImage.texture == null)
			{
				return 0f;
			}
			return itemImage.texture.height;
		}

		private float GetItemImageWidth()
		{
			if (itemImage == null)
			{
				return 0f;
			}
			if (itemImage.texture == null)
			{
				return 0f;
			}
			return itemImage.texture.width;
		}

		public override void Open()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_craft_result");
			base.Open();
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			if (_craftResultData.IsObtainedExp)
			{
				PlayMysekaiRankGaugeAsync().Forget();
			}
		}

		private void SetupMysekaiRankGauge()
		{
			CraftResultData craftResultData = _craftResultData;
			global::UnityEngine.RectTransform rankGaugeViewRoot = _rankGaugeViewRoot;
			bool isObtainedExp = craftResultData.IsObtainedExp;
			global::UnityEngine.GameObject gameObject = rankGaugeViewRoot.gameObject;
			if (isObtainedExp)
			{
				gameObject.SetActive(value: true);
				MysekaiRankGaugeViewDataModel viewDataModel = new MysekaiRankGaugeViewDataModel(new MysekaiRankModel(_craftResultData.StartTotalExp));
				_mysekaiRankGauge.Setup(viewDataModel);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayMysekaiRankGaugeAsync()
		{
			CraftResultData craftResultData = _craftResultData;
			await _mysekaiRankGauge.SetupAsync(craftResultData.StartTotalExp, craftResultData.AfterTotalExp, this.GetCancellationTokenOnDestroy());
		}

		private void OnClick()
		{
			CraftResultData craftResultData = _craftResultData;
			balloon.Setup(craftResultData.BalloonText);
		}

		private void OnDestroy()
		{
			itemImage.texture = null;
		}
	}
}
