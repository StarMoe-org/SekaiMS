using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateDetailShuffleContentView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private MysekaiGateCharacterVisitCountRateCell[] _characterVisitCountRateCells;

		public void Setup(MysekaiGateDetailDialogViewDataModel viewDataModel)
		{
			_gateNameText.SetText(viewDataModel.GateName);
			_thumbnailLoader.Load(viewDataModel.ThumbnailAssetBundleName, viewDataModel.ThumbnailFileName);
			SetupCharacterVisitCountRateCells(viewDataModel);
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
