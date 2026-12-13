using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SelectFixtureHeadUpDisplayView : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _customButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.TweenPosition tween;

		private global::DG.Tweening.Tweener _changeTargetAction;

		private global::UnityEngine.GameObject _followTarget;

		public void Setup()
		{
			Setup(null);
			Hide();
		}

		public void ChangeSelectSketchFixture(FixtureController target, bool isSwitch, global::System.Action onClickHUD)
		{
			ResetTargetAction();
			_customButton.RemoveAllAndAddListener(onClickHUD);
			if (global::CP.GameObjectUtility.IsNull(target))
			{
				ResetFollowTarget();
				return;
			}
			float height = target.Height;
			global::Sekai.TweenPosition tweenPosition = tween;
			_offset.y = height;
			tweenPosition.Restart();
			_followTarget = target.ViewObject;
			global::UnityEngine.Vector3 targetPosition = GetTargetPosition(_followTarget.transform.position);
			global::UnityEngine.Transform transform = base.transform;
			if (isSwitch)
			{
				_changeTargetAction = transform.DOLocalMove(targetPosition, 0.15f);
			}
			else
			{
				transform.localPosition = targetPosition;
			}
			Show();
		}

		public void ChangeSelectFixture(MysekaiUniqueID uid, bool isSwitch, global::System.Action onClickHUD)
		{
			ResetTargetAction();
			UId = uid;
			_customButton.RemoveAllAndAddListener(onClickHUD);
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
			if (global::CP.GameObjectUtility.IsNull(fixture))
			{
				ResetFollowTarget();
				return;
			}
			float height = fixture.Height;
			global::Sekai.TweenPosition tweenPosition = tween;
			_offset.y = height;
			tweenPosition.Restart();
			_followTarget = fixture.ViewObject;
			global::UnityEngine.Vector3 targetPosition = GetTargetPosition(_followTarget.transform.position);
			global::UnityEngine.Transform transform = base.transform;
			if (isSwitch)
			{
				_changeTargetAction = transform.DOLocalMove(targetPosition, 0.15f);
			}
			else
			{
				transform.localPosition = targetPosition;
			}
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				if (!layerComponent.GetEnableNavigateIcon(uid))
				{
					Show();
					return;
				}
				layerComponent.InvisibleNavigateIcon(uid);
			}
			Show();
		}

		public void ChangeSelectNPC(MysekaiUniqueID uid, MysekaiUniqueID prevUID, bool isSwitch, global::System.Action onClickHUD)
		{
			ResetTargetAction();
			UId = uid;
			_customButton.RemoveAllAndAddListener(onClickHUD);
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Find((NPCAvatarPresenter npc) => npc.UniqueID == uid);
			if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
			{
				ResetFollowTarget();
				return;
			}
			global::Sekai.TweenPosition tweenPosition = tween;
			_offset.y = 0.7f;
			tweenPosition.Restart();
			_followTarget = nPCAvatarPresenter.HipTransform.gameObject;
			global::UnityEngine.Vector3 targetPosition = GetTargetPosition(_followTarget.transform.position);
			global::UnityEngine.Transform transform = base.transform;
			if (isSwitch)
			{
				_changeTargetAction = transform.DOLocalMove(targetPosition, 0.15f);
			}
			else
			{
				transform.localPosition = targetPosition;
			}
			if (nPCAvatarPresenter.IsEnableNavigateTalkIcon())
			{
				ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
				if (layerComponent != null)
				{
					layerComponent.InvisibleTalkIcon(nPCAvatarPresenter);
				}
			}
			if (nPCAvatarPresenter.IsTweeting)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TweetSelecting, new TweetSelectingEvent(MysekaiEventType.TweetSelecting, state: true, uid, (bool isEnable) =>
				{
					if (isEnable)
					{
						onClickHUD();
					}
				}));
				Hide();
			}
			else
			{
				Show();
			}
		}

		public void ResetFollowTarget()
		{
			ResetTargetAction();
			_followTarget = null;
			Hide();
		}

		public void ResetTargetAction()
		{
			global::DG.Tweening.Tweener changeTargetAction = _changeTargetAction;
			if (changeTargetAction != null)
			{
				changeTargetAction.Kill();
				_changeTargetAction = null;
			}
		}

		private void Update()
		{
			UpdateFollowTargetPos();
		}

		public void UpdateFollowTargetPos()
		{
			if (_followTarget == null)
			{
				if (gameObject.activeSelf)
				{
					ResetFollowTarget();
				}
			}
			else
			{
				UpdatePosition(_followTarget.transform.position);
			}
		}

		public override void UpdatePosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			if (global::CP.GameObjectUtility.IsNull(fieldCamera) || global::CP.GameObjectUtility.IsNull(uiCamera))
			{
				return;
			}
			if (!global::CP.GameObjectUtility.IsNull(_changeTargetAction))
			{
				if (!_changeTargetAction.IsPlaying())
				{
					base.UpdatePosition(followTargetPosition);
				}
			}
			else
			{
				base.UpdatePosition(followTargetPosition);
			}
		}

		private global::UnityEngine.Vector3 GetTargetPosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			global::UnityEngine.Transform parent = GetComponent<global::UnityEngine.RectTransform>().parent;
			global::UnityEngine.Camera camera = fieldCamera;
			float y = _offset.y;
			global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = followTargetPosition.x,
				y = followTargetPosition.y + y,
				z = followTargetPosition.z
			});
			global::UnityEngine.Camera cam = uiCamera;
			if (parent is not null && !(parent is global::UnityEngine.RectTransform))
			{
				throw new global::System.InvalidCastException();
			}
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(parent as global::UnityEngine.RectTransform, new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			}, cam, out var localPoint);
			return new global::UnityEngine.Vector3
			{
				x = localPoint.x,
				y = localPoint.y
			};
		}

		public void Dispose()
		{
			global::DG.Tweening.Tweener changeTargetAction = _changeTargetAction;
			if (changeTargetAction != null)
			{
				changeTargetAction.Kill();
				_changeTargetAction = null;
			}
		}
	}
}
