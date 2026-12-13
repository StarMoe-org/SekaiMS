using System;
using UnityEngine;

namespace FUnit.Physics2D
{
	[global::System.SerializableAttribute]
	public struct BoxBounds : ISceneBounds
	{
		[global::UnityEngine.TooltipAttribute("中心の位置")]
		public global::UnityEngine.Vector2 position;

		[global::UnityEngine.TooltipAttribute("横と縦の幅")]
		public global::UnityEngine.Vector2 size;

		public BoxBounds(global::UnityEngine.Vector2 position, global::UnityEngine.Vector2 size)
		{
			this.position = position;
			this.size = size;
		}

		public readonly bool PerformEmbeddedCheck(global::UnityEngine.Vector2 startPosition, float radius, ref global::UnityEngine.Vector2 newPosition, ref global::UnityEngine.Vector2 hitNormal)
		{
			float x = size.x;
			float y = size.y;
			float x2 = position.x;
			float y2 = position.y;
			float num;
			if (startPosition.x + radius - (x * 0.5f + x2) > 0f)
			{
				newPosition.x = x * 0.5f + x2 - radius;
				num = -1f;
			}
			else
			{
				num = 0f;
			}
			global::UnityEngine.Vector2 vector;
			float num2;
			int num3;
			if (startPosition.y + radius - (y * 0.5f + y2) > 0f)
			{
				newPosition.y = y * 0.5f + y2 - radius;
				vector = new global::UnityEngine.Vector2
				{
					y = -1f
				};
				num2 = -1f;
				num = 0f;
				num3 = 1;
			}
			else
			{
				uint num4 = ((startPosition.x + radius - (x * 0.5f + x2) > 0f) ? 1u : 0u) & 1u;
				vector = new global::UnityEngine.Vector2
				{
					x = num
				};
				num2 = 0f;
				num3 = (int)num4;
			}
			if (startPosition.x - radius - (x2 - x * 0.5f) < 0f)
			{
				newPosition.x = x2 - x * 0.5f + radius;
				if (startPosition.y - radius - (y2 - y * 0.5f) < 0f)
				{
					goto IL_02c0;
				}
				vector = new global::UnityEngine.Vector2
				{
					x = 1f
				};
				num2 = 0f;
				num = 1f;
			}
			else
			{
				if (startPosition.y - radius - (y2 - y * 0.5f) < 0f)
				{
					goto IL_02c0;
				}
				if (num3 == 0)
				{
					return false;
				}
			}
			IL_0334:
			if (num * num + num2 * num2 > 0.0001f)
			{
				vector = ((!((float)global::System.Math.Sqrt(num * num + num2 * num2) > 1E-05f)) ? global::UnityEngine.Vector2.zero : new global::UnityEngine.Vector2
				{
					x = num / (float)global::System.Math.Sqrt(num * num + num2 * num2),
					y = num2 / (float)global::System.Math.Sqrt(num * num + num2 * num2)
				});
			}
			hitNormal = vector;
			return true;
			IL_02c0:
			newPosition.y = y2 - y * 0.5f + radius;
			vector = new global::UnityEngine.Vector2
			{
				y = 1f
			};
			num2 = 1f;
			num = 0f;
			goto IL_0334;
		}

		public readonly bool PerformMovementCollisionCheck(global::UnityEngine.Vector2 previousPosition, float collisionRadius, ref global::UnityEngine.Vector2 newPosition, ref float stopT, ref global::UnityEngine.Vector2 hitNormal)
		{
			float x = size.x;
			float y = size.y;
			float x2 = newPosition.x;
			float y2 = newPosition.y;
			float x3 = position.x;
			float y3 = position.y;
			float num;
			bool result;
			if (y2 + collisionRadius > y * 0.5f + y3)
			{
				newPosition.y = y * 0.5f + y3 - collisionRadius;
				if (!(y2 - previousPosition.y > 0f))
				{
					num = x2;
					result = false;
				}
				else
				{
					stopT = ((global::System.Math.Abs(y2 - previousPosition.y) > 1E-05f) ? global::System.Math.Abs((y2 - (y * 0.5f + y3 - collisionRadius)) / (y2 - previousPosition.y)) : 0f);
					hitNormal = new global::UnityEngine.Vector2
					{
						y = -1f
					};
					num = newPosition.x;
					result = true;
				}
			}
			else
			{
				num = x2;
				result = false;
			}
			if (num - collisionRadius < x3 - x * 0.5f)
			{
				newPosition.x = x3 - x * 0.5f + collisionRadius;
				float num2 = ((global::System.Math.Abs(num - previousPosition.x) > 1E-05f) ? global::System.Math.Abs((num - (x3 - x * 0.5f + collisionRadius)) / (num - previousPosition.x)) : 0f);
				if (!(x2 - previousPosition.x < 0f))
				{
					num = x3 - x * 0.5f + collisionRadius;
				}
				else if (!(num2 <= stopT))
				{
					num = x3 - x * 0.5f + collisionRadius;
				}
				else
				{
					stopT = num2;
					hitNormal = new global::UnityEngine.Vector2
					{
						x = 1f
					};
					num = newPosition.x;
					result = true;
				}
			}
			if (num + collisionRadius > x * 0.5f + x3)
			{
				newPosition.x = x * 0.5f + x3 - collisionRadius;
				float num3 = ((global::System.Math.Abs(num - previousPosition.x) > 1E-05f) ? global::System.Math.Abs((num - (x * 0.5f + x3 - collisionRadius)) / (num - previousPosition.x)) : 0f);
				if (x2 - previousPosition.x > 0f && num3 < stopT)
				{
					stopT = num3;
					hitNormal = new global::UnityEngine.Vector2
					{
						x = -1f
					};
					result = true;
				}
			}
			float y4 = newPosition.y;
			if (y4 - collisionRadius < y3 - y * 0.5f)
			{
				newPosition.y = y3 - y * 0.5f + collisionRadius;
				float num4 = ((global::System.Math.Abs(y4 - previousPosition.y) > 1E-05f) ? global::System.Math.Abs((y4 - (y3 - y * 0.5f + collisionRadius)) / (y4 - previousPosition.y)) : 0f);
				if (!(y2 - previousPosition.y < 0f))
				{
					return result;
				}
				if (!(num4 < stopT))
				{
					return result;
				}
				stopT = num4;
				hitNormal = new global::UnityEngine.Vector2
				{
					y = 1f
				};
				result = true;
			}
			return result;
		}

		public readonly global::UnityEngine.Vector2 ConstrainCircleToBounds(global::UnityEngine.Vector2 origin, float radius)
		{
			global::UnityEngine.Vector2 vector = position;
			global::UnityEngine.Vector2 vector2 = size;
			return new global::UnityEngine.Vector2
			{
				x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(origin.x) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.x) ^ global::System.BitConverter.SingleToInt32Bits(vector.x - vector2.x * 0.5f + radius)) & ((vector.x - vector2.x * 0.5f + radius > origin.x) ? (-1) : 0)) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.x) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.x) ^ global::System.BitConverter.SingleToInt32Bits(vector.x - vector2.x * 0.5f + radius)) & ((vector.x - vector2.x * 0.5f + radius > origin.x) ? (-1) : 0)) ^ global::System.BitConverter.SingleToInt32Bits(vector2.x * 0.5f + vector.x - radius)) & ((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(origin.x) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.x) ^ global::System.BitConverter.SingleToInt32Bits(vector.x - vector2.x * 0.5f + radius)) & ((vector.x - vector2.x * 0.5f + radius > origin.x) ? (-1) : 0))) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(vector2.x * 0.5f + vector.x - radius))) ? (-1) : 0))),
				y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(origin.y) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.y) ^ global::System.BitConverter.SingleToInt32Bits(vector.y - vector2.y * 0.5f + radius)) & ((vector.y - vector2.y * 0.5f + radius > origin.y) ? (-1) : 0)) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.y) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.y) ^ global::System.BitConverter.SingleToInt32Bits(vector.y - vector2.y * 0.5f + radius)) & ((vector.y - vector2.y * 0.5f + radius > origin.y) ? (-1) : 0)) ^ global::System.BitConverter.SingleToInt32Bits(vector2.y * 0.5f + vector.y - radius)) & ((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(origin.y) ^ ((global::System.BitConverter.SingleToInt32Bits(origin.y) ^ global::System.BitConverter.SingleToInt32Bits(vector.y - vector2.y * 0.5f + radius)) & ((vector.y - vector2.y * 0.5f + radius > origin.y) ? (-1) : 0))) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(vector2.y * 0.5f + vector.y - radius))) ? (-1) : 0)))
			};
		}
	}
}
