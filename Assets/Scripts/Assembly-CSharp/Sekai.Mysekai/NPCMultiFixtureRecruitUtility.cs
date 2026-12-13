using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class NPCMultiFixtureRecruitUtility
	{
		public static void TryRecruitForPendingTalk(NPCAvatarPresenter main, NPCAvatarAITalkData talkData)
		{
			if (talkData == null || main == null || talkData.TargetFixture == null || !IsMultiCharacterFixtureTalk(talkData))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = talkData.NPCAvatarCharacters.Where((NPCAvatarPresenter c) =>
			{
				if (c != null)
				{
					NPCAvatarPresenter nPCAvatarPresenter = main;
					return c.CharacterUnitId != nPCAvatarPresenter.CharacterUnitId;
				}
				return false;
			}).ToList();
			if (list.Count == 0)
			{
				return;
			}
			long lastPlanId = NPCTalkReservationUtility._lastPlanId;
			long num = NPCTalkReservationUtility.IssuePlanId();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list3 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			foreach (NPCAvatarPresenter item in list)
			{
				if (TryRecruitSubCharacter(item, talkData))
				{
					list2.Add(item);
				}
				else if (TryReserveSubCharacter(item, talkData, lastPlanId + 1L))
				{
					list3.Add(item);
				}
			}
			main.ActionModel?.SetPendingRecruitedSubCharacters(list2);
			main.ActionModel?.SetPendingReservationPlan(new NPCTalkReservationPlan(lastPlanId + 1L, list3));
		}

		public static bool CanRecruitOrReserveAllSubCharacters(NPCAvatarPresenter main, NPCAvatarAITalkData talkData)
		{
			if (main == null)
			{
				return false;
			}
			if (talkData == null)
			{
				return false;
			}
			if (talkData.TargetFixture == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
			if (nPCAvatarCharacters == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = nPCAvatarCharacters.GetEnumerator();
			int num;
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							num = 9;
							goto IL_01e8;
						}
						if (enumerator.Current.CharacterUnitId == main.CharacterUnitId)
						{
							continue;
						}
						flag = NPCTalkReservationUtility.CanReserve(siteType: talkData.TargetFixture.LocatedSiteType, member: enumerator.Current);
						goto IL_01b5;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						num = 0;
						break;
					}
					throw;
				}
				num = 10;
				IL_01e8:
				enumerator.Dispose();
				break;
				IL_01b5:
				if (flag)
				{
					continue;
				}
				num = 9;
				goto IL_01e8;
			}
			return num != 9;
		}

		public static bool TryReserveSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData, long planId)
		{
			if (talkData != null)
			{
				if (talkData.TargetFixture == null)
				{
					return false;
				}
				if (!NPCTalkReservationUtility.CanReserve(sub, talkData.TargetFixture.LocatedSiteType))
				{
					return false;
				}
				return NPCTalkReservationUtility.TryReserve(sub, new NPCTalkReservation(NPCTalkReservationKind.MultiFixture, planId, talkData, talkData));
			}
			return false;
		}

		public static bool TryStartSubFromReservation(NPCAvatarPresenter sub, NPCTalkReservation reservation, out string failReason)
		{
			failReason = null;
			NPCAvatarAITalkData mainPlanTalkData = reservation.MainPlanTalkData;
			if (mainPlanTalkData != null)
			{
				FixtureController targetFixture = mainPlanTalkData.TargetFixture;
				if (sub == null)
				{
					failReason = "家具不在";
					return false;
				}
				if (targetFixture == null)
				{
					failReason = "家具不在";
					return false;
				}
				if (sub.HFSMController == null)
				{
					failReason = "家具不在";
					return false;
				}
				if (sub.CanReachAssignedActionPoint(targetFixture, reservation.MainPlanTalkData, approachesActionPoint: true))
				{
					NPCTweetUtility.HideTweet(sub, sub.Model);
					sub.ResetFacial();
					SubFixtureActionLowerState lowerState = new SubFixtureActionLowerState(sub, sub.Model, null, targetFixture, reservation.MainPlanTalkData);
					sub.HFSMController.ForceTransitionToLower(lowerState);
					return true;
				}
				failReason = "AP到達不可";
				return false;
			}
			failReason = "家具不在";
			return false;
		}

		public static bool IsMultiCharacterFixtureTalk(NPCAvatarAITalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = talkData.MasterMysekaiCharacterTalk;
			if (masterMysekaiCharacterTalk != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterMysekaiCharacterTalk.id);
				if (masterMysekaiCharacterTalkPreActionByTalkId == null)
				{
					return false;
				}
				if (masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId == 0)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
				if (nPCAvatarCharacters == null)
				{
					return false;
				}
				return nPCAvatarCharacters.Count > 1;
			}
			return false;
		}

		public static bool TryRecruitSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData)
		{
			NPCHFSMController hFSMController = sub.HFSMController;
			if (hFSMController == null)
			{
				return false;
			}
			if (!sub.Model.AIModel.IsOverPrioritySomeCharacter)
			{
				if (!hFSMController.CanBeRecruited)
				{
					return false;
				}
				if (!sub.CanReachAssignedActionPoint(talkData.TargetFixture, talkData, approachesActionPoint: true))
				{
					return false;
				}
				NPCActionModel actionModel = sub.ActionModel;
				if (actionModel != null)
				{
					NPCTalkReservation talkReservation = actionModel.TalkReservation;
					if (talkReservation != null && talkReservation.MainPlanTalkData != talkData)
					{
						return false;
					}
				}
				if (!sub.HFSMController.TryCancel())
				{
					return false;
				}
				NPCTalkReservationUtility.DiscardReservationForPlan(sub, talkData);
				NPCTweetUtility.HideTweet(sub, sub.Model);
				sub.ResetFacial();
				SubFixtureActionLowerState lowerState = new SubFixtureActionLowerState(sub, sub.Model, null, talkData.TargetFixture, talkData);
				sub.HFSMController.ForceTransitionToLower(lowerState);
				return true;
			}
			return false;
		}
	}
}
