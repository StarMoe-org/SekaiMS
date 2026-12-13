using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class FUnitPointConstraint : IFUnitConstraint
	{
		[global::UnityEngine.TooltipAttribute("オンかオフか")]
		public bool isEnabled = true;

		[global::UnityEngine.TooltipAttribute("コンストレインされたオブジェクト")]
		public global::UnityEngine.Transform constrainedObject;

		[global::UnityEngine.TooltipAttribute("実際の計算結果から初期値へのローカル空間でのオフセット値")]
		public global::UnityEngine.Vector3 localOffset;

		[global::UnityEngine.TooltipAttribute("コンストレイン先のオブジェクト群")]
		public global::UnityEngine.Transform[] targets;

		[global::UnityEngine.TooltipAttribute("コンストレイン先のウェイト値。targetsと同じ数になる必要あり")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float[] weights;

		private global::System.Action applyFunc;

		private float normalizedTwoTargetWeight;

		public bool Enabled
		{
			get
			{
				return isEnabled;
			}
			set
			{
				isEnabled = value;
			}
		}

		public bool IsValid()
		{
			if (!(constrainedObject == null))
			{
				global::UnityEngine.Transform[] array = targets;
				if (array == null)
				{
					return false;
				}
				int num = array.Length;
				if (num == 0)
				{
					return false;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					bool flag;
					while (true)
					{
						flag = array[(nint)num2] == null;
						if (flag)
						{
							break;
						}
						if (num2 + 1L < array.Length)
						{
							num2++;
							continue;
						}
						return !flag;
					}
					return !flag;
				}
				return true;
			}
			return false;
		}

		[global::UnityEngine.ContextMenu("オフセット値を計算")]
		public void ComputeLocalOffset()
		{
			if (constrainedObject == null)
			{
				global::UnityEngine.Debug.LogError("<b>FUPointConstraint</b> : コンストレインされたオブジェクトが設定されていません");
				return;
			}
			global::UnityEngine.Vector3 localPosition = constrainedObject.localPosition;
			localOffset = global::UnityEngine.Vector3.zero;
			Initialize();
			applyFunc();
			global::UnityEngine.Vector3 localPosition2 = constrainedObject.localPosition;
			global::UnityEngine.Transform transform = constrainedObject;
			localOffset = new global::UnityEngine.Vector3
			{
				x = localPosition.x - localPosition2.x,
				y = localPosition.y - localPosition2.y,
				z = localPosition.z - localPosition2.z
			};
			transform.localPosition = localPosition;
		}

		public void Initialize()
		{
			global::UnityEngine.Transform[] array = targets;
			if (array == null)
			{
				targets = global::System.Array.Empty<global::UnityEngine.Transform>();
				array = targets;
			}
			weights = FUnitOrientConstraint.RefreshWeights(weights, array.Length);
			float[] array2 = weights;
			float[] array3 = FUnitOrientConstraint.NormalizeWeights(array2);
			weights = array2;
			float[] array4 = weights;
			float num;
			if (array4 == null)
			{
				num = 1f;
			}
			else
			{
				if (array4.Length != 2)
				{
					normalizedTwoTargetWeight = 1f;
					applyFunc = GetApplyFunc();
					return;
				}
				float num2 = array4[0];
				float num3 = array4[1];
				num = num3 / (num3 + num2);
			}
			normalizedTwoTargetWeight = num;
			applyFunc = GetApplyFunc();
			void ApplyMultiTarget()
			{
				int num4 = targets.Length;
				float z;
				float y;
				float x;
				if (num4 >= 1)
				{
					int num5 = 0;
					long num6 = 0L;
					float num7 = 0f;
					float num8 = 0f;
					float num9 = 0f;
					float num10;
					global::UnityEngine.Vector3 position;
					while (true)
					{
						float[] array5 = weights;
						if ((uint)num5 >= (uint)array5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Transform transform = targets[(nint)num6];
						if (transform is null)
						{
							throw new global::System.NullReferenceException();
						}
						num10 = array5[(nint)num6];
						position = transform.position;
						if (num4 == num5 + 1)
						{
							break;
						}
						int num11 = num5 + 1;
						ulong num12 = (uint)(num5 + 1);
						float num13 = num7 + num10 * position.x;
						float num14 = num8 + num10 * position.y;
						num9 += num10 * position.z;
						num8 = num14;
						num7 = num13;
						num6 = (long)num12;
						num5 = num11;
					}
					float num15 = num7 + num10 * position.x;
					float num16 = num8 + num10 * position.y;
					z = num9 + num10 * position.z;
					y = num16;
					x = num15;
				}
				else
				{
					x = 0f;
					y = 0f;
					z = 0f;
				}
				constrainedObject.position = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
				global::UnityEngine.Transform transform2 = constrainedObject;
				global::UnityEngine.Vector3 localPosition = transform2.localPosition;
				float x2 = localOffset.x;
				float y2 = localOffset.y;
				float z2 = localOffset.z;
				transform2.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + x2,
					y = localPosition.y + y2,
					z = localPosition.z + z2
				};
			}
			static void ApplyNothing()
			{
			}
			void ApplySingleTarget()
			{
				global::UnityEngine.Transform transform = targets[0];
				constrainedObject.position = transform.position;
				global::UnityEngine.Transform transform2 = constrainedObject;
				global::UnityEngine.Vector3 localPosition = transform2.localPosition;
				float x = localOffset.x;
				float y = localOffset.y;
				float z = localOffset.z;
				transform2.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + x,
					y = localPosition.y + y,
					z = localPosition.z + z
				};
			}
			void ApplyTwoTarget()
			{
				global::UnityEngine.Transform transform = targets[0];
				global::UnityEngine.Transform transform2 = constrainedObject;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = targets[1].position;
				float num4Local2 = normalizedTwoTargetWeight;
				global::UnityEngine.Vector3 position3 = default;
				float x = position.x;
				float num5Local2 = position2.x - position.x;
				float num10;
				if (!(num4Local2 < 0f))
				{
					float num6Local2 = 1f;
					float num7 = num4Local2;
					uint num8Local2 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9Local2 = (uint)global::System.BitConverter.SingleToInt32Bits(num6Local2);
					num10 = ((num7 == num6Local2) ? global::System.BitConverter.Int32BitsToSingle((int)(num8Local2 | num9Local2)) : (((num8Local2 & 0x7FFFFFFF) > 2139095040 && (num8Local2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8Local2 | 0x400000)) : (((num9Local2 & 0x7FFFFFFF) > 2139095040 && (num9Local2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9Local2 | 0x400000)) : (((num8Local2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8Local2 | 0x400000)) : (((num9Local2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9Local2 | 0x400000)) : ((!(num7 < num6Local2)) ? num6Local2 : num7))))));
				}
				else
				{
					num10 = 0f;
				}
				position3.x = x + num5Local2 * num10;
				float y = position.y;
				float num11Local2 = position2.y - position.y;
				float num16;
				if (!(num4Local2 < 0f))
				{
					float num12Local2 = 1f;
					float num13 = num4Local2;
					uint num14Local2 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15Local2 = (uint)global::System.BitConverter.SingleToInt32Bits(num12Local2);
					num16 = ((num13 == num12Local2) ? global::System.BitConverter.Int32BitsToSingle((int)(num14Local2 | num15Local2)) : (((num14Local2 & 0x7FFFFFFF) > 2139095040 && (num14Local2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14Local2 | 0x400000)) : (((num15Local2 & 0x7FFFFFFF) > 2139095040 && (num15Local2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15Local2 | 0x400000)) : (((num14Local2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14Local2 | 0x400000)) : (((num15Local2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15Local2 | 0x400000)) : ((!(num13 < num12Local2)) ? num12Local2 : num13))))));
				}
				else
				{
					num16 = 0f;
				}
				position3.y = y + num11Local2 * num16;
				float z = position.z;
				float num17 = position2.z - position.z;
				float num22;
				if (!(num4Local2 < 0f))
				{
					float num18 = 1f;
					float num19 = num4Local2;
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
				}
				else
				{
					num22 = 0f;
				}
				position3.z = z + num17 * num22;
				transform2.position = position3;
				global::UnityEngine.Transform transform3 = constrainedObject;
				global::UnityEngine.Vector3 localPosition = transform3.localPosition;
				float x2 = localOffset.x;
				float y2 = localOffset.y;
				float z2 = localOffset.z;
				transform3.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x + x2,
					y = localPosition.y + y2,
					z = localPosition.z + z2
				};
			}
			global::System.Action GetApplyFunc()
			{
				if (!(constrainedObject == null))
				{
					global::UnityEngine.Transform[] array5Local2 = targets;
					if (array5Local2 != null)
					{
						int num4Local3 = array5Local2.Length;
						if (num4Local3 != 0 && isEnabled)
						{
							return num4Local3 switch
							{
								1 => (global::System.Action)ApplySingleTarget, 
								2 => ApplyTwoTarget, 
								_ => ApplyMultiTarget, 
							};
						}
					}
				}
				return ApplyNothing;
			}
		}

		public void Apply()
		{
			applyFunc();
		}

		public global::UnityEngine.Transform GetConstrainedObject()
		{
			return constrainedObject;
		}

		public global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetTargets()
		{
			return targets;
		}

		public global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindDependencies()
		{
			return new global::System.Collections.Generic.List<global::UnityEngine.Transform>(targets);
		}

		public static FUnitPointConstraint CreateFromUnityConstraint(global::UnityEngine.Animations.PositionConstraint sourceConstraint)
		{
			if (!(sourceConstraint == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>(sourceConstraint.sourceCount);
				sourceConstraint.GetSources(sources);
				FUnitPointConstraint fUnitPointConstraint = new FUnitPointConstraint();
				fUnitPointConstraint.isEnabled = sourceConstraint.enabled;
				fUnitPointConstraint.constrainedObject = sourceConstraint.transform;
				fUnitPointConstraint.targets = ConstraintSourceUtilities.GetTargets(sources);
				fUnitPointConstraint.weights = ConstraintSourceUtilities.GetWeights(sources);
				fUnitPointConstraint.ComputeLocalOffset();
				return fUnitPointConstraint;
			}
			throw new global::System.ArgumentNullException("sourceConstraint");
		}

		public override string ToString()
		{
			string[] array = new string[5]
			{
				(!(constrainedObject != null)) ? "<null>" : constrainedObject.name,
				" ",
				$"Enabled: {isEnabled} ",
				"Targets: ",
				null
			};
			global::UnityEngine.Transform[] array2 = targets;
			array[4] = ((array2 == null) ? "<null>" : array2.Length.ToString());
			return string.Concat(array);
		}
	}
}
