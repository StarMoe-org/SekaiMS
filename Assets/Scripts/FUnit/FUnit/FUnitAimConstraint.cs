using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class FUnitAimConstraint : IFUnitConstraint
	{
		public enum WorldUpType
		{
			SceneUp,
			ObjectUp,
			ObjectRotation,
			Vector,
			None
		}

		[global::UnityEngine.TooltipAttribute("オンかオフになっているか")]
		public bool isEnabled = true;

		[global::UnityEngine.TooltipAttribute("コンストレインされたオブジェクト")]
		public global::UnityEngine.Transform constrainedObject;

		[global::UnityEngine.HeaderAttribute("Targets")]
		[global::UnityEngine.TooltipAttribute("コンストレイン先のターゲット群")]
		public global::UnityEngine.Transform[] targets;

		[global::UnityEngine.TooltipAttribute("ターゲットのウェイト値。targetsと同じ数が必要")]
		public float[] targetWeights;

		[global::UnityEngine.HeaderAttribute("Aim parameters")]
		public global::UnityEngine.Vector3 aimVector = global::UnityEngine.Vector3.right;

		public global::UnityEngine.Vector3 upVector = global::UnityEngine.Vector3.up;

		public WorldUpType worldUpType;

		public global::UnityEngine.Transform worldUpObject;

		public global::UnityEngine.Vector3 worldUpVector = global::UnityEngine.Vector3.up;

		[global::UnityEngine.HeaderAttribute("Automatically Generated")]
		[global::UnityEngine.ContextMenuItemAttribute("Compute offset rotation", "ComputeOffsetRotation")]
		public global::UnityEngine.Quaternion offsetRotation;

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

		public static WorldUpType UnityWorldUpTypeToWorldUpType(global::UnityEngine.Animations.AimConstraint.WorldUpType sourceType)
		{
			return (WorldUpType)(((uint)sourceType >= 4u) ? global::UnityEngine.Animations.AimConstraint.WorldUpType.None : sourceType);
		}

		public static FUnitAimConstraint CreateFromUnityConstraint(global::UnityEngine.Animations.AimConstraint sourceConstraint)
		{
			if (!(sourceConstraint == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> sources = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>(sourceConstraint.sourceCount);
				sourceConstraint.GetSources(sources);
				FUnitAimConstraint fUnitAimConstraint = new FUnitAimConstraint();
				fUnitAimConstraint.isEnabled = sourceConstraint.enabled;
				fUnitAimConstraint.constrainedObject = sourceConstraint.transform;
				fUnitAimConstraint.targets = ConstraintSourceUtilities.GetTargets(sources);
				fUnitAimConstraint.targetWeights = ConstraintSourceUtilities.GetWeights(sources);
				fUnitAimConstraint.aimVector = sourceConstraint.aimVector;
				fUnitAimConstraint.upVector = sourceConstraint.upVector;
				global::UnityEngine.Animations.AimConstraint.WorldUpType worldUpType = sourceConstraint.worldUpType;
				fUnitAimConstraint.worldUpType = (WorldUpType)(((uint)worldUpType >= 4u) ? global::UnityEngine.Animations.AimConstraint.WorldUpType.None : worldUpType);
				fUnitAimConstraint.worldUpObject = sourceConstraint.worldUpObject;
				fUnitAimConstraint.worldUpVector = sourceConstraint.worldUpVector;
				fUnitAimConstraint.ComputeOffsetRotation();
				return fUnitAimConstraint;
			}
			throw new global::System.ArgumentNullException("sourceConstraint");
		}

		public void ComputeOffsetRotation()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::UnityEngine.Debug.LogWarning("FUnitAimConstraint.ComputeOffsetRotation should not be called during play mode");
				return;
			}
			Initialize();
			global::UnityEngine.Quaternion localRotation = constrainedObject.localRotation;
			global::UnityEngine.Quaternion rotation = ComputeAimRotation();
			global::UnityEngine.Transform parent = constrainedObject.parent;
			float z;
			float num;
			float num2;
			float num3;
			if (parent != null)
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(parent.rotation);
				float x = quaternion.x;
				float y = quaternion.y;
				float w = quaternion.w;
				z = quaternion.z;
				num = w;
				num2 = y;
				num3 = x;
			}
			else
			{
				num3 = global::UnityEngine.Quaternion.identity.x;
				num2 = global::UnityEngine.Quaternion.identity.y;
				z = global::UnityEngine.Quaternion.identity.z;
				num = global::UnityEngine.Quaternion.identity.w;
			}
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(rotation);
			offsetRotation = new global::UnityEngine.Quaternion
			{
				x = localRotation.z * (num3 * quaternion2.z + (num2 * quaternion2.w + num * quaternion2.y) - z * quaternion2.x) + (localRotation.x * (num * quaternion2.w - num3 * quaternion2.x - num2 * quaternion2.y - z * quaternion2.z) + localRotation.w * (z * quaternion2.y + (num3 * quaternion2.w + num * quaternion2.x) - num2 * quaternion2.z)) - localRotation.y * (num2 * quaternion2.x + (z * quaternion2.w + num * quaternion2.z) - num3 * quaternion2.y),
				y = localRotation.x * (num2 * quaternion2.x + (z * quaternion2.w + num * quaternion2.z) - num3 * quaternion2.y) + (localRotation.y * (num * quaternion2.w - num3 * quaternion2.x - num2 * quaternion2.y - z * quaternion2.z) + localRotation.w * (num3 * quaternion2.z + (num2 * quaternion2.w + num * quaternion2.y) - z * quaternion2.x)) - localRotation.z * (z * quaternion2.y + (num3 * quaternion2.w + num * quaternion2.x) - num2 * quaternion2.z),
				z = localRotation.y * (z * quaternion2.y + (num3 * quaternion2.w + num * quaternion2.x) - num2 * quaternion2.z) + (localRotation.z * (num * quaternion2.w - num3 * quaternion2.x - num2 * quaternion2.y - z * quaternion2.z) + localRotation.w * (num2 * quaternion2.x + (z * quaternion2.w + num * quaternion2.z) - num3 * quaternion2.y)) - localRotation.x * (num3 * quaternion2.z + (num2 * quaternion2.w + num * quaternion2.y) - z * quaternion2.x),
				w = localRotation.w * (num * quaternion2.w - num3 * quaternion2.x - num2 * quaternion2.y - z * quaternion2.z) - localRotation.x * (z * quaternion2.y + (num3 * quaternion2.w + num * quaternion2.x) - num2 * quaternion2.z) - localRotation.y * (num3 * quaternion2.z + (num2 * quaternion2.w + num * quaternion2.y) - z * quaternion2.x) - localRotation.z * (num2 * quaternion2.x + (z * quaternion2.w + num * quaternion2.z) - num3 * quaternion2.y)
			};
		}

		public void Initialize()
		{
			global::UnityEngine.Transform[] array = targets;
			if (array == null)
			{
				targets = global::System.Array.Empty<global::UnityEngine.Transform>();
				array = targets;
			}
			int num = array.Length;
			float[] array2 = targetWeights;
			if (array2 != null && array2.Length == num)
			{
				return;
			}
			targetWeights = new float[num];
			float num2;
			float[] array3;
			long num3;
			if (num < 2)
			{
				if (num != 1)
				{
					return;
				}
				num2 = 1f;
				array3 = targetWeights;
				num3 = 0L;
			}
			else
			{
				num2 = 1f / (float)num;
				array3 = targetWeights;
				num3 = 0L;
			}
			while (true)
			{
				array3[(nint)num3] = num2;
				if ((uint)num == num3 + 1L)
				{
					break;
				}
				num3++;
			}
		}

		public void Apply()
		{
			constrainedObject.rotation = ComputeAimRotation();
			global::UnityEngine.Transform transform = constrainedObject;
			global::UnityEngine.Quaternion localRotation = transform.localRotation;
			float x = offsetRotation.x;
			float y = offsetRotation.y;
			float z = offsetRotation.z;
			float w = offsetRotation.w;
			transform.localRotation = new global::UnityEngine.Quaternion
			{
				x = localRotation.y * z + (localRotation.w * x + localRotation.x * w) - localRotation.z * y,
				y = localRotation.z * x + (localRotation.w * y + localRotation.y * w) - localRotation.x * z,
				z = localRotation.x * y + (localRotation.w * z + localRotation.z * w) - localRotation.y * x,
				w = localRotation.w * w - localRotation.x * x - localRotation.y * y - localRotation.z * z
			};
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
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			if (constrainedObject != null)
			{
				FindDependencies(controller: constrainedObject.root.GetComponentInChildren<ConstraintController>(includeInactive: true), rootItem: constrainedObject, aimConstraint: this, dependencies: list);
			}
			return list;
		}

		private static void FindDependencies(global::UnityEngine.Transform rootItem, ConstraintController controller, FUnitAimConstraint aimConstraint, global::System.Collections.Generic.List<global::UnityEngine.Transform> dependencies)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			list.Add(aimConstraint.constrainedObject.parent);
			list.Add(aimConstraint.worldUpObject);
			list.AddRange(aimConstraint.targets);
			foreach (global::UnityEngine.Transform item in FilterDependents(list, rootItem, dependencies))
			{
				FindDependencies(rootItem, controller, item, dependencies);
			}
			static global::System.Collections.Generic.IList<global::UnityEngine.Transform> FilterDependents(global::System.Collections.Generic.IList<global::UnityEngine.Transform> rawDependents, UnityEngine.Object root, global::System.Collections.Generic.List<global::UnityEngine.Transform> list3)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(rawDependents.Count);
				int count = rawDependents.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::UnityEngine.Transform transform = rawDependents[num];
						if (!(transform == null) && !(transform == root) && !list3.Contains(transform))
						{
							list2.Add(transform);
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					return list2;
				}
				return list2;
			}
		}

		private static void FindDependencies(global::UnityEngine.Transform rootItem, ConstraintController controller, global::UnityEngine.Transform transform, global::System.Collections.Generic.List<global::UnityEngine.Transform> dependencies)
		{
			if (transform == null)
			{
				return;
			}
			if (transform != rootItem)
			{
				if (dependencies.Contains(transform))
				{
					return;
				}
				dependencies.Add(transform);
				FindDependencies(rootItem, controller, transform.parent, dependencies);
			}
			if (controller == null)
			{
				return;
			}
			FUnitAimConstraint[] aimConstraints = controller.aimConstraints;
			if (aimConstraints == null || aimConstraints.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				FUnitAimConstraint fUnitAimConstraint = aimConstraints[(nint)num];
				if (!(fUnitAimConstraint.constrainedObject != transform))
				{
					FindDependencies(rootItem, controller, fUnitAimConstraint, dependencies);
				}
				if (num2 + 1 >= aimConstraints.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private global::UnityEngine.Quaternion ComputeAimRotation()
		{
			int num = targets.Length;
			float num14;
			float num15;
			float num16;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float num7;
				global::UnityEngine.Vector3 position;
				while (true)
				{
					float[] array = targetWeights;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Transform transform = targets[(nint)num3];
					if (transform is null)
					{
						throw new global::System.NullReferenceException();
					}
					num7 = array[(nint)num3];
					position = transform.position;
					if (num == num2 + 1)
					{
						break;
					}
					int num8 = num2 + 1;
					ulong num9 = (uint)(num2 + 1);
					float num10 = num4 + num7 * position.x;
					float num11 = num5 + num7 * position.z;
					num6 += num7 * position.y;
					num5 = num11;
					num4 = num10;
					num3 = (long)num9;
					num2 = num8;
				}
				float num12 = num4 + num7 * position.x;
				float num13 = num5 + num7 * position.z;
				num14 = num6 + num7 * position.y;
				num15 = num13;
				num16 = num12;
			}
			else
			{
				num16 = 0f;
				num15 = 0f;
				num14 = 0f;
			}
			global::UnityEngine.Vector3 position2 = constrainedObject.position;
			WorldUpType worldUpType = this.worldUpType;
			global::UnityEngine.Quaternion quaternion;
			if ((uint)worldUpType <= 3u)
			{
				float x;
				float y;
				float z;
				switch (worldUpType)
				{
				case WorldUpType.Vector:
					x = worldUpVector.x;
					y = worldUpVector.y;
					z = worldUpVector.z;
					break;
				case WorldUpType.ObjectRotation:
				{
					global::UnityEngine.Vector3 up = worldUpObject.up;
					float x2 = up.x;
					float y2 = up.y;
					z = up.z;
					y = y2;
					x = x2;
					break;
				}
				case WorldUpType.ObjectUp:
				{
					global::UnityEngine.Vector3 position3 = worldUpObject.position;
					float num17 = (position3.x - position2.x) * (1f / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y))));
					float num18 = (position3.y - position2.y) * (1f / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y))));
					z = (position3.z - position2.z) * (1f / (float)global::System.Math.Sqrt((position3.z - position2.z) * (position3.z - position2.z) + ((position3.x - position2.x) * (position3.x - position2.x) + (position3.y - position2.y) * (position3.y - position2.y))));
					y = num18;
					x = num17;
					break;
				}
				default:
					x = 0f;
					y = 1f;
					z = 0f;
					break;
				}
				quaternion = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = (num16 - position2.x) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y)))),
					y = (num14 - position2.y) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y)))),
					z = (num15 - position2.z) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y))))
				}, new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
			}
			else
			{
				quaternion = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = (num16 - position2.x) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y)))),
					y = (num14 - position2.y) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y)))),
					z = (num15 - position2.z) * (1f / (float)global::System.Math.Sqrt((num15 - position2.z) * (num15 - position2.z) + ((num16 - position2.x) * (num16 - position2.x) + (num14 - position2.y) * (num14 - position2.y))))
				});
			}
			global::UnityEngine.Vector3 vector = quaternion * aimVector;
			global::UnityEngine.Vector3 vector2 = quaternion * upVector;
			return global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = vector.x * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
				y = vector.y * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
				z = vector.z * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
			}, new global::UnityEngine.Vector3
			{
				x = vector2.x * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))),
				y = vector2.y * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))),
				z = vector2.z * (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)))
			});
		}
	}
}
