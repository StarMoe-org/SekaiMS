using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class ConstraintController : global::UnityEngine.MonoBehaviour
	{
		public FUnitPointConstraint[] pointConstraints;

		public FUnitOrientConstraint[] orientConstraints;

		public FUnitAimConstraint[] aimConstraints;

		private IFUnitConstraint[] constraints;

		private bool isInitialized;

		public void UpdateConstraints()
		{
			IFUnitConstraint[] array = constraints;
			if (array == null || !isInitialized || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				IFUnitConstraint iFUnitConstraint = array[(nint)num];
				if (iFUnitConstraint.Enabled)
				{
					iFUnitConstraint.Apply();
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public bool IsObjectConstrained(global::UnityEngine.Transform objectToFind)
		{
			FUnitPointConstraint[] array = pointConstraints;
			if (array == null || !global::System.Array.Exists(array, (FUnitPointConstraint item) => item.constrainedObject == objectToFind))
			{
				FUnitOrientConstraint[] array2 = orientConstraints;
				if (array2 != null && global::System.Array.Exists(array2, (FUnitOrientConstraint item) => item.constrainedObject == objectToFind))
				{
					return true;
				}
				FUnitAimConstraint[] array3 = aimConstraints;
				if (array3 != null)
				{
					return global::System.Array.Exists(array3, (FUnitAimConstraint item) => item.constrainedObject == objectToFind);
				}
				return false;
			}
			return true;
		}

		public void CacheConstraints()
		{
			if (pointConstraints == null)
			{
				pointConstraints = global::System.Array.Empty<FUnitPointConstraint>();
			}
			if (aimConstraints == null)
			{
				aimConstraints = global::System.Array.Empty<FUnitAimConstraint>();
			}
			FUnitOrientConstraint[] array = orientConstraints;
			if (array == null)
			{
				orientConstraints = global::System.Array.Empty<FUnitOrientConstraint>();
				array = orientConstraints;
			}
			constraints = BuildSortedConstraintList(pointConstraints, aimConstraints, array, gameObject);
			static void AddValidConstraints<T>(global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint> outputConstraints, T[] inputConstraints, global::UnityEngine.GameObject owner, string messageLabel) where T : IFUnitConstraint
			{
				int num = inputConstraints.Length;
				if (num < 1)
				{
					return;
				}
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					T val = inputConstraints[(nint)num2];
					if (val.IsValid())
					{
						outputConstraints.Add(val);
					}
					else
					{
						LogInvalidConstraintError(owner, messageLabel, num3);
					}
					if (num3 + 1 == num)
					{
						return;
					}
					if ((uint)(num3 + 1) >= (uint)inputConstraints.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			static IFUnitConstraint[] BuildSortedConstraintList(FUnitPointConstraint[] pointConstraints, FUnitAimConstraint[] aimConstraints, FUnitOrientConstraint[] orientConstraints, global::UnityEngine.GameObject gameObject)
			{
				if (pointConstraints == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (aimConstraints == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (orientConstraints == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num = pointConstraints.Length;
				global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint> list = new global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint>(aimConstraints.Length + num + orientConstraints.Length);
				AddValidConstraints<FUnitPointConstraint>(list, pointConstraints, gameObject, "pointConstraints");
				AddValidConstraints<FUnitAimConstraint>(list, aimConstraints, gameObject, "aimConstraints");
				AddValidConstraints<FUnitOrientConstraint>(list, orientConstraints, gameObject, "orientConstraints");
				return ConstraintDependencyResolver.ResolveConstraints(list);
			}
		}

		public static void LogInvalidConstraintError(global::UnityEngine.GameObject owner, string messageLabel, int constraintIndex)
		{
			global::UnityEngine.Debug.LogError("<b>" + owner.name + "</b> の <b>" + messageLabel + "</b>に<b>無効なコンストレイント</b>があります" + $"（<b>番号： {constraintIndex}</b>）", owner);
		}

		public void InitializeConstraints(bool forceReinitialize = false)
		{
			if (isInitialized && !forceReinitialize)
			{
				return;
			}
			CacheConstraints();
			IFUnitConstraint[] array = constraints;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].Initialize();
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				isInitialized = true;
			}
			else
			{
				isInitialized = true;
			}
		}

		private void Start()
		{
			InitializeConstraints();
		}
	}
}
