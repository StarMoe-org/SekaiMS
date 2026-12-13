using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BoostStaminaRecoveryMethodJewelContent : global::UnityEngine.MonoBehaviour
	{
		private const int SLIDER_INITIAL_SLIDE_VALUE = 1;

		private const int SLIDER_DEFAULT_MIN_VALUE = 1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost slider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton specifiedCommercialTransactionLawArticleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh paidJewelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumberChanger numberChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh quantity;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh useQuantity;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject maxText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject limitMessageBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh jewelAttentionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh confirmText;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _beforeBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _afterBoostStaminaView;

		private global::Sekai.MasterJewelBehavior cachedMasterData;

		public global::System.Action OnUpdateUseJewel;

		public int UseCrystalCount => slider.SliderValue;

		public void Setup(global::Sekai.MasterJewelBehavior master)
		{
			cachedMasterData = master;
			int currentTotalJewel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
			int num4;
			if (currentTotalJewel != 0)
			{
				int amount = master.amount;
				int num = currentTotalJewel;
				int num2 = amount;
				int num3 = num;
				num4 = num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				};
			}
			else
			{
				num4 = 0;
			}
			global::Sekai.ApiData.MasterMysekaiStamina masterMysekaiStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost);
			float num5 = ((masterMysekaiStamina == null) ? 0f : ((float)masterMysekaiStamina.maxStamina));
			int boostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina;
			int recoveryBoostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery().recoveryBoostStamina;
			global::System.Action<int> onChangeSelectedItem = UpdateView;
			int num6 = num4;
			int num7;
			if ((float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			int num9;
			if (num6 < num7)
			{
				num9 = num4;
			}
			else if ((float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina) == float.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				float num10 = (float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina);
				num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			int maxNum;
			if (num9 > 1)
			{
				int num11 = num4;
				int num12;
				if ((float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina) == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float num13 = (float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina);
					num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
				}
				if (num11 < num12)
				{
					maxNum = num4;
				}
				else if ((float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina) == float.PositiveInfinity)
				{
					maxNum = int.MinValue;
				}
				else
				{
					float num14 = (float)global::System.Math.Ceiling((num5 - (float)boostStamina) / (float)recoveryBoostStamina);
					maxNum = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
			}
			else
			{
				maxNum = 1;
			}
			global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(1, 1, maxNum, onChangeSelectedItem);
			slider.Setup(data);
			slider.SetSliderPositionOneValueMax();
			UpdateView(1);
			specifiedCommercialTransactionLawArticleButton.RemoveAllAndAddListener(OnClickSpecifiedCommercialTransactionLawArticle12);
		}

		private void UpdateBoostStaminaViewAfterConversion(int afterBoostStaminaValue)
		{
			(StaminaData, int) staminaData = HarvestUtility.GetStaminaData();
			MysekaiStaminaView beforeBoostStaminaView = _beforeBoostStaminaView;
			StaminaData staminaData2 = default;
			beforeBoostStaminaView.UpdateStaminaView(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), 0);
			(StaminaData, int) tuple = ConvertLiveBonusToBoostStamina(staminaData.Item1, afterBoostStaminaValue);
			_afterBoostStaminaView.UpdateStaminaView(tuple.Item1, tuple.Item2, isForceBoostView: true);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData.Item1);
			MysekaiStaminaView beforeBoostStaminaView2 = _beforeBoostStaminaView;
			StaminaData staminaData3 = default;
			beforeBoostStaminaView2.UpdateStaminaGageRate(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), staminaGageRate.Item1, staminaGageRate.Item2, 0f);
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(tuple.Item1);
			_afterBoostStaminaView.UpdateStaminaGageRate(tuple.Item1, staminaGageRate2.Item1, staminaGageRate2.Item2, staminaGageRate2.Item3, isBoostMode: true);
		}

		private void UpdateView(int slideValue)
		{
			int free = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.free;
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina;
			global::Sekai.MasterJewelBehavior masterJewelBehavior = cachedMasterData;
			int boostStamina = userMysekaiStamina.boostStamina;
			int amount = masterJewelBehavior.amount;
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
			global::Sekai.MasterJewelBehavior masterJewelBehavior2 = cachedMasterData;
			int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
			int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
			int jewelBehaviorTypeQuantity = masterJewelBehavior2.jewelBehaviorTypeQuantity;
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0;
			global::UnityEngine.GameObject gameObject = maxText;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			int num2 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
			int num3 = boostQuantity;
			int num4 = num2;
			gameObject.SetActive((num <= num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} + boostStamina) | (boostStamina >= num));
			global::Sekai.UIPartsNumberChanger uIPartsNumberChanger = numberChanger;
			int num5 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
			int num6 = boostQuantity;
			int num7 = num5;
			int numAfter;
			if (num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			} + boostStamina >= 1)
			{
				int num8 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
				int num9 = boostQuantity;
				int num10 = num8;
				if (num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} + boostStamina > num)
				{
					numAfter = num;
				}
				else
				{
					int num11 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
					int num12 = boostQuantity;
					int num13 = num11;
					numAfter = num12 switch
					{
						0 => 0, 
						-1 => -num13, 
						_ => num13 / num12, 
					} + boostStamina;
				}
			}
			else
			{
				numAfter = 1;
			}
			uIPartsNumberChanger.SetUp(boostStamina, numAfter);
			int amount2 = cachedMasterData.amount;
			useQuantity.SetText($"{amount2 * slideValue}");
			quantity.SetText($"{paid + free}");
			global::UnityEngine.GameObject gameObject2 = jewelAttentionText.gameObject;
			int num14 = (int)((uint)(paid + free - amount * slideValue) >> 31);
			gameObject2.SetActive(num14 != 0);
			paidJewelText.SetText(((int)paid).ToString());
			global::UnityEngine.GameObject gameObject3 = limitMessageBalloon;
			if (gameObject3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			int num15 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
			int num16 = boostQuantity;
			int num17 = num15;
			int num21;
			if (num16 switch
			{
				0 => 0, 
				-1 => -num17, 
				_ => num17 / num16, 
			} + boostStamina >= 1)
			{
				int num18 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
				int num19 = boostQuantity;
				int num20 = num18;
				if (num19 switch
				{
					0 => 0, 
					-1 => -num20, 
					_ => num20 / num19, 
				} + boostStamina > num)
				{
					num21 = num;
				}
				else
				{
					int num22 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
					int num23 = boostQuantity;
					int num24 = num22;
					num21 = num23 switch
					{
						0 => 0, 
						-1 => -num24, 
						_ => num24 / num23, 
					} + boostStamina;
				}
			}
			else
			{
				num21 = 1;
			}
			gameObject3.SetActive(num21 == num);
			specifiedCommercialTransactionLawArticleButton.SetActive(num14 == 0);
			slider.enabled = (num14 == 0) | (boostStamina < num);
			string format = global::Sekai.WordingManager.Get("MSG_BOOST_STAMINA_RECOVER_METHOD_JEWEL_CONFIRM");
			object arg = cachedMasterData.amount * slideValue;
			int recoveryBoostStamina2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery().recoveryBoostStamina;
			int num25 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
			int num26 = boostQuantity;
			int num27 = num25;
			int num31;
			if (num26 switch
			{
				0 => 0, 
				-1 => -num27, 
				_ => num27 / num26, 
			} + boostStamina >= 1)
			{
				int num28 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
				int num29 = boostQuantity;
				int num30 = num28;
				if (num29 switch
				{
					0 => 0, 
					-1 => -num30, 
					_ => num30 / num29, 
				} + boostStamina > num)
				{
					num31 = num;
				}
				else
				{
					int num32 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
					int num33 = boostQuantity;
					int num34 = num32;
					num31 = num33 switch
					{
						0 => 0, 
						-1 => -num34, 
						_ => num34 / num33, 
					} + boostStamina;
				}
			}
			else
			{
				num31 = 1;
			}
			int num35;
			if ((float)global::System.Math.Ceiling((float)(num31 - boostStamina) / (float)recoveryBoostStamina2) == float.PositiveInfinity)
			{
				num35 = int.MinValue;
			}
			else
			{
				int num36 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
				int num37 = boostQuantity;
				int num38 = num36;
				int num42;
				if (num37 switch
				{
					0 => 0, 
					-1 => -num38, 
					_ => num38 / num37, 
				} + boostStamina >= 1)
				{
					int num39 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
					int num40 = boostQuantity;
					int num41 = num39;
					if (num40 switch
					{
						0 => 0, 
						-1 => -num41, 
						_ => num41 / num40, 
					} + boostStamina > num)
					{
						num42 = num;
					}
					else
					{
						int num43 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
						int num44 = boostQuantity;
						int num45 = num43;
						num42 = num44 switch
						{
							0 => 0, 
							-1 => -num45, 
							_ => num45 / num44, 
						} + boostStamina;
					}
				}
				else
				{
					num42 = 1;
				}
				float num46 = (float)global::System.Math.Ceiling((float)(num42 - boostStamina) / (float)recoveryBoostStamina2);
				num35 = ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0);
			}
			string value = string.Format(format, arg, num35);
			confirmText.SetText(value);
			OnUpdateUseJewel?.Invoke();
			int num47 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
			int num48 = boostQuantity;
			int num49 = num47;
			int afterBoostStaminaValue;
			if (num48 switch
			{
				0 => 0, 
				-1 => -num49, 
				_ => num49 / num48, 
			} + boostStamina >= 1)
			{
				int num50 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
				int num51 = boostQuantity;
				int num52 = num50;
				if (num51 switch
				{
					0 => 0, 
					-1 => -num52, 
					_ => num52 / num51, 
				} + boostStamina > num)
				{
					afterBoostStaminaValue = num;
				}
				else
				{
					int num53 = jewelBehaviorTypeQuantity * slideValue * recoveryBoostStamina;
					int num54 = boostQuantity;
					int num55 = num53;
					afterBoostStaminaValue = num54 switch
					{
						0 => 0, 
						-1 => -num55, 
						_ => num55 / num54, 
					} + boostStamina;
				}
			}
			else
			{
				afterBoostStaminaValue = 1;
			}
			UpdateBoostStaminaViewAfterConversion(afterBoostStaminaValue);
		}

		private void OnClickSpecifiedCommercialTransactionLawArticle12()
		{
			
		}

		private (StaminaData staminaData, int boostStaminaStock) ConvertLiveBonusToBoostStamina(StaminaData staminaData, int afterBoostStaminaValue)
		{
			int boostStaminaStockCount = HarvestUtility.GetBoostStaminaStockCount(afterBoostStaminaValue);
			StaminaData staminaData2 = default;
			staminaData2 = new StaminaData(staminaData.normal, staminaData.enhance, afterBoostStaminaValue);
			(StaminaData, int) tuple = default;
			return (staminaData: staminaData2, boostStaminaStock: boostStaminaStockCount);
		}

		private void OnEndEditField(string text)
		{
			int slideValue;
			if (int.TryParse(text, out var result))
			{
				int sliderMinValue = slider.SliderMinValue;
				int sliderMaxValue = slider.SliderMaxValue;
				global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(minNum: slider.SliderMinValue, maxNum: slider.SliderMaxValue, onChangeSelectedItem: UpdateView, selectedNum: (result < sliderMinValue) ? sliderMinValue : ((result <= sliderMaxValue) ? result : sliderMaxValue));
				slider.Setup(data);
				slideValue = ((result < sliderMinValue) ? sliderMinValue : ((result <= sliderMaxValue) ? result : sliderMaxValue));
			}
			else
			{
				slideValue = slider.SliderValue;
			}
			UpdateView(slideValue);
		}
	}
}
