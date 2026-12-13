using System;
using System.Runtime.CompilerServices;

namespace XLua
{
	public static class HotfixDelegateBridge
	{
		public static bool xlua_get_hotfix_flag(int idx)
		{
			if (DelegateBridge.DelegateBridgeList.Length > idx)
			{
				return DelegateBridge.DelegateBridgeList[idx] != null;
			}
			return false;
		}

		public static DelegateBridge Get(int idx)
		{
			return DelegateBridge.DelegateBridgeList[idx];
		}

		public static void Set(int idx, DelegateBridge val)
		{
			if (DelegateBridge.DelegateBridgeList.Length <= idx)
			{
				DelegateBridge[] array = new DelegateBridge[idx + 1];
				long num = 0L;
				while (true)
				{
					int num2 = DelegateBridge.DelegateBridgeList.Length;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DelegateBridge).TypeHandle);
					if (num >= num2)
					{
						break;
					}
					DelegateBridge[] delegateBridgeList = DelegateBridge.DelegateBridgeList;
					if ((uint)num >= (uint)delegateBridgeList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					DelegateBridge delegateBridge = delegateBridgeList[(nint)num];
					if (delegateBridge == null || delegateBridge is DelegateBridge)
					{
						array[(nint)num] = delegateBridge;
						num++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				DelegateBridge.DelegateBridgeList = array;
			}
			DelegateBridge[] delegateBridgeList2 = DelegateBridge.DelegateBridgeList;
			if (delegateBridgeList2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (val != null)
			{
				if (((!delegateBridgeList2.GetType().GetElementType().IsInstanceOfType(val)) ? null : val) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				delegateBridgeList2[idx] = val;
			}
			else
			{
				delegateBridgeList2[idx] = val;
			}
		}
	}
}
