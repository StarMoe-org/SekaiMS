using System;
using DG.Tweening;
using DG.Tweening.Core;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiDeliveryGaugeContents : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _remainingCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge _deliveryGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _addedDeliveryPoint;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _memberBonusBalloon;

		[global::UnityEngine.SerializeField]
		private float _timeRateToFadeStart = 0.9f;

		[global::UnityEngine.SerializeField]
		private float _timeRataToFadeDuration = 0.5f;

		private bool _isUseIndex0;

		private global::DG.Tweening.Tween _remainingCountTween;

		private global::DG.Tweening.Sequence _gaugeSequence;

		private global::DG.Tweening.Tween _addPointCountTween;

		private float _beforeTargetValue;

		private const float GAUGE_TWEEN_INTERVAL_SECONDS = 0.01f;

		public void Setup(float currentGaugeFill, int remainingPoint, int memberBonus)
		{
			_gaugeSequence?.Kill();
			_remainingCountTween?.Kill();
			_addPointCountTween?.Kill();
			global::Sekai.UIPartsGauge deliveryGauge = _deliveryGauge;
			_beforeTargetValue = currentGaugeFill;
			deliveryGauge.Setup(currentGaugeFill);
			UpdateMemberBonusAmount(memberBonus);
			_remainingCountText.SetWordingText("MSG_REST_VALUE", remainingPoint);
			_addedDeliveryPoint.Hide();
		}

		public void Dispose()
		{
			_remainingCountTween?.Kill();
			_gaugeSequence?.Kill();
			_addPointCountTween?.Kill();
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void UpdateFill(float endValue, float animationTime)
		{
			float beforeTargetValue = _beforeTargetValue;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (global::System.Math.Abs(endValue - beforeTargetValue) < ((!(((!(global::System.Math.Abs(beforeTargetValue) > global::System.Math.Abs(endValue))) ? global::System.Math.Abs(endValue) : global::System.Math.Abs(beforeTargetValue)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(beforeTargetValue) > global::System.Math.Abs(endValue))) ? global::System.Math.Abs(endValue) : global::System.Math.Abs(beforeTargetValue)) * 1E-06f)))
			{
				return;
			}
			global::DG.Tweening.Sequence gaugeSequence = _gaugeSequence;
			if (gaugeSequence != null)
			{
				gaugeSequence.Kill();
				global::DG.Tweening.Sequence gaugeSequence2 = _gaugeSequence;
				_beforeTargetValue = endValue;
				if (gaugeSequence2 != null)
				{
					if (!gaugeSequence2.IsActive())
					{
						_gaugeSequence = global::DG.Tweening.DOTween.Sequence();
					}
				}
				else
				{
					_gaugeSequence = global::DG.Tweening.DOTween.Sequence();
				}
			}
			else
			{
				_beforeTargetValue = endValue;
				_gaugeSequence = global::DG.Tweening.DOTween.Sequence();
			}
			float endValue2;
			if (!(_deliveryGauge.Progress > endValue))
			{
				endValue2 = endValue;
			}
			else
			{
				float progress = _deliveryGauge.Progress;
				global::DG.Tweening.Sequence gaugeSequence3 = _gaugeSequence;
				global::DG.Tweening.Core.DOGetter<float> getter = () => _deliveryGauge.Progress;
				global::DG.Tweening.Core.DOSetter<float> setter = _deliveryGauge.Setup;
				float num6;
				if (!((1f - progress) / (1f - progress + endValue) < 0f))
				{
					float num = (1f - progress) / (1f - progress + endValue);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				global::DG.Tweening.Sequence sequence = gaugeSequence3.Append(global::DG.Tweening.DOTween.To(getter, setter, 1f, num6 * animationTime + 0f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
				{
					_deliveryGauge.Setup(0f);
				}));
				global::DG.Tweening.Sequence sequence2 = _gaugeSequence.AppendInterval(0.01f);
				float num12;
				if (!((1f - progress) / (1f - progress + endValue) < 0f))
				{
					float num7 = (1f - progress) / (1f - progress + endValue);
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				endValue2 = animationTime - (num12 * animationTime + 0f);
			}
			_gaugeSequence.Append(global::DG.Tweening.DOTween.To(() => _deliveryGauge.Progress, _deliveryGauge.Setup, endValue2, animationTime).SetEase(global::DG.Tweening.Ease.Linear));
		}

		public void UpdateRemainingPoint(int startPoint, int endPoint, float animationTime)
		{
			int num = startPoint;
			startPoint = num & ~((int)((uint)num >> 31 << 31) >> 31);
			_remainingCountTween?.Kill();
			_remainingCountTween = global::DG.Tweening.DOTween.To(() => startPoint, (int n) =>
			{
				startPoint = n;
			}, endPoint & ~((int)((uint)endPoint >> 31 << 31) >> 31), animationTime).OnUpdate(() =>
			{
				global::Sekai.UI.CustomTextMesh remainingCountText = _remainingCountText;
				object[] array = new object[1];
				object obj = startPoint;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					remainingCountText.SetWordingText("MSG_REST_VALUE", array);
				}
				else
				{
					array[0] = obj;
					remainingCountText.SetWordingText("MSG_REST_VALUE", array);
				}
			});
		}

		public void UpdateAddedDeliveryPoint(int startPoint, int endPoint, float animationTime)
		{
			int num = startPoint;
			startPoint = num & ~((int)((uint)num >> 31 << 31) >> 31);
			_addedDeliveryPoint.SetWordingText("WORD_ADD_FORMAT", startPoint);
			_addPointCountTween?.Kill();
			_addedDeliveryPoint.Show();
			_addPointCountTween = global::DG.Tweening.DOTween.To(() => startPoint, (int n) =>
			{
				startPoint = n;
			}, endPoint, animationTime).OnUpdate(() =>
			{
				global::Sekai.UI.CustomTextMesh addedDeliveryPoint = _addedDeliveryPoint;
				object[] array = new object[1];
				object obj = startPoint;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					addedDeliveryPoint.SetWordingText("WORD_ADD_FORMAT", array);
				}
				else
				{
					array[0] = obj;
					addedDeliveryPoint.SetWordingText("WORD_ADD_FORMAT", array);
				}
			});
		}

		public void HideAddDeliveryText()
		{
			_addedDeliveryPoint.Hide();
		}

		private void SetupFill(float fillAmount)
		{
			_deliveryGauge.Setup(fillAmount);
		}

		private void UpdateMemberBonusAmount(int amount)
		{
			if (amount > 0)
			{
				_memberBonusBalloon.MessageText = global::Sekai.WordingManager.GetFormat("WORD_MYSEKAI_DELIVERY_MEMBER_BONUS", amount);
				SetActiveMemberBonusBalloon(isActive: true);
			}
			else
			{
				SetActiveMemberBonusBalloon(isActive: false);
			}
		}

		private void SetActiveMemberBonusBalloon(bool isActive)
		{
			_memberBonusBalloon.gameObject.SetActive(isActive);
		}
	}
}
