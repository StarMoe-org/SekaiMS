using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class FUnitMayaOrientConstraint : IFUnitConstraint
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

		public enum Mode
		{
			Unity,
			Maya
		}

		public bool isEnabled = true;

		public Axis axis = Axis.All;

		public Mode mode;

		public global::UnityEngine.Transform constrainedObject;

		public global::UnityEngine.Transform[] targets;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float[] weights;

		private bool hasConstrainedObject;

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

		public static FUnitMayaOrientConstraint CreateFromUnityConstraint(global::UnityEngine.Animations.RotationConstraint sourceConstraint)
		{
			if (!(sourceConstraint == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>(sourceConstraint.sourceCount);
				sourceConstraint.GetSources(sources);
				FUnitMayaOrientConstraint fUnitMayaOrientConstraint = new FUnitMayaOrientConstraint();
				fUnitMayaOrientConstraint.isEnabled = sourceConstraint.enabled;
				fUnitMayaOrientConstraint.axis = (Axis)sourceConstraint.rotationAxis;
				fUnitMayaOrientConstraint.constrainedObject = sourceConstraint.transform;
				fUnitMayaOrientConstraint.targets = ConstraintSourceUtilities.GetTargets(sources);
				fUnitMayaOrientConstraint.weights = ConstraintSourceUtilities.GetWeights(sources);
				return fUnitMayaOrientConstraint;
			}
			throw new global::System.ArgumentNullException("sourceConstraint");
		}

		public void ResetWeights()
		{
			int num = targets.Length;
			weights = new float[num];
			if (num < 1)
			{
				return;
			}
			float[] array = weights;
			long num2 = 0L;
			while (true)
			{
				array[(nint)num2] = 1f / (float)num;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		public void Initialize()
		{
			hasConstrainedObject = constrainedObject != null;
		}

		public void Apply()
		{
			if (!isEnabled || !hasConstrainedObject)
			{
				return;
			}
			global::UnityEngine.Transform[] array = targets;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num == 0)
			{
				return;
			}
			float[] array2 = weights;
			if (array2 != null)
			{
				if (array2.Length != num)
				{
					ResetWeights();
				}
			}
			else
			{
				ResetWeights();
			}
			global::UnityEngine.Vector3 position = constrainedObject.position;
			global::UnityEngine.Quaternion rotation = targets[0].rotation;
			if (num == 2)
			{
				float[] array3 = weights;
				if (1u >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Transform transform = targets[1];
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num2 = array3[0];
				float num3 = array3[1];
				Mode mode = this.mode;
				global::UnityEngine.Quaternion rotation2 = transform.rotation;
				global::UnityEngine.Quaternion rotation3;
				float y;
				float num4;
				float num5;
				float num6;
				if (mode == Mode.Maya)
				{
					rotation3 = global::UnityEngine.Quaternion.Slerp(rotation, rotation2, num3 / (num3 + num2));
					float z = rotation3.z;
					float x = rotation3.x;
					float w = rotation3.w;
					y = rotation3.y;
					num4 = w;
					num5 = x;
					num6 = z;
				}
				else
				{
					rotation3 = global::UnityEngine.Quaternion.Lerp(rotation, rotation2, num3 / (num3 + num2));
					float z2 = rotation3.z;
					float x2 = rotation3.x;
					float w2 = rotation3.w;
					y = rotation3.y;
					num4 = w2;
					num5 = x2;
					num6 = z2;
				}
				global::UnityEngine.Transform transform2 = constrainedObject;
				if (this.axis == Axis.All)
				{
					transform2.rotation = rotation3;
				}
				else
				{
					global::UnityEngine.Transform parent = transform2.parent;
					float z3;
					float num7;
					float num8;
					float num9;
					if (parent != null)
					{
						global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(parent.rotation);
						float y2 = quaternion.y;
						float w3 = quaternion.w;
						float x3 = quaternion.x;
						z3 = quaternion.z;
						num7 = x3;
						num8 = w3;
						num9 = y2;
					}
					else
					{
						num7 = global::UnityEngine.Quaternion.identity.x;
						num9 = global::UnityEngine.Quaternion.identity.y;
						z3 = global::UnityEngine.Quaternion.identity.z;
						num8 = global::UnityEngine.Quaternion.identity.w;
					}
					if (this.mode == Mode.Maya)
					{
						global::UnityEngine.Vector3 vector = MayaEulerAngles.QuaternionToMayaEuler(new global::UnityEngine.Quaternion
						{
							x = num6 * num9 + (num5 * num8 + num4 * num7) - y * z3,
							y = num5 * z3 + (y * num8 + num4 * num9) - num6 * num7,
							z = y * num7 + (num6 * num8 + num4 * z3) - num5 * num9,
							w = num4 * num8 - num5 * num7 - y * num9 - num6 * z3
						});
						Axis axis = this.axis;
						constrainedObject.localRotation = MayaEulerAngles.MayaEulerToQuaternion(new global::UnityEngine.Vector3
						{
							x = (((axis & Axis.X) != 0) ? vector.x : 0f),
							y = (((((uint)axis >> 1) & 1) << 1 != 0) ? vector.y : 0f),
							z = (((((uint)axis >> 2) & 1) << 2 != 0) ? vector.z : 0f)
						});
					}
					else
					{
						global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Quaternion
						{
							x = num6 * num9 + (num5 * num8 + num4 * num7) - y * z3,
							y = num5 * z3 + (y * num8 + num4 * num9) - num6 * num7,
							z = y * num7 + (num6 * num8 + num4 * z3) - num5 * num9,
							w = num4 * num8 - num5 * num7 - y * num9 - num6 * z3
						}.eulerAngles;
						global::UnityEngine.Vector3 vector3 = vector2;
						global::UnityEngine.Transform transform3 = constrainedObject;
						Axis axis2 = this.axis;
						transform3.localEulerAngles = new global::UnityEngine.Vector3
						{
							x = (((axis2 & Axis.X) != 0) ? vector3.x : 0f),
							y = (((((uint)axis2 >> 1) & 1) << 1 != 0) ? vector3.y : 0f),
							z = (((((uint)axis2 >> 2) & 1) << 2 != 0) ? vector3.z : 0f)
						};
					}
				}
				constrainedObject.position = position;
			}
			else
			{
				global::UnityEngine.Debug.LogError(constrainedObject.name + " : Too many targets, only 1 or 2 supported");
			}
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
	}
}
