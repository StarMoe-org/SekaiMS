using System;
using CP;
using Sekai.Mysekai.HUD;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class WallMathUtility
	{
		public static (global::UnityEngine.Vector3 right, global::UnityEngine.Vector3 up, global::UnityEngine.Vector3 forward) GetWallAxisXYZ(global::Sekai.Mysekai.HUD.GridType gridType)
		{
			global::UnityEngine.Vector3 wallNormal = GetWallNormal(gridType);
			(global::UnityEngine.Vector3, global::UnityEngine.Vector3, global::UnityEngine.Vector3) result = default;
			result = (new global::UnityEngine.Vector3
			{
				x = wallNormal.z - wallNormal.y * 0f,
				y = wallNormal.x * 0f - wallNormal.z * 0f,
				z = wallNormal.y * 0f - wallNormal.x
			}, new global::UnityEngine.Vector3
			{
				y = 1f
			}, wallNormal);
			return result;
		}

		public static global::UnityEngine.Vector3 GetWallNormal(MysekaiLayoutType layoutType)
		{
			return GetWallNormal(SiteLayoutUtility.GetGridType(layoutType));
		}

		public static global::UnityEngine.Vector3 GetWallNormal(global::Sekai.Mysekai.HUD.GridType gridType)
		{
			int value;
			int value2;
			if ((uint)(gridType + -2) < 4u)
			{
				int num = ((gridType + -2 != global::Sekai.Mysekai.HUD.GridType.None) ? ((gridType + -2 != global::Sekai.Mysekai.HUD.GridType.Floor) ? ((gridType + -2 != global::Sekai.Mysekai.HUD.GridType.Front) ? 1065353216 : (-1082130432)) : 0) : 0);
				value = ((gridType + -2 == global::Sekai.Mysekai.HUD.GridType.None) ? 1065353216 : ((gridType + -2 == global::Sekai.Mysekai.HUD.GridType.Floor) ? (-1082130432) : 0));
				value2 = num;
			}
			else
			{
				global::CP.LogUtility.LogError($"不正なGridTypeです {gridType}");
				value2 = 0;
				value = 0;
			}
			return new global::UnityEngine.Vector3
			{
				x = global::System.BitConverter.Int32BitsToSingle(value2),
				z = global::System.BitConverter.Int32BitsToSingle(value)
			};
		}
	}
}
