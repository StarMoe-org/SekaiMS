using UnityEngine;

namespace FUnit
{
	public class DrivenKeyController : global::UnityEngine.MonoBehaviour
	{
		public DrivenKey[] drivenKeys;

		public void InitializeKeys()
		{
			DrivenKey[] array = drivenKeys;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].Initialize();
				if (num == num3 + 1)
				{
					break;
				}
				array = drivenKeys;
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public void Apply()
		{
			DrivenKey[] array = drivenKeys;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Apply();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnValidate()
		{
			InitializeKeys();
		}

		private void Start()
		{
			InitializeKeys();
		}
	}
}
