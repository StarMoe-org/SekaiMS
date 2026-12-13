using System;

namespace Sekai.Mysekai
{
	[global::System.FlagsAttribute]
	public enum MysekaiLayoutType : byte
	{
		none = 1,
		floor = 2,
		rug = 4,
		road = 8,
		wall_front = 0x10,
		wall_back = 0x20,
		wall_right = 0x40,
		wall_left = 0x80,
		field = floor | rug | road,
		wall = wall_front | wall_back | wall_right | wall_left,
		all = wall | field
	}
}
