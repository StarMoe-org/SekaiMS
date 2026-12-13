using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCObjectiveDecider
	{
		private class FixtureTalkEntry : INPCLotteryEntry
		{
			private readonly NPCObjectiveDecider _decider;

			public float Percent => global::Sekai.ClientConfig.Mysekai.NPCLotteryFixtureTalkPercent;

			public FixtureTalkEntry(NPCObjectiveDecider decider)
			{
				_decider = decider;
			}

			public bool TryCreatePlan(out NPCObjectivePlan plan)
			{
				bool flag = _decider.HasUnreadTalk();
				NPCObjectiveDecider decider = _decider;
				plan = ((!flag) ? decider.CreateFixtureTalkSubTreePlan() : decider.CreateYetReadFixtureTalkPlan());
				return plan != null;
			}
		}

		private class AlreadyReadFixtureTalkEntry : INPCLotteryEntry
		{
			private readonly NPCObjectiveDecider _decider;

			public float Percent => global::Sekai.ClientConfig.Mysekai.NPCLotteryAlreadyReadFixtureTalkPercent;

			public AlreadyReadFixtureTalkEntry(NPCObjectiveDecider decider)
			{
				_decider = decider;
			}

			public bool TryCreatePlan(out NPCObjectivePlan plan)
			{
				plan = _decider.CreateFixtureTalkSubTreePlan();
				return plan != null;
			}
		}

		private readonly NPCAvatarPresenter _presenter;

		private readonly NPCAvatarModel _model;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.INPCLotteryEntry> _entries = new global::System.Collections.Generic.List<global::Sekai.Mysekai.INPCLotteryEntry>();

		public NPCObjectiveDecider(NPCAvatarPresenter presenter, NPCAvatarModel model)
		{
			_presenter = presenter;
			_model = model;
			RegisterEntry(new FixtureTalkEntry(this));
			RegisterEntry(new AlreadyReadFixtureTalkEntry(this));
		}

		public void RegisterEntry(INPCLotteryEntry entry)
		{
			if (entry != null)
			{
				_entries.Add(entry);
			}
		}

		public NPCObjectivePlan Decide()
		{
			int num = UnityEngine.Random.Range(0, 100);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.INPCLotteryEntry>.Enumerator enumerator = _entries.GetEnumerator();
			float num2 = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					INPCLotteryEntry current = enumerator.Current;
					float percent = current.Percent;
					if (num2 + percent <= (float)num)
					{
						num2 += percent;
						continue;
					}
					if (current.TryCreatePlan(out var plan))
					{
						return plan;
					}
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return CreateGeneralTalkPlan();
		}

		private bool HasUnreadTalk()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Any((MysekaiTalkData data) => !data.IsRead);
		}

		private NPCObjectivePlan CreateYetReadFixtureTalkPlan()
		{
			int num = MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(_presenter);
			if (num == 0)
			{
				num = MysekaiTalkUtility.LotteryReadTalkId(_presenter);
				if (num == 0)
				{
					return CreateGeneralTalkPlan();
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
			if (masterMysekaiCharacterTalk != null)
			{
				NPCObjectivePlan nPCObjectivePlan;
				if (masterMysekaiCharacterTalk.IsCommonSomeCharacterTalk)
				{
					nPCObjectivePlan = CreateCommonSomeCharacterTalkPlan(masterMysekaiCharacterTalk);
					if (nPCObjectivePlan != null)
					{
						return nPCObjectivePlan;
					}
				}
				else
				{
					global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
					if (mysekaiCharacterTalkConditions != null)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = mysekaiCharacterTalkConditions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition c) => c.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
						if (masterMysekaiCharacterTalkCondition != null)
						{
							FixtureController targetCharacterTalkFixture = MysekaiTalkUtility.GetTargetCharacterTalkFixture(num, _presenter, masterMysekaiCharacterTalkCondition);
							if (targetCharacterTalkFixture != null)
							{
								nPCObjectivePlan = CreateFixtureTalkPlan(num, targetCharacterTalkFixture);
								if (nPCObjectivePlan != null)
								{
									return nPCObjectivePlan;
								}
							}
						}
					}
				}
			}
			return CreateGeneralTalkPlan();
		}

		private NPCObjectivePlan CreateFixtureTalkSubTreePlan()
		{
			int num = UnityEngine.Random.Range(0, 100);
			if (global::Sekai.ClientConfig.Mysekai.NPCLotteryNoneTalkFixtureActionPercent > (float)num)
			{
				NPCObjectivePlan nPCObjectivePlan = CreateNoneTalkPlanFromTalkData(NPCAvatarAITalkDataFactory.CreateNoneTalkData(_presenter));
				if (nPCObjectivePlan != null)
				{
					return nPCObjectivePlan;
				}
				return CreateGeneralTalkPlan();
			}
			int num2 = UnityEngine.Random.Range(0, 100);
			if (global::Sekai.ClientConfig.Mysekai.NPCLotteryAlreadyReadFixtureTalkPercentWhenHasNotRead > (float)num2)
			{
				return CreateAlreadyReadFixtureTalkPlan();
			}
			return CreateCommonFixtureTalkPlan();
		}

		public NPCObjectivePlan CreateCommonSomeCharacterTalkPlan(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
			if (masterMysekaiCharacterTalk != null)
			{
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup();
				if (mysekaiGameCharacterUnitGroup == null)
				{
					return null;
				}
				int[] none0GameCharacterUnitIds = mysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
				if ((uint)(none0GameCharacterUnitIds.Length + -2) > 3u)
				{
					return null;
				}
				if (!none0GameCharacterUnitIds.Contains(_model.CharacterUnitId))
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
				int num = none0GameCharacterUnitIds.Length;
				global::System.Collections.Generic.HashSet<int> hashSet;
				bool flag;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					hashSet = null;
					flag = false;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						NPCAvatarModel model = _model;
						if (model == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num4 = none0GameCharacterUnitIds[(nint)num2];
						if (num4 != model.CharacterUnitId)
						{
							NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num4);
							if (!NPCTalkReservationUtility.CanReserve(nPCAvatarPresenter, _model.CurrentSiteType))
							{
								return null;
							}
							bool canBeRecruited = nPCAvatarPresenter.HFSMController.CanBeRecruited;
							if (!NPCCommonSomeCharacterTalkUtility.CanVerifyReachability(nPCAvatarPresenter))
							{
								if (hashSet == null)
								{
									hashSet = new global::System.Collections.Generic.HashSet<int>();
								}
								bool flag2 = hashSet.Add(nPCAvatarPresenter.CharacterUnitId);
							}
							list.Add(nPCAvatarPresenter);
							flag = !canBeRecruited || flag;
						}
						num = none0GameCharacterUnitIds.Length;
						if (num2 + 1L >= num)
						{
							break;
						}
						num2++;
						num3 = (uint)num;
					}
				}
				else
				{
					flag = false;
					hashSet = null;
				}
				int count = list.Count;
				if (count != num + -1)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>(count + 1);
				list2.Add(_presenter);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> participants = list2;
				participants.AddRange(list);
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3;
				if (!flag && NPCCommonSomeCharacterTalkUtility.IsAllMembersWithinImmediateDistance(participants))
				{
					list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(participants.Count);
					foreach (NPCAvatarPresenter item in participants)
					{
						list3.Add(item.Position);
					}
				}
				else
				{
					if (!NPCCommonSomeCharacterTalkUtility.TryDecideGatherPositions(participants, out var standPositions, hashSet))
					{
						return null;
					}
					list3 = standPositions;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarAITalkData> memberTalkDatas = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarAITalkData>(participants.Count);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list4 = participants;
				int num5 = 0;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarAITalkData> list5;
				while (true)
				{
					int count2 = list4.Count;
					list5 = memberTalkDatas;
					if (num5 >= count2)
					{
						break;
					}
					list5.Add(NPCAvatarAITalkData.CreateCommonSomeCharacterTalkData(masterTalk, masterMysekaiCharacterTalkPreActionByTalkId, list3[num5], _presenter, participants));
					list4 = participants;
					num5++;
				}
				NPCAvatarAITalkData selfTalkData = list5[0];
				long planId = 0L;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
				return new NPCObjectivePlan(() =>
				{
					_presenter.ActionModel?.SetPendingTalkData(selfTalkData);
					long num6 = NPCTalkReservationUtility.IssuePlanId();
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list6 = participants;
					planId = num6;
					for (int num7 = 1; num7 < list6.Count; num7++)
					{
						NPCAvatarPresenter nPCAvatarPresenter2 = list6[num7];
						if (!NPCCommonSomeCharacterTalkUtility.TryRecruitMember(nPCAvatarPresenter2, memberTalkDatas[num7], selfTalkData) && NPCTalkReservationUtility.CanReserve(nPCAvatarPresenter2, _model.CurrentSiteType))
						{
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarAITalkData> list7 = memberTalkDatas;
							if (NPCTalkReservationUtility.TryReserve(nPCAvatarPresenter2, new NPCTalkReservation(mainPlanTalkData: selfTalkData, kind: NPCTalkReservationKind.CommonSomeCharacter, planId: planId, memberTalkData: list7[num7])))
							{
								reservedMembers.Add(nPCAvatarPresenter2);
							}
						}
						list6 = participants;
						if (list6 == null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					_presenter.ActionModel?.SetPendingReservationPlan(new NPCTalkReservationPlan(planId, reservedMembers));
					NPCObjectiveDecider nPCObjectiveDecider = this;
					return new MoveToPositionUpperState(targetPosition: selfTalkData.TargetPosition, presenter: nPCObjectiveDecider._presenter, model: nPCObjectiveDecider._model)
					{
						CanBeRecruited = false
					};
				}, (NPCUpperStateResult result) =>
				{
					NPCAvatarAITalkData nPCAvatarAITalkData = _presenter.ActionModel?.ConsumePendingTalkData();
					NPCObjectiveDecider nPCObjectiveDecider = this;
					NPCAvatarPresenter presenter = nPCObjectiveDecider._presenter;
					NPCAvatarModel model2 = nPCObjectiveDecider._model;
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk2 = masterTalk;
					if (nPCAvatarAITalkData == null)
					{
						nPCAvatarAITalkData = selfTalkData;
					}
					return new CommonSomeCharacterCommunicationLowerState(planId: planId, presenter: presenter, model: model2, arrivalContext: result, masterTalk: masterTalk2, talkData: nPCAvatarAITalkData, memberTalkDatas: memberTalkDatas, reservedMembers: reservedMembers);
				});
			}
			return null;
		}

		private NPCObjectivePlan CreateAlreadyReadFixtureTalkPlan()
		{
			int num = MysekaiTalkUtility.LotteryAlreadyReadTalkId(_presenter);
			if (num == 0)
			{
				return CreateGeneralTalkPlan();
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
			NPCObjectivePlan nPCObjectivePlan;
			if (masterMysekaiCharacterTalk != null && masterMysekaiCharacterTalk.IsCommonSomeCharacterTalk)
			{
				nPCObjectivePlan = CreateCommonSomeCharacterTalkPlan(masterMysekaiCharacterTalk);
				if (nPCObjectivePlan == null)
				{
					return CreateGeneralTalkPlan();
				}
			}
			else
			{
				FixtureController targetCharacterTalkFixture = MysekaiTalkUtility.GetTargetCharacterTalkFixture(num, _presenter);
				if (targetCharacterTalkFixture == null)
				{
					return CreateGeneralTalkPlan();
				}
				nPCObjectivePlan = CreateFixtureTalkPlan(num, targetCharacterTalkFixture);
				if (nPCObjectivePlan == null)
				{
					return CreateGeneralTalkPlan();
				}
			}
			return nPCObjectivePlan;
		}

		private NPCObjectivePlan CreateFixtureTalkPlan(int talkId, FixtureController fixture)
		{
			if (fixture.TryReserve(_presenter))
			{
				NPCAvatarAITalkData talkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(_model.AIModel, talkId, _presenter, fixture);
				NPCAvatarAITalkData nPCAvatarAITalkData = talkData;
				if (nPCAvatarAITalkData != null)
				{
					if (!_presenter.CanReachAssignedActionPoint(fixture, nPCAvatarAITalkData))
					{
						fixture.Unreserve(_presenter);
						return null;
					}
					if (NPCMultiFixtureRecruitUtility.IsMultiCharacterFixtureTalk(talkData) && !NPCMultiFixtureRecruitUtility.CanRecruitOrReserveAllSubCharacters(_presenter, talkData))
					{
						fixture.Unreserve(_presenter);
						return null;
					}
					global::UnityEngine.Vector3? actionPointPos = _presenter.GetActionPointPositionFromTalkData(fixture, talkData);
					return new NPCObjectivePlan(() =>
					{
						_presenter.ActionModel?.SetPendingTalkData(talkData);
						NPCMultiFixtureRecruitUtility.TryRecruitForPendingTalk(_presenter, talkData);
						NPCObjectiveDecider nPCObjectiveDecider = this;
						MoveToFixtureUpperState moveToFixtureUpperState = new MoveToFixtureUpperState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, fixture, actionPointPos);
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
						if (nPCAvatarCharacters != null)
						{
							if (nPCAvatarCharacters.Count < 2)
							{
								return moveToFixtureUpperState;
							}
							moveToFixtureUpperState.CanBeRecruited = false;
						}
						return moveToFixtureUpperState;
					}, actionPointPosition: actionPointPos, talkData: talkData, createLowerOverride: null, targetFixture: fixture);
				}
				fixture.Unreserve(_presenter);
				return null;
			}
			return null;
		}

		private NPCObjectivePlan CreateNoneTalkPlan()
		{
			return CreateNoneTalkPlanFromTalkData(NPCAvatarAITalkDataFactory.CreateNoneTalkData(_presenter));
		}

		private NPCObjectivePlan CreateNoneTalkPlanFromTalkData(NPCAvatarAITalkData talkData)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = talkData;
			if (nPCAvatarAITalkData != null)
			{
				FixtureController fixture = nPCAvatarAITalkData.TargetFixture;
				FixtureController fixtureController = fixture;
				if (fixtureController == null)
				{
					return null;
				}
				if (!_presenter.CanReachAssignedActionPoint(fixtureController, talkData))
				{
					return null;
				}
				if (!fixture.TryReserve(_presenter))
				{
					return null;
				}
				global::UnityEngine.Vector3? actionPointPos = _presenter.GetActionPointPositionFromTalkData(fixture, talkData);
				return new NPCObjectivePlan(() =>
				{
					_presenter.ActionModel?.SetPendingTalkData(talkData);
					_presenter.ActionModel?.SetSkipNextRest(skip: true);
					NPCObjectiveDecider nPCObjectiveDecider = this;
					return new MoveToFixtureUpperState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, fixture, actionPointPos);
				}, (NPCUpperStateResult result) =>
				{
					NPCAvatarAITalkData talkData2 = _presenter.ActionModel?.ConsumePendingTalkData();
					NPCObjectiveDecider nPCObjectiveDecider = this;
					return new NoneTalkFixtureActionLowerState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, result, talkData2);
				}, actionPointPosition: actionPointPos, talkData: talkData, targetFixture: fixture);
			}
			return null;
		}

		private NPCObjectivePlan CreateCommonFixtureTalkPlan()
		{
			(bool, NPCAvatarAITalkData) tuple = NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(_model.AIModel, _presenter);
			if (tuple.Item1)
			{
				FixtureController fixture = ((tuple.Item2 != null) ? tuple.Item2.TargetFixture : null);
				FixtureController fixtureController = fixture;
				if (fixtureController == null)
				{
					return CreateGeneralTalkPlan();
				}
				if (!fixtureController.TryReserve(_presenter))
				{
					return CreateGeneralTalkPlan();
				}
				return new NPCObjectivePlan(() =>
				{
					NPCObjectiveDecider nPCObjectiveDecider = this;
					return new MoveToFixtureUpperState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, fixture);
				}, (NPCUpperStateResult result) =>
				{
					NPCObjectiveDecider nPCObjectiveDecider = this;
					return new CommonFixtureTweetLowerState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, result);
				});
			}
			return CreateGeneralTalkPlan();
		}

		private NPCObjectivePlan CreateGeneralTalkPlan()
		{
			global::UnityEngine.Vector3 vector = NPCAvatarAITalkDataFactory.DecideGeneralTalkDestination(_model.AIModel, _presenter);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = null;
			global::UnityEngine.Vector3 destination = vector;
			int num = MysekaiTalkUtility.LotteryGeneralTalkId(_presenter);
			if (num != 0)
			{
				masterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
			}
			if (masterTalk != null)
			{
				_model.AIModel.SetTweetId(0);
				_model.AIModel.SetTweetId(masterTalk);
				NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(_model.AIModel, masterTalk, _presenter);
				if (nPCAvatarAITalkData != null)
				{
					_model.AIModel.SetAITalkDataDirectly(nPCAvatarAITalkData);
				}
			}
			return new NPCObjectivePlan(() =>
			{
				NPCObjectiveDecider nPCObjectiveDecider = this;
				return new MoveToPositionUpperState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, destination, toleratesNoneRoute: true);
			}, (NPCUpperStateResult result) =>
			{
				NPCObjectiveDecider nPCObjectiveDecider = this;
				return new GeneralTalkLowerState(nPCObjectiveDecider._presenter, nPCObjectiveDecider._model, result, masterTalk);
			});
		}
	}
}
