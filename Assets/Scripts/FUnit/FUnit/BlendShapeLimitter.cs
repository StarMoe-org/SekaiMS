using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.SkinnedMeshRenderer))]
	public class BlendShapeLimitter : global::UnityEngine.MonoBehaviour
	{
		public int[] targetIndices;

		[global::UnityEngine.RangeAttribute(0f, 100f)]
		public float maxWeight = 50f;

		private global::UnityEngine.SkinnedMeshRenderer blendShapeRenderer;

		public void Apply()
		{
			int[] array = targetIndices;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = blendShapeRenderer;
				if (skinnedMeshRenderer is null)
				{
					throw new global::System.NullReferenceException();
				}
				int index = array[(nint)num2];
				float blendShapeWeight = skinnedMeshRenderer.GetBlendShapeWeight(index);
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2 = blendShapeRenderer;
				float num4 = maxWeight;
				skinnedMeshRenderer2.SetBlendShapeWeight(index, (!(blendShapeWeight < num4)) ? num4 : blendShapeWeight);
				int num5 = array.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
			}
		}

		private void Start()
		{
			if (targetIndices == null)
			{
				targetIndices = global::System.Array.Empty<int>();
			}
			blendShapeRenderer = GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
		}

		private void LateUpdate()
		{
			Apply();
		}
	}
}
