using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Physics2D
{
	public class PhysicsScene : global::UnityEngine.MonoBehaviour
	{
		public enum BoundsType
		{
			Box,
			Triangle
		}

		[global::UnityEngine.TooltipAttribute("毎フレームLateUpdateで自動的に実行するか否か")]
		public bool simulateAutomatically = true;

		[global::UnityEngine.HeaderAttribute("Simulation")]
		[global::UnityEngine.TooltipAttribute("シミュレーションの実行速度")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float simulationSpeed = 0.5f;

		[global::UnityEngine.TooltipAttribute("1フレ毎にシミュレーションを行う回数")]
		public int iterationCount = 2;

		[global::UnityEngine.TooltipAttribute("丸の位置のスムージング割合")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float smoothingWeight = 0.5f;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.HeaderAttribute("Physics")]
		[global::UnityEngine.TooltipAttribute("シーンが移動する速度の倍率")]
		public float velocityRatio = 0.2f;

		[global::UnityEngine.TooltipAttribute("丸同士の辺り判定を取るか否か")]
		public bool enableMoverToMoverCollision = true;

		[global::UnityEngine.TooltipAttribute("重力の強さ")]
		public float gravity = 1f;

		[global::UnityEngine.TooltipAttribute("重力の方向")]
		public global::UnityEngine.Vector3 gravityVector;

		[global::UnityEngine.HeaderAttribute("Bounds")]
		public BoundsType boundsType;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("シミュレーション全体の移動範囲／四角形")]
		private BoxBounds bounds;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("シミュレーション全体の移動範囲／三角形")]
		private TriangleBounds triangleBounds;

		[global::UnityEngine.TooltipAttribute("移動する丸")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Movers")]
		private global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> movers;

		private global::UnityEngine.Transform cachedTransform;

		private global::UnityEngine.Vector3 previousPosition;

		private global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> emptyList;

		public BoxBounds Bounds => bounds;

		public TriangleBounds TriangleBounds => triangleBounds;

		public global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> Movers => movers;

		public void Simulate(float deltaTime)
		{
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> list = movers;
			if (list == null || list.Count == 0)
			{
				return;
			}
			global::UnityEngine.Transform transform = cachedTransform;
			float num = gravity;
			float x = gravityVector.x;
			float y = gravityVector.y;
			float z = gravityVector.z;
			float num2 = simulationSpeed;
			global::UnityEngine.Vector3 vector = transform.InverseTransformVector(new global::UnityEngine.Vector3
			{
				x = num * x,
				y = num * y,
				z = num * z
			});
			global::UnityEngine.Vector3 position = cachedTransform.position;
			global::UnityEngine.Transform transform2 = cachedTransform;
			float y2 = previousPosition.y;
			float z2 = previousPosition.z;
			float x2 = previousPosition.x;
			float num3 = velocityRatio;
			global::UnityEngine.Vector3 vector2 = transform2.InverseTransformVector(new global::UnityEngine.Vector3
			{
				x = position.x - x2,
				y = position.y - y2,
				z = position.z - z2
			});
			bool flag = enableMoverToMoverCollision;
			previousPosition.x = position.x;
			previousPosition.y = position.y;
			int num4 = iterationCount;
			previousPosition.z = position.z;
			BoundsType boundsType = this.boundsType;
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> otherMovers = (flag ? movers : emptyList);
			iterationCount = ((num4 <= 1) ? 1 : num4);
			object worldBounds = ((boundsType != BoundsType.Triangle) ? ((object)bounds) : ((object)triangleBounds));
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> list2 = movers;
			for (int num5 = 0; num5 < iterationCount; num5++)
			{
				foreach (CircleMover item in list2)
				{
					item.Move(num2 * deltaTime / (float)((num4 <= 1) ? 1 : num4), new global::UnityEngine.Vector2
					{
						x = vector.x,
						y = vector.y
					}, (ISceneBounds)worldBounds, new global::UnityEngine.Vector2
					{
						x = num3 / (num2 * deltaTime) * vector2.x,
						y = num3 / (num2 * deltaTime) * vector2.y
					}, otherMovers);
				}
				list2 = movers;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			foreach (CircleMover item2 in list2)
			{
				item2.UpdateSmoothedPosition((ISceneBounds)worldBounds, smoothingWeight);
			}
		}

		public void ResetMoverSmoothedPositions()
		{
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> list = movers;
			if (list == null)
			{
				return;
			}
			foreach (CircleMover item in list)
			{
				global::UnityEngine.Vector2 position = item.position;
				item.ResetSmoothedPosition();
			}
		}

		private void Awake()
		{
			cachedTransform = transform;
			if (movers == null)
			{
				movers = new global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover>();
			}
			if (emptyList == null)
			{
				emptyList = new global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover>();
			}
		}

		private void Start()
		{
			previousPosition = cachedTransform.position;
		}

		private void LateUpdate()
		{
			float deltaTime = global::UnityEngine.Time.deltaTime;
			if (simulateAutomatically)
			{
				Simulate(deltaTime);
			}
		}

		public PhysicsScene()
		{
			gravityVector.x = 0f;
			gravityVector.y = -1f;
			gravityVector.z = 0f;
		}
	}
}
