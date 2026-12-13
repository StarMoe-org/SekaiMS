using System;
using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class NPCActionModel
	{
		private int _rotatingCount;

		private int _animationChangingCount;

		public NPCActionStateType CurrentStateType { get; private set; }

		public NPCActionStateType BeforeStateType { get; private set; }

		public NPCAvatarAITalkData PendingTalkData { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> PendingRecruitedSubCharacters { get; private set; }

		public NPCTalkReservation TalkReservation { get; private set; }

		public NPCTalkReservationPlan PendingReservationPlan { get; private set; }

		public FixtureController TargetFixture { get; private set; }

		public FixtureController LastActionFixture { get; private set; }

		public float LastTweetCompletedTime { get; private set; }

		public float LastSomeCharacterCommunicationTime { get; private set; }

		public int TweetId { get; private set; }

		public bool SkipNextRest { get; private set; }

		public bool IsRotating => _rotatingCount > 0;

		public bool IsAnimationChanging => _animationChangingCount > 0;

		public void SetPendingTalkData(NPCAvatarAITalkData talkData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = PendingRecruitedSubCharacters;
			if (list != null)
			{
				if (list.Count < 1)
				{
					PendingTalkData = talkData;
					return;
				}
				DissolvePendingRecruitedSubCharacters(null);
			}
			PendingTalkData = talkData;
		}

		public void SetPendingRecruitedSubCharacters(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters)
		{
			PendingRecruitedSubCharacters = subCharacters;
		}

		public void SetPendingReservationPlan(NPCTalkReservationPlan plan)
		{
			PendingReservationPlan = plan;
		}

		public NPCTalkReservationPlan ConsumePendingReservationPlan()
		{
			NPCTalkReservationPlan result = PendingReservationPlan;
			PendingReservationPlan = null;
			return result;
		}

		public void SetTargetFixture(FixtureController fixture)
		{
			TargetFixture = fixture;
		}

		public void SetLastActionFixture(FixtureController fixture)
		{
			LastActionFixture = fixture;
		}

		public void SetLastTweetCompletedTime(float time)
		{
			LastTweetCompletedTime = time;
		}

		public void SetLastSomeCharacterCommunicationTime(float time)
		{
			LastSomeCharacterCommunicationTime = time;
		}

		public void SetTweetId(int id)
		{
			TweetId = id;
		}

		public void SetSkipNextRest(bool skip)
		{
			SkipNextRest = skip;
		}

		public bool TrySetTalkReservation(NPCTalkReservation reservation)
		{
			if (reservation != null)
			{
				if (TalkReservation != null)
				{
					return false;
				}
				TalkReservation = reservation;
				return true;
			}
			return false;
		}

		public void IncrementRotating()
		{
			_rotatingCount++;
		}

		public void DecrementRotating()
		{
			int rotatingCount = _rotatingCount;
			if (rotatingCount >= 1)
			{
				_rotatingCount = rotatingCount + -1;
			}
		}

		public void IncrementAnimationChanging()
		{
			_animationChangingCount++;
		}

		public void DecrementAnimationChanging()
		{
			int animationChangingCount = _animationChangingCount;
			if (animationChangingCount >= 1)
			{
				_animationChangingCount = animationChangingCount + -1;
			}
		}

		public bool ConsumeSkipNextRest()
		{
			bool result = SkipNextRest;
			SkipNextRest = false;
			return result;
		}

		public void UpdateStateType(NPCActionStateType stateType)
		{
			NPCActionStateType nPCActionStateType = CurrentStateType;
			if (nPCActionStateType != stateType && nPCActionStateType != NPCActionStateType.None)
			{
				CurrentStateType = stateType;
				BeforeStateType = nPCActionStateType;
			}
		}

		public NPCAvatarAITalkData ConsumePendingTalkData()
		{
			NPCAvatarAITalkData result = PendingTalkData;
			PendingTalkData = null;
			return result;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> ConsumePendingRecruitedSubCharacters()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> result = PendingRecruitedSubCharacters;
			PendingRecruitedSubCharacters = null;
			return result;
		}

		public NPCTalkReservation ConsumeTalkReservation()
		{
			NPCTalkReservation result = TalkReservation;
			TalkReservation = null;
			return result;
		}

		public bool ClearTalkReservationIfMatch(long planId)
		{
			NPCTalkReservation nPCTalkReservation = TalkReservation;
			if (nPCTalkReservation != null)
			{
				if (nPCTalkReservation.PlanId != planId)
				{
					return false;
				}
				TalkReservation = null;
				return true;
			}
			return false;
		}

		public void DissolvePendingRecruitedSubCharacters(string reason)
		{
			NPCTalkReservationPlan nPCTalkReservationPlan = PendingReservationPlan;
			PendingReservationPlan = null;
			if (nPCTalkReservationPlan != null && NPCTalkReservationUtility.ClearReservations(planId: nPCTalkReservationPlan.PlanId, reservedMembers: nPCTalkReservationPlan.ReservedMembers) == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = PendingRecruitedSubCharacters;
			PendingRecruitedSubCharacters = null;
			if (list == null || list.Count == 0)
			{
				return;
			}
			foreach (NPCAvatarPresenter item in list)
			{
				item?.HFSMController?.ForceInterrupt(NPCUpperStateType.RandomWalk);
			}
		}
	}
}
