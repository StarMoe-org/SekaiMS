using System;
using UnityEngine;

namespace FUnit
{
	public class Rotator : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("回転軸の空間（自分かワールド座標）")]
		public global::UnityEngine.Space space;

		[global::UnityEngine.TooltipAttribute("回転の原点。Pivotが未設定でSpaceがWorldの場合有効")]
		public global::UnityEngine.Vector3 origin;

		[global::UnityEngine.TooltipAttribute("回転軸")]
		public global::UnityEngine.Vector3 axis;

		[global::UnityEngine.TooltipAttribute("回転速度（度／秒）")]
		public float speed;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("回転の原点オブジェクト。SpaceがWorldの場合有効。設定するとOriginが無視されます。")]
		private global::UnityEngine.Transform pivot;

		private global::UnityEngine.Transform targetTransform;

		private bool hasPivot;

		private void Start()
		{
			targetTransform = transform;
			hasPivot = pivot != null;
		}

		private void OnValidate()
		{
			hasPivot = pivot != null;
		}

		private void LateUpdate()
		{
			float num = speed;
			if (global::System.Math.Abs(num) < 1E-06f)
			{
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			switch (space)
			{
			case global::UnityEngine.Space.World:
			{
				bool flag = hasPivot;
				global::UnityEngine.Transform transform = targetTransform;
				float z;
				float y2;
				float x2;
				if (flag)
				{
					global::UnityEngine.Vector3 position = pivot.position;
					float x = position.x;
					float y = position.y;
					z = position.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					x2 = origin.x;
					y2 = origin.y;
					z = origin.z;
				}
				transform.RotateAround(axis: axis, point: new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				}, angle: num * deltaTime);
				break;
			}
			case global::UnityEngine.Space.Self:
				targetTransform.Rotate(axis, num * deltaTime, global::UnityEngine.Space.Self);
				break;
			}
		}

		public Rotator()
		{
			global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up;
			speed = 20f;
			axis = up;
		}
	}
}
