using System;

namespace Sekai.Mysekai.HUD
{
	[global::System.FlagsAttribute]
	public enum GridFillState : byte
	{
		Empty = 0,
		Highlight = 1,
		FixtureExist = 2,
		HidedFixture = 4,
		MotionArea = 8,
		MotionDisableArea = 0x10,
		MotionConflictArea = 0x20
	}
}
