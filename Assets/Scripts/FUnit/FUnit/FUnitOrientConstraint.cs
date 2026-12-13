using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class FUnitOrientConstraint : IFUnitConstraint
	{
		[global::System.FlagsAttribute]
		public enum Axis
		{
			None = 0,
			X = 1,
			Y = 2,
			Z = 4,
			All = X | Y | Z
		}

		[global::UnityEngine.TooltipAttribute("オンかオフか")]
		public bool isEnabled = true;

		[global::UnityEngine.TooltipAttribute("コンストレインされる軸")]
		public Axis axis = Axis.All;

		[global::UnityEngine.TooltipAttribute("コンストレインされたオブジェクト")]
		public global::UnityEngine.Transform constrainedObject;

		[global::UnityEngine.TooltipAttribute("コンストレイン先のオブジェクト群")]
		public global::UnityEngine.Transform[] targets;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("コンストレイン先のウェイト値。targetsと同じ数になる必要あり")]
		public float[] weights;

		private const float ToleranceForUpdate = 1E-05f;

		private global::System.Action applyFunc;

		private global::UnityEngine.Transform cachedParent;

		private bool hasParent;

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

		public static Axis UnityAxisToAxis(UnityEngine.Animations.Axis sourceAxis)
		{
			return (Axis)sourceAxis;
		}

		public static FUnitOrientConstraint CreateFromUnityConstraint(global::UnityEngine.Animations.RotationConstraint sourceConstraint)
		{
			if (!(sourceConstraint == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>(sourceConstraint.sourceCount);
				sourceConstraint.GetSources(sources);
				FUnitOrientConstraint fUnitOrientConstraint = new FUnitOrientConstraint();
				fUnitOrientConstraint.isEnabled = sourceConstraint.enabled;
				fUnitOrientConstraint.axis = (Axis)sourceConstraint.rotationAxis;
				fUnitOrientConstraint.constrainedObject = sourceConstraint.transform;
				fUnitOrientConstraint.targets = ConstraintSourceUtilities.GetTargets(sources);
				fUnitOrientConstraint.weights = ConstraintSourceUtilities.GetWeights(sources);
				return fUnitOrientConstraint;
			}
			throw new global::System.ArgumentNullException("sourceConstraint");
		}

		public static float[] RefreshWeights(float[] weights, int targetCount)
		{
			if (weights != null && weights.Length == targetCount)
			{
				return weights;
			}
			float[] array = new float[targetCount];
			if (targetCount < 1)
			{
				return array;
			}
			long num = 0L;
			while (true)
			{
				array[(nint)num] = 1f / (float)targetCount;
				if ((uint)targetCount == num + 1L)
				{
					break;
				}
				num++;
			}
			return array;
		}

		public static float[] NormalizeWeights(float[] weights)
		{
			int num = weights.Length;
			float num7;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = (uint)num;
				long num3 = 0L;
				long num4 = num;
				float num5 = 0f;
				float num6;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num6 = weights[(nint)num3];
					if (num4 + -1L == 0L)
					{
						break;
					}
					num2 += -1L;
					num3++;
					num4 += -1L;
					num5 += num6;
				}
				num7 = num5 + num6;
			}
			else
			{
				num7 = 0f;
			}
			if (global::System.Math.Abs(num7) > 0.0001f)
			{
				if (num < 1)
				{
					return weights;
				}
				long num8 = 0L;
				long num9 = (uint)num;
				while (true)
				{
					weights[(nint)num8] = weights[(nint)num8] / num7;
					if (num9 == 1L)
					{
						break;
					}
					num8++;
					num9 += -1L;
				}
				return weights;
			}
			return weights;
		}

		public static float GetNormalizedTwoTargetWeight(float[] weights)
		{
			if (weights == null)
			{
				return 1f;
			}
			if (weights.Length != 2)
			{
				return 1f;
			}
			float num = weights[0];
			float num2 = weights[1];
			return num2 / (num2 + num);
		}

		public void Initialize()
		{
			global::UnityEngine.Transform[] array = targets;
			if (array == null)
			{
				targets = global::System.Array.Empty<global::UnityEngine.Transform>();
				array = targets;
			}
			weights = RefreshWeights(weights, array.Length);
			float[] array2 = weights;
			float num;
			if (array2 == null)
			{
				num = 1f;
			}
			else if (array2.Length != 2)
			{
				num = 1f;
			}
			else
			{
				float num2 = array2[0];
				float num3 = array2[1];
				num = num3 / (num3 + num2);
			}
			global::UnityEngine.Transform transform = constrainedObject;
			normalizedTwoTargetWeight = num;
			cachedParent = transform.parent;
			hasParent = cachedParent != null;
			applyFunc = GetApplyFunc();
			void ApplyMultiTargetFullAxes()
			{
				ApplyRotationIfAboveThreshold(BlendMultiTargetRotations());
			}
			void ApplyMultiTargetLimitedAxes()
			{
				ApplyRotationLimitedAxes(BlendMultiTargetRotations());
			}
			static void ApplyNothing()
			{
			}
			void ApplyRotationIfAboveThreshold(global::UnityEngine.Quaternion newRotation)
			{
				global::UnityEngine.Quaternion rotation = constrainedObject.rotation;
				if (global::System.Math.Abs(newRotation.w - rotation.w) > 1E-05f || global::System.Math.Abs(newRotation.z - rotation.z) > 1E-05f || global::System.Math.Abs(newRotation.x - rotation.x) > 1E-05f || global::System.Math.Abs(newRotation.y - rotation.y) > 1E-05f)
				{
					constrainedObject.rotation = newRotation;
				}
			}
			void ApplyRotationLimitedAxes(global::UnityEngine.Quaternion newWorldRotation)
			{
				float w;
				float z2;
				float y2;
				float x2;
				if (!hasParent)
				{
					float x = newWorldRotation.x;
					float y = newWorldRotation.y;
					float z = newWorldRotation.z;
					w = newWorldRotation.w;
					z2 = z;
					y2 = y;
					x2 = x;
				}
				else
				{
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(cachedParent.rotation);
					float num4 = newWorldRotation.z * quaternion.y + (newWorldRotation.x * quaternion.w + newWorldRotation.w * quaternion.x) - newWorldRotation.y * quaternion.z;
					float num5 = newWorldRotation.x * quaternion.z + (newWorldRotation.y * quaternion.w + newWorldRotation.w * quaternion.y) - newWorldRotation.z * quaternion.x;
					float num6 = newWorldRotation.y * quaternion.x + (newWorldRotation.z * quaternion.w + newWorldRotation.w * quaternion.z) - newWorldRotation.x * quaternion.y;
					w = newWorldRotation.w * quaternion.w - newWorldRotation.x * quaternion.x - newWorldRotation.y * quaternion.y - newWorldRotation.z * quaternion.z;
					z2 = num6;
					y2 = num5;
					x2 = num4;
				}
				global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
				{
					x = x2,
					y = y2,
					z = z2,
					w = w
				}.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				Axis axis = this.axis;
				constrainedObject.localEulerAngles = new global::UnityEngine.Vector3
				{
					x = (((axis & Axis.X) != 0) ? vector2.x : 0f),
					y = (((((uint)axis >> 1) & 1) << 1 != 0) ? vector2.y : 0f),
					z = (((((uint)axis >> 2) & 1) << 2 != 0) ? vector2.z : 0f)
				};
			}
			void ApplySingleTargetFullAxes()
			{
				ApplyRotationIfAboveThreshold(targets[0].rotation);
			}
			void ApplySingleTargetLimitedAxes()
			{
				ApplyRotationLimitedAxes(targets[0].rotation);
			}
			void ApplyTwoTargetFullAxes()
			{
				ApplyRotationIfAboveThreshold(global::UnityEngine.Quaternion.Lerp(targets[0].rotation, targets[1].rotation, normalizedTwoTargetWeight));
			}
			void ApplyTwoTargetLimitedAxes()
			{
				ApplyRotationLimitedAxes(global::UnityEngine.Quaternion.Lerp(targets[0].rotation, targets[1].rotation, normalizedTwoTargetWeight));
			}
			global::UnityEngine.Quaternion BlendMultiTargetRotations()
			{
				global::UnityEngine.Transform[] array3 = targets;
				int num4Local2 = array3.Length;
				float num20;
				float num21;
				float num22;
				float num23;
				if (num4Local2 >= 1)
				{
					long num5Local2 = 0L;
					int num6Local2 = 0;
					float num7 = 0f;
					float num8 = 0f;
					float num9 = 0f;
					float num10 = 0f;
					global::UnityEngine.Quaternion rotation;
					float num11;
					while (true)
					{
						rotation = array3[(nint)num5Local2].rotation;
						num11 = weights[(nint)num5Local2];
						if (num4Local2 == num6Local2 + 1)
						{
							break;
						}
						array3 = targets;
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						ulong num12 = (uint)(num6Local2 + 1);
						int num13 = num6Local2 + 1;
						float num14 = num7 + rotation.x * num11;
						float num15 = num8 + rotation.w * num11;
						float num16 = num9 + rotation.z * num11;
						num10 += rotation.y * num11;
						num9 = num16;
						num8 = num15;
						num7 = num14;
						num6Local2 = num13;
						num5Local2 = (long)num12;
					}
					float num17 = num7 + rotation.x * num11;
					float num18 = num8 + rotation.w * num11;
					float num19 = num9 + rotation.z * num11;
					num20 = num10 + rotation.y * num11;
					num21 = num19;
					num22 = num18;
					num23 = num17;
				}
				else
				{
					num23 = 0f;
					num22 = 0f;
					num21 = 0f;
					num20 = 0f;
				}
				return new global::UnityEngine.Quaternion
				{
					x = num23 * (1f / (float)global::System.Math.Sqrt(num22 * num22 + (num21 * num21 + (num20 * num20 + num23 * num23)))),
					y = num20 * (1f / (float)global::System.Math.Sqrt(num22 * num22 + (num21 * num21 + (num20 * num20 + num23 * num23)))),
					z = num21 * (1f / (float)global::System.Math.Sqrt(num22 * num22 + (num21 * num21 + (num20 * num20 + num23 * num23)))),
					w = num22 * (1f / (float)global::System.Math.Sqrt(num22 * num22 + (num21 * num21 + (num20 * num20 + num23 * num23))))
				};
			}
			global::System.Action GetApplyFunc()
			{
				if (!(constrainedObject == null))
				{
					global::UnityEngine.Transform[] array3 = targets;
					if (array3 != null)
					{
						int num4Local3 = array3.Length;
						if (num4Local3 != 0 && isEnabled)
						{
							if (axis == Axis.All)
							{
								return num4Local3 switch
								{
									1 => (global::System.Action)ApplySingleTargetFullAxes, 
									2 => ApplyTwoTargetFullAxes, 
									_ => ApplyMultiTargetFullAxes, 
								};
							}
							return num4Local3 switch
							{
								1 => (global::System.Action)ApplySingleTargetLimitedAxes, 
								2 => ApplyTwoTargetLimitedAxes, 
								_ => ApplyMultiTargetLimitedAxes, 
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

		public global::System.Collections.Generic.IList<global::UnityEngine.Transform> GetTargets()
		{
			return targets;
		}

		public global::System.Collections.Generic.IList<global::UnityEngine.Transform> FindDependencies()
		{
			return new global::System.Collections.Generic.List<global::UnityEngine.Transform>(targets);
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
