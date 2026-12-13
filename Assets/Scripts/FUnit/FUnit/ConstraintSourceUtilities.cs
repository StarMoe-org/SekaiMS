using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	internal static class ConstraintSourceUtilities
	{
		public static global::UnityEngine.Transform[] GetTargets(global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources)
		{
			int count = sources.Count;
			global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					global::UnityEngine.Transform sourceTransform = sources[num].sourceTransform;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (sourceTransform is not null && !(sourceTransform is global::UnityEngine.Transform))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = sourceTransform;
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

		public static float[] GetWeights(global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources)
		{
			int count = sources.Count;
			float[] array = new float[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = sources[num].weight;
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
}
