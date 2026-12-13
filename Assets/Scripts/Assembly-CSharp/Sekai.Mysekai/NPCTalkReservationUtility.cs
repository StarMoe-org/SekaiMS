using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public static class NPCTalkReservationUtility
	{
		internal static long _lastPlanId;

		public static long IssuePlanId()
		{
			long lastPlanId = _lastPlanId;
			_lastPlanId = lastPlanId + 1L;
			return lastPlanId + 1L;
		}

		public static bool TryReserve(NPCAvatarPresenter member, NPCTalkReservation reservation)
		{
			if (member != null)
			{
				if (member.ActionModel == null)
				{
					return false;
				}
				return member.ActionModel.TrySetTalkReservation(reservation);
			}
			return false;
		}

		public static bool IsHoldingReservation(NPCAvatarPresenter member, long planId)
		{
			if (member != null)
			{
				NPCActionModel actionModel = member.ActionModel;
				bool flag;
				long num;
				if (actionModel != null)
				{
					NPCTalkReservation talkReservation = actionModel.TalkReservation;
					if (talkReservation == null)
					{
						flag = false;
						num = 0L;
					}
					else
					{
						long planId2 = talkReservation.PlanId;
						long? num2 = null;
						num2 = planId2;
						bool flag2 = num2.HasValue;
						num = num2.GetValueOrDefault();
						flag = flag2;
					}
				}
				else
				{
					flag = false;
					num = 0L;
				}
				return flag && num == planId;
			}
			return false;
		}

		public static bool IsHoldingOtherPlanReservation(NPCAvatarPresenter member, NPCAvatarAITalkData mainPlanTalkData)
		{
			if (member == null)
			{
				return false;
			}
			NPCActionModel actionModel = member.ActionModel;
			if (actionModel == null)
			{
				return false;
			}
			NPCTalkReservation talkReservation = actionModel.TalkReservation;
			if (talkReservation != null)
			{
				return talkReservation.MainPlanTalkData != mainPlanTalkData;
			}
			return false;
		}

		public static void DiscardReservationForPlan(NPCAvatarPresenter member, NPCAvatarAITalkData mainPlanTalkData)
		{
			if (member == null)
			{
				return;
			}
			NPCActionModel actionModel = member.ActionModel;
			if (actionModel != null)
			{
				NPCTalkReservation talkReservation = actionModel.TalkReservation;
				if (talkReservation != null && talkReservation.MainPlanTalkData == mainPlanTalkData)
				{
					member.ActionModel.ConsumeTalkReservation();
				}
			}
		}

		public static bool CanReserve(NPCAvatarPresenter member, global::Sekai.MysekaiSiteType siteType)
		{
			if (member == null)
			{
				return false;
			}
			if (member.HFSMController != null)
			{
				if (member.Model.CurrentSiteType != siteType)
				{
					return false;
				}
				if (member.CurrentStateType == NPCActionStateType.ChangeSite)
				{
					return false;
				}
				if (member.Model.AIModel.IsOverPrioritySomeCharacter)
				{
					return false;
				}
				NPCActionModel actionModel = member.ActionModel;
				if (actionModel != null)
				{
					return actionModel.TalkReservation == null;
				}
				return true;
			}
			return false;
		}

		public static bool IsReservationValid(NPCTalkReservation reservation, out string invalidReason)
		{
			invalidReason = null;
			if (reservation != null)
			{
				NPCAvatarAITalkData mainPlanTalkData = reservation.MainPlanTalkData;
				if (mainPlanTalkData == null)
				{
					invalidReason = "予約データ不正";
					return false;
				}
				NPCAvatarPresenter mainNpcAvatarCharacter = mainPlanTalkData.MainNpcAvatarCharacter;
				if (mainNpcAvatarCharacter != null)
				{
					NPCHFSMController hFSMController = mainNpcAvatarCharacter.HFSMController;
					if (hFSMController == null)
					{
						invalidReason = "発起人不在";
						return false;
					}
					if (hFSMController.CurrentLowerState is IReservationHostLowerState { ActiveTalkData: var activeTalkData } reservationHostLowerState && activeTalkData == reservation.MainPlanTalkData)
					{
						if (reservationHostLowerState.IsAcceptingArrivals())
						{
							return true;
						}
						invalidReason = "受付終了";
						return false;
					}
					if (mainNpcAvatarCharacter.HFSMController.CurrentPhase == HFSMPhase.Upper)
					{
						NPCActionModel actionModel = mainNpcAvatarCharacter.ActionModel;
						if (actionModel == null)
						{
							invalidReason = "募集終了";
							return false;
						}
						NPCTalkReservationPlan pendingReservationPlan = actionModel.PendingReservationPlan;
						if (pendingReservationPlan == null)
						{
							invalidReason = "募集終了";
							return false;
						}
						long planId = pendingReservationPlan.PlanId;
						long? num = null;
						num = planId;
						if (!num.HasValue)
						{
							invalidReason = "募集終了";
							return false;
						}
						long planId2 = reservation.PlanId;
						if (num.GetValueOrDefault() == planId2)
						{
							return true;
						}
					}
					invalidReason = "募集終了";
					return false;
				}
				invalidReason = "発起人不在";
				return false;
			}
			invalidReason = "予約データ不正";
			return false;
		}

		public static bool TryStartFromReservation(NPCAvatarPresenter member, NPCTalkReservation reservation, out string failReason)
		{
			failReason = null;
			NPCTalkReservationKind kind = reservation.Kind;
			switch (kind)
			{
			case NPCTalkReservationKind.CommonSomeCharacter:
				return NPCCommonSomeCharacterTalkUtility.TryStartGatheringFromReservation(member, reservation, out failReason);
			default:
				failReason = $"未対応の種別({kind})";
				return false;
			case NPCTalkReservationKind.MultiFixture:
				return NPCMultiFixtureRecruitUtility.TryStartSubFromReservation(member, reservation, out failReason);
			case NPCTalkReservationKind.CommunicationWhileDoingWait:
				return CommunicationWhileDoingWaitLowerState.TryStartSubFromReservation(member, reservation, out failReason);
			}
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> ClearReservations(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers, long planId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (reservedMembers != null)
			{
				foreach (NPCAvatarPresenter reservedMember in reservedMembers)
				{
					if (reservedMember != null && reservedMember.ActionModel != null && reservedMember.ActionModel.ClearTalkReservationIfMatch(planId))
					{
						list.Add(reservedMember);
					}
				}
				return list;
			}
			return list;
		}
	}
}
