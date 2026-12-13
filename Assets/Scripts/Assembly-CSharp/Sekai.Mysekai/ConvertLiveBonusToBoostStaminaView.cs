using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ConvertLiveBonusToBoostStaminaView : global::UnityEngine.MonoBehaviour
	{
		private const int SLIDER_INITIAL_SLIDE_VALUE = 1;

		private const int SLIDER_DEFAULT_MIN_VALUE = 1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _slider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCostBeforeAfterNumber _liveBonusChange;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _liveBonusSettingDescription;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _beforeBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _afterBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject limitMessageBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _liveBnousNotEnoughLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _warningMessage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeLiveBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterLiveBonusText;

		private int _beforeBoostCount;

		public int SelectItemCount => _slider.SliderValue;

		public void Initialize()
		{
			global::Sekai.UI.UIPartsSelectCost.ViewData sliderViewData = GetSliderViewData();
			_slider.Setup(sliderViewData);
			_slider.SetSliderPositionOneValueMax();
			UpdateComsumptionNum(sliderViewData.SelectedNum);
			UpdateBoostStaminaViewAfterConversion(sliderViewData.SelectedNum);
			_liveBnousNotEnoughLabel.SetActive(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost < 1);
		}

		private global::Sekai.UI.UIPartsSelectCost.ViewData GetSliderViewData()
		{
			int boostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina;
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0;
			int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
			int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
			int currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
			int val;
			if ((float)global::System.Math.Ceiling((float)(num - boostStamina) / (float)recoveryBoostStamina * (float)boostQuantity) == float.PositiveInfinity)
			{
				val = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling((float)(num - boostStamina) / (float)recoveryBoostStamina * (float)boostQuantity);
				val = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			return new global::Sekai.UI.UIPartsSelectCost.ViewData(1, 1, global::System.Math.Max(global::System.Math.Min(currentBoost, val), 1), UpdateComsumptionNum);
		}

		private void UpdateComsumptionNum(int value)
		{
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
			int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
			int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
			global::Sekai.UI.CustomTextMesh liveBonusSettingDescription = _liveBonusSettingDescription;
			object[] array = new object[2] { value, null };
			int num = recoveryBoostStamina * value;
			int num2 = boostQuantity;
			int num3 = num;
			uint num4 = (uint)((ulong)(num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} * 1374389535L) >> 63);
			int num5 = recoveryBoostStamina * value;
			int num6 = boostQuantity;
			int num7 = num5;
			array[1] = (int)num4 + ((int)((ulong)(num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			} * 1374389535L) >> 37) << 5 >> 5);
			liveBonusSettingDescription.text = global::Sekai.WordingManager.GetFormat("MSG_BOOST_STAMINA_RECOVER_METHOD_LIVE_BONUS_CONFIRM", array);
			int currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost;
			int numAfter = global::System.Math.Max(currentBoost - value, 0);
			_liveBonusChange.SetUp(currentBoost, numAfter);
			UpdateBoostStaminaViewAfterConversion(value);
		}

		private void UpdateBoostStaminaViewAfterConversion(int selectLiveBonusCount)
		{
			(StaminaData, int) staminaData = HarvestUtility.GetStaminaData();
			MysekaiStaminaView beforeBoostStaminaView = _beforeBoostStaminaView;
			StaminaData staminaData2 = default;
			beforeBoostStaminaView.UpdateStaminaView(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), 0);
			(StaminaData, int) tuple = ConvertLiveBonusToBoostStamina(staminaData.Item1, selectLiveBonusCount);
			_afterBoostStaminaView.UpdateStaminaView(tuple.Item1, tuple.Item2, isForceBoostView: true);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData.Item1);
			MysekaiStaminaView beforeBoostStaminaView2 = _beforeBoostStaminaView;
			StaminaData staminaData3 = default;
			beforeBoostStaminaView2.UpdateStaminaGageRate(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), staminaGageRate.Item1, staminaGageRate.Item2, 0f);
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(tuple.Item1);
			_afterBoostStaminaView.UpdateStaminaGageRate(tuple.Item1, staminaGageRate2.Item1, staminaGageRate2.Item2, staminaGageRate2.Item3, isBoostMode: true);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0;
			limitMessageBalloon.SetActive(num <= tuple.Item1.boost);
			_warningMessage.SetActive(num <= tuple.Item1.boost);
			if (num <= tuple.Item1.boost)
			{
				_beforeLiveBonusText.color = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
				_afterLiveBonusText.color = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			}
		}

		private (StaminaData staminaData, int boostStaminaStock) ConvertLiveBonusToBoostStamina(StaminaData staminaData, int selectLiveBonusCount)
		{
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
			int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
			int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
			int num = recoveryBoostStamina * selectLiveBonusCount;
			int num2 = boostQuantity;
			int num3 = num;
			int boostStaminaStockCount = HarvestUtility.GetBoostStaminaStockCount(num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			} + staminaData.boost);
			StaminaData item = default;
			int normal = staminaData.normal;
			int enhance = staminaData.enhance;
			int num4 = recoveryBoostStamina * selectLiveBonusCount;
			int num5 = boostQuantity;
			int num6 = num4;
			item = new StaminaData(normal, enhance, num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			} + staminaData.boost);
			(StaminaData, int) tuple = default;
			return (staminaData: item, boostStaminaStock: boostStaminaStockCount);
		}
	}
}
