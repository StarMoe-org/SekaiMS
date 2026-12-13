using CP;
using JetBrains.Annotations;

namespace Sekai.Mysekai
{
	public class FixtureColorDataCollection
	{
		public readonly FixtureColorData[] Colors;

		public FixtureColorDataCollection(FixtureColorData[] colors)
		{
			Colors = colors;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public FixtureColorData Get(global::Sekai.MysekaiFixtureColorId colorTextureId)
		{
			global::Sekai.MysekaiFixtureColorId mysekaiFixtureColorId = colorTextureId;
			int num = mysekaiFixtureColorId.AsArrayIndex();
			if ((uint)num >> 31 << 31 == 0)
			{
				FixtureColorData[] colors = Colors;
				int num2 = colors.Length;
				if (num2 == 0)
				{
					return null;
				}
				if (num2 < 1)
				{
					return null;
				}
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					FixtureColorData fixtureColorData = colors[(nint)num3];
					if ((global::Sekai.MysekaiFixtureColorId)fixtureColorData.ColorTextureId == mysekaiFixtureColorId)
					{
						return fixtureColorData;
					}
					if (num4 + 1 >= colors.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
				return null;
			}
			global::CP.LogUtility.LogError($"負のインデックスが指定されました : index = {num}");
			return null;
		}
	}
}
