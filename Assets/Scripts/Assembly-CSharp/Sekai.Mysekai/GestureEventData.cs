using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GestureEventData : MysekaiEventDataBase
	{
		public GestureType Gesture { get; private set; }

		public InputState State { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> TouchDataList { get; private set; }

		public global::UnityEngine.Vector2 DeltaVector2 { get; set; }

		public float DeltaFloat { get; set; }

		public global::UnityEngine.Vector2 Position { get; set; }

		public GestureEventData(GestureType gesture, global::System.Collections.Generic.List<global::Sekai.Mysekai.TouchData> list)
			: base(MysekaiEventType.Gesture)
		{
			TouchDataList = list;
			Gesture = gesture;
		}

		public void ChangeState(InputState state)
		{
			State = state;
		}
	}
}
