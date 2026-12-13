using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	public class MysekaiDashActionButton : MysekaiActionButtonBase
	{
		public enum ButtonState
		{
			Enable,
			Active
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _iconImages;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _activeEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _activeEffectRing;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconEffectImage1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconEffectImage2;

		private global::DG.Tweening.Tweener _tweener;

		private global::DG.Tweening.Tweener _effectLoopTweener1;

		private global::DG.Tweening.Tweener _effectLoopTweener2;

		private global::DG.Tweening.Sequence _effectSequence;

		private readonly global::UnityEngine.Vector3 _effectStartScale = new global::UnityEngine.Vector3
		{
			x = 0.7f,
			y = 0.7f,
			z = 0.7f
		};

		private ButtonState? _currentState;

		private void Awake()
		{
			ResetLineEffectAlpha();
		}

		public override void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			if (global::Sekai.Mysekai.MysekaiUtility.IsAllowedToChangeDashMode())
			{
				Show();
				RemoveAllAndAddListener(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode = (byte)(sbyte)((global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode ? 1u : 0u) ^ 1u) != 0;
					onAction?.Invoke();
					UpdateState();
				});
				UpdateState(effectImmediately: true);
				ResetLineEffectAlpha();
				_button.OnPressInteractionOverride = OnPressInteractionOverride;
				_button.OnReleaseInteractionOverride = OnReleaseInteractionOverride;
			}
			else
			{
				Hide();
			}
		}

		private void OnPressInteractionOverride()
		{
			ButtonState? currentState = _currentState;
			if ((long)(uint)currentState.GetValueOrDefault() != 1L || !currentState.HasValue)
			{
				ChangeButtonColor(ButtonState.Active);
			}
		}

		private void OnReleaseInteractionOverride()
		{
			ButtonState? currentState = _currentState;
			if ((long)(uint)currentState.GetValueOrDefault() != 1L || !currentState.HasValue)
			{
				ChangeButtonColor(ButtonState.Enable);
			}
		}

		private void UpdateState(bool effectImmediately = false)
		{
			SetState(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode ? ButtonState.Active : ButtonState.Enable, effectImmediately);
		}

		public void SetState(ButtonState state, bool effectImmediately = false)
		{
			if (!((ButtonState?)_currentState).HasValue || ((ButtonState?)_currentState).GetValueOrDefault() != state)
			{
				if (state == ButtonState.Active)
				{
					EffectActivate(effectImmediately);
				}
				else
				{
					EffectDeactivate(effectImmediately);
				}
				ButtonState? buttonState = null;
				_currentState = state;
			}
		}

		private void EffectActivate(bool immediately = false)
		{
			ChangeButtonColor(ButtonState.Active);
			_activeEffectRoot.SetActive(value: true);
			_activeEffectRoot.transform.localScale = _effectStartScale;
			_effectSequence?.Kill();
			_effectSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_effectSequence, _activeEffectRoot.transform.DOScale(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = 1f
			}, 0.2f).SetEase(global::DG.Tweening.Ease.OutBack));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_effectSequence, _activeEffectRing.DOFade(1f, 0.13f));
			if (immediately)
			{
				_effectSequence?.Complete();
			}
			global::DG.Tweening.Tweener effectLoopTweener = _effectLoopTweener1;
			if (effectLoopTweener != null)
			{
				if (!effectLoopTweener.IsActive())
				{
					effectLoopTweener.Restart();
				}
			}
			else
			{
				_effectLoopTweener1 = _activeEffectRoot.transform.DORotate(new global::UnityEngine.Vector3
				{
					z = -360f
				}, 0.8f, global::DG.Tweening.RotateMode.FastBeyond360).SetLoops(-1, global::DG.Tweening.LoopType.Restart).SetEase(global::DG.Tweening.Ease.Linear);
			}
			global::DG.Tweening.Tweener effectLoopTweener2 = _effectLoopTweener2;
			if (effectLoopTweener2 != null)
			{
				effectLoopTweener2.Restart();
				return;
			}
			_effectLoopTweener2 = global::DG.Tweening.DOVirtual.Float(0f, 180f, 0.4f, (float rad) =>
			{
				global::Sekai.UI.CustomImage iconEffectImage = _iconEffectImage1;
				if (iconEffectImage is null)
				{
					throw new global::System.NullReferenceException();
				}
				iconEffectImage.Alpha = global::System.Math.Abs(global::ReSekai.Decompiler.NativeImports.sinf(rad * ((float)3.141592653589793 / 180f)));
				global::Sekai.UI.CustomImage iconEffectImage2 = _iconEffectImage1;
				_iconEffectImage2.Alpha = 1f - iconEffectImage2.Alpha;
			}).SetLoops(-1, global::DG.Tweening.LoopType.Restart);
		}

		private void EffectDeactivate(bool immediately = false)
		{
			ChangeButtonColor(ButtonState.Enable);
			_effectSequence.Kill();
			_effectSequence = global::DG.Tweening.DOTween.Sequence();
			_activeEffectRoot.transform.localScale = new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = 1f
			};
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_effectSequence, _activeEffectRoot.transform.DOScale(_effectStartScale, 0.1f).SetEase(global::DG.Tweening.Ease.InBack));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_effectSequence, _activeEffectRing.DOFade(1f, 0.1f));
			global::DG.Tweening.Tweener tweener = _effectLoopTweener2.Pause();
			ResetLineEffectAlpha();
			global::DG.Tweening.Sequence sequence3 = _effectSequence.OnComplete(() =>
			{
				_activeEffectRoot.SetActive(value: false);
			});
			if (immediately)
			{
				_effectSequence?.Complete();
			}
		}

		private void ChangeButtonColor(ButtonState state)
		{
			_iconImages.ForEach((global::Sekai.UI.CustomImage x) =>
			{
				MysekaiDashActionButton mysekaiDashActionButton = this;
				if (mysekaiDashActionButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Color iconColor = mysekaiDashActionButton.GetIconColor(state);
				global::UnityEngine.Color color = x.color;
				x.color = new global::UnityEngine.Color
				{
					r = iconColor.r,
					g = iconColor.g,
					b = iconColor.b,
					a = color.a
				};
			});
		}

		private global::UnityEngine.Color GetIconColor(ButtonState state)
		{
			float r;
			float g;
			float b;
			float a;
			if (state != ButtonState.Active)
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				r = global::Sekai.ColorUtility.COLOR_TAP_GN_1.r;
				g = global::Sekai.ColorUtility.COLOR_TAP_GN_1.g;
				b = global::Sekai.ColorUtility.COLOR_TAP_GN_1.b;
				a = global::Sekai.ColorUtility.COLOR_TAP_GN_1.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public void ShowWithAnimation()
		{
			global::DG.Tweening.Tweener tweener = _tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode)
			{
				EffectActivate();
			}
			else
			{
				EffectDeactivate();
			}
			_canvasGroup.alpha = 0f;
			ShowObject(flag: true);
			_tweener = _canvasGroup.DOFade(1f, 0.15f).SetEase(global::DG.Tweening.Ease.Linear);
		}

		public void HideWithAnimation()
		{
			global::DG.Tweening.Tweener tweener = _tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			_canvasGroup.alpha = 1f;
			_tweener = _canvasGroup.DOFade(1f, 0.15f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
			{
				ShowObject(flag: false);
			});
		}

		public override void ShowObject(bool flag)
		{
			if (gameObject.activeSelf != flag)
			{
				SetState(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode ? ButtonState.Active : ButtonState.Enable);
			}
			base.ShowObject(flag);
		}

		private void OnDestroy()
		{
			_tweener?.Kill();
			_effectLoopTweener1?.Kill();
			_effectLoopTweener2?.Kill();
			_effectSequence?.Kill();
			_tweener = null;
			_effectLoopTweener1 = null;
			_effectLoopTweener2 = null;
			_effectSequence = null;
		}

		private void ResetLineEffectAlpha()
		{
			_iconEffectImage1.Alpha = 0f;
			_iconEffectImage2.Alpha = 1f;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
