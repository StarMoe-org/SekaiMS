using UnityEngine;

namespace Sekai.Mysekai
{
	public class JoyStickEventData : MysekaiEventDataBase
	{
		public InputState State { get; private set; }

		public global::UnityEngine.Vector2 Direction { get; set; }

		public global::UnityEngine.Vector2 Position { get; set; }

		public JoyStickEventData()
			: base(MysekaiEventType.JoyStick)
		{
		}

		public void ChangeState(InputState state)
		{
			State = state;
		}
	}
}
