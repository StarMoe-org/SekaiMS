using System;

namespace Sekai.Mysekai
{
	[global::System.FlagsAttribute]
	public enum GestureType
	{
		NONE = 0,
		TAP = 1,
		DUO_TAP = 2,
		DOUBLE_TAP = 4,
		DUO_DOUBLE_TAP = 8,
		DRAG = 0x10,
		DUO_DRAG = 0x20,
		PINCH = 0x40,
		LONG_TOUCH = 0x80,
		DUO_LONG_TOUCH = 0x100,
		TALK_TAP = TAP | DOUBLE_TAP | LONG_TOUCH
	}
}
