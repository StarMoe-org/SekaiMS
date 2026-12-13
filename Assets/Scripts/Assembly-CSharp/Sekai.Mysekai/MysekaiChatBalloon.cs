using System;
using CP;
using DG.Tweening;
using Sekai.Multiplay;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiChatBalloon : global::Sekai.Multiplay.VirtualLiveLobbyHUD
	{
		public enum Status
		{
			Opening,
			Open,
			Closing
		}

		private const float MAX_WIDTH = 536f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText _chatText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _balloonRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenBase _tweener;

		private float _timer;

		private float _viewTime;

		private Status _status;

		private global::UnityEngine.Transform _normalFollowTarget;

		private global::UnityEngine.Transform _useTimelineFixtureFollowTarget;

		private bool _useTimelineFixture;

		public global::System.Action<global::Sekai.Mysekai.MysekaiChatBalloon> OnFinished { get; set; }

		public string UserId { get; set; }

		public void Setup(global::UnityEngine.Transform normalfollowTarget, global::UnityEngine.Transform useTimelineFixtureFollowTarget, string userId, string text, global::UnityEngine.Camera lobbyCamera, global::UnityEngine.Camera uiCamera, bool useTimelineFixture)
		{
			if (!(normalfollowTarget == null))
			{
				if (useTimelineFixtureFollowTarget == null)
				{
					Destroy();
					return;
				}
				UserId = userId;
				_status = Status.Opening;
				Setup(lobbyCamera, uiCamera);
				_normalFollowTarget = normalfollowTarget;
				_useTimelineFixtureFollowTarget = useTimelineFixtureFollowTarget;
				global::Sekai.UI.CustomText chatText = _chatText;
				_useTimelineFixture = useTimelineFixture;
				_timer = 0f;
				chatText.text = text;
				int length = _chatText.text.Length;
				global::UnityEngine.RectTransform balloonRect = _balloonRect;
				float viewTime;
				if (!((float)length * 0.2f + 3f < 3f))
				{
					float num = (float)length * 0.2f + 3f;
					float num2 = 8f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					viewTime = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					viewTime = 3f;
				}
				_viewTime = viewTime;
				balloonRect.sizeDelta = new global::UnityEngine.Vector2
				{
					x = 536f,
					y = 116f
				};
				float preferredWidth = _chatText.preferredWidth;
				float preferredHeight = _chatText.preferredHeight;
				global::UnityEngine.RectTransform balloonRect2 = _balloonRect;
				float y = ((!(preferredHeight > 64f)) ? 82f : 116f);
				global::UnityEngine.Vector2 sizeDelta = default;
				float x;
				if (!(preferredWidth + 48f < 98f))
				{
					float num6 = preferredWidth + 48f;
					float num7 = 536f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					x = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					x = 98f;
				}
				sizeDelta.x = x;
				sizeDelta.y = y;
				balloonRect2.sizeDelta = sizeDelta;
				transform.localScale = global::UnityEngine.Vector3.zero;
				UpdatePosition();
				_tweener.Stop();
				_tweener.SetCallback((global::Sekai.TweenBase tweenBase) =>
				{
					_status = Status.Open;
				});
				_tweener.Play(global::Sekai.TweenBase.PlayDirection.Forward);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_COMMON_STAMP");
			}
			else
			{
				Destroy();
			}
		}

		private void Update()
		{
			if (!(_normalFollowTarget == null))
			{
				if (_useTimelineFixtureFollowTarget == null)
				{
					Destroy();
					return;
				}
				UpdatePosition();
				if (_status != Status.Open)
				{
					return;
				}
				float timer = _timer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float viewTime = _viewTime;
				_timer = timer + deltaTime;
				if (timer + deltaTime >= viewTime)
				{
					_status = Status.Closing;
					transform.DOScale(0f, 0.125f).OnComplete(() =>
					{
						Destroy();
					});
				}
			}
			else
			{
				Destroy();
			}
		}

		private void UpdatePosition()
		{
			global::UnityEngine.Vector3 position = ((!_useTimelineFixture) ? _normalFollowTarget : _useTimelineFixtureFollowTarget).position;
			bool useTimelineFixture = _useTimelineFixture;
			transform.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y + ((!useTimelineFixture) ? 0.85f : 0.35f),
				z = position.z
			});
		}

		public void Destroy()
		{
			OnFinished?.Invoke(this);
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
