using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaToneDropItemView : MysekaiAreaDropItemView
	{
		private global::DG.Tweening.Sequence _dropItemAnimation;

		private const float _dropItemEndY = 0.5f;

		private const float _dropItemDuration = 2f;

		private const float _dropItemLoopDuration = 1f;

		private const float _dropItemStartY = 2f;

		public override void Init(MysekaiUniqueID uid)
		{
			base.Init(uid);
			global::UnityEngine.Transform viewTransform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform();
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Vector3 position2 = base.transform.position;
			global::UnityEngine.Vector3 position3 = base.transform.position;
			global::UnityEngine.Vector3 forward = viewTransform.forward;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x + forward.x,
				y = position2.y + 2f + forward.y,
				z = position3.z + forward.z
			};
			global::UnityEngine.Transform transform2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.transform;
			global::UnityEngine.Transform transform3 = base.transform;
			global::UnityEngine.Vector3 vector = transform2.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			transform3.rotation = global::UnityEngine.Quaternion.Euler(0f, vector2.y + 180f, 0f);
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			global::DG.Tweening.Sequence sequence = _dropItemAnimation.Append(base.transform.DOLocalMoveY(player.GetViewTransform().transform.localPosition.y + 0.5f, 2f).SetEase(global::DG.Tweening.Ease.InOutSine));
			_dropItemAnimation.Append(base.transform.DOBlendableLocalMoveBy(new global::UnityEngine.Vector3
			{
				y = 0.1f
			}, 1f).SetEase(global::DG.Tweening.Ease.InOutSine).SetLoops(-1, global::DG.Tweening.LoopType.Yoyo));
		}
	}
}
