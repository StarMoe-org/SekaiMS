using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiMissionUtility
	{
		public static global::Sekai.ApiData.MasterMysekaiNormalMission GetParentMission(int missionSheetId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissions(missionSheetId)?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiNormalMission x) => x.NormalMissionCategory == global::Sekai.MysekaiNormalMissionCategory.complete);
		}

		public static global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> GetChildMissions(int missionSheetId)
		{
			try
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> masterMysekaiNormalMissions = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissions(missionSheetId);
				if (masterMysekaiNormalMissions != null)
				{
					return (from x in masterMysekaiNormalMissions
						where x.NormalMissionCategory == global::Sekai.MysekaiNormalMissionCategory.normal
						orderby x.seq
						select x).ToList();
				}
				return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>();
			}
		}

		public static global::Sekai.ApiData.UserMysekaiNormalMissionSheet GetCurrentMissionSheet()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet;
		}

		public static int GetCurrentMissionSheetId()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId;
			}
			return 0;
		}

		public static global::Sekai.ApiData.MasterMysekaiNormalMissionSheet GetLastMissionSheet()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheets()?.OrderByDescending((global::Sekai.ApiData.MasterMysekaiNormalMissionSheet x) => x.seq).FirstOrDefault();
		}

		public static bool IsAllCompleted()
		{
			int currentMissionSheetId = GetCurrentMissionSheetId();
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet lastMissionSheet = GetLastMissionSheet();
			if (lastMissionSheet != null)
			{
				if (lastMissionSheet.id != currentMissionSheetId)
				{
					return false;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissions == null)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissions.Length == 0;
			}
			return false;
		}

		public static global::Sekai.ApiData.UserMysekaiNormalMission GetMissionUserData(int missionSheetId, int normalMissionId)
		{
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMysekaiNormalMissionSheet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheet(missionSheetId);
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMysekaiNormalMissionSheet2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheet(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId);
			global::Sekai.ApiData.UserMysekaiNormalMission userMysekaiNormalMission;
			if (masterMysekaiNormalMissionSheet.seq < masterMysekaiNormalMissionSheet2.seq)
			{
				userMysekaiNormalMission = new global::Sekai.ApiData.UserMysekaiNormalMission(progress: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissions(missionSheetId, normalMissionId)?.requirement1 ?? 0, mysekaiNormalMissionId: normalMissionId, mysekaiMissionStatus: global::Sekai.MysekaiMissionStatus.received);
			}
			else
			{
				userMysekaiNormalMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissions?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiNormalMission x) => x.mysekaiNormalMissionId == normalMissionId);
				if (userMysekaiNormalMission == null)
				{
					userMysekaiNormalMission = new global::Sekai.ApiData.UserMysekaiNormalMission(normalMissionId, 0, global::Sekai.MysekaiMissionStatus.not_achieved);
				}
			}
			return userMysekaiNormalMission;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> GetMissionRewards(int normalMissionId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMissionReward> masterMysekaiNormalMissionRewards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionRewards(normalMissionId);
			if (masterMysekaiNormalMissionRewards != null)
			{
				foreach (global::Sekai.ApiData.MasterMysekaiNormalMissionReward item in masterMysekaiNormalMissionRewards.OrderBy((global::Sekai.ApiData.MasterMysekaiNormalMissionReward x) => x.seq))
				{
					MysekaiMissionRewardData mysekaiMissionRewardData = default;
					list.Add(new MysekaiMissionRewardData(item));
				}
				return list;
			}
			return list;
		}

		public static MysekaiMissionViewData CreateViewData(global::Sekai.ApiData.MasterMysekaiNormalMission masterData)
		{
			if (masterData != null)
			{
				return new MysekaiMissionViewData(masterData, GetMissionUserData(masterData.mysekaiNormalMissionSheetId, masterData.id), GetMissionRewards(masterData.id));
			}
			return new MysekaiMissionViewData();
		}

		public static MysekaiMissionViewData CreateRecommendViewData()
		{
			global::Sekai.ApiData.MasterMysekaiNormalMission parentMission = GetParentMission(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId);
			MysekaiMissionViewData mysekaiMissionViewData;
			if (parentMission != null)
			{
				global::Sekai.ApiData.UserMysekaiNormalMission missionUserData = GetMissionUserData(parentMission.mysekaiNormalMissionSheetId, parentMission.id);
				if (missionUserData.MissionStatus == global::Sekai.MysekaiMissionStatus.received)
				{
					mysekaiMissionViewData = null;
				}
				else
				{
					mysekaiMissionViewData = new MysekaiMissionViewData(parentMission, missionUserData, GetMissionRewards(parentMission.id));
					mysekaiMissionViewData.UpdateProgress(GetChildMissionProgressCount(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId));
				}
			}
			else
			{
				mysekaiMissionViewData = null;
			}
			return mysekaiMissionViewData;
		}

		public static int GetChildMissionProgressCount(int missionSheetId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>.Enumerator enumerator = GetChildMissions(missionSheetId).GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::Sekai.ApiData.MasterMysekaiNormalMission current = enumerator.Current;
					num = (((uint)(GetMissionUserData(current.mysekaiNormalMissionSheetId, current.id).MissionStatus + -1) < 2u) ? (num + 1) : num);
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static global::System.Collections.Generic.List<int> GetChildMissionAchivedList(int missionSheetId)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::Sekai.ApiData.MasterMysekaiNormalMission childMission in GetChildMissions(missionSheetId))
			{
				if (GetMissionUserData(childMission.mysekaiNormalMissionSheetId, childMission.id).MissionStatus == global::Sekai.MysekaiMissionStatus.achieved)
				{
					list.Add(childMission.id);
				}
			}
			return list;
		}

		public static bool IsChildMissionAchieved(int missionSheetId, int normalMissionId)
		{
			return GetMissionUserData(missionSheetId, normalMissionId).MissionStatus != global::Sekai.MysekaiMissionStatus.not_achieved;
		}

		public static bool IsChildMissionAllAchieved()
		{
			bool flag;
			try
			{
				using global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>.Enumerator enumerator = GetChildMissions(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId).GetEnumerator();
				global::Sekai.ApiData.MasterMysekaiNormalMission current;
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					current = enumerator.Current;
				}
				while (GetMissionUserData(current.mysekaiNormalMissionSheetId, current.id).MissionStatus != global::Sekai.MysekaiMissionStatus.not_achieved);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			if (flag)
			{
				return false;
			}
			return true;
		}

		public static bool IsChildMissionReceiveAvailable()
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>.Enumerator enumerator = GetChildMissions(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId).GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					global::Sekai.ApiData.MasterMysekaiNormalMission current = enumerator.Current;
					if (GetMissionUserData(current.mysekaiNormalMissionSheetId, current.id).MissionStatus != global::Sekai.MysekaiMissionStatus.achieved)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public static global::Sekai.UIPartsThumbnail CreateMissionRewardTopThumbnail(MysekaiMissionRewardData reward, global::UnityEngine.Transform parent)
		{
			global::Sekai.MysekaiNormalMissionRewardType normalMissionRewardType = reward.Reward.NormalMissionRewardType;
			global::Sekai.UIPartsThumbnail uIPartsThumbnail;
			if (normalMissionRewardType != global::Sekai.MysekaiNormalMissionRewardType.resource_box)
			{
				uIPartsThumbnail = MysekaiResourceUtility.CreatePlayerStatusThumbnail(normalMissionRewardType, parent.transform);
				if (reward.Reward.NormalMissionRewardType == global::Sekai.MysekaiNormalMissionRewardType.mysekai_rank_obtained_exp)
				{
					global::Sekai.ApiData.MasterMysekaiNormalMissionRewardMysekaiRankObtainedExp masterMysekaiNormalMissionRewardMysekaiRankObtainedExp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionRewardMysekaiRankObtainedExp(reward.Reward.externalId);
					if (masterMysekaiNormalMissionRewardMysekaiRankObtainedExp != null)
					{
						uIPartsThumbnail.VisibleInnerText = true;
						uIPartsThumbnail.SetQuantity(masterMysekaiNormalMissionRewardMysekaiRankObtainedExp.quantity);
					}
				}
			}
			else
			{
				global::Sekai.MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_normal_mission_reward", reward.Reward.externalId);
				if (masterResourceBox != null)
				{
					if (!masterResourceBox.IsExistDetails())
					{
						uIPartsThumbnail = null;
					}
					else if (masterResourceBox.resourceBoxType == "expand")
					{
						global::Sekai.ResourceBoxDetail[] details = masterResourceBox.details;
						uIPartsThumbnail = ((details.Length >= 1) ? global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new global::Sekai.UserResource(details[0]), parent, global::Sekai.UIPartsThumbnail.Size.Manual) : null);
					}
					else
					{
						uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(masterResourceBox, parent, global::Sekai.UIPartsThumbnail.Size.S);
					}
				}
				else
				{
					uIPartsThumbnail = null;
				}
			}
			if (uIPartsThumbnail != null)
			{
				uIPartsThumbnail.Stretch();
			}
			return uIPartsThumbnail;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> ConvertRewardDataToDetailData(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> rewards)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData>();
			if (rewards != null && rewards.Count != 0)
			{
				foreach (MysekaiMissionRewardData reward3 in rewards)
				{
					switch (reward3.Reward.NormalMissionRewardType)
					{
					case global::Sekai.MysekaiNormalMissionRewardType.mysekai_release_element:
						break;
					default:
					{
						MysekaiMissionRewardDetailData mysekaiMissionRewardDetailData4 = default;
						list.Add(new MysekaiMissionRewardDetailData(reward3.Reward));
						break;
					}
					case global::Sekai.MysekaiNormalMissionRewardType.resource_box:
					{
						global::Sekai.MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_normal_mission_reward", reward3.Reward.externalId);
						if (masterResourceBox == null || !masterResourceBox.IsExistDetails())
						{
							break;
						}
						string resourceBoxType = masterResourceBox.resourceBoxType;
						if (resourceBoxType == "list")
						{
							global::Sekai.UserResource reward = new global::Sekai.UserResource(masterResourceBox.details[0]);
							MysekaiMissionRewardDetailData mysekaiMissionRewardDetailData = default;
							list.Add(new MysekaiMissionRewardDetailData(reward));
						}
						else if (resourceBoxType == "expand")
						{
							foreach (global::Sekai.ResourceBoxDetail item in masterResourceBox.details.OrderBy((global::Sekai.ResourceBoxDetail x) => x.seq))
							{
								global::Sekai.UserResource reward2 = new global::Sekai.UserResource(item);
								MysekaiMissionRewardDetailData mysekaiMissionRewardDetailData2 = default;
								list.Add(new MysekaiMissionRewardDetailData(reward2));
							}
						}
						else
						{
							MysekaiMissionRewardDetailData mysekaiMissionRewardDetailData3 = default;
							list.Add(new MysekaiMissionRewardDetailData(masterResourceBox));
						}
						break;
					}
					}
				}
			}
			return list;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowMissionComoplete(string text, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			MysekaiMissionCompleteDialog dlg = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiMissionCompleteDialog>(null, null, allowCloseExternal: true, global::Sekai.DialogType.MysekaiMissionCompleteDialog);
			dlg.Setup(text);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)dlg.CurrentState >> 1 << 1 == 4, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowMissionComoplete(int missionSheetId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMysekaiNormalMissionSheet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheet(missionSheetId);
			if (masterMysekaiNormalMissionSheet != null)
			{
				await ShowMissionComoplete(masterMysekaiNormalMissionSheet.name, ct);
			}
			else
			{
				global::CP.LogUtility.LogError($"指定したセカイミッションのID:{missionSheetId}は存在しませんでした");
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowMissionStart(string text, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isFinished = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiMissionStartDialog>(null, () =>
			{
				isFinished = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiMissionStartDialog).Setup(text);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowMissionStart(int missionSheetId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMysekaiNormalMissionSheet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheet(missionSheetId);
			if (masterMysekaiNormalMissionSheet != null)
			{
				await ShowMissionStart(masterMysekaiNormalMissionSheet.name, ct);
			}
			else
			{
				global::CP.LogUtility.LogError($"指定したセカイミッションのID:{missionSheetId}は存在しませんでした");
			}
		}

		public static void SetNoticeWait(bool isWait)
		{
			ScreenLayerMysekaiNotice layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiNotice>(global::Sekai.MenuScreenType.MysekaiNotice);
			if (!(layerComponent == null))
			{
				layerComponent.SetMissionNoticeWait(isWait);
			}
		}

		public static bool AvailableMissionPutFixtureByMainGenre(int siteId, int mainGenreId, global::Sekai.MysekaiSettableLayoutType settableLayoutType)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutMainGenre((mainGenreId != 27) ? mainGenreId : 5, siteId))
			{
				global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (((mainGenreId != 27) ? mainGenreId : 5) == 6)
				{
					global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = instance.UserMysekaiCanvases;
					if (userMysekaiCanvases.Length < 1)
					{
						goto IL_03c9;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = userMysekaiCanvases[(nint)num];
						if (userMysekaiCanvas.quantity >= 1 && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiCanvas.mysekaiFixtureId).SettableLayoutType == settableLayoutType && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(userMysekaiCanvas.mysekaiFixtureId, userMysekaiCanvas.cardId, userMysekaiCanvas.isSpecialTraining) > 0)
						{
							break;
						}
						if (num2 + 1 >= userMysekaiCanvases.Length)
						{
							goto IL_03c9;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				else
				{
					global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = instance.UserMysekaiFixtures;
					if (userMysekaiFixtures.Length < 1)
					{
						goto IL_03c9;
					}
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num3];
						if (userMysekaiFixture.quantity >= 1 && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(userMysekaiFixture.mysekaiFixtureId).mysekaiFixtureMainGenreId == ((mainGenreId != 27) ? mainGenreId : 5) && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(userMysekaiFixture.mysekaiFixtureId) > 0)
						{
							break;
						}
						if (num4 + 1 >= userMysekaiFixtures.Length)
						{
							goto IL_03c9;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				return true;
			}
			IL_03c9:
			foreach (int putTargetSpecificFixture in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixtures)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(putTargetSpecificFixture);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.convertPutMainGenreMap.ContainsKey(masterFixture.id))
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.convertPutMainGenreMap[masterFixture.id] != ((mainGenreId != 27) ? mainGenreId : 5))
					{
						continue;
					}
				}
				else if (masterFixture.mysekaiFixtureMainGenreId != ((mainGenreId != 27) ? mainGenreId : 5))
				{
					continue;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(putTargetSpecificFixture) < 1)
				{
					continue;
				}
				return true;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixturesBySite.ContainsKey(siteId))
			{
				foreach (int item in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixturesBySite[siteId])
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item);
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.convertPutMainGenreMap.ContainsKey(masterFixture2.id))
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.convertPutMainGenreMap[masterFixture2.id] != ((mainGenreId != 27) ? mainGenreId : 5))
						{
							continue;
						}
					}
					else if (masterFixture2.mysekaiFixtureMainGenreId != ((mainGenreId != 27) ? mainGenreId : 5))
					{
						continue;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(item) >= 1)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		public static bool AvailableMissionPutFixtureByMainSubGenre(int siteId, int mainGenreId, int subGenreId)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutMainGenre(mainGenreId, siteId))
			{
				foreach (int putTargetSpecificFixture in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixtures)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(putTargetSpecificFixture).mysekaiFixtureSubGenreId != subGenreId || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(putTargetSpecificFixture) < 1)
					{
						continue;
					}
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixturesBySite.ContainsKey(siteId))
				{
					foreach (int item in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.putTargetSpecificFixturesBySite[siteId])
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(item).mysekaiFixtureSubGenreId == subGenreId && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(item) >= 1)
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}
			return true;
		}

		public static global::Sekai.MysekaiSettableLayoutType ConvertContentTypeToSettableType(global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			if ((uint)(contentListType + -1) >= 2u)
			{
				return (global::Sekai.MysekaiSettableLayoutType)(((contentListType != global::Sekai.Mysekai.ContentList.ContentListType.Wall) ? 1 : 0) & 1);
			}
			return global::Sekai.MysekaiSettableLayoutType.road;
		}

		public static bool ExpansionToMissionScreen()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ContainsTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_MISSION_RETURN);
			if (flag)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_MISSION_RETURN, global::Sekai.ScreenLayerMysekaiMission.SiteExpandStatus.FinishExpand);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiMission);
			}
			return flag;
		}
	}
}
