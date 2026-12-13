using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MysekaiStaminaView : global::UnityEngine.MonoBehaviour
	{
		private const string BOOST_STAMINA_ICON_SPRITE_NAME = "icon_stamina_boost_h40";

		private const string NORMAL_STAMINA_ICON_SPRITE_NAME = "icon_stamina_normal_h40";

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("StaminaGageBGImage")]
		private global::Sekai.UI.CustomImage _staminaGageImageOnStock;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("StaminaGageBGImage")]
		private global::Sekai.UI.CustomImage _staminaGageImageOnNoStock;

		private const float DECREASE_STAMINA_ANIMATION_TIME = 0.5f;

		private const float REFRESH_STAMINA_ANIMATION_TIME = 0.5f;

		private const float REFRESH_STAMINA_ANIMATION_AFTER_TIME = 0.2f;

		[global::UnityEngine.SerializeField]
		internal global::Sekai.UI.CustomImage _staminaGageImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _staminaDecreaseGageImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _staminaIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _staminaGradiantImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _boostStaminaCount;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		private global::System.Threading.CancellationTokenSource _harvestPlayerHUDCancellationTokenSource;

		private global::DG.Tweening.Tweener alphaTweener;

		private const float StaminaSizeRate = 0.2f;

		private const float StaminaTimeRate = 0.5f;

		public float CurrentGaugeRate => _staminaGageImage.fillAmount;

		public bool IsShowing => _canvasGroup.gameObject.activeSelf;

		public void UpdateStaminaView(StaminaData staminaData, int boostStaminaStockCount, bool isForceBoostView = false)
		{
			SetStaminaGaugeColor(staminaData, isForceBoostView);
			global::Sekai.UI.CustomImage staminaGageImageOnStock = _staminaGageImageOnStock;
			global::Sekai.UI.CustomImage boostStaminaCount;
			string spriteName;
			if (boostStaminaStockCount >= 1)
			{
				staminaGageImageOnStock.enabled = true;
				_staminaGageImageOnNoStock.enabled = false;
				if ((uint)(boostStaminaStockCount + -1) <= 8u)
				{
					_boostStaminaCount.enabled = true;
					boostStaminaCount = _boostStaminaCount;
					spriteName = $"txt_stamina_{boostStaminaStockCount}";
					goto IL_016b;
				}
			}
			else
			{
				staminaGageImageOnStock.enabled = false;
				_staminaGageImageOnNoStock.enabled = true;
			}
			global::Sekai.UI.CustomImage boostStaminaCount2 = _boostStaminaCount;
			if (boostStaminaStockCount < 10)
			{
				boostStaminaCount2.enabled = false;
				return;
			}
			boostStaminaCount2.enabled = true;
			boostStaminaCount = _boostStaminaCount;
			spriteName = $"txt_stamina_{9}";
			IL_016b:
			boostStaminaCount.SpriteName = spriteName;
		}

		public void UpdateStaminaGageRate(StaminaData staminaData, float normalStaminaRate, float enhanceStaminaRate, float boostStaminaRate, bool isBoostMode = false)
		{
			global::Sekai.UI.CustomImage staminaGageImage;
			float fillAmount;
			if (HarvestUtility.GetBoostStaminaStockCount(staminaData.boost) > 9)
			{
				staminaGageImage = _staminaGageImage;
				fillAmount = 1f;
			}
			else
			{
				staminaGageImage = _staminaGageImage;
				fillAmount = ((staminaData.enhance < 1) ? ((staminaData.boost <= 0 && !isBoostMode) ? normalStaminaRate : boostStaminaRate) : ((staminaData.boost <= 0 && !isBoostMode) ? enhanceStaminaRate : boostStaminaRate));
			}
			staminaGageImage.fillAmount = fillAmount;
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateStaminaView(float preStaminaRate, float currentStaminaRate, global::System.Threading.CancellationToken cancellationToken, float duration = 0.5f)
		{
			_staminaGageImage.fillAmount = preStaminaRate;
			await _staminaGageImage.DOFillAmount(currentStaminaRate, duration).ToAwaiter().ToUniTask(cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask StaminaGageChangeAnimation(global::System.Threading.CancellationToken cancellationToken)
		{
			global::UnityEngine.Transform target = _canvasGroup.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			await target.DOPunchScale(new global::UnityEngine.Vector3
			{
				x = x * 0.2f,
				y = y * 0.2f,
				z = z * 0.2f
			}, 0.5f).ToAwaiter().ToUniTask(cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DecreaseStaminaView(float preStaminaRate, float currentStaminaRate, global::System.Threading.CancellationToken cancellationToken)
		{
			_staminaDecreaseGageImage.fillAmount = preStaminaRate;
			await _staminaDecreaseGageImage.DOFillAmount(currentStaminaRate, 0.5f).ToAwaiter().ToUniTask(cancellationToken);
		}

		public void UpdateStaminaDecreaseGage(float staminaRate)
		{
			_staminaDecreaseGageImage.fillAmount = staminaRate;
		}

		public void UpdateStaminaGage(float staminaRate)
		{
			_staminaGageImage.fillAmount = staminaRate;
		}

		public async global::Cysharp.Threading.Tasks.UniTask RefreshStaminaViewAsync(float prevNormal, float toNormal, global::System.Threading.CancellationToken cancellationToken)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_stamina_refresh");
			_staminaGageImage.fillAmount = prevNormal;
			_staminaDecreaseGageImage.fillAmount = 0f;
			(StaminaData, int) staminaData = HarvestUtility.GetStaminaData();
			var (currentStaminaData, boostStaminaStockCount) = staminaData;
			UpdateStaminaView(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), 0);
			await _staminaGageImage.DOFillAmount(toNormal, 0.5f).ToAwaiter().ToUniTask(cancellationToken);
			if (currentStaminaData.boost >= 1)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				UpdateStaminaViewAll(currentStaminaData, boostStaminaStockCount);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private void UpdateStaminaViewAll(StaminaData currentStaminaData, int boostStaminaStockCount)
		{
			UpdateStaminaView(currentStaminaData, boostStaminaStockCount);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(currentStaminaData);
			UpdateStaminaGageRate(currentStaminaData, staminaGageRate.Item1, staminaGageRate.Item2, staminaGageRate.Item3);
			global::Sekai.UI.CustomImage staminaDecreaseGageImage = _staminaDecreaseGageImage;
			float num = default;
			if (currentStaminaData.enhance < 1)
			{
				(num, _, _) = staminaGageRate;
			}
			else
			{
				num = staminaGageRate.Item2;
			}
			staminaDecreaseGageImage.fillAmount = ((currentStaminaData.boost <= 0) ? num : staminaGageRate.Item3);
		}

		private void SetStaminaGaugeColor(StaminaData staminaData, bool isForceBoostView = false)
		{
			global::Sekai.UI.CustomImage staminaGageImage = _staminaGageImage;
			float r;
			float g;
			float b;
			float a;
			if (staminaData.boost > 0 || staminaData.enhance > 0 || isForceBoostView)
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				global::UnityEngine.Color color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.normal_stamina);
				float r2 = color.r;
				float g2 = color.g;
				float b2 = color.b;
				a = color.a;
				b = b2;
				g = g2;
				r = r2;
			}
			staminaGageImage.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			_staminaGradiantImage.enabled = staminaData.boost > 0 || staminaData.enhance > 0 || isForceBoostView;
			_staminaIcon.SpriteName = ((staminaData.boost <= 0 && !isForceBoostView) ? "icon_stamina_normal_h40" : "icon_stamina_boost_h40");
			global::Sekai.UI.CustomImage staminaIcon = _staminaIcon;
			bool isEmptyStamina = ((StaminaData)staminaData).IsEmptyStamina;
			float r3;
			float g3;
			float b3;
			float a2;
			if (!isEmptyStamina)
			{
				r3 = 1f;
				g3 = 1f;
				b3 = 1f;
				a2 = 1f;
			}
			else if (isForceBoostView)
			{
				r3 = 1f;
				g3 = 1f;
				b3 = 1f;
				a2 = 1f;
			}
			else
			{
				global::UnityEngine.Color color2 = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_rd);
				if (!isEmptyStamina)
				{
					throw new global::System.NullReferenceException();
				}
				float r4 = color2.r;
				float g4 = color2.g;
				float b4 = color2.b;
				a2 = color2.a;
				b3 = b4;
				g3 = g4;
				r3 = r4;
			}
			staminaIcon.color = new global::UnityEngine.Color
			{
				r = r3,
				g = g3,
				b = b3,
				a = a2
			};
			_staminaIcon.SetNativeSize();
		}

		public void Show(global::System.Action onComplete = null)
		{
			alphaTweener?.Kill(complete: true);
			_canvasGroup.gameObject.SetActive(value: true);
			alphaTweener = _canvasGroup.DOFade(1f, 0.1f).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
		}

		public void Hide(global::System.Action onComplete = null)
		{
			alphaTweener?.Kill(complete: true);
			alphaTweener = _canvasGroup.DOFade(0f, 0.1f).OnComplete(() =>
			{
				_canvasGroup.gameObject.SetActive(value: false);
				onComplete?.Invoke();
			});
		}
	}
}
