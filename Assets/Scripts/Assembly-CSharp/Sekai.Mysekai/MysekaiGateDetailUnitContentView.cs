using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateDetailUnitContentView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateLevelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader[] _unitLogoLoaderArray;

		[global::UnityEngine.SerializeField]
		private MysekaiGateCharacterVisitCountRateCell[] _characterVisitCountRateCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _powerBonusRateText;

		public void Setup(MysekaiGateDetailDialogViewDataModel viewDataModel)
		{
			_gateNameText.SetText(viewDataModel.GateName);
			_thumbnailLoader.Load(viewDataModel.ThumbnailAssetBundleName, viewDataModel.ThumbnailFileName);
			global::Sekai.UnitLogoLoader[] unitLogoLoaderArray = _unitLogoLoaderArray;
			if (unitLogoLoaderArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					unitLogoLoaderArray[(nint)num].Load(viewDataModel.UnitType);
					if (num2 + 1 >= unitLogoLoaderArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			SetupGateLevelText(viewDataModel);
			SetupCharacterVisitCountRateCells(viewDataModel);
			global::Sekai.UI.CustomTextMesh powerBonusRateText = _powerBonusRateText;
			object[] array = new object[1];
			object obj = viewDataModel.PowerBonusRate;
			if (obj != null)
			{
				array[0] = obj;
				powerBonusRateText.SetText(global::Sekai.WordingManager.GetFormat("FORMAT_ADD_PARAM", array));
			}
			else
			{
				array[0] = obj;
				powerBonusRateText.SetText(global::Sekai.WordingManager.GetFormat("FORMAT_ADD_PARAM", array));
			}
		}

		private void SetupGateLevelText(MysekaiGateDetailDialogViewDataModel viewDataModel)
		{
			string value;
			if (viewDataModel.IsMaxLevel)
			{
				object[] array = new object[1];
				string text = viewDataModel.GateLevel.ToString();
				if (text != null)
				{
					array[0] = text;
					value = global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_GATE_MAX_LEVEL", array);
				}
				else
				{
					array[0] = text;
					value = global::Sekai.WordingManager.GetFormat("FORMAT_MYSEKAI_GATE_MAX_LEVEL", array);
				}
			}
			else
			{
				value = viewDataModel.GateLevel.ToString();
			}
			_gateLevelText.SetText(value);
		}

		private void SetupCharacterVisitCountRateCells(MysekaiGateDetailDialogViewDataModel viewDataModel)
		{
			MysekaiGateCharacterVisitCountRateCell[] characterVisitCountRateCells = _characterVisitCountRateCells;
			int num = characterVisitCountRateCells.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (viewDataModel == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiGateCharacterVisitCountRateCell mysekaiGateCharacterVisitCountRateCell = characterVisitCountRateCells[(nint)num3];
				if (viewDataModel.CharacterVisitCountRateDictionary.TryGetValue(mysekaiGateCharacterVisitCountRateCell.CharacterVisitCount, out var value))
				{
					mysekaiGateCharacterVisitCountRateCell.Setup(value);
				}
				else
				{
					mysekaiGateCharacterVisitCountRateCell.SetupEmpty();
				}
				num = characterVisitCountRateCells.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Dispose()
		{
			_characterVisitCountRateCells.ForEach((MysekaiGateCharacterVisitCountRateCell x) =>
			{
				x.Dispose();
			});
		}
	}
}
