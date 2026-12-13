using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateLevelUpConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader _unitLogoLoader;

		[global::UnityEngine.SerializeField]
		private MysekaiGateCharacterVisitCountRateDifferenceCell[] _characterVisitCountRateDifferenceCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforePowerBonusRateText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterPowerBonusRateText;

		public void Setup(MysekaiGateModel mysekaiGateModel)
		{
			if (mysekaiGateModel != null)
			{
				messageBodyTextMesh.SetText(string.Format(global::Sekai.WordingManager.Get("MSG_CONFIRM_GATE_LEVEL_UP"), mysekaiGateModel.GateName));
				_unitLogoLoader.Load(mysekaiGateModel.UnitType);
				SetupCharacterVisitCountRate(mysekaiGateModel);
				SetupPowerBonusRate(mysekaiGateModel);
			}
			else
			{
				global::CP.LogUtility.LogError("ゲートのモデルがnullです.");
				Close();
			}
		}

		private void SetupCharacterVisitCountRate(MysekaiGateModel mysekaiGateModel)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, float> item in mysekaiGateModel.CharacterVisitCountRateDictionary)
			{
				int characterVisitCount = item.Key;
				MysekaiGateCharacterVisitCountRateDifferenceCell mysekaiGateCharacterVisitCountRateDifferenceCell = _characterVisitCountRateDifferenceCells.FirstOrDefault((MysekaiGateCharacterVisitCountRateDifferenceCell x) => x.CharacterVisitCount == characterVisitCount);
				if (!global::CP.GameObjectUtility.IsNull(mysekaiGateCharacterVisitCountRateDifferenceCell))
				{
					mysekaiGateCharacterVisitCountRateDifferenceCell.Setup(afterCharacterVisitCountRate: MysekaiGateUtility.GetCharacterVisitCountRateDictionary(mysekaiGateModel.MysekaiGateId, mysekaiGateModel.NextGateLevel)[characterVisitCount], beforeCharacterVisitCountRate: item.Value);
				}
			}
		}

		private void SetupPowerBonusRate(MysekaiGateModel mysekaiGateModel)
		{
			_beforePowerBonusRateText.SetText(string.Format(global::Sekai.WordingManager.Get("FORMAT_ADD_PARAM"), mysekaiGateModel.PowerBonusRate));
			float powerBonusRate = MysekaiGateUtility.GetPowerBonusRate(mysekaiGateModel.MysekaiGateId, mysekaiGateModel.NextGateLevel);
			_afterPowerBonusRateText.SetText(string.Format(global::Sekai.WordingManager.Get("FORMAT_ADD_PARAM"), powerBonusRate));
			_afterPowerBonusRateText.color = global::Sekai.ColorUtility.GetChangedValueTextColor(mysekaiGateModel.PowerBonusRate, powerBonusRate, global::Sekai.ColorUtility.FONT_COLOR_BLACK);
		}

		public override void Close()
		{
			_characterVisitCountRateDifferenceCells.ForEach((MysekaiGateCharacterVisitCountRateDifferenceCell x) =>
			{
				x.Dispose();
			});
			base.Close();
		}
	}
}
