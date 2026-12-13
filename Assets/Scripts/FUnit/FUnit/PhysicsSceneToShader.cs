using System;
using System.Collections.Generic;
using FUnit.Physics2D;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PhysicsSceneToShader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("Objects")]
		[global::UnityEngine.TooltipAttribute("対象のRenderer")]
		public global::UnityEngine.Renderer targetRenderer;

		[global::UnityEngine.TooltipAttribute("対象Rendererのマテリアル番号")]
		public int materialIndex;

		[global::UnityEngine.TooltipAttribute("実行するPhysicsScene")]
		public global::FUnit.Physics2D.PhysicsScene physicsScene;

		[global::UnityEngine.HeaderAttribute("UV Conversion")]
		[global::UnityEngine.TooltipAttribute("UV変換用のオフセット値")]
		public global::UnityEngine.Vector2 mappingOffset;

		[global::UnityEngine.TooltipAttribute("UV変換用のサイズ")]
		public float mappingSize = 0.1f;

		[global::UnityEngine.TooltipAttribute("いちじ停止中か否か")]
		[global::UnityEngine.HeaderAttribute("Simulation")]
		public bool isPaused;

		[global::UnityEngine.TooltipAttribute("フレーム間隔の計算")]
		public TimeStepper timeStepper;

		private const int ObjectCount = 8;

		private int[] positionIds;

		private int[] sizeIds;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private void Start()
		{
			TimeStepper timeStepper = this.timeStepper;
			if (timeStepper == null)
			{
				this.timeStepper = new TimeStepper();
				timeStepper = this.timeStepper;
			}
			timeStepper.Initialize();
			positionIds = BuildProperties(8, (int x) => $"_Spangle{x}_position");
			sizeIds = BuildProperties(8, (int x) => $"_Spangle{x}_size");
			if (physicsScene != null)
			{
				physicsScene.simulateAutomatically = false;
			}
			propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			static int[] BuildProperties(int count, global::System.Func<int, string> nameBuilder)
			{
				int[] array = new int[count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						array[(nint)num2] = global::UnityEngine.Shader.PropertyToID(nameBuilder(num));
						if ((uint)count == num2 + 1L)
						{
							break;
						}
						num++;
						num2++;
					}
					return array;
				}
				return array;
			}
		}

		private void LateUpdate()
		{
			if (!isPaused)
			{
				float deltaTime = timeStepper.ComputeTimeStep();
				physicsScene.Simulate(deltaTime);
			}
			global::System.Collections.Generic.List<global::FUnit.Physics2D.CircleMover> movers = physicsScene.Movers;
			if (movers == null)
			{
				return;
			}
			targetRenderer.GetPropertyBlock(propertyBlock, materialIndex);
			int count = movers.Count;
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					float radius = movers[num].radius;
					float num3 = mappingSize;
					global::FUnit.Physics2D.CircleMover circleMover = movers[num];
					if (circleMover == null)
					{
						throw new global::System.NullReferenceException();
					}
					int[] array = positionIds;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = propertyBlock;
					if (materialPropertyBlock == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Vector2 smoothedPosition = circleMover.SmoothedPosition;
					global::UnityEngine.Vector2 vector = mappingOffset;
					materialPropertyBlock.SetVector(array[(nint)num2], new global::UnityEngine.Vector4
					{
						x = (smoothedPosition.x + vector.x) * 0.5f / radius - num3 * 0.5f / radius * 0.5f + 0.5f,
						y = (smoothedPosition.y + vector.y) * -0.5f / radius - num3 * 0.5f / radius * 0.5f + 0.5f
					});
					int[] array2 = sizeIds;
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = propertyBlock;
					if (materialPropertyBlock2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					materialPropertyBlock2.SetFloat(array2[(nint)num2], num3 * 0.5f / radius);
					if (((((count >= 8) ? 8 : count) <= 1) ? 1L : ((count >= 8) ? 8L : ((uint)count))) == num2 + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			targetRenderer.SetPropertyBlock(propertyBlock, materialIndex);
		}
	}
}
