using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public static class GridColorProfileLoader
	{
		private static class PhenomenaName
		{
			public const string SUNNY = "SUNNY";

			public const string EVENING = "EVENING";

			public const string NIGHT = "NIGHT";

			public const string FINE = "FINE";

			public const string FULLMOON = "FULLMOON";

			public const string RAIN = "RAIN";

			public const string RAINNIGHT = "RAINNIGHT";

			public const string THUNDER = "THUNDER";

			public const string METEORSHOWER = "METEORSHOWER";

			public const string SNOW = "SNOW";

			public const string SNOWNIGHT = "SNOWNIGHT";

			public const string SOAPBUBBLE = "SOAPBUBBLE";

			public const string UNIVERSE = "UNIVERSE";

			public const string SEKAI = "SEKAI";

			public const string CLOUD = "CLOUD";

			public const string UNDERWATER = "UNDERWATER";

			public const string RAINBOW = "RAINBOW";

			public const string MELODYRAIN = "MELODYRAIN";
		}

		private static GridColorProfileTable _colorProfileTable;

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static GridColorProfileTable LoadTable()
		{
			GridColorProfileTable gridColorProfileTable = global::UnityEngine.Resources.Load<GridColorProfileTable>("Data/GridColorProfileTable");
			return (!(gridColorProfileTable == null)) ? gridColorProfileTable : null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static GridColorProfile LoadColorProfile(IGridColorData data)
		{
			if (_colorProfileTable == null)
			{
				_colorProfileTable = LoadTable();
			}
			if (_colorProfileTable == null)
			{
				return null;
			}
			string gridColorKey = data.GridColorKey;
			return _colorProfileTable.GetGridColorProfile(gridColorKey);
		}
	}
}
