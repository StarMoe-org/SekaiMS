using UnityEngine;

namespace Sekai.Mysekai
{
	public class LvDesignLine : global::UnityEngine.MonoBehaviour
	{
		private void OnDrawGizmos()
		{
			int num = -30;
			while (true)
			{
				int num2 = num - ((int)(((long)((ulong)(num * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num * 1717986919L) >> 63)) * 10;
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					r = ((num2 != 0) ? 0f : 1f),
					b = ((num2 != 0) ? 1f : 0f),
					a = 1f
				};
				global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
				{
					x = -30f,
					z = num
				}, new global::UnityEngine.Vector3
				{
					x = 30f,
					z = num
				});
				global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
				{
					x = num,
					z = -30f
				}, new global::UnityEngine.Vector3
				{
					x = num,
					z = 30f
				});
				if (num + 1 == 31)
				{
					break;
				}
				num++;
			}
		}
	}
}
