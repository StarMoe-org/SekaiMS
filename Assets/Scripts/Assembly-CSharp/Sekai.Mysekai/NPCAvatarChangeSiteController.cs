using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarChangeSiteController
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CChangeSiteAsync_003Ed__7 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> moveCharacterDataList;

			public global::System.Threading.CancellationToken ct;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator _003C_003E7__wrap1;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag = default;
				try
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator enumerator = default;
					int num = _003C_003E1__state;
					int num2;
					bool flag3 = default;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = default;
					bool flag4 = default;
					if (num != 0)
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> list = moveCharacterDataList;
						flag = (uint)num >> 31 != 0;
						flag = (uint)num >> 31 != 0;
						_003C_003E7__wrap1 = list.GetEnumerator();
						flag = (uint)num >> 31 != 0;
						bool flag2 = (uint)num >> 31 != 0;
						num2 = 0;
						flag3 = flag2;
					}
					else
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						flag4 = true;
						num2 = 1;
					}
					bool flag5 = default;
					global::System.Exception ex2;
					try
					{
						switch (num2)
						{
						case 1:
							flag5 = flag4;
							awaiter2.GetResult();
							flag3 = flag4;
							goto default;
						default:
							while (true)
							{
								flag5 = flag3;
								if (!_003C_003E7__wrap1.MoveNext())
								{
									break;
								}
								NPCAvatarPresenter npcAvatarPresenter = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator)_003C_003E7__wrap1).Current.NpcAvatarPresenter;
								flag5 = flag3;
								if (npcAvatarPresenter == null)
								{
									throw new global::System.NullReferenceException();
								}
								NPCAvatarChangeSiteType changeSiteType = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator)_003C_003E7__wrap1).Current.ChangeSiteType;
								global::Sekai.MysekaiSiteType targetSiteType = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator)_003C_003E7__wrap1).Current.TargetSiteType;
								flag5 = flag3;
								if (npcAvatarPresenter.CurrentSiteType == targetSiteType)
								{
									continue;
								}
								flag5 = flag3;
								MoveNPC(new NPCAvatarChangeSiteData
								{
									ChangeSiteType = changeSiteType,
									TargetSiteType = targetSiteType,
									NpcAvatarPresenter = npcAvatarPresenter
								});
								global::System.Threading.CancellationToken token = ct;
								flag5 = flag3;
								global::Cysharp.Threading.Tasks.UniTask task = MonitorCharacterObjectiveAsync(new NPCAvatarChangeSiteData
								{
									ChangeSiteType = changeSiteType,
									TargetSiteType = targetSiteType,
									NpcAvatarPresenter = npcAvatarPresenter
								}, token);
								flag5 = flag3;
								flag5 = flag3;
								if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
									flag4 = flag3;
									awaiter2 = awaiter3;
									goto case 1;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag5 = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag5 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								return;
							}
							break;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						goto IL_044b;
					}
					flag5 = flag3;
					ex2 = null;
					IL_044b:
					if (flag5)
					{
						flag = flag5;
						_003C_003E7__wrap1.Dispose();
					}
					if (ex2 != null)
					{
						flag = flag5;
						throw ex2;
					}
				}
				catch (global::System.Exception ex3)
				{
					try
					{
						if (!(ex3 is global::System.OperationCanceledException))
						{
							throw ex3;
						}
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>.Enumerator enumerator = moveCharacterDataList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								bool flag6 = enumerator.Current.NpcAvatarPresenter.TryCancelCurrentObjective();
							}
						}
						finally
						{
							if (flag)
							{
								enumerator.Dispose();
							}
						}
					}
					catch (global::System.Exception exception)
					{
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						return;
					}
					goto IL_067c;
				}
				_003C_003E7__wrap1 = default;
				IL_067c:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> _lotteryCharacterChangeSiteDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>();

		private static global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		public static async global::Cysharp.Threading.Tasks.UniTask StartChangeSiteLoop(global::System.Threading.CancellationToken ct)
		{
			Reset();
			while (!ct.IsCancellationRequested)
			{
				float characterChangeSiteIntervalSecond = global::Sekai.ClientConfig.Mysekai.CharacterChangeSiteIntervalSecond;
				global::System.Threading.CancellationToken cancellationToken = ct;
				int millisecondsDelay;
				if (characterChangeSiteIntervalSecond == float.PositiveInfinity)
				{
					millisecondsDelay = 0;
				}
				else
				{
					float num = characterChangeSiteIntervalSecond;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) * 1000;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				if (_lotteryCharacterChangeSiteDataList == null || _lotteryCharacterChangeSiteDataList.Count == 0)
				{
					continue;
				}
				_lotteryCharacterChangeSiteDataList.ForEach((NPCAvatarChangeSiteData data) =>
				{
				});
				int num2 = UnityEngine.Random.Range(0, 100);
				if (!(global::Sekai.ClientConfig.Mysekai.CharacterChangeSiteRate > (float)num2))
				{
					await ChangeSiteAsync(_lotteryCharacterChangeSiteDataList, _cancellationTokenSource.Token);
					if (AllCharacterArrived(_lotteryCharacterChangeSiteDataList))
					{
						_lotteryCharacterChangeSiteDataList = null;
					}
				}
			}
			Cancel();
		}

		private static bool AllCharacterArrived(global::System.Collections.Generic.IList<global::Sekai.Mysekai.NPCAvatarChangeSiteData> dataList)
		{
			return dataList.All((NPCAvatarChangeSiteData data) => data.NpcAvatarPresenter.CurrentSiteType == data.TargetSiteType);
		}

		private static void Reset()
		{
			_lotteryCharacterChangeSiteDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>();
		}

		public static void LotteryChangeSiteCharacters(global::Sekai.MysekaiSiteType targetSiteType)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId != global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId.ToString() || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				return;
			}
			Cancel();
			if (targetSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(targetSiteType + -1) > 2u)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "キャラクターのサイト移動で移動できないサイトが指定されました。" + targetSiteType);
				}
				else
				{
					_lotteryCharacterChangeSiteDataList = LotteryChangeSiteDataList(targetSiteType);
				}
			}
			else
			{
				_lotteryCharacterChangeSiteDataList = AllCharacterMoveOutChangeSiteDataList(global::Sekai.MysekaiSiteType.home_site);
			}
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> AllCharacterMoveOutChangeSiteDataList(global::Sekai.MysekaiSiteType targetSiteType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>();
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				if (nPC.CurrentSiteType != targetSiteType)
				{
					list.Add(new NPCAvatarChangeSiteData
					{
						ChangeSiteType = NPCAvatarChangeSiteType.Move,
						TargetSiteType = targetSiteType,
						NpcAvatarPresenter = nPC
					});
				}
			}
			return list;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CChangeSiteAsync_003Ed__7))]
		private static global::Cysharp.Threading.Tasks.UniTask ChangeSiteAsync(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> moveCharacterDataList, global::System.Threading.CancellationToken ct)
		{
			_003CChangeSiteAsync_003Ed__7 obj = new _003CChangeSiteAsync_003Ed__7
			{
				_003C_003E1__state = -1,
				moveCharacterDataList = moveCharacterDataList,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask MonitorCharacterObjectiveAsync(NPCAvatarChangeSiteData moveCharacterData, global::System.Threading.CancellationToken token)
		{
			float elapsedTime = 0f;
			while (!token.IsCancellationRequested && HasCharactersMovedAsExpected(moveCharacterData))
			{
				NPCAvatarPresenter npcAvatarPresenter = moveCharacterData.NpcAvatarPresenter;
				if (moveCharacterData.TargetSiteType == npcAvatarPresenter.CurrentSiteType)
				{
					break;
				}
				float num = elapsedTime;
				float unscaledDeltaTime = global::UnityEngine.Time.unscaledDeltaTime;
				elapsedTime = num + unscaledDeltaTime;
				if (num + unscaledDeltaTime > 60f)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(token);
			}
		}

		private static bool HasCharactersMovedAsExpected(NPCAvatarChangeSiteData notArrivedCharacterData)
		{
			if (notArrivedCharacterData.NpcAvatarPresenter.Model.IsVisible)
			{
				NPCHFSMController hFSMController = notArrivedCharacterData.NpcAvatarPresenter.HFSMController;
				if (hFSMController == null)
				{
					return false;
				}
				NPCUpperStateBase currentUpperState = hFSMController.CurrentUpperState;
				if (currentUpperState != null)
				{
					bool flag = currentUpperState is ChangeSiteUpperState;
					if (flag && flag)
					{
						return true;
					}
				}
				NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
				if (currentLowerState == null)
				{
					return false;
				}
				bool flag2 = currentLowerState is ChangeSiteLowerState;
				if (!flag2)
				{
					return false;
				}
				if (flag2)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		private static void Cancel()
		{
			if (_cancellationTokenSource != null)
			{
				if (_cancellationTokenSource.IsCancellationRequested)
				{
					_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
					return;
				}
				_cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
			}
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
		}

		private static void MoveNPC(NPCAvatarChangeSiteData moveCharacterDataList)
		{
			if (moveCharacterDataList.ChangeSiteType == NPCAvatarChangeSiteType.Move && moveCharacterDataList.NpcAvatarPresenter.TryCancelCurrentObjective())
			{
				moveCharacterDataList.NpcAvatarPresenter.Model.UpdateTargetSiteType(moveCharacterDataList.TargetSiteType);
				moveCharacterDataList.NpcAvatarPresenter.SetSiteChangeObjective(moveCharacterDataList.NpcAvatarPresenter);
				moveCharacterDataList.NpcAvatarPresenter.SetCanInterruptTalkData(enable: true, NPCObjectiveType.ChangeSite);
			}
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> LotteryChangeSiteDataList(global::Sekai.MysekaiSiteType targetSiteType)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarChangeSiteData>();
			foreach (NPCAvatarPresenter item in LotteryCharacters(targetSiteType))
			{
				if (item.CurrentSiteType != targetSiteType)
				{
					list.Add(new NPCAvatarChangeSiteData
					{
						ChangeSiteType = NPCAvatarChangeSiteType.Move,
						TargetSiteType = targetSiteType,
						NpcAvatarPresenter = item
					});
				}
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> LotteryCharacters(global::Sekai.MysekaiSiteType siteType)
		{
			int mysekaiRank = MysekaiUtility.GetMysekaiRank();
			int siteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId;
			global::Sekai.ApiData.MasterMysekaiSiteLevel masterMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(siteId, mysekaiRank);
			int count;
			global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> source;
			int val;
			if (masterMysekaiSiteLevel != null)
			{
				int npcMaxCount = masterMysekaiSiteLevel.characterEntryMaxNum;
				count = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Count;
				FixtureController[] putFixtures = (from fixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture()
					where fixture.LocatedSiteType == siteType
					select fixture).ToArray();
				MysekaiTalkData[] masterTalksByFixtures = GetMasterTalksByFixtures(putFixtures, onlyUnRead: true);
				if (masterTalksByFixtures != null)
				{
					MysekaiTalkData[] array = masterTalksByFixtures.Where((MysekaiTalkData talk) => talk.TalkCharacterCount <= npcMaxCount).ToArray();
					if (array.Length != 0)
					{
						int maxCount = array.Max((MysekaiTalkData talk) => talk.TalkCharacterCount);
						int[] characterUnitIds = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(masterTalksByFixtures.Where((MysekaiTalkData talk) => talk.TalkCharacterCount <= maxCount).ToArray().RandomPick()
							.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
						source = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.OrderBy((NPCAvatarPresenter npc) => characterUnitIds.Contains(npc.CharacterUnitId)).ThenBy((NPCAvatarPresenter _) => global::System.Guid.NewGuid());
						val = npcMaxCount;
						goto IL_04ed;
					}
				}
				MysekaiTalkData mysekaiTalkData = (from talk in GetMasterTalksByFixtures(putFixtures)
					where talk.TalkCharacterCount <= npcMaxCount
					orderby talk.TalkCharacterCount
					select talk).FirstOrDefault();
				if (mysekaiTalkData == null)
				{
					return new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
				}
				int[] characterUnitIds2 = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(mysekaiTalkData.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
				source = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.OrderBy((NPCAvatarPresenter npc) => characterUnitIds2.Contains(npc.CharacterUnitId)).ThenBy((NPCAvatarPresenter _) => global::System.Guid.NewGuid());
				val = npcMaxCount;
			}
			else
			{
				return new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			}
			IL_04ed:
			return source.Take(global::System.Math.Min(count, val)).ToList();
		}

		private static MysekaiTalkData[] GetMasterTalksByFixtures(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.FixtureController> putFixtures, bool onlyUnRead = false)
		{
			int[] fixtureIds = putFixtures.Select((FixtureController fixture) => fixture.FixtureId).ToArray();
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.Where((MysekaiTalkData talk) =>
			{
				if (!onlyUnRead || !talk.IsRead)
				{
					global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talk.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
					if (mysekaiCharacterTalkConditions == null)
					{
						return false;
					}
					global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = mysekaiCharacterTalkConditions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition condition) => condition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
					if (masterMysekaiCharacterTalkCondition == null)
					{
						return false;
					}
					return fixtureIds.Contains(masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue);
				}
				return false;
			}).ToArray();
		}

		private static bool IsMatchFixtureIsInHouse(int[] inHouseFixtureIds, global::Sekai.ApiData.MasterMysekaiCharacterTalk talk, NPCAvatarPresenter npc)
		{
			if (talk != null)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = talk.GetMysekaiCharacterTalkConditions();
				if (mysekaiCharacterTalkConditions == null)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = mysekaiCharacterTalkConditions.ToArray();
				if (array == null)
				{
					return false;
				}
				if (!array.Any())
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = array.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition c) => c != null && c.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
				if (masterMysekaiCharacterTalkCondition == null)
				{
					return false;
				}
				return inHouseFixtureIds.Contains(masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue);
			}
			return false;
		}

		private static bool IsMatchCharacterCondition(global::Sekai.ApiData.MasterMysekaiCharacterTalk talk, NPCAvatarPresenter npc)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGameCharacterUnitGroup(talk.mysekaiGameCharacterUnitGroupId).GameCharacterUnitIds.Contains(npc.CharacterUnitId);
		}

		private static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> LotteryRandomNpcs(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcs, int count)
		{
			return npcs.OrderBy((NPCAvatarPresenter _) => global::System.Guid.NewGuid()).Take(count).ToList();
		}

		public static void Dispose()
		{
			Cancel();
		}
	}
}
