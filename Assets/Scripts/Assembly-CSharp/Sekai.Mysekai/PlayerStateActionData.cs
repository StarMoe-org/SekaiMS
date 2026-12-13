using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerStateActionData
	{
		public MysekaiUniqueID TargetUID { get; private set; }

		public global::UnityEngine.Vector3 TargetPosition { get; private set; }

		public global::UnityEngine.Vector3 InputVec { get; private set; }

		public global::UnityEngine.GameObject LookAtObject { get; private set; }

		public bool CanIntercept { get; private set; }

		public float DestinationThreshold { get; private set; } = 1f;

		public bool IsStoppedNoPositionChangeOverPeriod { get; private set; }

		public void SetTargetUniqueID(MysekaiUniqueID uid)
		{
			TargetUID = uid;
		}

		public void SetInputVec(global::UnityEngine.Vector3 vector)
		{
			InputVec = vector;
		}

		public void SetTargetPos(global::UnityEngine.Vector3 pos)
		{
			TargetPosition = pos;
		}

		public void SetLookAtTarget(global::UnityEngine.GameObject obj)
		{
			LookAtObject = obj;
		}

		public void SetInterceptFlag(bool flag)
		{
			CanIntercept = flag;
		}

		public void SetDestinationThreshold(float value)
		{
			DestinationThreshold = value;
		}

		public void SetIsStoppedNoPositionChangeOverPeriod(bool flag)
		{
			IsStoppedNoPositionChangeOverPeriod = flag;
		}
	}
}
