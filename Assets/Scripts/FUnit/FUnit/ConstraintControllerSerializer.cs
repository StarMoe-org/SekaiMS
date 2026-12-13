using System;
using System.Collections.Generic;
using System.Linq;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class ConstraintControllerSerializer
	{
		[global::System.SerializableAttribute]
		public class PointConstraintSerializer
		{
			public bool isEnabled;

			public string constrainedObject;

			public string[] targets;

			public float[] weights;

			public static PointConstraintSerializer CreateFromConstraint(FUnitPointConstraint constraint)
			{
				PointConstraintSerializer pointConstraintSerializer = new PointConstraintSerializer();
				pointConstraintSerializer.isEnabled = constraint.isEnabled;
				pointConstraintSerializer.constrainedObject = GetObjectName(constraint.constrainedObject);
				pointConstraintSerializer.targets = GetObjectNames(constraint.targets);
				pointConstraintSerializer.weights = GetArray(constraint.weights);
				return pointConstraintSerializer;
			}

			public FUnitPointConstraint BuildConstraint(global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.Transform transform = rootObject.FindChildByName(constrainedObject);
				global::UnityEngine.Transform[] source = targets.Select((string targetName) => rootObject.FindChildByName(targetName)).ToArray();
				FUnitPointConstraint fUnitPointConstraint;
				if (transform == null)
				{
					fUnitPointConstraint = null;
				}
				else if (source.Any((global::UnityEngine.Transform target) => target == null))
				{
					fUnitPointConstraint = null;
				}
				else
				{
					fUnitPointConstraint = new FUnitPointConstraint();
					fUnitPointConstraint.isEnabled = isEnabled;
					fUnitPointConstraint.constrainedObject = transform;
					fUnitPointConstraint.targets = source;
					fUnitPointConstraint.weights = weights;
				}
				return fUnitPointConstraint;
			}
		}

		[global::System.SerializableAttribute]
		public class OrientConstraintSerializer
		{
			public bool isEnabled;

			public FUnitOrientConstraint.Axis axis;

			public string constrainedObject;

			public string[] targets;

			public float[] weights;

			public static OrientConstraintSerializer CreateFromConstraint(FUnitOrientConstraint constraint)
			{
				OrientConstraintSerializer orientConstraintSerializer = new OrientConstraintSerializer();
				orientConstraintSerializer.isEnabled = constraint.isEnabled;
				orientConstraintSerializer.axis = constraint.axis;
				orientConstraintSerializer.constrainedObject = GetObjectName(constraint.constrainedObject);
				orientConstraintSerializer.targets = GetObjectNames(constraint.targets);
				orientConstraintSerializer.weights = GetArray(constraint.weights);
				return orientConstraintSerializer;
			}

			public FUnitOrientConstraint BuildConstraint(global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.Transform transform = rootObject.FindChildByName(constrainedObject);
				global::UnityEngine.Transform[] source = targets.Select((string targetName) => rootObject.FindChildByName(targetName)).ToArray();
				FUnitOrientConstraint fUnitOrientConstraint;
				if (transform == null)
				{
					fUnitOrientConstraint = null;
				}
				else if (source.Any((global::UnityEngine.Transform target) => target == null))
				{
					fUnitOrientConstraint = null;
				}
				else
				{
					fUnitOrientConstraint = new FUnitOrientConstraint();
					fUnitOrientConstraint.isEnabled = isEnabled;
					fUnitOrientConstraint.axis = axis;
					fUnitOrientConstraint.constrainedObject = transform;
					fUnitOrientConstraint.targets = source;
					fUnitOrientConstraint.weights = weights;
				}
				return fUnitOrientConstraint;
			}
		}

		[global::System.SerializableAttribute]
		public class AimConstraintSerializer
		{
			public bool isEnabled;

			public string constrainedObject;

			public string[] targets;

			public float[] targetWeights;

			public global::UnityEngine.Vector3 aimVector;

			public global::UnityEngine.Vector3 upVector;

			public FUnitAimConstraint.WorldUpType worldUpType;

			public string worldUpObject;

			public global::UnityEngine.Vector3 worldUpVector;

			public global::UnityEngine.Quaternion offsetRotation;

			public static AimConstraintSerializer CreateFromConstraint(FUnitAimConstraint constraint)
			{
				AimConstraintSerializer aimConstraintSerializer = new AimConstraintSerializer();
				aimConstraintSerializer.isEnabled = constraint.isEnabled;
				aimConstraintSerializer.constrainedObject = GetObjectName(constraint.constrainedObject);
				aimConstraintSerializer.targets = GetObjectNames(constraint.targets);
				aimConstraintSerializer.targetWeights = GetArray(constraint.targetWeights);
				aimConstraintSerializer.aimVector = constraint.aimVector;
				aimConstraintSerializer.upVector = constraint.upVector;
				aimConstraintSerializer.worldUpType = constraint.worldUpType;
				aimConstraintSerializer.worldUpObject = GetObjectName(constraint.worldUpObject);
				aimConstraintSerializer.worldUpVector = constraint.worldUpVector;
				aimConstraintSerializer.offsetRotation = constraint.offsetRotation;
				return aimConstraintSerializer;
			}

			public FUnitAimConstraint BuildConstraint(global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.Transform transform = rootObject.FindChildByName(constrainedObject);
				global::UnityEngine.Transform[] source = targets.Select((string targetName) => rootObject.FindChildByName(targetName)).ToArray();
				FUnitAimConstraint fUnitAimConstraint;
				if (transform == null)
				{
					fUnitAimConstraint = null;
				}
				else if (source.Any((global::UnityEngine.Transform target) => target == null))
				{
					fUnitAimConstraint = null;
				}
				else
				{
					fUnitAimConstraint = new FUnitAimConstraint();
					fUnitAimConstraint.isEnabled = isEnabled;
					fUnitAimConstraint.constrainedObject = transform;
					fUnitAimConstraint.targets = source;
					fUnitAimConstraint.targetWeights = targetWeights;
					fUnitAimConstraint.aimVector = aimVector;
					fUnitAimConstraint.upVector = upVector;
					fUnitAimConstraint.worldUpType = worldUpType;
					fUnitAimConstraint.worldUpObject = rootObject.FindChildByName(worldUpObject);
					fUnitAimConstraint.worldUpVector = worldUpVector;
					fUnitAimConstraint.offsetRotation = offsetRotation;
				}
				return fUnitAimConstraint;
			}
		}

		public const string IdentifierToken = "FU_Constraints";

		public const int SupportedVersion = 1;

		public string identifier = "FU_Constraints";

		public int version = 1;

		public PointConstraintSerializer[] pointConstraints;

		public OrientConstraintSerializer[] orientConstraints;

		public AimConstraintSerializer[] aimConstraints;

		public static ConstraintControllerSerializer CreateFromController(ConstraintController controller)
		{
			ConstraintControllerSerializer constraintControllerSerializer;
			if (controller == null)
			{
				constraintControllerSerializer = null;
			}
			else
			{
				constraintControllerSerializer = new ConstraintControllerSerializer();
				constraintControllerSerializer.identifier = "FU_Constraints";
				constraintControllerSerializer.version = 1;
				FUnitOrientConstraint[] array = controller.orientConstraints;
				constraintControllerSerializer.orientConstraints = ((array == null) ? global::System.Array.Empty<OrientConstraintSerializer>() : array.Select(OrientConstraintSerializer.CreateFromConstraint).ToArray());
				FUnitAimConstraint[] array2 = controller.aimConstraints;
				constraintControllerSerializer.aimConstraints = ((array2 == null) ? global::System.Array.Empty<AimConstraintSerializer>() : array2.Select(AimConstraintSerializer.CreateFromConstraint).ToArray());
			}
			return constraintControllerSerializer;
		}

		public bool VerifyHeader()
		{
			if (!(identifier != "FU_Constraints"))
			{
				int num = version;
				if (num == 1)
				{
					return true;
				}
				global::UnityEngine.Debug.LogError($"versionが無効です: {num}\n（正しくは{1}）");
				return false;
			}
			global::UnityEngine.Debug.LogError("identifierが無効です: " + identifier + "\n（正しくはFU_Constraints）");
			return false;
		}

		public ConstraintController BuildController(global::UnityEngine.GameObject rootObject)
		{
			ConstraintController constraintController;
			if (VerifyHeader())
			{
				FUnitPointConstraint[] array = pointConstraints.Select((PointConstraintSerializer pointConstraint) => pointConstraint.BuildConstraint(rootObject)).ToArray();
				FUnitOrientConstraint[] array2 = orientConstraints.Select((OrientConstraintSerializer orientConstraint) => orientConstraint.BuildConstraint(rootObject)).ToArray();
				FUnitAimConstraint[] array3 = aimConstraints.Select((AimConstraintSerializer aimConstraint) => aimConstraint.BuildConstraint(rootObject)).ToArray();
				ConstraintController[] components = rootObject.GetComponents<ConstraintController>();
				if (components.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						UnityEngine.Object.Destroy(components[(nint)num]);
						if (num + 1L >= components.Length)
						{
							break;
						}
						num++;
					}
				}
				int num2 = array.Length;
				if (array2.Length + num2 + array3.Length == 0)
				{
					constraintController = null;
				}
				else
				{
					constraintController = rootObject.AddComponent<ConstraintController>();
					constraintController.pointConstraints = array;
					constraintController.aimConstraints = array3;
					constraintController.orientConstraints = array2;
				}
			}
			else
			{
				constraintController = null;
			}
			return constraintController;
		}

		public bool RebuildController(ConstraintController controller)
		{
			if (!(controller == null))
			{
				if (!VerifyHeader())
				{
					return false;
				}
				global::UnityEngine.GameObject rootObject = controller.gameObject;
				FUnitPointConstraint[] array = pointConstraints.Select((PointConstraintSerializer pointConstraint) => pointConstraint.BuildConstraint(rootObject)).ToArray();
				FUnitOrientConstraint[] array2 = orientConstraints.Select((OrientConstraintSerializer orientConstraint) => orientConstraint.BuildConstraint(rootObject)).ToArray();
				FUnitAimConstraint[] array3 = aimConstraints.Select((AimConstraintSerializer aimConstraint) => aimConstraint.BuildConstraint(rootObject)).ToArray();
				controller.pointConstraints = array;
				controller.aimConstraints = array3;
				controller.orientConstraints = array2;
				return true;
			}
			return false;
		}

		private static string GetObjectName(UnityEngine.Object target)
		{
			if (target != null)
			{
				return target.name;
			}
			return "";
		}

		private static string[] GetObjectNames<T>(global::System.Collections.Generic.IList<T> targets) where T : UnityEngine.Object
		{
			if (targets != null)
			{
				return targets.Select(GetObjectName).ToArray();
			}
			return global::System.Array.Empty<string>();
		}

		private static T[] GetArray<T>(global::System.Collections.Generic.IList<T> items)
		{
			if (items != null)
			{
				return items.ToArray();
			}
			return global::System.Array.Empty<T>();
		}
	}
}
