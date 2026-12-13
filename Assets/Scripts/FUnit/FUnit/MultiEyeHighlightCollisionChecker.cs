using System;
using UnityEngine;

namespace FUnit
{
	public class MultiEyeHighlightCollisionChecker : EyeLookNew.IEyeLookListener
	{
		private readonly global::UnityEngine.SkinnedMeshRenderer eyelidRenderer;

		private readonly EyeHighlightCollision[] eyeHighlightCollisions;

		private readonly float[] blendShapeWeightCache;

		private readonly bool shouldClampWeights;

		public static MultiEyeHighlightCollisionChecker Build(global::UnityEngine.GameObject root)
		{
			EyeHighlightCollision[] componentsInChildren = root.GetComponentsInChildren<EyeHighlightCollision>(includeInactive: true);
			if (componentsInChildren.Length != 0)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[0].eyelidRenderer;
				if (skinnedMeshRenderer == null)
				{
					return null;
				}
				if (skinnedMeshRenderer.sharedMesh == null)
				{
					return null;
				}
				return new MultiEyeHighlightCollisionChecker(skinnedMeshRenderer, componentsInChildren);
			}
			return null;
		}

		public void OnPostComputeUVs(global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightOffsets)
		{
			float[] array = blendShapeWeightCache;
			int num = array.Length;
			float[] array2;
			if (num >= 1)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = eyelidRenderer;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					array[(nint)num3] = skinnedMeshRenderer.GetBlendShapeWeight(num2) * 0.01f;
					if ((uint)num + -1L == num3)
					{
						break;
					}
					skinnedMeshRenderer = eyelidRenderer;
					array = blendShapeWeightCache;
					num2++;
					num3++;
				}
				if (!shouldClampWeights)
				{
					array2 = blendShapeWeightCache;
				}
				else if (num <= 0)
				{
					array2 = blendShapeWeightCache;
				}
				else
				{
					array2 = blendShapeWeightCache;
					long num4 = 0L;
					while (true)
					{
						float num5 = array2[(nint)num4];
						float[] array3 = array2;
						nint num6 = (nint)num4;
						float num7 = 0f;
						float num8 = num5;
						uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
						float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))));
						float num12 = 1f;
						float num13 = num11;
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						array3[num6] = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
						if ((uint)num == num4 + 1L)
						{
							break;
						}
						num4++;
					}
				}
			}
			else
			{
				array2 = blendShapeWeightCache;
			}
			EyeHighlightCollision.PerformCollisionChecks(eyeOffsets, eyeHighlightOffsets, array2, eyeHighlightCollisions);
		}

		private MultiEyeHighlightCollisionChecker(global::UnityEngine.SkinnedMeshRenderer eyelidRenderer, EyeHighlightCollision[] eyeHighlightCollisions)
		{
			this.eyelidRenderer = eyelidRenderer;
			this.eyeHighlightCollisions = eyeHighlightCollisions;
			blendShapeWeightCache = new float[eyelidRenderer.sharedMesh.blendShapeCount];
			shouldClampWeights = eyeHighlightCollisions[0].clampWeights;
		}
	}
}
