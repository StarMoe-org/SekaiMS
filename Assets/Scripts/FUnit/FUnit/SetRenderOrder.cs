using System;
using UnityEngine;

namespace FUnit
{
	public class SetRenderOrder : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.TextAsset sortingOrderAsset;

		public static void SetSortingOrder(global::UnityEngine.GameObject rootObject, string sortingOrderSource)
		{
			global::UnityEngine.Renderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			string[] array = sortingOrderSource.Split("\r\n".ToCharArray());
			char[] separator = " \t".ToCharArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				string text = array[(nint)num];
				string[] array2 = text.Split(separator);
				if (array2.Length >= 2 && int.TryParse(array2[1], out var result))
				{
					string rendererName = array2[0];
					global::UnityEngine.Renderer[] array3 = global::System.Array.FindAll(componentsInChildren, (global::UnityEngine.Renderer item) => rendererName.Equals(item.name, global::System.StringComparison.OrdinalIgnoreCase));
					if (array3.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							array3[(nint)num3].sortingOrder = result;
							if (num4 + 1 >= array3.Length)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Awake()
		{
			if (!(sortingOrderAsset == null))
			{
				SetSortingOrder(gameObject, sortingOrderAsset.text);
			}
		}
	}
}
