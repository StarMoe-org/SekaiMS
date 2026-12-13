using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiTalkUtility
	{
		private static global::System.Collections.Generic.Dictionary<int, int> _actionFixtureCache = new global::System.Collections.Generic.Dictionary<int, int>();

		private const int LARGE_GROUP_PRIORITY_MIN_MEMBER_COUNT = 3;

		private const int MAX_WEIGHTED_MEMBER_COUNT = 4;

		private static bool IsMatchIgnoreGateTalkIfEntryRecent(ITalkCharacter npc, MysekaiTalkData talkData)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
			if (mysekaiCharacterTalkConditions != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = mysekaiCharacterTalkConditions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				if (masterMysekaiCharacterTalkCondition != null)
				{
					FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
					if (gateFixture == null)
					{
						return false;
					}
					if (gateFixture.FixtureId != masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue)
					{
						return true;
					}
					return npc.ElapsedTimeSinceInitialized > (float)global::Sekai.ClientConfig.Mysekai.CharacterGateActionElapsedTime;
				}
				return true;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"talk id: {talkData.MysekaiMasterCharacterTalkId}の条件が存在しませんでした");
			return true;
		}

		private static void CacheCharacterAndFixture(ITalkCharacter character, int talkId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId).GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition talk) => talk.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition == null)
			{
				return;
			}
			int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
			if (mysekaiCharacterTalkConditionTypeValue != 0)
			{
				if (_actionFixtureCache.ContainsKey(character.CharacterUnitId))
				{
					bool flag = _actionFixtureCache.Remove(character.CharacterUnitId);
				}
				_actionFixtureCache.Add(character.CharacterUnitId, mysekaiCharacterTalkConditionTypeValue);
			}
		}

		private static bool WithoutPrevSelectedFixture(ITalkCharacter character, MysekaiTalkData talk)
		{
			if (_actionFixtureCache.TryGetValue(character.CharacterUnitId, out var value))
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talk.MasterMysekaiCharacterTalk.id);
				if (masterMysekaiCharacterTalk != null)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition2) => masterMysekaiCharacterTalkCondition2.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
					if (masterMysekaiCharacterTalkCondition == null)
					{
						return true;
					}
					int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
					if (mysekaiCharacterTalkConditionTypeValue == 0)
					{
						return true;
					}
					return value != mysekaiCharacterTalkConditionTypeValue;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"talk id: {talk.MasterMysekaiCharacterTalk.id}のマスタが存在しませんでした");
				return true;
			}
			return true;
		}

		private static bool IsFixtureAction(MysekaiTalkData talk)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talk.MasterMysekaiCharacterTalk.id).GetMysekaiCharacterTalkConditions().Any((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition) => masterMysekaiCharacterTalkCondition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
		}

		public static int LotteryTalkId(ITalkCharacter character, int fixtureId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData>();
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList;
			for (int num = 0; num < talkList.Count; num++)
			{
				MysekaiTalkData mysekaiTalkData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList[num];
				if (MatchesLotteryConditions(character, fixtureId, mysekaiTalkData))
				{
					list.Add(mysekaiTalkData);
				}
				talkList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList;
			}
			if (list.Count != 0)
			{
				return list.RandomPick()?.MysekaiMasterCharacterTalkId ?? 0;
			}
			return 0;
		}

		internal static bool MatchesLotteryConditions(ITalkCharacter character, int fixtureId, MysekaiTalkData talk)
		{
			if (!IsMatchedPrevTalk(character.CharacterUnitId, talk))
			{
				if (!IsMatchedFixtureConditionByFixtureId(character, fixtureId, talk))
				{
					return false;
				}
				if (!CanPlayableFixtureCondition(character, talk))
				{
					return false;
				}
				if (!IsSamePuttingFixture(character, talk))
				{
					return false;
				}
				if (!IsMatchedFixtureMotionArea(talk))
				{
					return false;
				}
				if (!IsMatchedCharactersAndSiteCondition(character, talk))
				{
					return false;
				}
				return IsMatchedCondition(character, talk);
			}
			return false;
		}

		public static int DebugLotteryTalkId(ITalkCharacter character, int fixtureId)
		{
			MysekaiTalkData[] array = (from talk in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList
				where IsMatchedFixtureConditionByFixtureId(character, fixtureId, talk)
				where DebugCanPlayableFixtureCondition(character, talk)
				where IsSamePuttingFixture(character, talk)
				where IsMatchedCharactersAndSiteCondition(character, talk)
				where IsMatchedCondition(character, talk)
				select talk).ToArray();
			return array[UnityEngine.Random.Range(0, array.Length)].MysekaiMasterCharacterTalkId;
		}

		private static bool IsMatchedFixtureMotionArea(MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition != null)
			{
				int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
				int? num = null;
				num = mysekaiCharacterTalkConditionTypeValue;
				if (!num.HasValue)
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(num.Value).Any((FixtureController fixture) => !fixture.GetMotionArea().IsOverlap);
			}
			return true;
		}

		private static bool IsSamePuttingFixture(ITalkCharacter character, MysekaiTalkData talk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = talk.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition != null)
			{
				int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
				int? num = null;
				num = mysekaiCharacterTalkConditionTypeValue;
				if (!num.HasValue)
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(num.Value).Any((FixtureController fixture) => fixture.LocatedSiteType == character.CurrentSiteType);
			}
			return true;
		}

		public static int LotteryGeneralTalkId(ITalkCharacter character)
		{
			MysekaiTalkData[] array = (from talk in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList
				where IsMatchedSingleCharacterCondition(character.CharacterUnitId, talk)
				where IsGeneralTalk(talk)
				where !IsMatchedPrevTalk(character.CharacterUnitId, talk)
				where IsMatchedGeneralCondition(talk)
				where IsMatchedEnvironmentSiteCondition(character, talk)
				where CanPlayableFixtureCondition(character, talk)
				select talk).ToArray();
			int num = array.Length;
			if (num != 0)
			{
				return array[UnityEngine.Random.Range(0, num)].MysekaiMasterCharacterTalkId;
			}
			(bool, int) prevTalkId = GetPrevTalkId(character);
			return prevTalkId.Item1 ? prevTalkId.Item2 : 0;
		}

		private static (bool isSucceed, int talkId) GetPrevTalkId(ITalkCharacter character)
		{
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId);
			bool item;
			int num;
			if (nPCAvatarPresenter != null)
			{
				NPCAvatarAITalkData prevAITalkData = nPCAvatarPresenter.PrevAITalkData;
				if (prevAITalkData == null)
				{
					item = false;
					num = 0;
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = prevAITalkData.MasterMysekaiCharacterTalk;
					if (masterMysekaiCharacterTalk == null)
					{
						item = false;
						num = 0;
					}
					else
					{
						num = masterMysekaiCharacterTalk.id;
						item = num != 0;
					}
				}
			}
			else
			{
				item = false;
				num = 0;
			}
			(bool, int) tuple = default;
			return (isSucceed: item, talkId: num);
		}

		public static int[] LotteryAllGeneralTalk(ITalkCharacter character)
		{
			return (from x in (from talk in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList
					where IsMatchedSingleCharacterCondition(character.CharacterUnitId, talk)
					where IsGeneralTalk(talk)
					where IsMatchedGeneralCondition(talk)
					where IsMatchedEnvironmentSiteCondition(character, talk)
					select talk).ToArray()
				select x.MysekaiMasterCharacterTalkId).ToArray();
		}

		public static bool IsGeneralTalk(MysekaiTalkData talkData)
		{
			bool result = default;
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> enumerator;
			global::System.Exception ex2;
			if (mysekaiCharacterTalkConditions != null)
			{
				enumerator = mysekaiCharacterTalkConditions.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.MysekaiCharacterTalkConditionType characterTalkConditionType = enumerator.Current.CharacterTalkConditionType;
						if ((uint)characterTalkConditionType <= 4u && (((1 << (int)characterTalkConditionType) & 3) | (int)((((uint)(1 << (int)characterTalkConditionType) >> 4) & 1) << 4)) != 0)
						{
							goto IL_0128;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0170;
				}
				ex2 = null;
				goto IL_0170;
			}
			return false;
			IL_01a9:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0170:
			if (enumerator != null)
			{
				result = false;
				enumerator.Dispose();
				goto IL_01a9;
			}
			result = false;
			goto IL_01a9;
			IL_0128:
			if (enumerator != null)
			{
				ex2 = null;
				result = true;
				enumerator.Dispose();
				goto IL_01a9;
			}
			ex2 = null;
			result = true;
			goto IL_01a9;
		}

		private static bool IsMatchedFixtureCondition(ITalkCharacter character, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = masterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition != null)
			{
				int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
				FixtureController[] array = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(mysekaiCharacterTalkConditionTypeValue).ToArray();
				if (array.Length == 0)
				{
					return false;
				}
				if (!array.Any((FixtureController fixture) => fixture.LocatedSiteType == character.CurrentSiteType))
				{
					return false;
				}
				return masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue == mysekaiCharacterTalkConditionTypeValue;
			}
			return false;
		}

		private static bool IsMatchedFixtureConditionByFixtureId(ITalkCharacter character, int fixtureId, MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition != null)
			{
				FixtureController[] array = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(fixtureId).ToArray();
				if (array.Length == 0)
				{
					return false;
				}
				if (!array.Any((FixtureController fixture) => fixture.LocatedSiteType == character.CurrentSiteType))
				{
					return false;
				}
				return masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue == fixtureId;
			}
			return false;
		}

		public static bool CanPlayableFixtureCondition(ITalkCharacter character, MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = talkData.MasterMysekaiCharacterTalk;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator;
			bool flag;
			global::System.Exception ex2;
			if (masterMysekaiCharacterTalkCondition != null)
			{
				int[] none0GameCharacterUnitIds = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds;
				int num = none0GameCharacterUnitIds.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (character == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num4 = none0GameCharacterUnitIds[(nint)num2];
						if (num4 != character.CharacterUnitId)
						{
							NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num4);
							if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
							{
								return false;
							}
							if (!CanRecruitOrReserveTalkMember(character, nPCAvatarPresenter))
							{
								return false;
							}
						}
						int num5 = none0GameCharacterUnitIds.Length;
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
					}
				}
				enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue).GetEnumerator();
				try
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							break;
						}
						FixtureController current = enumerator.Current;
						if (CanUseFixtureCaseActionPoints(talkData.MysekaiMasterCharacterTalkId, current) && CanActionableFixture(character, current))
						{
							goto IL_0315;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_034b;
				}
				ex2 = null;
				goto IL_034b;
			}
			if (masterMysekaiCharacterTalk.IsCommonSomeCharacterTalk)
			{
				return CanReserveAllCommonSomeCharacterTalkMembers(character, talkData);
			}
			return true;
			IL_0375:
			enumerator.Dispose();
			goto IL_0384;
			IL_0315:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0375;
			}
			ex2 = null;
			IL_0384:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_034b:
			if (enumerator != null)
			{
				flag = false;
				goto IL_0375;
			}
			flag = false;
			goto IL_0384;
		}

		private static bool CanReserveAllCommonSomeCharacterTalkMembers(ITalkCharacter character, MysekaiTalkData talkData)
		{
			int[] none0GameCharacterUnitIds = talkData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds;
			int num = none0GameCharacterUnitIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (character == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num4 = none0GameCharacterUnitIds[(nint)num2];
					if (num4 != character.CharacterUnitId)
					{
						NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num4);
						if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
						{
							return false;
						}
						if (!CanRecruitOrReserveTalkMember(character, nPCAvatarPresenter))
						{
							return false;
						}
					}
					int num5 = none0GameCharacterUnitIds.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
				return true;
			}
			return true;
		}

		public static bool CanActionableFixture(ITalkCharacter character, FixtureController fixture)
		{
			if (IsAvailableFixtureCaseCharacter(character, fixture))
			{
				return IsAvailableFixtureCasePutStatus(character, fixture);
			}
			return false;
		}

		private static bool IsAvailableFixtureCaseCharacter(ITalkCharacter character, FixtureController fixture)
		{
			if (!fixture.NPCOnlyTalkUsingFlag)
			{
				if (fixture.IsAnyActionSlotUsing())
				{
					return false;
				}
				{
					foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => npc != character))
					{
						if (item != character)
						{
							if (item.ActionModel?.PendingTalkData?.TargetFixture == fixture)
							{
								return false;
							}
							if (item.TalkData != null && item.TalkData.TargetFixture == fixture)
							{
								return false;
							}
						}
					}
					return true;
				}
			}
			return false;
		}

		private static bool IsAvailableFixtureCasePutStatus(ITalkCharacter character, FixtureController fixture)
		{
			if (character.CurrentSiteType == fixture.LocatedSiteType)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(fixture.LocatedSiteType);
				if (site != null)
				{
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId);
					if (nPCAvatarPresenter != null && !nPCAvatarPresenter.UnmovableFixtureList.Any((MysekaiUniqueID fixtureUniqueId) => fixtureUniqueId == fixture.UId))
					{
						global::UnityEngine.Vector3 position = character.Position;
						global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
						if (!((float)global::System.Math.Sqrt((position.z - globalPosition.z) * (position.z - globalPosition.z) + ((position.x - globalPosition.x) * (position.x - globalPosition.x) + (position.y - globalPosition.y) * (position.y - globalPosition.y))) > 1000f) && !fixture.GetMotionArea().IsOverlap)
						{
							if ((byte)fixture.GetGridPosition().Y == 0)
							{
								return true;
							}
							GridPosition gridPosition = fixture.GetGridPosition() + GridPosition.Down;
							TileData tileData = site.SiteModel.GetTileData(fixture.LayoutData.LayoutType, gridPosition);
							if (tileData.IsExists)
							{
								return !MysekaiFixtureUtility.IsBlock(tileData.FixtureId);
							}
						}
					}
				}
			}
			return false;
		}

		private static bool CanReachActionableFixture(NPCAvatarPresenter characterPresenter, FixtureController fixture, bool approachesActionPoint)
		{
			if (characterPresenter != null)
			{
				if (approachesActionPoint)
				{
					return characterPresenter.CanReachFixtureActionPoint(fixture);
				}
				return characterPresenter.CanReachNearFixture(fixture);
			}
			return false;
		}

		private static bool ApproachesActionPointByTalkId(int talkId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(talkId);
			if (masterMysekaiCharacterTalkPreActionByTalkId == null)
			{
				return false;
			}
			if (masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId != 0)
			{
				return true;
			}
			return masterMysekaiCharacterTalkPreActionByTalkId.IsWaitWithCommunication;
		}

		public static bool CanUseFixtureCaseActionPoints(int talkId, FixtureController fixture)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(talkId);
			if (masterMysekaiCharacterTalkPreActionByTalkId == null)
			{
				return false;
			}
			int mysekaiCharacterTalkFixtureTimelineGroupId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId;
			if (mysekaiCharacterTalkFixtureTimelineGroupId != 0)
			{
				return CanUseFixtureCaseActionPointsCaseTimelineGroupId(mysekaiCharacterTalkFixtureTimelineGroupId, fixture);
			}
			return true;
		}

		public static bool CanUseFixtureCaseActionPointsCaseTimelineGroupId(int groupId, FixtureController fixture)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] masterMysekaiFixtureNPCTimelines = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureNPCTimelines(groupId);
			if (masterMysekaiFixtureNPCTimelines != null)
			{
				return CanUseFixtureCaseActionPoints(fixture, masterMysekaiFixtureNPCTimelines);
			}
			return false;
		}

		private static bool CanUseFixtureCaseActionPoints(FixtureController fixture, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline[] timelines)
		{
			if (timelines.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint mysekaiCharacterTalkActionPoint;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = timelines[(nint)num];
					mysekaiCharacterTalkActionPoint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkActionPoint(masterMysekaiCharacterTalkFixtureTimeline.mysekaiCharacterTalkActionPointId);
					if (mysekaiCharacterTalkActionPoint != null)
					{
						break;
					}
					if (num2 + 1 < timelines.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return false;
				}
				global::System.Collections.Generic.Dictionary<int, int>.Enumerator enumerator = mysekaiCharacterTalkActionPoint.GetGameCharacterUnitIdActionPointDictionary().GetEnumerator();
				int num3;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = fixture.IsPlayableActionPoints(enumerator.Current.Key);
							goto IL_01a5;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num3 = 0;
							break;
						}
						throw;
					}
					num3 = 8;
					IL_01d8:
					enumerator.Dispose();
					break;
					IL_01a5:
					if (flag)
					{
						continue;
					}
					num3 = 7;
					goto IL_01d8;
				}
				return num3 != 7;
			}
			return false;
		}

		private static bool DebugCanPlayableFixtureCondition(ITalkCharacter character, MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			if (masterMysekaiCharacterTalkCondition != null)
			{
				if (CanPlayableFixtureCondition(character, talkData))
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator();
					int num;
					while (true)
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> availableFixtures;
						try
						{
							if (enumerator.MoveNext())
							{
								if (enumerator.Current.TalkData == null || enumerator.Current.TalkData.TargetFixture == null || enumerator.Current.TalkData.TargetFixture.FixtureId != masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue)
								{
									continue;
								}
								availableFixtures = GetAvailableFixtures(enumerator.Current.TalkData.TargetFixture.FixtureId);
								goto IL_0253;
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
						num = 8;
						IL_029d:
						enumerator.Dispose();
						break;
						IL_0253:
						if (availableFixtures.Count != 0)
						{
							continue;
						}
						num = 7;
						goto IL_029d;
					}
					return num != 7;
				}
				return false;
			}
			return true;
		}

		private static bool IsExistsActionPoint(global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition)
		{
			if (condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixturesBy(condition.mysekaiCharacterTalkConditionTypeValue).First().ActionPoints.Count > 0;
			}
			return false;
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetAvailableFixtures(int fixtureId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(fixtureId).ToList();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (nPC.TalkData == null || nPC.TalkData.TargetFixture == null)
				{
					continue;
				}
				foreach (FixtureController item in list)
				{
					list2.Add(item);
				}
			}
			return list2;
		}

		private static bool IsMatchedEnvironmentSiteCondition(ITalkCharacter character, MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiSiteGroup[] masterMysekaiSiteGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteGroup(talkData.MasterMysekaiCharacterTalk.mysekaiSiteGroupId);
			bool result;
			if (masterMysekaiSiteGroup != null)
			{
				int[] array = masterMysekaiSiteGroup.Select((global::Sekai.ApiData.MasterMysekaiSiteGroup x) => x.mysekaiSiteId).ToArray();
				int num = array.Length;
				if (num < 1)
				{
					result = false;
				}
				else
				{
					result = num > 0;
					long num2 = 0L;
					while (true)
					{
						int siteId = array[(nint)num2];
						global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
						if (character.CurrentSiteType == masterMysekaiSite.SiteType)
						{
							break;
						}
						int num3 = array.Length;
						if (num2 + 1L < num3)
						{
							long num4 = num2 + 1L;
							result = num2 + 1L < num3;
							num2 = num4;
							continue;
						}
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		private static bool IsMatchedCondition(ITalkCharacter character, MysekaiTalkData talkData)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
			if (mysekaiCharacterTalkConditions != null)
			{
				using (global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> enumerator = mysekaiCharacterTalkConditions.GetEnumerator())
				{
					bool flag = false;
					flag = false;
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition current = enumerator.Current;
						global::Sekai.MysekaiCharacterTalkConditionType characterTalkConditionType = current.CharacterTalkConditionType;
						if (characterTalkConditionType != global::Sekai.MysekaiCharacterTalkConditionType.after_set_fixture)
						{
							if ((uint)characterTalkConditionType > 4u)
							{
								throw new global::System.ArgumentOutOfRangeException();
							}
							bool flag2;
							switch (characterTalkConditionType)
							{
							case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_character_visit_count:
								flag = true;
								break;
							case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_tag_id:
								flag2 = IsMatchedFixtureTagCondition(current);
								goto IL_0192;
							case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id:
								flag2 = IsMatchedFixtureCondition(character, talkData.MasterMysekaiCharacterTalk);
								goto IL_0192;
							case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_phenomena_id:
								flag2 = IsMatchedPhenomenaCondition(current);
								goto IL_0192;
							default:
								{
									flag = true;
									break;
								}
								IL_0192:
								flag = flag || flag2;
								break;
							}
						}
					}
					return flag;
				}
			}
			return false;
		}

		private static bool IsMatchedGeneralCondition(MysekaiTalkData talkData)
		{
			using global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> enumerator = talkData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().GetEnumerator();
			bool flag = false;
			flag = false;
			while (enumerator.MoveNext())
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition current = enumerator.Current;
				switch (current.CharacterTalkConditionType)
				{
				case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_character_visit_count:
					flag = true;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case global::Sekai.MysekaiCharacterTalkConditionType.mysekai_phenomena_id:
				{
					bool flag2 = IsMatchedPhenomenaCondition(current);
					flag = flag || flag2;
					break;
				}
				case global::Sekai.MysekaiCharacterTalkConditionType.read_event_story_episode_id:
					flag = true;
					break;
				}
			}
			return flag;
		}

		private static bool IsMatchedAfterSetFixtureCondition()
		{
			return false;
		}

		private static bool IsMatchedCharacterVisitCountCondition()
		{
			return true;
		}

		private static bool IsMatchedPhenomenaCondition(global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition)
		{
			if (condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_phenomena_id)
			{
				if (condition.mysekaiCharacterTalkConditionTypeValue != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private static bool IsMatchedReadEventStoryEpisodeCondition()
		{
			return true;
		}

		private static bool IsMatchedFixtureTagCondition(global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition)
		{
			int[] source = MysekaiUtility.GetFixtureTagIdsFromTagGroupId(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(condition.mysekaiCharacterTalkConditionTypeValue).mysekaiFixtureTagGroup.id).ToArray();
			global::System.Collections.Generic.List<int> alreadyPutFixtureTagIds = new global::System.Collections.Generic.List<int>();
			foreach (FixtureController item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture())
			{
				global::System.Collections.Generic.List<int> collection = MysekaiUtility.GetFixtureTagIdsFromTagGroupId(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item.FixtureId).mysekaiFixtureTagGroup.id).ToList();
				alreadyPutFixtureTagIds.AddRange(collection);
			}
			alreadyPutFixtureTagIds = alreadyPutFixtureTagIds.Distinct().ToList();
			return source.Any((int conditionTagId) => alreadyPutFixtureTagIds.Contains(conditionTagId));
		}

		private static bool IsMatchedCharacterCondition(int characterUnitId, MysekaiTalkData talkData)
		{
			return MysekaiUtility.GetFirstMatchCharacterUnitId(talkData.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).AsPrimitive() == characterUnitId;
		}

		private static bool IsMatchedPrevTalk(int characterUnitId, MysekaiTalkData talkData)
		{
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
			if (nPCAvatarPresenter != null)
			{
				NPCAvatarAITalkData prevAITalkData = nPCAvatarPresenter.PrevAITalkData;
				if (prevAITalkData == null)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = prevAITalkData.MasterMysekaiCharacterTalk;
				if (masterMysekaiCharacterTalk == null)
				{
					return false;
				}
				return masterMysekaiCharacterTalk.id == talkData.MysekaiMasterCharacterTalkId;
			}
			return false;
		}

		private static bool IsMatchedSingleCharacterCondition(int characterUnitId, MysekaiTalkData talkData)
		{
			int[] array = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(talkData.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
			if (array.Count() == 1)
			{
				return array[0] == characterUnitId;
			}
			return false;
		}

		private static bool IsMatchedCharactersAndSiteCondition(ITalkCharacter character, MysekaiTalkData talkData)
		{
			int[] talkCharacterUnitIds = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(talkData.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ToDictionary((NPCAvatarPresenter npc) => npc.CharacterUnitId, (NPCAvatarPresenter npc) => npc);
			if (IsMultiPersonFurnitureTalkAndMainCharacter(character, talkData.MasterMysekaiCharacterTalk))
			{
				if (!IsMultiPersonFurnitureTalkAnContainsCharacterUnitId(talkData.MasterMysekaiCharacterTalk, talkCharacterUnitIds))
				{
					return false;
				}
				if (!IsSingleTalkAndContainsCharacterUnitId(character, talkCharacterUnitIds, talkData.MasterMysekaiCharacterTalk))
				{
					return false;
				}
				return IsEnvironmentMatched(npcAvatarPresenters, talkCharacterUnitIds, talkData);
			}
			return false;
		}

		private static bool IsSingleTalkAndContainsCharacterUnitId(ITalkCharacter character, int[] talkCharacterUnitIds, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
				return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
			}).ToArray()
				.IsNullOrEmpty())
			{
				if (talkCharacterUnitIds.Length == 1)
				{
					if (character == null)
					{
						throw new global::System.NullReferenceException();
					}
					return talkCharacterUnitIds[0] == character.CharacterUnitId;
				}
				return false;
			}
			return true;
		}

		private static bool IsEnvironmentMatched(global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, int[] talkCharacterUnitIds, MysekaiTalkData talkData)
		{
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = talkCharacterUnitIds.Select((int id) => npcAvatarPresenters[id]).ToList().GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 5;
						break;
					}
					if (IsMatchedEnvironmentSiteCondition(enumerator.Current, talkData))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return num != 4;
		}

		private static bool IsMultiPersonFurnitureTalkAndMainCharacter(ITalkCharacter character, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(masterTalk.mysekaiGameCharacterUnitGroupId);
			if (mysekaiGameCharacterUnitGroup != null)
			{
				if (mysekaiGameCharacterUnitGroup.gameCharacterUnitId2 != 0)
				{
					global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk> allMysekaiTalkSomeCharacterTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline();
					if (allMysekaiTalkSomeCharacterTimeline == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk[] array = allMysekaiTalkSomeCharacterTimeline.Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
						return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
					}).ToArray();
					if (array.Length != 0)
					{
						return array.Any((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
						{
							ITalkCharacter talkCharacter = character;
							return timeline.mainGameCharacterUnitId == talkCharacter.CharacterUnitId;
						});
					}
					global::CP.LogUtility.LogError($"character: {character.Name}, character_id: {character.CharacterUnitId}, talk_id: {masterTalk.id}の複数人家具会話のタイムラインマスタが見つかりませんでした。マスタを確認してください");
					return false;
				}
				return true;
			}
			global::CP.LogUtility.LogError($"character: {character.Name}, character_id: {character.CharacterUnitId}, talk_id: {masterTalk.id}のキャラクターグループマスタが見つかりませんでした。マスタを確認してください");
			return false;
		}

		private static bool IsMultiPersonFurnitureTalkAnContainsCharacterUnitId(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, int[] talkCharacterUnitIds)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
				return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
			}).ToArray()
				.IsNullOrEmpty())
			{
				if (GetCharacterIdsByGroupId(masterTalk.mysekaiGameCharacterUnitGroupId).All(((global::System.Collections.Generic.IEnumerable<int>)talkCharacterUnitIds).Contains<int>))
				{
					return true;
				}
				return false;
			}
			return true;
		}

		private static global::System.Collections.Generic.IEnumerable<int> GetCharacterIdsByGroupId(int groupId)
		{
			global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(groupId);
			if (mysekaiGameCharacterUnitGroup != null)
			{
				return mysekaiGameCharacterUnitGroup.GameCharacterUnitIds.Where((int id) => id != 0);
			}
			return new int[0];
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetFixtureTimelineIds_003Ed__46))]
		public static global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture> GetFixtureTimelineIds(int[] talkIds)
		{
			_003CGetFixtureTimelineIds_003Ed__46 obj = new _003CGetFixtureTimelineIds_003Ed__46(-2);
			obj._003C_003E3__talkIds = talkIds;
			return obj;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> CreateFixtureNpcActionLocateDataList(FixtureController targetFixture, int unitGroupId, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterTimeline)
		{
			if (targetFixture == null)
			{
				return null;
			}
			if (masterTimeline == null)
			{
				return null;
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint mysekaiCharacterTalkActionPoint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkActionPoint(masterTimeline.mysekaiCharacterTalkActionPointId);
			if (mysekaiCharacterTalkActionPoint != null)
			{
				if (targetFixture.ActionPoints == null)
				{
					return null;
				}
				global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(unitGroupId);
				if (mysekaiGameCharacterUnitGroup == null)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>();
				int[] gameCharacterUnitIds = mysekaiGameCharacterUnitGroup.GameCharacterUnitIds;
				long num = 0L;
				int num2 = 0;
				while (num < gameCharacterUnitIds.Length)
				{
					int num3 = gameCharacterUnitIds[(nint)num];
					if (num3 != 0)
					{
						int num4 = mysekaiCharacterTalkActionPoint.gameCharacterUnitIdActionPoints[(nint)num];
						if (num4 != 0 && TryGenerateFixtureActionLocateData(num2, mysekaiCharacterTalkActionPoint, num4, num3, targetFixture, out var data))
						{
							list.Add(data);
						}
					}
					gameCharacterUnitIds = mysekaiGameCharacterUnitGroup.GameCharacterUnitIds;
					num++;
					num2++;
				}
				return list;
			}
			return null;
		}

		private static bool TryGenerateFixtureActionLocateData(int unitIndex, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, int gameCharacterUnitIdActionPoint, int gameCharacterUnitId, FixtureController targetFixture, out global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data)
		{
			if (gameCharacterUnitIdActionPoint != 0)
			{
				return TryGenerateFixtureActionLocateData(unitIndex, masterMysekaiCharacterTalkActionPoint, targetFixture.ActionPoints, gameCharacterUnitId, gameCharacterUnitIdActionPoint, out data);
			}
			data = default;
			return false;
		}

		public static bool TryGenerateFixturePlayerActionLocateData(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> masterTimeline, FixtureAttachPoint component, int index, out global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData data)
		{
			if (TryParseActionPointNameToActionPointIdAndSlotId(component, out var actionPointId, out var slotId))
			{
				global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline masterMysekaiFixturePlayerTimeline = masterTimeline.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline x) => x.actionPoint == actionPointId);
				if (masterMysekaiFixturePlayerTimeline == null)
				{
					data = default;
					return false;
				}
				string assetbundleName = masterMysekaiFixturePlayerTimeline.assetbundleName;
				data = new global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData
				{
					index = index,
					slotId = slotId,
					assetName = assetbundleName
				};
				return true;
			}
			data = default;
			return false;
		}

		public static bool TryParseActionPointNameToActionPointIdAndSlotId(FixtureAttachPoint component, out int actionPointId, out int slotId)
		{
			string[] array = component.StartLoc.name.Replace("loc_start", "").Split('_');
			actionPointId = -1;
			slotId = 0;
			if (array.Length != 0)
			{
				bool flag = int.TryParse(array[0], out var result);
				actionPointId = ((!flag) ? (-1) : result);
				if (((!flag) ? (-1) : result) == -1)
				{
					return false;
				}
				if (array.Length >= 2)
				{
					slotId = (int.TryParse(array[1], out var result2) ? result2 : 0);
				}
				return true;
			}
			return false;
		}

		public static bool TryParseActionPointNameToSlotId(FixtureAttachPoint component, out int slotId)
		{
			if (component != null)
			{
				if (global::CP.GameObjectUtility.IsNull(component.StartLoc))
				{
					slotId = 0;
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "アクションポイントのコンポーネントがnullでした");
					return false;
				}
				string[] array = component.StartLoc.name.Replace("loc_start", "").Split('_');
				slotId = 0;
				int num = array.Length;
				if (num == 0)
				{
					return false;
				}
				if (num >= 2)
				{
					slotId = (int.TryParse(array[1], out var result) ? result : 0);
				}
				return true;
			}
			slotId = 0;
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "アクションポイントのコンポーネントがnullでした");
			return false;
		}

		public static global::UnityEngine.Vector3 GetCenterPosition(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters)
		{
			global::UnityEngine.Vector3[] array = characters.Select((NPCAvatarPresenter character) => character.Position).ToArray();
			int num = array.Length;
			float num2 = global::UnityEngine.Vector3.zero.z;
			float num3 = global::UnityEngine.Vector3.zero.x;
			float num4 = global::UnityEngine.Vector3.zero.y;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num5 = (uint)num;
				long num6 = 0L;
				long num7 = num;
				float x;
				float y;
				float z;
				while (true)
				{
					if (num5 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					x = array[(nint)num6].x;
					y = array[(nint)num6].y;
					z = array[(nint)num6].z;
					if (num7 + -1L == 0L)
					{
						break;
					}
					num5 += -1L;
					num6++;
					num7 += -1L;
					num3 += x;
					num4 += y;
					num2 += z;
				}
				num3 += x;
				num4 += y;
				num2 += z;
				return new global::UnityEngine.Vector3
				{
					x = num3 / (float)num,
					y = num4 / (float)num,
					z = num2 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num3 / (float)num,
				y = num4 / (float)num,
				z = num2 / (float)num
			};
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction LotteryMasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction(ITalkCharacter character)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> enumerator = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions()
				orderby global::System.Guid.NewGuid()
				select x).GetEnumerator();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = enumerator.Current;
					if (masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.gameCharacterUnitId == character.CharacterUnitId && GetTargetNoTalkFixture(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction, character) != null)
					{
						goto IL_012c;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0162;
			}
			ex2 = null;
			goto IL_0162;
			IL_0193:
			if (ex2 == null)
			{
				return masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction;
			}
			throw ex2;
			IL_0162:
			if (enumerator != null)
			{
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = null;
				enumerator.Dispose();
				goto IL_0193;
			}
			masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = null;
			goto IL_0193;
			IL_012c:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_0193;
			}
			ex2 = null;
			goto IL_0193;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54))]
		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> CreateFixtureNpcActionLocateDataFprWhileDoingTalk(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character)
		{
			_003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54 obj = new _003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54(-2);
			obj._003C_003E3__masterTalk = masterTalk;
			obj._003C_003E3__targetFixture = targetFixture;
			return obj;
		}

		private static bool TryGenerateFixtureActionLocateData(int unitIndex, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> actionPointList, int gameCharacterUnitId, int actionPointId, out global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data)
		{
			if (TryFindActionPointByGameCharacterUnitId(unitIndex, masterMysekaiCharacterTalkActionPoint, actionPointList, gameCharacterUnitId, out var actionPoint))
			{
				string[] array = actionPoint.StartLoc.name.Replace("loc_start", "").Split('_');
				int slotId = ((array.Length >= 2) ? (int.TryParse(array[1], out var result) ? result : 0) : unitIndex);
				if (actionPointId != -1)
				{
					int num = 0;
					while (true)
					{
						if (num >= actionPointList.Count)
						{
							data = default;
							return false;
						}
						if (actionPointList[num] == actionPoint)
						{
							break;
						}
						num++;
					}
					data = new global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData
					{
						gameCharacterUnitId = gameCharacterUnitId,
						index = num,
						slotId = slotId
					};
					return true;
				}
				global::CP.LogUtility.LogError("ActionPointの名前が不正です。actionPoint:" + actionPoint.StartLoc.name);
				data = default;
				return false;
			}
			data = default;
			return false;
		}

		private static bool TryFindActionPointByGameCharacterUnitId(int unitIndex, global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> actionPointList, int gameCharacterUnitId, out FixtureAttachPoint actionPoint)
		{
			actionPoint = null;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureAttachPoint> enumerator = actionPointList.GetEnumerator();
			global::System.Exception ex2;
			int num2;
			bool result2;
			try
			{
				while (enumerator.MoveNext())
				{
					FixtureAttachPoint current = enumerator.Current;
					string text = new string(current.StartLoc.gameObject.name.Split('_')[1].Where(char.IsDigit).ToArray());
					bool flag = text == string.Empty;
					if (!int.TryParse(text, out var result))
					{
						continue;
					}
					int num = masterMysekaiCharacterTalkActionPoint.gameCharacterUnitIdActionPoints[unitIndex];
					if (result != num)
					{
						continue;
					}
					actionPoint = current;
					goto IL_01bc;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					num2 = 0;
					result2 = false;
					enumerator.Dispose();
					goto IL_0260;
				}
				num2 = 0;
				result2 = false;
				goto IL_0260;
			}
			if (enumerator != null)
			{
				ex2 = null;
				num2 = 5;
				result2 = false;
				enumerator.Dispose();
				goto IL_0260;
			}
			ex2 = null;
			num2 = 5;
			result2 = false;
			goto IL_0260;
			IL_01bc:
			if (enumerator != null)
			{
				ex2 = null;
				num2 = 4;
				result2 = true;
				enumerator.Dispose();
			}
			else
			{
				ex2 = null;
				num2 = 4;
				result2 = true;
			}
			IL_0260:
			if (ex2 == null)
			{
				if (num2 == 5)
				{
					result2 = actionPoint != null;
				}
				return result2;
			}
			throw ex2;
		}

		public static int LotteryNotYetReadFixtureTalkId(ITalkCharacter character)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData>();
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList;
			for (int num = 0; num < talkList.Count; num++)
			{
				MysekaiTalkData mysekaiTalkData = talkList[num];
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = mysekaiTalkData.MasterMysekaiCharacterTalk;
				if (masterMysekaiCharacterTalk != null && !mysekaiTalkData.IsRead && (masterMysekaiCharacterTalk.IsFixtureActionTalk || masterMysekaiCharacterTalk.IsCommonSomeCharacterTalk))
				{
					list.Add(mysekaiTalkData);
				}
			}
			return LotteryTalkId(character, list);
		}

		public static int LotteryReadTalkId(ITalkCharacter character)
		{
			return LotteryTalkId(character, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Where((MysekaiTalkData talk) => talk.IsRead));
		}

		public static global::System.Collections.Generic.List<int> GetUnReadFixtureActionTalkId(ITalkCharacter character)
		{
			return GetFixtureActionTalkId(character, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Where((MysekaiTalkData talk) => !talk.IsRead));
		}

		public static int LotteryAlreadyReadTalkId(ITalkCharacter character)
		{
			return LotteryTalkId(character, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Where((MysekaiTalkData talk) => talk.IsRead).ToArray());
		}

		public static int LotteryTalkId(ITalkCharacter character, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiTalkData> talkData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData>();
			if (talkData.Count() >= 1)
			{
				int num = 0;
				while (true)
				{
					MysekaiTalkData mysekaiTalkData = talkData.ElementAt(num);
					if (MatchesLotteryConditions(character, mysekaiTalkData))
					{
						list.Add(mysekaiTalkData);
					}
					if (num + 1 >= talkData.Count())
					{
						break;
					}
					num++;
				}
			}
			if (list.Count != 0)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiTalkData> source = list.Where((MysekaiTalkData master) => WithoutPrevSelectedFixture(character, master));
				int[] enableTalkCounts = GetEnableTalkCounts(list);
				int[] array = enableTalkCounts.Where((int count) => (uint)(count + -3) < 2u).ToArray();
				int num2 = array.Length;
				int num3 = LotteryMemberCount((num2 != 0) ? array : enableTalkCounts);
				if (num2 != 0 && num3 == 0)
				{
					num3 = LotteryMemberCount(enableTalkCounts);
				}
				if (NPCHFSMController.EnableFileLog)
				{
					string text = string.Join(" ", from t in list
						group t by t.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds.Length into g
						orderby g.Key
						select $"{g.Key}人={g.Count()}件");
				}
				if (num3 != 0)
				{
					MysekaiTalkData mysekaiTalkData2 = LotteryTalkByMemberCount(list, num3);
					if (source.Contains(mysekaiTalkData2))
					{
						CacheCharacterAndFixture(character, mysekaiTalkData2.MysekaiMasterCharacterTalkId);
					}
					return mysekaiTalkData2.MysekaiMasterCharacterTalkId;
				}
				return 0;
			}
			return 0;
		}

		private static bool MatchesLotteryConditions(ITalkCharacter character, MysekaiTalkData talk)
		{
			if (IsMatchedCharacterCondition(character.CharacterUnitId, talk) && !IsMatchedPrevTalk(character.CharacterUnitId, talk) && IsMatchedCondition(character, talk) && IsSamePuttingFixture(character, talk) && IsMatchedFixtureMotionArea(talk) && CanPlayableFixtureCondition(character, talk) && IsMatchedEnvironmentSiteCondition(character, talk))
			{
				return IsMatchIgnoreGateTalkIfEntryRecent(character, talk);
			}
			return false;
		}

		private static global::System.Collections.Generic.List<int> GetFixtureActionTalkId(ITalkCharacter character, global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiTalkData> talkData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = (from talk in (from talk in (from talk in talkData
						where !IsMatchedPrevTalk(character.CharacterUnitId, talk)
						where IsMatchedCharacterCondition(character.CharacterUnitId, talk)
						where IsMatchedCondition(character, talk)
						where IsSamePuttingFixture(character, talk)
						select talk).Where(IsMatchedFixtureMotionArea)
					where CanPlayableFixtureCondition(character, talk)
					where IsMatchedEnvironmentSiteCondition(character, talk)
					select talk).Where(IsUseTimeline)
				where IsMatchedSubCharacterSite(character, talk)
				select talk).ToList();
			if (list.Count != 0)
			{
				return (from talk in list.Where(IsFixtureAction)
					select talk.MysekaiMasterCharacterTalkId).ToList();
			}
			return null;
		}

		private static bool IsUseTimeline(MysekaiTalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(talkData.MysekaiMasterCharacterTalkId);
			if (masterMysekaiCharacterTalkPreActionByTalkId == null)
			{
				return false;
			}
			return masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId != 0;
		}

		private static bool IsMatchedSubCharacterSite(ITalkCharacter character, MysekaiTalkData talkData)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (talkData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds.Any((int id) => character.CharacterUnitId == id))
			{
				foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
				{
					list.Add(nPC);
				}
			}
			if (list.Count > 0)
			{
				return list.All((NPCAvatarPresenter subCharacter) => character.CurrentSiteType == subCharacter.CurrentSiteType);
			}
			return true;
		}

		private static MysekaiTalkData LotteryTalkByMemberCount(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> targetList, int memberCount)
		{
			return targetList.Where((MysekaiTalkData target) =>
			{
				int[] none0GameCharacterUnitIds = target.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds;
				return memberCount == none0GameCharacterUnitIds.Length;
			}).RandomPick();
		}

		private static int[] GetEnableTalkCounts(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> targetList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (MysekaiTalkData target in targetList)
			{
				int item = target.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds.Count((int id) => id != 0);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		private static bool CanRecruitOrReserveTalkMember(ITalkCharacter character, NPCAvatarPresenter npc)
		{
			return NPCTalkReservationUtility.CanReserve(npc, character.CurrentSiteType);
		}

		private static int LotteryMemberCount(int[] enableTalkCounts)
		{
			(int, float)[] array = new (int, float)[4];
			float nPCLotteryTalk1Wight = global::Sekai.ClientConfig.Mysekai.NPCLotteryTalk1Wight;
			(int, float) tuple = default;
			array[0] = (1, nPCLotteryTalk1Wight);
			float nPCLotteryTalk2Wight = global::Sekai.ClientConfig.Mysekai.NPCLotteryTalk2Wight;
			(int, float) tuple2 = default;
			array[1] = (2, nPCLotteryTalk2Wight);
			float nPCLotteryTalk3Wight = global::Sekai.ClientConfig.Mysekai.NPCLotteryTalk3Wight;
			(int, float) tuple3 = default;
			array[2] = (3, nPCLotteryTalk3Wight);
			float nPCLotteryTalk4Wight = global::Sekai.ClientConfig.Mysekai.NPCLotteryTalk4Wight;
			(int, float) tuple4 = default;
			array[3] = (4, nPCLotteryTalk4Wight);
			(int, float)[] array2 = array.Where(((int count, float weight) target) => enableTalkCounts.Contains(target.count)).ToArray();
			float num = UnityEngine.Random.Range(0f, array2.Sum(((int count, float weight) target) => target.weight));
			int num2 = array2.Length;
			if ((long)((ulong)(uint)num2 << 32) >= 1L)
			{
				long num3 = (uint)num2;
				long num4 = 0L;
				float num5 = 0f;
				long num6 = num2;
				while (true)
				{
					if (num3 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					(int, float) tuple5 = array2[(nint)num4];
					if (num < num5 + tuple5.Item2)
					{
						return tuple5.Item1;
					}
					if (num6 + -1L == 0L)
					{
						break;
					}
					long num7 = num3 + -1L;
					long num8 = num4 + 1L;
					float num9 = num5 + tuple5.Item2;
					num6 += -1L;
					num5 = num9;
					num4 = num8;
					num3 = num7;
				}
				return 0;
			}
			return 0;
		}

		public static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter character)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (masterMysekaiCharacterTalk != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition c) => c.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				if (masterMysekaiCharacterTalkCondition == null)
				{
					return null;
				}
				int[] none0GameCharacterUnitIds = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds;
				int num = none0GameCharacterUnitIds.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (character == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num4 = none0GameCharacterUnitIds[(nint)num2];
						if (num4 != character.CharacterUnitId)
						{
							NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num4);
							if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
							{
								return null;
							}
							if (!CanRecruitOrReserveTalkMember(character, nPCAvatarPresenter))
							{
								return null;
							}
						}
						int num5 = none0GameCharacterUnitIds.Length;
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
					}
					return GetTargetCharacterTalkFixture(talkId, character, masterMysekaiCharacterTalkCondition);
				}
				return GetTargetCharacterTalkFixture(talkId, character, masterMysekaiCharacterTalkCondition);
			}
			global::CP.LogUtility.LogError("何故か会話データが取得できませんでした");
			return null;
		}

		public static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter character, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> fixtures = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(condition.mysekaiCharacterTalkConditionTypeValue);
			bool approachesActionPoint = ApproachesActionPointByTalkId(talkId);
			NPCAvatarPresenter characterPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId);
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator = fixtures.GetEnumerator();
			FixtureController fixtureController;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					fixtureController = enumerator.Current;
					if (CanUseFixtureCaseActionPoints(talkId, fixtureController) && CanActionableFixture(character, fixtureController) && CanReachActionableFixture(characterPresenter, fixtureController, approachesActionPoint))
					{
						goto IL_012f;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0165;
			}
			ex2 = null;
			IL_0165:
			if (enumerator != null)
			{
				fixtureController = null;
				goto IL_0187;
			}
			fixtureController = null;
			goto IL_0196;
			IL_012f:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0187;
			}
			ex2 = null;
			IL_0196:
			if (ex2 == null)
			{
				return fixtureController;
			}
			throw ex2;
			IL_0187:
			enumerator.Dispose();
			goto IL_0196;
		}

		public static FixtureController GetRandomCharacterTalkFixture(int talkId, ITalkCharacter character)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (masterMysekaiCharacterTalk != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition c) => c.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				if (masterMysekaiCharacterTalkCondition == null)
				{
					return null;
				}
				return GetRandomCharacterTalkFixture(talkId, character, masterMysekaiCharacterTalkCondition);
			}
			global::CP.LogUtility.LogError("何故か会話データが取得できませんでした");
			return null;
		}

		private static FixtureController GetRandomCharacterTalkFixture(int talkId, ITalkCharacter character, global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.FixtureController>();
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> fixtures = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(condition.mysekaiCharacterTalkConditionTypeValue);
			bool approachesActionPoint = ApproachesActionPointByTalkId(talkId);
			NPCAvatarPresenter characterPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId);
			foreach (FixtureController item in fixtures)
			{
				if (CanUseFixtureCaseActionPoints(talkId, item) && CanActionableFixture(character, item) && CanReachActionableFixture(characterPresenter, item, approachesActionPoint))
				{
					bool flag = hashSet.Add(item);
				}
			}
			if (hashSet.Any())
			{
				return hashSet.RandomPick();
			}
			return null;
		}

		public static FixtureController GetTargetNoTalkFixture(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction noTalkActionData, ITalkCharacter character)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator;
			FixtureController fixtureController;
			global::System.Exception ex2;
			if (noTalkActionData.gameCharacterUnitId == character.CharacterUnitId)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> allFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture();
				int mysekaiCharacterTalkFixtureTimelineGroupId = noTalkActionData.mysekaiCharacterTalkFixtureTimelineGroupId;
				NPCAvatarPresenter characterPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(character.CharacterUnitId);
				enumerator = allFixture.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						fixtureController = enumerator.Current;
						if (fixtureController.FixtureId == noTalkActionData.mysekaiFixtureId && CanUseFixtureCaseActionPointsCaseTimelineGroupId(noTalkActionData.mysekaiCharacterTalkFixtureTimelineGroupId, fixtureController) && CanActionableFixture(character, fixtureController) && CanReachActionableFixture(characterPresenter, fixtureController, mysekaiCharacterTalkFixtureTimelineGroupId != 0))
						{
							goto IL_01a5;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_01db;
				}
				ex2 = null;
				goto IL_01db;
			}
			return null;
			IL_020c:
			if (ex2 == null)
			{
				return fixtureController;
			}
			throw ex2;
			IL_01db:
			if (enumerator != null)
			{
				fixtureController = null;
				enumerator.Dispose();
				goto IL_020c;
			}
			fixtureController = null;
			goto IL_020c;
			IL_01a5:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_020c;
			}
			ex2 = null;
			goto IL_020c;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetFixtureTimelineIds_003Ed__46 : global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiFixture>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::Sekai.ApiData.MasterMysekaiFixture _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal int[] talkIds;

			public int[] _003C_003E3__talkIds;

			internal global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalk> _003C_003E7__wrap1;

			global::Sekai.ApiData.MasterMysekaiFixture global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiFixture>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetFixtureTimelineIds_003Ed__46(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						int[] talkIds = this.talkIds;
						_003C_003E7__wrap1 = (from talk in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterMysekaiCharacterTalk()
							where talkIds.Contains(talk.id)
							select talk).GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiCharacterTalk> enumerator = _003C_003E7__wrap1;
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = _003C_003E7__wrap1.Current.GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
						if (masterMysekaiCharacterTalkCondition != null && masterMysekaiCharacterTalkCondition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id)
						{
							int mysekaiCharacterTalkConditionTypeValue = masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue;
							_003C_003E2__current = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiCharacterTalkConditionTypeValue);
							_003C_003E1__state = 1;
							return true;
						}
						enumerator = _003C_003E7__wrap1;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiFixture> global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture>.GetEnumerator()
			{
				_003CGetFixtureTimelineIds_003Ed__46 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetFixtureTimelineIds_003Ed__46(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetFixtureTimelineIds_003Ed__46(0);
				}
				obj.talkIds = _003C_003E3__talkIds;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixture>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal FixtureController targetFixture;

			public FixtureController _003C_003E3__targetFixture;

			internal global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk;

			public global::Sekai.ApiData.MasterMysekaiCharacterTalk _003C_003E3__masterTalk;

			internal global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup _003CunitGroup_003E5__2;

			internal global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint _003CmasterActionPoint_003E5__3;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint> _003CactionPointList_003E5__4;

			internal int _003Ci_003E5__5;

			global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				int num2;
				long num3;
				if (num != 1)
				{
					if (num == 0)
					{
						FixtureController fixtureController = targetFixture;
						_003C_003E1__state = -1;
						if (fixtureController != null)
						{
							int mysekaiGameCharacterUnitGroupId = masterTalk.mysekaiGameCharacterUnitGroupId;
							_003CunitGroup_003E5__2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(mysekaiGameCharacterUnitGroupId);
							if (_003CunitGroup_003E5__2 != null)
							{
								global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
								if (masterMysekaiCharacterTalkPreActionByTalkId != null)
								{
									global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTogetherCommunication masterMysekaiCharacterTalkFixtureTogetherCommunication = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkFixtureTogetherCommunication(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTogetherCommunicationId);
									if (masterMysekaiCharacterTalkFixtureTogetherCommunication != null)
									{
										_003CmasterActionPoint_003E5__3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkActionPoint(masterMysekaiCharacterTalkFixtureTogetherCommunication.mysekaiCharacterTalkActionPointId);
										_003CactionPointList_003E5__4 = targetFixture.ActionPoints.ToList();
										_003Ci_003E5__5 = 0;
										num2 = 0;
										num3 = 0L;
										goto IL_0265;
									}
								}
							}
						}
					}
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_021e;
				IL_0265:
				int[] gameCharacterUnitIds = _003CunitGroup_003E5__2.GameCharacterUnitIds;
				if (num2 >= gameCharacterUnitIds.Length)
				{
					return false;
				}
				int num4 = gameCharacterUnitIds[(nint)num3];
				if (num4 != 0)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint = _003CmasterActionPoint_003E5__3;
					int num5 = masterMysekaiCharacterTalkActionPoint.gameCharacterUnitIdActionPoints[(nint)num3];
					if (num5 != 0 && TryGenerateFixtureActionLocateData(num2, masterMysekaiCharacterTalkActionPoint, _003CactionPointList_003E5__4, num4, num5, out var data))
					{
						_003C_003E2__current = data;
						_003C_003E1__state = 1;
						return true;
					}
				}
				IL_021e:
				int num6 = _003Ci_003E5__5;
				_003Ci_003E5__5 = num6 + 1;
				num2 = num6 + 1;
				num3 = (uint)(num6 + 1);
				goto IL_0265;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>.GetEnumerator()
			{
				_003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CCreateFixtureNpcActionLocateDataFprWhileDoingTalk_003Ed__54(0);
				}
				obj.masterTalk = _003C_003E3__masterTalk;
				obj.targetFixture = _003C_003E3__targetFixture;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>)this).GetEnumerator();
			}
		}
	}
}
