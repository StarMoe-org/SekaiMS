using UnityEngine.AI;

namespace Sekai.SuperVirtualLive
{
	public static class NavigationPropertyConst
	{
		public enum AreaType
		{
			Walkable,
			Lobby_Center,
			Lobby_North,
			Lobby_East,
			Lobby_West,
			Lobby_South_East,
			Lobby_South_West,
			Lobby_Puddle,
			Lobby_Trampoline,
			Lobby_Piano,
			Max
		}

		public const int BIND_OBJECT_NONE = -1;

		private static readonly int[] Masks = InitializeMasks();

		private static int[] InitializeMasks()
		{
			int[] array = new int[10];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					int areaFromName = global::UnityEngine.AI.NavMesh.GetAreaFromName(((AreaType)num).ToString());
					int num3 = array.Length;
					array[(nint)num2] = 1 << areaFromName;
					if (num2 + 1L >= num3)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static int GetMask(this AreaType mask)
		{
			return Masks[(int)mask];
		}

		public static AreaType GetAreaType(int mask)
		{
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num < Masks.Length)
				{
					if ((Masks[(nint)num2] & ~mask) == 0)
					{
						break;
					}
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				num = 0;
				break;
			}
			return (AreaType)num;
		}
	}
}
