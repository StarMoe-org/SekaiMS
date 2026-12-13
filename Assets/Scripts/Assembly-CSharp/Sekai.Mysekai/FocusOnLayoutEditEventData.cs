using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class FocusOnLayoutEditEventData : MysekaiEventDataBase
	{
		public global::UnityEngine.Vector3 FocusTargetPos { get; }

		public global::UnityEngine.Vector3 FocusTargetSize { get; }

		public global::System.Action OnFocusCompleted { get; }

		public bool IsZoomSupport { get; }

		public FocusOnLayoutEditEventData(global::UnityEngine.Vector3 focusTargetPos, global::UnityEngine.Vector3 focusTargetSize, global::System.Action onFocusCompleted = null)
			: base(MysekaiEventType.FocusOnLayoutEdit)
		{
			OnFocusCompleted = onFocusCompleted;
			FocusTargetPos = focusTargetPos;
			FocusTargetSize = focusTargetSize;
			IsZoomSupport = true;
		}

		public FocusOnLayoutEditEventData(global::UnityEngine.Vector3 focusTargetPos, global::UnityEngine.Vector3 focusTargetSize, bool isZoomSupport, global::System.Action onFocusCompleted = null)
			: base(MysekaiEventType.FocusOnLayoutEdit)
		{
			OnFocusCompleted = onFocusCompleted;
			FocusTargetPos = focusTargetPos;
			FocusTargetSize = focusTargetSize;
			IsZoomSupport = isZoomSupport;
		}
	}
}
