using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCUpperStateResult
	{
		public NPCUpperStateType StateType { get; }

		public FixtureController TargetFixture { get; }

		public NPCAvatarPresenter TargetNPC { get; }

		public global::UnityEngine.Vector3 ArrivalPosition { get; }

		public AvatarMoveStatus MoveStatus { get; }

		public NPCUpperStateResult(NPCUpperStateType stateType, global::UnityEngine.Vector3 arrivalPosition, FixtureController targetFixture = null, NPCAvatarPresenter targetNPC = null, AvatarMoveStatus moveStatus = AvatarMoveStatus.Success)
		{
			StateType = stateType;
			ArrivalPosition = arrivalPosition;
			TargetFixture = targetFixture;
			TargetNPC = targetNPC;
			MoveStatus = moveStatus;
		}
	}
}
