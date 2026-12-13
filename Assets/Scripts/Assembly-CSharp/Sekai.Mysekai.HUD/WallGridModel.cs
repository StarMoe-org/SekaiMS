using System;

namespace Sekai.Mysekai.HUD
{
	public sealed class WallGridModel
	{
		private static class TypeIndex
		{
			public const int Front = 0;

			public const int Back = 1;

			public const int Right = 2;

			public const int Left = 3;
		}

		private Grid2DModel[] _gridModels;

		private readonly GridType[] WallGridTypes = new GridType[4]
		{
			GridType.Front,
			GridType.Back,
			GridType.Right,
			GridType.Left
		};

		public Grid2DModel GetModel(GridType type)
		{
			if ((uint)(type + -2) <= 3u)
			{
				return (type + -2) switch
				{
					GridType.Back => _gridModels[3], 
					GridType.Front => _gridModels[2], 
					GridType.Floor => _gridModels[1], 
					_ => _gridModels[0], 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("type", type, null);
		}

		public WallGridModel(global::Sekai.Mysekai.GridBound bound)
		{
			_gridModels = new Grid2DModel[WallGridTypes.Length];
			GridType[] wallGridTypes = WallGridTypes;
			long num = 8L;
			long num2 = 0L;
			while (true)
			{
				if (num + -8L >= wallGridTypes.Length)
				{
					return;
				}
				GridType gridType = wallGridTypes[(nint)(num + -8L)];
				Grid2DModel[] gridModels = _gridModels;
				Grid2DModel grid2DModel = new Grid2DModel(gridType, bound);
				if ((uint)(num + -8L) >= (uint)gridModels.Length)
				{
					break;
				}
				gridModels[(nint)num2] = grid2DModel;
				wallGridTypes = WallGridTypes;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void ResetFill()
		{
			Grid2DModel[] gridModels = _gridModels;
			if (gridModels.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				gridModels[(nint)num].FillDataTable.ResetFill();
				if (num2 + 1 >= gridModels.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
