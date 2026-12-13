using System;
using CP;
using DG.Tweening;
using Sekai.Multiplay;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiStamp : global::Sekai.Multiplay.VirtualLiveLobbyHUD
	{
		public enum Status
		{
			Opening,
			Open,
			Closing
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _texLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _balloontexLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _balloonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _stampImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenBase _tweener;

		private global::UnityEngine.Transform _normalFollowTarget;

		private global::UnityEngine.Transform _useTimelineFixtureFollowTarget;

		private bool _useTimelineFixture;

		private float _timer;

		private Status _status;

		private DG.Tweening.Tween _closeTween;

		public global::System.Action<global::Sekai.Mysekai.MysekaiStamp> OnFinished { get; set; }

		public string UserId { get; set; }

		public void Setup(global::UnityEngine.Transform normalfollowTarget, global::UnityEngine.Transform useTimelineFixtureFollowTarget, string userId, int stampId, global::UnityEngine.Camera lobbyCamera, global::UnityEngine.Camera uiCamera, bool useTimelineFixture)
		{
			if (!(normalfollowTarget == null))
			{
				if (useTimelineFixtureFollowTarget == null)
				{
					Destroy();
					return;
				}
				_normalFollowTarget = normalfollowTarget;
				_useTimelineFixtureFollowTarget = useTimelineFixtureFollowTarget;
				_useTimelineFixture = useTimelineFixture;
				UserId = userId;
				_status = Status.Opening;
				Setup(lobbyCamera, uiCamera);
				_timer = 0f;
				transform.localScale = global::UnityEngine.Vector3.zero;
				_tweener.Stop();
				_closeTween?.Kill();
				SetToFollowPosition();
				global::Sekai.MasterStampModel masterStampModel = new global::Sekai.MasterStampModel(stampId);
				_balloontexLoader.Load(global::Sekai.AssetBundleNames.GetStampBalloonBundleName(), masterStampModel.BalloonAssetBundleName, OnLoadStampBalloon);
				bool shouldAdjustSize = masterStampModel.IsIllustration || masterStampModel.IsNoCharacterIllustration;
				_texLoader.Load(global::Sekai.AssetBundleNames.GetStampBundleName(masterStampModel.AssetBundleName), masterStampModel.AssetBundleName, (global::Sekai.AssetManager.BundleElement element) =>
				{
					global::Sekai.UI.CustomRawImage stampImage = _stampImage;
					if (shouldAdjustSize)
					{
						stampImage.rectTransform.sizeDelta = new global::UnityEngine.Vector2
						{
							x = 201.28f,
							y = 174.08f
						};
					}
					else
					{
						stampImage.SetNativeSize();
					}
				});
			}
			else
			{
				Destroy();
			}
		}

		private void OnLoadStampBalloon(global::Sekai.AssetManager.BundleElement element)
		{
			_balloonImage.SetNativeSize();
			_tweener.SetCallback((global::Sekai.TweenBase x) =>
			{
				_status = Status.Open;
			});
			_tweener.Play(global::Sekai.TweenBase.PlayDirection.Forward);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_COMMON_STAMP");
		}

		private void Update()
		{
			if (_normalFollowTarget == null)
			{
				Destroy();
				return;
			}
			SetToFollowPosition();
			if (_status == Status.Open)
			{
				float timer = _timer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				_timer = timer + deltaTime;
				if (timer + deltaTime >= 3f)
				{
					_status = Status.Closing;
					_closeTween = transform.DOScale(0f, 0.125f).OnComplete(Destroy);
				}
			}
		}

		private void SetToFollowPosition()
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

		private void Destroy()
		{
			OnFinished?.Invoke(this);
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
