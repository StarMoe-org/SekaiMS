using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCTalkReservation
	{
		public const float GATHER_DEADLINE_SECONDS = 30f;

		public NPCTalkReservationKind Kind { get; }

		public long PlanId { get; }

		public NPCAvatarAITalkData MainPlanTalkData { get; }

		public NPCAvatarAITalkData MemberTalkData { get; }

		public float IssuedTime { get; }

		public int MainCharacterUnitId
		{
			get
			{
				NPCAvatarAITalkData nPCAvatarAITalkData = MainPlanTalkData;
				if (nPCAvatarAITalkData != null)
				{
					NPCAvatarPresenter mainNpcAvatarCharacter = nPCAvatarAITalkData.MainNpcAvatarCharacter;
					if (mainNpcAvatarCharacter == null)
					{
						return 0;
					}
					int characterUnitId = mainNpcAvatarCharacter.CharacterUnitId;
					int? num = null;
					return new int?(characterUnitId).GetValueOrDefault();
				}
				return 0;
			}
		}

		public FixtureController TargetFixture => MainPlanTalkData?.TargetFixture;

		public NPCTalkReservation(NPCTalkReservationKind kind, long planId, NPCAvatarAITalkData mainPlanTalkData, NPCAvatarAITalkData memberTalkData)
		{
			Kind = kind;
			PlanId = planId;
			MainPlanTalkData = mainPlanTalkData;
			MemberTalkData = memberTalkData;
			IssuedTime = global::UnityEngine.Time.time;
		}
	}
}
