using System.Collections.Generic;

namespace FUnit.ConstraintControllerExtensions
{
	public static class ConstraintUtilities
	{
		public static int GetTotalConstraintCount(this global::FUnit.ConstraintController controller)
		{
			if (controller == null)
			{
				return 0;
			}
			int num = CountNonNulls<global::FUnit.FUnitAimConstraint>(controller.aimConstraints);
			return CountNonNulls<global::FUnit.FUnitOrientConstraint>(controller.orientConstraints) + num + CountNonNulls<global::FUnit.FUnitPointConstraint>(controller.pointConstraints);
			static int CountNonNulls<T>(T[] items) where T : class
			{
				if (items == null)
				{
					return 0;
				}
				int num2 = items.Length;
				if (num2 >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					T val;
					while (true)
					{
						val = items[(nint)num3];
						if (num3 + 1L >= num2)
						{
							break;
						}
						long num5 = num3 + 1L;
						num4 = ((val != null) ? (num4 + 1) : num4);
						num3 = num5;
					}
					return (val != null) ? (num4 + 1) : num4;
				}
				return 0;
			}
		}

		public static global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint> GetAllConstraints(this global::FUnit.ConstraintController controller)
		{
			global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint> list;
			if (controller == null)
			{
				list = new global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint>();
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::FUnit.IFUnitConstraint>(controller.GetTotalConstraintCount());
				AddNonNulls<global::FUnit.IFUnitConstraint>(list, controller.pointConstraints);
				AddNonNulls<global::FUnit.IFUnitConstraint>(list, controller.orientConstraints);
				AddNonNulls<global::FUnit.IFUnitConstraint>(list, controller.aimConstraints);
			}
			return list;
			static void AddNonNulls<T>(global::System.Collections.Generic.List<T> list2, T[] newItems) where T : class
			{
				if (newItems != null && newItems.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						T val = newItems[(nint)num];
						if (val != null)
						{
							list2.Add(val);
						}
						if (num + 1L >= newItems.Length)
						{
							break;
						}
						num++;
					}
				}
			}
		}
	}
}
