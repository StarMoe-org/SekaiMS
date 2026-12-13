using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiAfterEditNPCUtility
	{
		private const float READ_TALK_REPLAY_RATE = 0.3f;

		public static async global::Cysharp.Threading.Tasks.UniTask OnEdit(global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse response, FixtureController[] updateFixtures, global::Sekai.MysekaiSiteType editedSiteType, global::System.Threading.CancellationToken ct)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateForTutorialTalkList();
			}
			else
			{
				MysekaiTalkDataStore instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance;
				instance.UpdateTalkList(response.lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories, response.lotteryOtherMysekaiCharacterTalkWithReadHistories, response.deletedMysekaiCharacterTalkIds);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> targetCharacters = await ExecuteAfterEditNPCAction(updateFixtures, editedSiteType, ct);
			if (targetCharacters == null)
			{
				return;
			}
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => !targetCharacters.Contains(npc)))
			{
				if (CanUpdateObjectiveInTutorial(item))
				{
					item.ForceUpdateObjective();
				}
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>> ExecuteAfterEditNPCAction(FixtureController[] updateFixtures, global::Sekai.MysekaiSiteType editedSiteType, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = LotteryHighPriorityReactionTalk(updateFixtures);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> targetCharacters;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> result;
			if (masterMysekaiCharacterTalk != null)
			{
				int[] characterUnitIds = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().GameCharacterUnitIds.Where((int id) => id != 0).ToArray();
				targetCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPCs(characterUnitIds).ToList();
				if (targetCharacters.Any((NPCAvatarPresenter character) =>
				{
					NPCHFSMController hFSMController = character.HFSMController;
					if (hFSMController != null)
					{
						NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
						if (currentLowerState == null)
						{
							return false;
						}
						bool flag = currentLowerState is TutorialWaitLowerState;
						if (!flag)
						{
							return false;
						}
						TutorialWaitLowerState tutorialWaitLowerState = currentLowerState as TutorialWaitLowerState;
						return flag;
					}
					return false;
				}))
				{
					result = null;
					return result;
				}
				await ExecuteHighPriorityTalk(masterMysekaiCharacterTalk, targetCharacters, updateFixtures, default);
			}
			else
			{
				targetCharacters = LotteryAfterEditReactionCharacters(editedSiteType).ToList();
				if (targetCharacters.Any((NPCAvatarPresenter character) =>
				{
					NPCHFSMController hFSMController = character.HFSMController;
					if (hFSMController != null)
					{
						NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
						if (currentLowerState == null)
						{
							return false;
						}
						bool flag = currentLowerState is TutorialWaitLowerState;
						if (!flag)
						{
							return false;
						}
						TutorialWaitLowerState tutorialWaitLowerState = currentLowerState as TutorialWaitLowerState;
						return flag;
					}
					return false;
				}))
				{
					result = null;
					return result;
				}
				await ExecuteAfterEditLayout(targetCharacters, ct);
			}
			result = targetCharacters;
			return result;
		}

		private static global::Sekai.ApiData.MasterMysekaiCharacterTalk LotteryHighPriorityReactionTalk(FixtureController[] updateFixtures)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = LotteryReactionTalk(updateFixtures, targetsReadTalks: false);
			if (masterMysekaiCharacterTalk == null)
			{
				if (!(UnityEngine.Random.value < 0.3f))
				{
					return null;
				}
				return LotteryReactionTalk(updateFixtures, targetsReadTalks: true);
			}
			return masterMysekaiCharacterTalk;
		}

		private static bool CanReplayReadTalk()
		{
			return UnityEngine.Random.value < 0.3f;
		}

		private static global::Sekai.ApiData.MasterMysekaiCharacterTalk LotteryReactionTalk(FixtureController[] updateFixtures, bool targetsReadTalks)
		{
			int talkId = default;
			MysekaiTalkData[] matchConditionTalkDataList = GetMatchConditionTalkDataList(updateFixtures, targetsReadTalks);
			global::UnityEngine.Vector3 centerPos = GetCenterPosition(updateFixtures);
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.OrderBy((NPCAvatarPresenter npc) =>
			{
				global::UnityEngine.Vector3 position = npc.Position;
				float x = centerPos.x;
				float y = centerPos.y;
				float z = centerPos.z;
				return (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
			}).GetEnumerator();
			global::Sekai.ApiData.MasterMysekaiCharacterTalk result;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (!CanUpdateObjectiveInTutorial(current) || (talkId = MysekaiTalkUtility.LotteryTalkId(current, matchConditionTalkDataList)) == 0)
					{
						continue;
					}
					result = matchConditionTalkDataList.First((MysekaiTalkData talk) => talk.MysekaiMasterCharacterTalkId == talkId).MasterMysekaiCharacterTalk;
					goto IL_0162;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0198;
			}
			ex2 = null;
			IL_0198:
			if (enumerator != null)
			{
				result = null;
				goto IL_01ba;
			}
			result = null;
			goto IL_01c9;
			IL_0162:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01ba;
			}
			ex2 = null;
			IL_01c9:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_01ba:
			enumerator.Dispose();
			goto IL_01c9;
		}

		private static MysekaiTalkData[] GetMatchConditionTalkDataList(FixtureController[] updateFixtures, bool targetsReadTalks)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiTalkData> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiTalkData>();
			foreach (MysekaiTalkData talk in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList)
			{
				if (talk.IsRead != targetsReadTalks)
				{
					continue;
				}
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talk.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
				if (mysekaiCharacterTalkConditions == null)
				{
					continue;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = mysekaiCharacterTalkConditions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				if (masterMysekaiCharacterTalkCondition == null || updateFixtures.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					FixtureController fixtureController = updateFixtures[(nint)num];
					if (fixtureController.FixtureId == masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue && MysekaiTalkUtility.CanUseFixtureCaseActionPoints(talk.MysekaiMasterCharacterTalkId, fixtureController) && CanActionTargetFixture(fixtureController))
					{
						bool flag = hashSet.Add(talk);
						break;
					}
					if (num2 + 1 >= updateFixtures.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			return hashSet.ToArray();
		}

		private static bool CanActionTargetFixture(FixtureController fixture)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!MysekaiTalkUtility.CanActionableFixture(enumerator.Current, fixture))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private static global::UnityEngine.Vector3 GetCenterPosition(FixtureController[] fixtures)
		{
			int num = fixtures.Count();
			int num2 = fixtures.Length;
			float num3 = global::UnityEngine.Vector3.zero.y;
			float num4 = global::UnityEngine.Vector3.zero.z;
			float num5 = global::UnityEngine.Vector3.zero.x;
			if (num2 >= 1)
			{
				long num6 = 0L;
				int num7 = 0;
				global::UnityEngine.Vector3 position;
				while (true)
				{
					position = fixtures[(nint)num6].ViewObject.transform.position;
					if (num7 + 1 >= fixtures.Length)
					{
						break;
					}
					ulong num8 = (uint)(num7 + 1);
					int num9 = num7 + 1;
					float num10 = num5 + position.x;
					float num11 = num3 + position.y;
					num4 += position.z;
					num3 = num11;
					num5 = num10;
					num7 = num9;
					num6 = (long)num8;
				}
				float num12 = num5 + position.x;
				float num13 = num3 + position.y;
				num4 += position.z;
				num3 = num13;
				num5 = num12;
				return new global::UnityEngine.Vector3
				{
					x = num5 / (float)num,
					y = num3 / (float)num,
					z = num4 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num5 / (float)num,
				y = num3 / (float)num,
				z = num4 / (float)num
			};
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ExecuteHighPriorityTalk(global::Sekai.ApiData.MasterMysekaiCharacterTalk highPriorityTalk, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> characters, FixtureController[] updateFixtures, global::System.Threading.CancellationToken ct)
		{
			if (highPriorityTalk == null)
			{
				return;
			}
			NPCAvatarPresenter nPCAvatarPresenter;
			if (characters.Count < 2)
			{
				nPCAvatarPresenter = characters.First();
			}
			else
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk2 = highPriorityTalk;
					return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk2.id;
				});
				if (masterMysekaiCharacterTalkSomeCharacterTalk == null)
				{
					return;
				}
				nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(masterMysekaiCharacterTalkSomeCharacterTalk.mainGameCharacterUnitId);
			}
			if (nPCAvatarPresenter != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = highPriorityTalk.GetMysekaiCharacterTalkConditions().First((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = highPriorityTalk;
				FixtureController targetFixture = GetTargetCharacterTalkFixture(masterMysekaiCharacterTalk.id, nPCAvatarPresenter, masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue, updateFixtures);
				if (nPCAvatarPresenter.TryCancelCurrentObjective())
				{
					nPCAvatarPresenter.ForceUpdateHighPriorityFixtureReactionObjective(highPriorityTalk, targetFixture);
				}
			}
		}

		private static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter mainCharacter, int fixtureId, FixtureController[] updateFixtures)
		{
			FixtureController fixtureController;
			if (updateFixtures.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					fixtureController = updateFixtures[(nint)num];
					if (fixtureController.FixtureId == fixtureId && MysekaiTalkUtility.CanUseFixtureCaseActionPoints(talkId, fixtureController) && MysekaiTalkUtility.CanActionableFixture(mainCharacter, fixtureController))
					{
						break;
					}
					if (num2 + 1 < updateFixtures.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					fixtureController = null;
					break;
				}
			}
			else
			{
				fixtureController = null;
			}
			return fixtureController;
		}

		private static bool CanUpdateObjectiveInTutorial(NPCAvatarPresenter npc)
		{
			if (!MysekaiTutorialManager.IsTutorial || npc.TalkData.NpcAvatarAITalkType != NPCAvatarAITalkType.TutorialWaiting)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					if (npc.TalkData == null)
					{
						return true;
					}
					if (npc.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.TutorialWaiting)
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask ExecuteAfterEditLayout(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> afterEditCharacters, global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = afterEditCharacters.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator)enumerator).Current;
					if (CanUpdateObjectiveInTutorial(current) && current.TryCancelCurrentObjective())
					{
						current.ForceUpdateAfterEditReactionObjective();
						await global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(500, 1000), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> LotteryAfterEditReactionCharacters(global::Sekai.MysekaiSiteType siteType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> source = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter x) => x.CurrentSiteType == siteType).ToList();
			if (source.Any())
			{
				global::UnityEngine.Vector3 playerPosition = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = source.OrderBy((NPCAvatarPresenter x) =>
				{
					float x2 = playerPosition.x;
					float y = playerPosition.y;
					float z = playerPosition.z;
					global::UnityEngine.Vector3 position = x.Position;
					return (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x2 - position.x) * (x2 - position.x) + (y - position.y) * (y - position.y)));
				}).ToList();
				int count = list.Count;
				int maxExclusive;
				if ((float)global::System.Math.Ceiling((float)count * 0.5f) == float.PositiveInfinity)
				{
					maxExclusive = -2147483647;
				}
				else
				{
					float num = (float)global::System.Math.Ceiling((float)count * 0.5f);
					maxExclusive = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) + 1;
				}
				return list.Take(UnityEngine.Random.Range(1, maxExclusive));
			}
			return (NPCAvatarPresenter[])global::System.Linq.Enumerable.Empty<NPCAvatarPresenter>();
		}
	}
}
