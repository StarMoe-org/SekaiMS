using System;
using System.Collections.Generic;
using System.Linq;
using FUnit.GameObjectExtensions;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit
{
	public class UnityConstraintRecords : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class ConstraintSourceRecord
		{
			public global::UnityEngine.Transform sourceTransform;

			public float weight;
		}

		[global::System.SerializableAttribute]
		public class RotationConstraintInfo
		{
			public string name;

			public global::UnityEngine.Quaternion localRotation;

			public bool constraintActive;

			public global::UnityEngine.Vector3 rotationAtRest;

			public global::UnityEngine.Animations.Axis rotationAxis;

			public global::UnityEngine.Vector3 rotationOffset;

			public float weight;

			public ConstraintSourceRecord[] sources;

			public static RotationConstraintInfo FromConstraint(global::UnityEngine.Animations.RotationConstraint constraint)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> source = new global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource>();
				constraint.GetSources(source);
				RotationConstraintInfo rotationConstraintInfo = new RotationConstraintInfo();
				rotationConstraintInfo.name = constraint.name;
				rotationConstraintInfo.localRotation = constraint.transform.localRotation;
				rotationConstraintInfo.constraintActive = constraint.constraintActive;
				rotationConstraintInfo.rotationAtRest = constraint.rotationAtRest;
				rotationConstraintInfo.rotationAxis = constraint.rotationAxis;
				rotationConstraintInfo.rotationOffset = constraint.rotationOffset;
				rotationConstraintInfo.weight = constraint.weight;
				rotationConstraintInfo.sources = source.Select((global::UnityEngine.Animations.ConstraintSource constraintSource2) =>
				{
					ConstraintSourceRecord constraintSourceRecord = new ConstraintSourceRecord();
					global::UnityEngine.Animations.ConstraintSource constraintSource = constraintSource2;
					constraintSourceRecord.sourceTransform = constraintSource.sourceTransform;
					constraintSourceRecord.weight = constraintSource.weight;
					return constraintSourceRecord;
				}).ToArray();
				return rotationConstraintInfo;
			}

			public global::UnityEngine.Animations.RotationConstraint CreateConstraint(global::UnityEngine.GameObject gameObject)
			{
				global::UnityEngine.Animations.RotationConstraint rotationConstraint;
				if (gameObject == null)
				{
					rotationConstraint = null;
				}
				else
				{
					gameObject.transform.localRotation = localRotation;
					rotationConstraint = gameObject.AddComponent<global::UnityEngine.Animations.RotationConstraint>();
					rotationConstraint.constraintActive = false;
					rotationConstraint.rotationAtRest = rotationAtRest;
					rotationConstraint.rotationAxis = rotationAxis;
					rotationConstraint.rotationOffset = rotationOffset;
					rotationConstraint.weight = weight;
					rotationConstraint.SetSources(sources.Select((ConstraintSourceRecord source) =>
					{
						global::UnityEngine.Transform sourceTransform = source.sourceTransform;
						return new global::UnityEngine.Animations.ConstraintSource
						{
							sourceTransform = sourceTransform,
							weight = source.weight
						};
					}).ToList());
					rotationConstraint.locked = true;
					rotationConstraint.constraintActive = constraintActive;
				}
				return rotationConstraint;
			}
		}

		public RotationConstraintInfo[] rotationConstraints;

		[global::UnityEngine.ContextMenu("コンストレイントを作成")]
		public void BuildConstraints()
		{
			RotationConstraintInfo[] array = rotationConstraints;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RotationConstraintInfo rotationConstraintInfo = array[(nint)num];
				global::UnityEngine.Transform transform = gameObject.FindChildByName(rotationConstraintInfo.name);
				if (transform != null)
				{
					global::UnityEngine.Animations.RotationConstraint rotationConstraint = rotationConstraintInfo.CreateConstraint(transform.gameObject);
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
