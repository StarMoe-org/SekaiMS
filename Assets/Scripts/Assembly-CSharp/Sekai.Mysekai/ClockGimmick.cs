using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ClockGimmick : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string actionTriggerName = string.Empty;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("毎時アニメーションを発火する分を指定します。\n0~59の値を入力してください。\n例: 0, 15, 30, 45 を指定すると、毎時0分、15分、30分、45分にアニメーションが発火します。\n空の場合は発火しません。")]
		private global::System.Collections.Generic.List<int> triggerMinutes = new global::System.Collections.Generic.List<int>();

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject hourMesh;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject minuteMesh;

		private global::UnityEngine.Animator animator;

		private int lastTriggeredHour = -1;

		private int lastTriggeredMinute = -1;

		private void Awake()
		{
			if (animator == null)
			{
				animator = GetComponent<global::UnityEngine.Animator>();
			}
			SetupClockTime();
		}

		private void Update()
		{
			SetupClockTime();
			CheckAndTriggerAnimation();
		}

		private void CheckAndTriggerAnimation()
		{
			if (!(animator == null) && !string.IsNullOrEmpty(actionTriggerName) && triggerMinutes.Count != 0)
			{
				global::System.DateTime now = global::System.DateTime.Now;
				int hour = now.Hour;
				int minute = now.Minute;
				if (triggerMinutes.Contains(minute) && (lastTriggeredHour != hour || lastTriggeredMinute != minute))
				{
					animator.SetTrigger(actionTriggerName);
					lastTriggeredHour = hour;
					lastTriggeredMinute = minute;
				}
			}
		}

		private void SetupClockTime()
		{
			if (!global::CP.GameObjectUtility.IsNull(hourMesh) && !global::CP.GameObjectUtility.IsNull(minuteMesh))
			{
				global::System.DateTime now = global::System.DateTime.Now;
				int hour = now.Hour;
				int minute = now.Minute;
				hourMesh.transform.localEulerAngles = new global::UnityEngine.Vector3
				{
					z = -((float)(hour - ((int)(((long)((ulong)(hour * 715827883L) >> 33 << 33) >> 33) & 0xFFFFFFFFL) + (int)((ulong)(hour * 715827883L) >> 63)) * 12) * 30f + (float)minute / 60f * 30f)
				};
				minuteMesh.transform.localEulerAngles = new global::UnityEngine.Vector3
				{
					z = (float)minute * -6f
				};
			}
		}
	}
}
