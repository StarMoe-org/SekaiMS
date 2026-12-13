using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class FocusOnTutorialLayoutEditEventData : MysekaiEventDataBase
	{
		public global::UnityEngine.Vector3 FocusTargetPos { get; }

		public float CameraYaw { get; }

		public global::System.Action OnFocusCompleted { get; }

		public FocusOnTutorialLayoutEditEventData(global::UnityEngine.Vector3 focusTargetPos, float cameraYaw, global::System.Action onFocusCompleted = null)
			: base(MysekaiEventType.FocusOnTutorialLayoutEdit)
		{
			OnFocusCompleted = onFocusCompleted;
			FocusTargetPos = focusTargetPos;
			CameraYaw = cameraYaw;
		}
	}
}
