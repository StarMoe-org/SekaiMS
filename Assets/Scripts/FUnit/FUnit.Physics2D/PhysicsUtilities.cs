using System;
using UnityEngine;

namespace FUnit.Physics2D
{
	public static class PhysicsUtilities
	{
		public static bool RayIntersectsCircle(global::UnityEngine.Vector2 rayStart, global::UnityEngine.Vector2 rayDir, float rayLength, global::UnityEngine.Vector2 circleOrigin, float radius, out float hitT)
		{
			hitT = 1f;
			if (!(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y)))) <= 0f))
			{
				if (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y) + ((!(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y)))) > 0f)) ? 0f : ((float)global::System.Math.Sqrt(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))))))) < 0f)
				{
					return false;
				}
				if (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y) - ((!(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y)))) > 0f)) ? 0f : ((float)global::System.Math.Sqrt(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))))))) > rayLength)
				{
					return false;
				}
				float num;
				if (!(rayLength > 1E-06f))
				{
					num = 0f;
				}
				else
				{
					float num2 = (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y) - ((!(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y)))) > 0f)) ? 0f : ((float)global::System.Math.Sqrt(radius * radius - ((circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.x - rayStart.x - rayDir.x * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) + (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))) * (circleOrigin.y - rayStart.y - rayDir.y * (rayDir.x * (circleOrigin.x - rayStart.x) + rayDir.y * (circleOrigin.y - rayStart.y))))))) + -1E-08f) / rayLength;
					float num3 = 0f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
				}
				hitT = num;
				return true;
			}
			return false;
		}
	}
}
