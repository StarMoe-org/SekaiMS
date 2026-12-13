using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class BoostStaminaRecoverConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumberChanger liveBoostNumberChanger;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _beforeNormalStaminaView;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _beforeBoostStaminaView;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_beforeBoostStaminaView")]
		private MysekaiStaminaView _afterNormalStaminaView;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _afterBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeWarningMessage;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_warningMessage")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterWarningMessage;

		public void Initialize(StaminaData staminaData)
		{
			int recoveryBoostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery().recoveryBoostStamina;
			int boostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina;
			global::Sekai.UI.CustomTextMesh customTextMesh = messageBodyTextMesh;
			object[] array = new object[1];
			int num;
			if ((float)global::System.Math.Ceiling((float)staminaData.boost / (float)recoveryBoostStamina) == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling((float)staminaData.boost / (float)recoveryBoostStamina);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			array[0] = num;
			customTextMesh.SetText(global::Sekai.WordingManager.GetFormat("MSG_BOOST_STAMINA_RECOVER_CONFIRM", array));
			liveBoostNumberChanger.SetUp(boostStamina, boostStamina + staminaData.boost);
			UpdateStaminaView(_beforeNormalStaminaView, _beforeBoostStaminaView, _beforeWarningMessage, boostStamina);
			UpdateStaminaView(_afterNormalStaminaView, _afterBoostStaminaView, _afterWarningMessage, boostStamina + staminaData.boost);
		}

		private void UpdateStaminaView(MysekaiStaminaView normalView, MysekaiStaminaView boostView, global::Sekai.UI.CustomTextMesh warningMessage, int boostStaminaValue)
		{
			(StaminaData, int) staminaData = HarvestUtility.GetStaminaData(boostStaminaValue);
			(StaminaData, int) tuple = ConvertLiveBonusToBoostStamina(staminaData.Item1, boostStaminaValue);
			StaminaData staminaData2 = default;
			normalView.UpdateStaminaView(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), 0);
			boostView.UpdateStaminaView(tuple.Item1, tuple.Item2, isForceBoostView: true);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData.Item1);
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(tuple.Item1);
			StaminaData staminaData3 = default;
			normalView.UpdateStaminaGageRate(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), staminaGageRate.Item1, staminaGageRate.Item2, 0f);
			boostView.UpdateStaminaGageRate(tuple.Item1, staminaGageRate2.Item1, staminaGageRate.Item2, staminaGageRate2.Item3, isBoostMode: true);
			warningMessage.SetActive((global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0) <= tuple.Item1.boost);
		}

		private (StaminaData staminaData, int boostStaminaStock) ConvertLiveBonusToBoostStamina(StaminaData staminaData, int afterBoostStaminaValue)
		{
			int boostStaminaStockCount = HarvestUtility.GetBoostStaminaStockCount(afterBoostStaminaValue);
			StaminaData staminaData2 = default;
			staminaData2 = new StaminaData(staminaData.normal, staminaData.enhance, afterBoostStaminaValue);
			(StaminaData, int) tuple = default;
			return (staminaData: staminaData2, boostStaminaStock: boostStaminaStockCount);
		}
	}
}
