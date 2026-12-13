using System;

namespace CP.Realtime
{
	[global::System.FlagsAttribute]
	public enum NetworkTransformFlags : ushort
	{
		None = 0,
		Position = 1,
		Rotation = 2,
		Scale = 4,
		Default = Position | Rotation,
		All = Default | Scale
	}
}
