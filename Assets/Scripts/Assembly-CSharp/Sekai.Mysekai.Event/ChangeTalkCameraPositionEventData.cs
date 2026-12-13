using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai.Event
{
	public class ChangeTalkCameraPositionEventData : global::Sekai.Mysekai.MysekaiEventDataBase
	{
		public global::System.Collections.Generic.ICollection<global::UnityEngine.Transform> TargetGameObjects { get; private set; }

		public global::UnityEngine.Transform PlayerTransform { get; private set; }

		public ChangeTalkCameraPositionEventData(global::Sekai.Mysekai.MysekaiEventType type, global::System.Collections.Generic.ICollection<global::UnityEngine.Transform> targetGameObjects, global::UnityEngine.Transform playerTransform)
			: base(type)
		{
			TargetGameObjects = targetGameObjects;
			PlayerTransform = playerTransform;
		}
	}
}
