using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class TweetHeadUpDisplay : HeadUpDisplayBase, global::System.IDisposable
	{
		private const float SELECTING_OVERLAY_ALPHA = 0.4f;

		private readonly float _animationDuration = 0.2f;

		private global::DG.Tweening.Sequence _sequence;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _contentText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _animationRectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _customText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _overlayImage1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _overlayImage2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		private global::Sekai.MysekaiSiteType _siteType;

		private bool _isSelecting;

		private global::DG.Tweening.Sequence _selectSequence;

		private int _characterUnitId;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _animationRoot;

		public global::UnityEngine.Transform TargetTransform { get; private set; }

		public void Initialize(TweetHUDEvent eventData)
		{
			_canvasGroup.alpha = 0f;
			SetUp(eventData).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TweetSelecting, OnReceiveSelectingEvent);
		}

		public void SetOnClickAction(global::System.Action<bool> action)
		{
			_button.RemoveAllAndAddListener(() =>
			{
				global::System.Action<bool> action2 = action;
				if (action2 != null)
				{
					action2(_isSelecting);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mysekai_ui_decision");
				}
			});
		}

		private void OnReceiveSelectingEvent(MysekaiEventDataBase data)
		{
			if (data != null && data is TweetSelectingEvent)
			{
				TweetSelectingEvent tweetSelectingEvent = data as TweetSelectingEvent;
				SetSelecting(tweetSelectingEvent.State, tweetSelectingEvent.UID);
				SetOnClickAction(tweetSelectingEvent.OnClick);
			}
		}

		public void SetSelecting(bool isSelecting, MysekaiUniqueID uid)
		{
			if (IsTalkParticipantUID(uid))
			{
				global::DG.Tweening.Sequence selectSequence = _selectSequence;
				_isSelecting = isSelecting;
				selectSequence?.Kill();
				global::Sekai.UI.CustomImage overlayImage = _overlayImage1;
				global::Sekai.UI.CustomImage overlayImage2;
				float alpha;
				if (isSelecting)
				{
					overlayImage.Alpha = 0.4f;
					overlayImage2 = _overlayImage2;
					alpha = 0.4f;
				}
				else
				{
					overlayImage.Alpha = 0f;
					overlayImage2 = _overlayImage2;
					alpha = 0f;
				}
				overlayImage2.Alpha = alpha;
				_selectSequence = global::DG.Tweening.DOTween.Sequence().Append(_animationRoot.DOScale(1.1f, 0.15f)).Append(_animationRoot.DOScale(1f, 0.05f));
				_selectSequence.Play();
			}
			else if (!isSelecting)
			{
				_isSelecting = false;
			}
		}

		private bool IsTalkParticipantUID(MysekaiUniqueID uid)
		{
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_characterUnitId);
			bool flag;
			if (nPCAvatarPresenter == null)
			{
				flag = false;
			}
			else if (nPCAvatarPresenter.UniqueID == uid)
			{
				flag = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = nPCAvatarPresenter.TalkData?.NPCAvatarCharacters;
				if (!list.IsNullOrEmpty())
				{
					if (list.Count < 1)
					{
						flag = false;
					}
					else
					{
						int num = 0;
						while (true)
						{
							flag = list[num].UniqueID == uid;
							if (flag)
							{
								return flag;
							}
							if (num + 1 >= list.Count)
							{
								break;
							}
							num++;
						}
					}
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetUp(TweetHUDEvent TweetHUDEvent)
		{
			_characterUnitId = TweetHUDEvent.CharacterUnitId;
			TargetTransform = TweetHUDEvent.TargetTransform;
			_siteType = TweetHUDEvent.SiteType;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(TweetHUDEvent.CharacterUnitId);
			SetAlignment();
			Setup();
			_layoutGroup.CalculateLayoutInputHorizontal();
			_layoutGroup.CalculateLayoutInputVertical();
			_layoutGroup.SetLayoutHorizontal();
			_layoutGroup.SetLayoutVertical();
			_offset.y = 1f;
			if (IsNeedShow())
			{
				_canvasGroup.alpha = 1f;
			}
			ShowAnimation().Forget();
			_contentText.SetText(TweetHUDEvent.Content);
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
		}

		private void SetAlignment()
		{
			global::Sekai.UI.CustomTextMesh customText = _customText;
			customText.alignment = ((customText.textInfo.lineCount < 2) ? global::TMPro.TextAlignmentOptions.Center : global::TMPro.TextAlignmentOptions.Left);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowAnimation()
		{
			global::DG.Tweening.Sequence sequence = _sequence;
			if (sequence != null && !sequence.IsComplete())
			{
				_sequence.Complete();
			}
			_animationRectTransform.localScale = global::UnityEngine.Vector3.zero;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			_sequence = global::DG.Tweening.DOTween.Sequence().Append(_animationRectTransform.DOScale(1f, _animationDuration)).SetEase(global::DG.Tweening.Ease.Linear);
			await _sequence.Play().ToAwaiter(transform.GetCancellationTokenOnDestroy());
			_sequence = null;
		}

		private void Update()
		{
			bool flag = IsNeedShow();
			global::UnityEngine.CanvasGroup canvasGroup = _canvasGroup;
			if (flag)
			{
				canvasGroup.alpha = 1f;
				(bool, global::UnityEngine.Vector3) tuple = CalculateCenterPosition();
				if (tuple.Item1)
				{
					UpdatePosition(tuple.Item2);
					UpdateScale();
					return;
				}
				canvasGroup = _canvasGroup;
			}
			canvasGroup.alpha = 0f;
		}

		private bool IsNeedShow()
		{
			if (!global::CP.GameObjectUtility.IsNull(TargetTransform))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.SiteMove)
				{
					return false;
				}
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != _siteType)
				{
					return false;
				}
				return !IsBehindCamera(TargetTransform.position);
			}
			return false;
		}

		private (bool isSucceed, global::UnityEngine.Vector3 pos) CalculateCenterPosition()
		{
			bool item;
			float x;
			float y;
			float z;
			if (global::CP.GameObjectUtility.IsNull(TargetTransform))
			{
				item = false;
				x = 0f;
				y = 0f;
				z = 0f;
			}
			else
			{
				global::UnityEngine.Vector3 position = TargetTransform.position;
				float x2 = position.x;
				float y2 = position.y;
				z = position.z;
				y = y2;
				x = x2;
				item = true;
			}
			(bool, global::UnityEngine.Vector3) result = default;
			result = (item, new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
			return result;
		}

		private void UpdateScale()
		{
			if (global::CP.GameObjectUtility.IsNull(fieldCamera))
			{
				return;
			}
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.Transform transform = TargetTransform;
			global::UnityEngine.Vector3 vector = fieldCamera.WorldToScreenPoint(transform.position);
			global::UnityEngine.Transform transform2;
			float x;
			float y;
			float z;
			if (!(vector.y >= (float)height * 0.5f))
			{
				transform2 = base.transform;
				x = global::UnityEngine.Vector3.one.x;
				y = global::UnityEngine.Vector3.one.y;
				z = global::UnityEngine.Vector3.one.z;
			}
			else
			{
				transform2 = base.transform;
				float y2 = global::UnityEngine.Vector3.one.y;
				float z2 = global::UnityEngine.Vector3.one.z;
				float x2 = global::UnityEngine.Vector3.one.x;
				float num6;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num = ((float)height - vector.y) / ((float)height * 0.5f);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) * 0.5f + 0.5f;
				}
				else
				{
					num6 = 0.5f;
				}
				float num7 = num6 * x2;
				float num13;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num8 = ((float)height - vector.y) / ((float)height * 0.5f);
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10)))))) * 0.5f + 0.5f;
				}
				else
				{
					num13 = 0.5f;
				}
				float num14 = num13 * y2;
				float num20;
				if (!(((float)height - vector.y) / ((float)height * 0.5f) < 0f))
				{
					float num15 = ((float)height - vector.y) / ((float)height * 0.5f);
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17)))))) * 0.5f + 0.5f;
				}
				else
				{
					num20 = 0.5f;
				}
				z = num20 * z2;
				y = num14;
				x = num7;
			}
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void Dispose()
		{
			HideAnimation(Destroy).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TweetSelecting, OnReceiveSelectingEvent);
		}

		private void Destroy()
		{
			_sequence?.Complete();
			_sequence = null;
			UnityEngine.Object.Destroy(gameObject);
		}

		private async global::Cysharp.Threading.Tasks.UniTask HideAnimation(global::System.Action onEnd)
		{
			global::DG.Tweening.Sequence sequence = _sequence;
			if (sequence != null && !sequence.IsComplete())
			{
				_sequence.Complete();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			_sequence = global::DG.Tweening.DOTween.Sequence().Append(_animationRectTransform.DOScale(0f, _animationDuration)).SetEase(global::DG.Tweening.Ease.Linear)
				.OnComplete(onEnd.Invoke);
			await _sequence.Play().ToAwaiter(transform.GetCancellationTokenOnDestroy());
		}
	}
}
