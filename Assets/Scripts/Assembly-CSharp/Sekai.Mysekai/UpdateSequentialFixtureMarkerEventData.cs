using UnityEngine;

namespace Sekai.Mysekai
{
	public class UpdateSequentialFixtureMarkerEventData : MysekaiEventDataBase
	{
		private global::UnityEngine.Vector3 _TargetPosition = global::UnityEngine.Vector3.zero;

		public SequentialFixtureMarkerType Type { get; private set; }

		public bool IsActive { get; private set; }

		public global::UnityEngine.Vector3 TargetPosition
		{
			get
			{
				return _TargetPosition;
			}
			private set
			{
				_TargetPosition = value;
			}
		}

		public UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType type, bool isActive)
			: base(MysekaiEventType.UpdateSequentialFixtureMarker)
		{
			Type = type;
			IsActive = isActive;
		}

		public UpdateSequentialFixtureMarkerEventData(SequentialFixtureMarkerType type, bool isActive, global::UnityEngine.Vector3 targetPosition)
			: base(MysekaiEventType.UpdateSequentialFixtureMarker)
		{
			Type = type;
			_TargetPosition.x = targetPosition.x;
			_TargetPosition.y = targetPosition.y;
			IsActive = isActive;
			_TargetPosition.z = targetPosition.z;
		}
	}
}
