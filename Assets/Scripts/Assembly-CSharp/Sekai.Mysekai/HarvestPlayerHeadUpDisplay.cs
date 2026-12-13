using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestPlayerHeadUpDisplay : HeadUpDisplayBase
	{
		private const float DECREASE_STAMINA_ANIMATION_TIME = 0.5f;

		private const float DECREASE_STAMINA_OVER_GAGES_ANIMATION_TIME = 0.5f;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _staminaView;

		[global::UnityEngine.SerializeField]
		private BulkHarvestChargeGaugeView _bulkHarvestChargeGaugeView;

		private bool _isChargeGaugeShowing;

		private global::DG.Tweening.Tweener _tweenCache;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		public void Init()
		{
			Setup();
			if (_bulkHarvestChargeGaugeView != null)
			{
				BulkHarvestChargeGaugeView bulkHarvestChargeGaugeView = _bulkHarvestChargeGaugeView;
				bulkHarvestChargeGaugeView.LoadMaxEffect();
				bulkHarvestChargeGaugeView.HideImmediate();
			}
		}

		public void SetupStaminaGage(StaminaData staminaData)
		{
			int boostStaminaStockCount = HarvestUtility.GetBoostStaminaStockCount(staminaData.boost);
			_staminaView.UpdateStaminaView(staminaData, boostStaminaStockCount);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData);
			_staminaView.UpdateStaminaGageRate(staminaData, staminaGageRate.Item1, staminaGageRate.Item2, staminaGageRate.Item3);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DecreaseStaminaAnimation(StaminaData currentData, StaminaData prevData, global::System.Threading.CancellationToken cancellationToken)
		{
			float num4 = default;
			float num3 = default;
			float preStaminaRate = default;
			float num2 = default;
			float num = default;
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(prevData);
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(currentData);
			float currentStaminaRate;
			if (prevData.boost >= 1)
			{
				if ((uint)currentData.boost >> 31 << 31 == 0)
				{
					currentStaminaRate = staminaGageRate2.Item3;
				}
				else
				{
					if ((uint)currentData.boost >> 31 << 31 != 0)
					{
						float item = staminaGageRate.Item3;
						if (!(staminaGageRate2.Item2 > 0f))
						{
							(num, _, _) = staminaGageRate2;
						}
						else
						{
							num = staminaGageRate2.Item2;
						}
						currentStaminaRate = num;
						preStaminaRate = item;
						goto IL_02d2;
					}
					if (!(staminaGageRate2.Item2 > 0f))
					{
						(num2, _, _) = staminaGageRate2;
					}
					else
					{
						num2 = staminaGageRate2.Item2;
					}
					currentStaminaRate = num2;
				}
				if (!(staminaGageRate.Item3 < staminaGageRate2.Item3))
				{
					preStaminaRate = staminaGageRate.Item3;
				}
				else if (!(staminaGageRate2.Item3 <= 0f))
				{
					preStaminaRate = 1f;
				}
				else if (!(staminaGageRate2.Item2 > 0f))
				{
					(preStaminaRate, _, _) = staminaGageRate;
				}
				else
				{
					if (this is null)
					{
						throw new global::System.NullReferenceException();
					}
					preStaminaRate = staminaGageRate.Item2;
				}
			}
			else
			{
				if (!(staminaGageRate.Item2 > 0f))
				{
					(num3, _, _) = staminaGageRate;
				}
				else
				{
					num3 = staminaGageRate.Item2;
				}
				if (!(staminaGageRate2.Item2 > 0f))
				{
					(num4, _, _) = staminaGageRate2;
				}
				else
				{
					num4 = staminaGageRate2.Item2;
				}
				currentStaminaRate = num4;
				preStaminaRate = num3;
			}
			IL_02d2:
			await _staminaView.DecreaseStaminaView(preStaminaRate, currentStaminaRate, cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DecreaseStaminaAnimationOverGages(StaminaData beforeStamina, StaminaData afterStamina, float decreaseGageAwaitTime, global::System.Threading.CancellationToken cancellationToken)
		{
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData stamina, float fromRate, float toRate)> steps = CreateStaminaDecreaseSteps(beforeStamina, afterStamina);
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData, float, float)> list = steps;
			float totalDecreaseRate = 0f;
			foreach (var item in list)
			{
				float num = totalDecreaseRate;
				float num2 = item.Item2 - item.Item3;
				float num3 = 0f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				totalDecreaseRate = num + ((num4 != num3) ? (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) <= 2139095040) ? (((num6 & 0x7FFFFFFF) <= 2139095040) ? ((!(num4 > num3)) ? num3 : num4) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5))) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6))))) : global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)));
			}
			int i = 0;
			int num7 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData, float, float)> list2 = steps;
				if (num7 >= list2.Count)
				{
					break;
				}
				(StaminaData, float, float) tuple = list2[num7];
				_staminaView.UpdateStaminaView(boostStaminaStockCount: HarvestUtility.GetBoostStaminaStockCount(tuple.Item1.boost), staminaData: tuple.Item1);
				_staminaView.UpdateStaminaGage(tuple.Item2);
				_staminaView.UpdateStaminaDecreaseGage(tuple.Item2);
				if (i >= 1)
				{
					_staminaView.StaminaGageChangeAnimation(cancellationToken).Forget();
				}
				if (!(tuple.Item2 <= tuple.Item3))
				{
					await _staminaView.UpdateStaminaView(tuple.Item2, tuple.Item3, cancellationToken, (tuple.Item2 - tuple.Item3) * 0.5f / totalDecreaseRate);
				}
				int num8 = i;
				i = num8 + 1;
				num7 = num8 + 1;
			}
			SetupStaminaGage(afterStamina);
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData, float, float)> list3 = steps;
			(StaminaData stamina, float fromRate, float toRate) lastStep = list3[list3.Count + -1];
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(decreaseGageAwaitTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			await _staminaView.DecreaseStaminaView(lastStep.fromRate, lastStep.toRate, cancellationToken);
		}

		private static global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData stamina, float fromRate, float toRate)> CreateStaminaDecreaseSteps(StaminaData beforeStamina, StaminaData afterStamina)
		{
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData, float, float)> list = new global::System.Collections.Generic.List<(global::Sekai.Mysekai.StaminaData, float, float)>();
			if (beforeStamina.boost >= 1)
			{
				int boostStaminaPerGauge = HarvestUtility.GetBoostStaminaPerGauge();
				float num = HarvestUtility.GetCurrentStaminaGageRate(beforeStamina);
				double num4;
				if (!(num * (float)boostStaminaPerGauge >= 0f))
				{
					if ((((double)(num * (float)boostStaminaPerGauge) != global::System.Math.Truncate(num * (float)boostStaminaPerGauge)) ? ((double)(num * (float)boostStaminaPerGauge) - global::System.Math.Truncate(num * (float)boostStaminaPerGauge)) : (((double)(num * (float)boostStaminaPerGauge) == 0.0) ? ((double)(num * (float)boostStaminaPerGauge)) : ((!((double)(num * (float)boostStaminaPerGauge) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(num * (float)boostStaminaPerGauge);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num * (float)boostStaminaPerGauge) + num2) : global::System.Math.Truncate(num * (float)boostStaminaPerGauge));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)(num * (float)boostStaminaPerGauge) + -0.5);
					}
				}
				else if ((((double)(num * (float)boostStaminaPerGauge) != global::System.Math.Truncate(num * (float)boostStaminaPerGauge)) ? ((double)(num * (float)boostStaminaPerGauge) - global::System.Math.Truncate(num * (float)boostStaminaPerGauge)) : (((double)(num * (float)boostStaminaPerGauge) == 0.0) ? ((double)(num * (float)boostStaminaPerGauge)) : ((!((double)(num * (float)boostStaminaPerGauge) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(num * (float)boostStaminaPerGauge);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num * (float)boostStaminaPerGauge) + num2) : global::System.Math.Truncate(num * (float)boostStaminaPerGauge));
				}
				else
				{
					num4 = global::System.Math.Floor((double)(num * (float)boostStaminaPerGauge) + 0.5);
				}
				StaminaData staminaData = beforeStamina;
				int num6 = beforeStamina.boost;
				int num7;
				if (num4 == double.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					double num8 = num4;
					num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
				}
				int num9 = num6 - num7;
				int num10;
				if (num4 == double.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					double num11 = num4;
					num10 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
				}
				int num12 = num10 - beforeStamina.boost;
				StaminaData staminaData2 = beforeStamina;
				int num13 = num12;
				int num14 = num9;
				StaminaData item = staminaData;
				while (true)
				{
					(StaminaData, float, float) item2 = default;
					item2 = (item, num, (float)(((num14 <= afterStamina.boost) ? afterStamina.boost : num14) + num13) / (float)boostStaminaPerGauge);
					list.Add(item2);
					if (num14 <= afterStamina.boost)
					{
						break;
					}
					staminaData2 = new StaminaData(beforeStamina.normal, beforeStamina.enhance, ((num14 >= afterStamina.boost) ? num14 : afterStamina.boost) + -1);
					item = staminaData2;
					num = 1f;
					num14 -= boostStaminaPerGauge;
					num13 += boostStaminaPerGauge;
				}
				if (afterStamina.boost > 0)
				{
					return list;
				}
			}
			StaminaData staminaData3 = default;
			staminaData3 = new StaminaData(beforeStamina.normal, beforeStamina.enhance, 0);
			if (staminaData3.enhance >= 1)
			{
				float item3 = ((afterStamina.enhance < 1) ? 0f : HarvestUtility.GetCurrentStaminaGageRate(afterStamina));
				float currentStaminaGageRate = HarvestUtility.GetCurrentStaminaGageRate(staminaData3);
				(StaminaData, float, float) tuple = default;
				list.Add((staminaData3, currentStaminaGageRate, item3));
				if (afterStamina.enhance > 0)
				{
					return list;
				}
			}
			StaminaData staminaData4 = default;
			staminaData4 = new StaminaData(beforeStamina.normal, 0, 0);
			float currentStaminaGageRate2 = HarvestUtility.GetCurrentStaminaGageRate(staminaData4);
			float currentStaminaGageRate3 = HarvestUtility.GetCurrentStaminaGageRate(afterStamina);
			(StaminaData, float, float) tuple2 = default;
			list.Add((staminaData4, currentStaminaGageRate2, currentStaminaGageRate3));
			return list;
		}

		public void UpdateStaminaGateRate(StaminaData staminaData, float normalStaminaRate, float enhanceStaminaRate, float boostStaminaRate)
		{
			_staminaView.UpdateStaminaGageRate(staminaData, normalStaminaRate, enhanceStaminaRate, boostStaminaRate);
		}

		public void UpdateStaminaDecreaseGage(float staminaRate)
		{
			_staminaView.UpdateStaminaDecreaseGage(staminaRate);
		}

		public void UpdateStaminaGage(float staminaRate)
		{
			_staminaView.UpdateStaminaGage(staminaRate);
		}

		public async global::Cysharp.Threading.Tasks.UniTask StaminaViewAnimation(StaminaData preStamina, StaminaData nextStamina, global::System.Threading.CancellationToken cancellationToken)
		{
			float num = default;
			float targetFillAmount = default;
			int sumStamina = nextStamina.SumStamina;
			int sumStamina2 = preStamina.SumStamina;
			StaminaData staminaData = preStamina;
			bool isIncrease = sumStamina > sumStamina2;
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData);
			StaminaData staminaData2 = nextStamina;
			float preNormalGaugeRate = staminaGageRate.Item1;
			float preEnhanceGaugeRate = staminaGageRate.Item2;
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(staminaData2);
			if (nextStamina.boost >= 1)
			{
				targetFillAmount = staminaGageRate2.Item3;
				if (this is null)
				{
					throw new global::System.NullReferenceException();
				}
				num = staminaGageRate2.Item3;
			}
			else if (nextStamina.enhance < 1)
			{
				(targetFillAmount, _, _) = staminaGageRate2;
				(num, _, _) = staminaGageRate2;
			}
			else
			{
				targetFillAmount = staminaGageRate2.Item2;
				num = staminaGageRate2.Item2;
			}
			MysekaiStaminaView staminaView = _staminaView;
			float fillAmount = staminaView._staminaGageImage.fillAmount;
			float num2;
			float num3;
			float currentStaminaRate;
			if (isIncrease)
			{
				if (!(fillAmount > num))
				{
					goto IL_029c;
				}
				num2 = 1f - fillAmount;
				num3 = 1f - fillAmount + num;
				currentStaminaRate = 1f;
			}
			else
			{
				if (!(fillAmount < num))
				{
					goto IL_029c;
				}
				num2 = fillAmount;
				num3 = fillAmount + (1f - num);
				currentStaminaRate = 0f;
			}
			float firstHalfDuration = num2 * 0.5f / num3;
			await staminaView.UpdateStaminaView(fillAmount, currentStaminaRate, cancellationToken, num2 * 0.5f / num3);
			_staminaView.UpdateStaminaView(nextStamina, HarvestUtility.GetBoostStaminaStockCount(nextStamina.boost));
			float num4;
			if (isIncrease)
			{
				num4 = 0f;
			}
			else if (nextStamina.boost > 0)
			{
				num4 = 1f;
			}
			else
			{
				int enhance = preStamina.enhance;
				float num5 = preEnhanceGaugeRate;
				float num6 = preNormalGaugeRate;
				num4 = ((enhance <= 0) ? num6 : num5);
			}
			_staminaView.UpdateStaminaGageRate(nextStamina, num4, num4, num4);
			UpdateStaminaDecreaseGage(num4);
			_staminaView.StaminaGageChangeAnimation(cancellationToken).Forget();
			await _staminaView.UpdateStaminaView(num4, targetFillAmount, cancellationToken, 0.5f - firstHalfDuration);
			return;
			IL_029c:
			await staminaView.UpdateStaminaView(fillAmount, num, cancellationToken);
			_staminaView.UpdateStaminaView(nextStamina, HarvestUtility.GetBoostStaminaStockCount(nextStamina.boost));
		}

		public async global::Cysharp.Threading.Tasks.UniTask RefreshStaminaViewAsync(float prevNormal, float toNormal, global::System.Threading.CancellationToken cancellationToken)
		{
			await _staminaView.RefreshStaminaViewAsync(prevNormal, toNormal, cancellationToken);
		}

		public void RefreshStamina(StaminaData staminaData, int boostStaminaStockCount)
		{
			_staminaView.UpdateStaminaView(staminaData, boostStaminaStockCount);
		}

		public void LackOfStamina()
		{
			Show();
			_tweenCache?.Kill();
			_tweenCache = _staminaView.transform.DOShakePosition(0.3f, new global::UnityEngine.Vector3
			{
				x = 20f
			}, 115);
		}

		public void ShowBulkHarvestChargeGauge()
		{
			if (!(_bulkHarvestChargeGaugeView == null))
			{
				base.Show();
				MysekaiStaminaView staminaView = _staminaView;
				_isChargeGaugeShowing = true;
				if (staminaView.IsShowing)
				{
					_staminaView.Hide();
				}
				_bulkHarvestChargeGaugeView.SetRate(0f);
				_bulkHarvestChargeGaugeView.Show();
			}
		}

		public void UpdateBulkHarvestChargeGauge(float rate)
		{
			if (!(_bulkHarvestChargeGaugeView == null))
			{
				_bulkHarvestChargeGaugeView.SetRate(rate);
			}
		}

		public void HideBulkHarvestChargeGauge()
		{
			if (!(_bulkHarvestChargeGaugeView == null))
			{
				BulkHarvestChargeGaugeView bulkHarvestChargeGaugeView = _bulkHarvestChargeGaugeView;
				_isChargeGaugeShowing = false;
				bulkHarvestChargeGaugeView.Hide();
			}
		}

		public override void Show()
		{
			base.Show();
			if (!_isChargeGaugeShowing)
			{
				_staminaView.Show();
			}
		}

		public override void Hide()
		{
			_staminaView.Hide(() =>
			{
				base.Hide();
			});
		}
	}
}
