using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestUserDataManager
	{
		private static HarvestUserDataManager _instance;

		private const int RETRY_COUNT = 2;

		private const float HARVEST_SYNC_TIMEOUT = 5f;

		private global::System.Threading.CancellationTokenSource _loopCancellationTokenSource;

		private global::System.Threading.CancellationTokenSource _executeCancellationTokenSource;

		private int _retryCount;

		private readonly global::System.Collections.Generic.HashSet<int> _alreadyCollectMaterials;

		private int _beforeUserBoost;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> _harvestActions;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData> _gatherActions;

		private global::System.Collections.Generic.HashSet<int> _workingTresureBox;

		private global::System.Collections.Generic.Dictionary<int, int> _spawningTreasureBoxCounts;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.BreakTimeLocalIncreaseStack> _breakTimeLocalIncreaseStacks = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BreakTimeLocalIncreaseStack>();

		private bool _wasHarvestInBreakTime;

		private bool _hasVisitedHarvestSiteInCurrentSession;

		public static HarvestUserDataManager Instance
		{
			get
			{
				HarvestUserDataManager harvestUserDataManager = _instance;
				if (harvestUserDataManager == null)
				{
					harvestUserDataManager = new HarvestUserDataManager();
				}
				return harvestUserDataManager;
			}
			private set
			{
				_instance = value;
			}
		}

		public static bool IsCreated => _instance != null;

		public global::System.Action OnDataMismatchError { get; set; }

		private GatherService GatherService { get; set; }

		private HarvestService HarvestService { get; set; }

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> ActionStacks { get; set; }

		public bool HasVisitedHarvestSiteInCurrentSession
		{
			get
			{
				return _hasVisitedHarvestSiteInCurrentSession;
			}
			set
			{
				_hasVisitedHarvestSiteInCurrentSession = value;
			}
		}

		public static HarvestUserDataManager GetIfCreated()
		{
			return _instance;
		}

		public static int GetLocalBreakPointSafe()
		{
			return _instance?.GetLocalBreakTimePointIncrease() ?? 0;
		}

		private HarvestUserDataManager()
		{
			_instance = this;
			HarvestService = new HarvestService();
			GatherService = new GatherService();
			ActionStacks = new global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack>(32);
			_alreadyCollectMaterials = new global::System.Collections.Generic.HashSet<int>();
			_harvestActions = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData>();
			_gatherActions = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData>();
			_workingTresureBox = new global::System.Collections.Generic.HashSet<int>();
			_spawningTreasureBoxCounts = new global::System.Collections.Generic.Dictionary<int, int>();
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiTreasureBox> GetUnspawnTresureBoxes()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTreasureBoxes.Where((global::Sekai.ApiData.UserMysekaiTreasureBox x) => x.UserMysekaiTreasureBoxStatus == global::Sekai.UserMysekaiTreasureBoxStatus.before_spawned);
		}

		public void StartTresureBox(global::Sekai.ApiData.UserMysekaiTreasureBox box)
		{
			if (!_workingTresureBox.Contains(box.seq))
			{
				_workingTresureBox.Add(box.seq);
			}
		}

		public bool ExistsUnspawnTresureBox()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTreasureBoxes != null)
			{
				global::Sekai.ApiData.UserMysekaiTreasureBox[] userMysekaiTreasureBoxes = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTreasureBoxes;
				if (userMysekaiTreasureBoxes.Length < 1)
				{
					return false;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox = userMysekaiTreasureBoxes[(nint)num];
					if (userMysekaiTreasureBox.UserMysekaiTreasureBoxStatus == global::Sekai.UserMysekaiTreasureBoxStatus.before_spawned && !_workingTresureBox.Contains(userMysekaiTreasureBox.seq))
					{
						return true;
					}
					if (num2 + 1 >= userMysekaiTreasureBoxes.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return false;
			}
			return false;
		}

		public void StartSpawnTreasureBox(int siteId)
		{
			bool flag = _spawningTreasureBoxCounts.TryGetValue(siteId, out var value);
			_spawningTreasureBoxCounts[siteId] = value + 1;
		}

		public void FinishSpawnTreasureBox(int siteId)
		{
			if (_spawningTreasureBoxCounts.TryGetValue(siteId, out var value))
			{
				global::System.Collections.Generic.Dictionary<int, int> spawningTreasureBoxCounts = _spawningTreasureBoxCounts;
				if (value > 1)
				{
					spawningTreasureBoxCounts[siteId] = value + -1;
				}
				else
				{
					bool flag = spawningTreasureBoxCounts.Remove(siteId);
				}
			}
		}

		public bool IsSpawningTreasureBox(int siteId)
		{
			int value;
			return _spawningTreasureBoxCounts.TryGetValue(siteId, out value) && value > 0;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> SyncTresureBoxSpawned(int siteId, int seq, global::Sekai.MysekaiSiteHarvestRefreshType mysekaiSiteHarvestRefreshType, float x, float z)
		{
			MysekaiTreasureBoxSpawnService mysekaiTreasureBoxSpawnService = new MysekaiTreasureBoxSpawnService();
			global::Sekai.ApiData.UserMysekaiHarvestSpawnRequest userMysekaiHarvestSpawnRequest = new global::Sekai.ApiData.UserMysekaiHarvestSpawnRequest();
			userMysekaiHarvestSpawnRequest.seq = seq;
			userMysekaiHarvestSpawnRequest.mysekaiSiteId = siteId;
			userMysekaiHarvestSpawnRequest.mysekaiSiteHarvestRefreshType = mysekaiSiteHarvestRefreshType.ToString().ToLower();
			userMysekaiHarvestSpawnRequest.positionX = ((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0) ^ ((((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0) ^ int.MinValue) & ((x == float.PositiveInfinity) ? (-1) : 0));
			userMysekaiHarvestSpawnRequest.positionZ = ((z == z) ? ((!(z < 2.1474836E+09f)) ? int.MaxValue : ((z > -2.1474836E+09f) ? ((int)z) : int.MinValue)) : 0) ^ ((((z == z) ? ((!(z < 2.1474836E+09f)) ? int.MaxValue : ((z > -2.1474836E+09f) ? ((int)z) : int.MinValue)) : 0) ^ int.MinValue) & ((z == float.PositiveInfinity) ? (-1) : 0));
			await mysekaiTreasureBoxSpawnService.Execute(new global::Sekai.Api.PatchUserMysekaiSpawnApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiHarvestSpawnRequest));
			bool result;
			if (mysekaiTreasureBoxSpawnService.CurrentStatus == MysekaiTreasureBoxSpawnService.ExecuteStatus.Success)
			{
				if (_workingTresureBox.Contains(seq))
				{
					_workingTresureBox.Remove(seq);
				}
				_retryCount = 0;
				result = true;
			}
			else
			{
				int retryCount = _retryCount;
				_retryCount = retryCount + 1;
				if (retryCount + 1 < 3)
				{
					result = await SyncTresureBoxSpawned(siteId, seq, mysekaiSiteHarvestRefreshType, x, z);
				}
				else
				{
					OnDataMismatchError?.Invoke();
					if (_workingTresureBox.Contains(seq))
					{
						_workingTresureBox.Remove(seq);
					}
					result = false;
				}
			}
			return result;
		}

		public int GetMaterialCount(int resoruceId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list = ActionStacks;
			int num = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				if (list[num].ActionStackType == MysekaiConstants.HarvestActionStackType.Gather)
				{
					GatherStackData gatherStackData = ActionStacks[num] as GatherStackData;
					if (gatherStackData.ResourceId == resoruceId)
					{
						num2 = gatherStackData.Quantity + num2;
					}
				}
				list = ActionStacks;
				num++;
			}
			return MysekaiUserDataUtility.GetMaterialCount(resoruceId) + num2;
		}

		public bool IsNewGetMaterial(int resourceId)
		{
			if (MysekaiUserDataUtility.IsNewMaterial(resourceId))
			{
				return !_alreadyCollectMaterials.Contains(resourceId);
			}
			return false;
		}

		public void MarkEarnedMaterial(int resourceId)
		{
			if (_alreadyCollectMaterials.Contains(resourceId))
			{
				_alreadyCollectMaterials.Add(resourceId);
			}
		}

		public int GetToolDurability(int toolId, int userDataToolDurability)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list = ActionStacks;
			int num = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				if (list[num].ActionStackType == MysekaiConstants.HarvestActionStackType.Harvest)
				{
					global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = (ActionStacks[num] as HarvestStackData).MasterMysekaiTool;
					if (masterMysekaiTool != null)
					{
						num2 = ((masterMysekaiTool.id == toolId) ? (num2 + 1) : num2);
					}
				}
				list = ActionStacks;
				num++;
			}
			return userDataToolDurability - num2;
		}

		public bool CanCollectResource(MysekaiDropItemModel dropItemModel)
		{
			return CanCollectResource(dropItemModel.ResourceId, dropItemModel.ResourceTypeEnum, dropItemModel.Quantity);
		}

		public bool CanCollectResource(int resourceId, global::Sekai.Constants.ResourceType resourceType, int quantity)
		{
			if ((uint)(resourceType + -39) <= 5u)
			{
				switch (resourceType + -39)
				{
				case global::Sekai.Constants.ResourceType.material:
					return CanCollectMaterial(resourceId, quantity);
				default:
					return CanCollectFixture(quantity);
				case global::Sekai.Constants.ResourceType.music:
					break;
				case global::Sekai.Constants.ResourceType.virtual_coin:
				case global::Sekai.Constants.ResourceType.area_item:
				case global::Sekai.Constants.ResourceType.music_vocal:
					return true;
				}
			}
			else if (resourceType == global::Sekai.Constants.ResourceType.material)
			{
				return true;
			}
			return false;
		}

		public bool CanCollectMaterial(int resourceId, int quantity)
		{
			if (MysekaiUserDataUtility.IsMaterialReceivableOverPossessionLimit(resourceId))
			{
				return true;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list = ActionStacks;
			int num = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				if (list[num].ActionStackType == MysekaiConstants.HarvestActionStackType.Gather)
				{
					num2 = (ActionStacks[num] as GatherStackData).Quantity + num2;
				}
				list = ActionStacks;
				num++;
			}
			return num2 + quantity + MysekaiUserDataUtility.GetTotalMaterialPossession() <= MysekaiUserDataUtility.GetMaterialMaxCount();
		}

		public void StartProcess()
		{
			ScheduleExecuteHarvestLogData().Forget();
		}

		public bool CanCollectFixture(int quantity)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list = ActionStacks;
			int num = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				if (list[num].ActionStackType == MysekaiConstants.HarvestActionStackType.Gather)
				{
					num2 = (ActionStacks[num] as GatherStackData).Quantity + num2;
				}
				list = ActionStacks;
				num++;
			}
			return num2 + quantity + MysekaiUserDataUtility.GetFixtureTotalCount() <= MysekaiUserDataUtility.GetFixtureMaxCount();
		}

		public StaminaData GetUnSynchronizedStaminaData()
		{
			int num;
			int num2;
			int num3;
			using (global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.HarvestStackData> enumerator = ActionStacks.OfType<HarvestStackData>().GetEnumerator())
			{
				num = 0;
				num2 = 0;
				num3 = 0;
				num = 0;
				num2 = 0;
				num3 = 0;
				while (enumerator.MoveNext())
				{
					HarvestStackData current = enumerator.Current;
					int normal = current.UseStamina.normal;
					int enhance = current.UseStamina.enhance;
					int boost = current.UseStamina.boost;
					num = normal + num;
					num2 = enhance + num2;
					num3 += boost;
				}
			}
			return new StaminaData
			{
				normal = num,
				enhance = num2,
				boost = num3
			};
		}

		public void EnqueueActionStack(IHarvestActionStack actionData)
		{
			ActionStacks.Add(actionData);
			HarvestLogToString(actionData);
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitHarvestSync()
		{
			float timeout = 0f;
			while (ActionStacks.Count > 0)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				float num = timeout;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				timeout = num + deltaTime;
				if (!(num + deltaTime >= 5f))
				{
					continue;
				}
				global::CP.LogUtility.LogError("採取同期の待機がタイムアウトしました");
				break;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ScheduleExecuteHarvestLogData()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _loopCancellationTokenSource);
			while (!_loopCancellationTokenSource.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(global::Sekai.ClientConfig.Mysekai.HarvestAPIInterval), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _loopCancellationTokenSource.Token);
				await ExecuteHarvestLogData();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteHarvestLogData()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _executeCancellationTokenSource);
			if (ActionStacks.Count == 0)
			{
				return;
			}
			long apiStartTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> harvestActions = _harvestActions;
			_ = harvestActions.Count;
			harvestActions.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData> gatherActions = _gatherActions;
			_ = gatherActions.Count;
			gatherActions.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list = ActionStacks;
			for (int num = 0; num < list.Count; num++)
			{
				switch (list[num].ActionStackType)
				{
				case MysekaiConstants.HarvestActionStackType.Gather:
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list3 = ActionStacks;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData> gatherActions2 = _gatherActions;
					IHarvestActionStack harvestActionStack2 = list3[num];
					gatherActions2.Add((harvestActionStack2 == null || !(harvestActionStack2 is GatherStackData)) ? null : (harvestActionStack2 as GatherStackData));
					break;
				}
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case MysekaiConstants.HarvestActionStackType.Harvest:
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list2 = ActionStacks;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> harvestActions2 = _harvestActions;
					IHarvestActionStack harvestActionStack = list2[num];
					harvestActions2.Add((harvestActionStack == null || !(harvestActionStack is HarvestStackData)) ? null : (harvestActionStack as HarvestStackData));
					break;
				}
				case MysekaiConstants.HarvestActionStackType.None:
					break;
				}
				list = ActionStacks;
			}
			bool isApiError = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _loopCancellationTokenSource);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> harvestActions3 = _harvestActions;
			if (harvestActions3.Count >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestApiBlukData>.Enumerator enumerator = GatheringActionLogToAPIConverter.CreateHarvestRequests(harvestActions3).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						HarvestApiBlukData request = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestApiBlukData>.Enumerator)enumerator).Current;
						HarvestService harvestService = HarvestService;
						if (MysekaiTutorialManager.IsTutorial)
						{
							await harvestService.Execute(request.tutorialApi, _loopCancellationTokenSource.Token, () =>
							{
								RemoveHarvestActionStack(request.actionStacks);
							}, apiStartTimestamp);
						}
						else
						{
							await harvestService.Execute(request.api, _loopCancellationTokenSource.Token, () =>
							{
								RemoveHarvestActionStack(request.actionStacks);
							}, apiStartTimestamp);
						}
						if (HarvestService.CurrentStatus == HarvestService.ExecuteStatus.Error)
						{
							isApiError = true;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			if (_gatherActions.Count >= 1)
			{
				if (MysekaiTutorialManager.IsTutorial)
				{
					global::Sekai.Api.PostUserMysekaiTutorialGatherApi gatherAPI = new global::Sekai.Api.PostUserMysekaiTutorialGatherApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, GatheringActionLogToAPIConverter.CreateGatherRequest(_gatherActions));
					global::System.Threading.CancellationTokenSource loopCancellationTokenSource = _loopCancellationTokenSource;
					await GatherService.Execute(gatherAPI, loopCancellationTokenSource.Token);
				}
				else
				{
					global::Sekai.Api.PostUserMysekaiGatherApi gatherAPI2 = new global::Sekai.Api.PostUserMysekaiGatherApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, GatheringActionLogToAPIConverter.CreateGatherRequest(_gatherActions));
					global::System.Threading.CancellationTokenSource loopCancellationTokenSource2 = _loopCancellationTokenSource;
					await GatherService.Execute(gatherAPI2, loopCancellationTokenSource2.Token);
				}
				switch (GatherService.CurrentStatus)
				{
				case GatherService.ExecuteStatus.Error:
					isApiError = true;
					break;
				case GatherService.ExecuteStatus.Success:
					RemoveGatherActionStack(_gatherActions);
					break;
				}
			}
			if (isApiError)
			{
				int retryCount = _retryCount;
				_retryCount = retryCount + 1;
				if (retryCount + 1 >= 3)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.IHarvestActionStack> list4 = ActionStacks;
					_ = list4.Count;
					list4.Clear();
					OnDataMismatchError?.Invoke();
				}
			}
			else
			{
				_retryCount = 0;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _executeCancellationTokenSource);
		}

		private void RemoveHarvestActionStack(global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestStackData> actionStacks)
		{
			foreach (HarvestStackData actionStack in actionStacks)
			{
				RemoveActionStack(actionStack);
			}
		}

		private void RemoveGatherActionStack(global::System.Collections.Generic.List<global::Sekai.Mysekai.GatherStackData> actionStacks)
		{
			foreach (GatherStackData actionStack in actionStacks)
			{
				RemoveActionStack(actionStack);
			}
		}

		private void RemoveActionStack(IHarvestActionStack actionStack)
		{
			ActionStacks.Remove(actionStack);
		}

		public int GetLocalBreakTimePointIncrease()
		{
			return _breakTimeLocalIncreaseStacks.Sum((BreakTimeLocalIncreaseStack stack) => stack.IncreaseAmount);
		}

		public void ResetLocalBreakTimePointIncrease()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.BreakTimeLocalIncreaseStack> breakTimeLocalIncreaseStacks = _breakTimeLocalIncreaseStacks;
			int count = breakTimeLocalIncreaseStacks.Count;
			breakTimeLocalIncreaseStacks.Clear();
		}

		public void AddBreakTimeLocalIncreaseStack(int increaseAmount, int baseServerPoint)
		{
			if (increaseAmount >= 1)
			{
				long currentTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.BreakTimeLocalIncreaseStack> breakTimeLocalIncreaseStacks = _breakTimeLocalIncreaseStacks;
				BreakTimeLocalIncreaseStack breakTimeLocalIncreaseStack = new BreakTimeLocalIncreaseStack();
				breakTimeLocalIncreaseStack.IncreaseAmount = increaseAmount;
				breakTimeLocalIncreaseStack.BaseServerPoint = baseServerPoint;
				breakTimeLocalIncreaseStack.Timestamp = currentTimestamp;
				breakTimeLocalIncreaseStacks.Add(breakTimeLocalIncreaseStack);
			}
		}

		public void RemoveReflectedBreakTimeStacks(int currentServerPoint, long apiStartTimestamp)
		{
			_breakTimeLocalIncreaseStacks.RemoveAll((BreakTimeLocalIncreaseStack stack) =>
			{
				long timestamp = stack.Timestamp;
				long num = apiStartTimestamp;
				return stack.BaseServerPoint < currentServerPoint && timestamp < num;
			});
		}

		public int GetUnreflectedBreakTimeIncrease(long serverLastIncreaseAt)
		{
			return _breakTimeLocalIncreaseStacks.Where((BreakTimeLocalIncreaseStack stack) => stack.Timestamp > serverLastIncreaseAt).Sum((BreakTimeLocalIncreaseStack stack) => stack.IncreaseAmount);
		}

		public void SetHarvestInBreakTime(bool isInBreakTime)
		{
			_wasHarvestInBreakTime = isInBreakTime;
		}

		public bool WasHarvestInBreakTime()
		{
			return _wasHarvestInBreakTime;
		}

		public void ResetHarvestInBreakTimeFlag()
		{
			_wasHarvestInBreakTime = false;
		}

		private void HarvestLogToString(IHarvestActionStack logData, bool isError = false)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			object[] array;
			string format;
			if (logData != null)
			{
				if (logData is HarvestStackData)
				{
					HarvestStackData harvestStackData = logData as HarvestStackData;
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("採取ログデータ");
					HarvestObjectModel harvestObjectModel = harvestStackData.HarvestObjectModel;
					array = new object[4];
					object obj = harvestObjectModel.MysekaiSiteHarvestFixtureType;
					if (obj == null || obj is object)
					{
						array[0] = obj;
						MysekaiUniqueID uid = harvestObjectModel.Uid;
						if (uid is null || uid is object)
						{
							array[1] = uid;
							object obj2 = harvestObjectModel.Hp;
							if (obj2 == null || obj2 is object)
							{
								array[2] = obj2;
								object obj3 = harvestObjectModel.HarvestFixtureStatus;
								if (obj3 != null)
								{
									if (!(obj3 is object))
									{
										throw new global::System.ArrayTypeMismatchException();
									}
									array[3] = obj3;
									format = "[採取アクション対象]Type:{0}, Uid:{1}, 残りHP:{2}, Status:{3}";
								}
								else
								{
									array[3] = obj3;
									format = "[採取アクション対象]Type:{0}, Uid:{1}, 残りHP:{2}, Status:{3}";
								}
								goto IL_0572;
							}
						}
					}
				}
				else
				{
					if (!(logData is GatherStackData))
					{
						global::CP.LogUtility.LogError("ログデータの型が不正です");
						return;
					}
					GatherStackData gatherStackData = logData as GatherStackData;
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("アイテム取得ログデータ");
					array = new object[6];
					object obj5 = gatherStackData.SiteId;
					if (obj5 == null || obj5 is object)
					{
						array[0] = obj5;
						object obj6 = gatherStackData.PositionX;
						if (obj6 == null || obj6 is object)
						{
							array[1] = obj6;
							object obj7 = gatherStackData.PositionZ;
							if (obj7 == null || obj7 is object)
							{
								array[2] = obj7;
								string resourceType = gatherStackData.ResourceType;
								if (resourceType == null || resourceType is object)
								{
									array[3] = resourceType;
									object obj8 = gatherStackData.ResourceId;
									if (obj8 == null || obj8 is object)
									{
										array[4] = obj8;
										object obj9 = gatherStackData.Hp;
										if (obj9 != null)
										{
											if (!(obj9 is object))
											{
												throw new global::System.ArrayTypeMismatchException();
											}
											array[5] = obj9;
											format = "[取得ドロップアイテム対象]SiteId:{0}, X:{1}, Z:{2}, RresourceType:{3}, ResourceId:{4}, HP:{5}";
										}
										else
										{
											array[5] = obj9;
											format = "[取得ドロップアイテム対象]SiteId:{0}, X:{1}, Z:{2}, RresourceType:{3}, ResourceId:{4}, HP:{5}";
										}
										goto IL_0572;
									}
								}
							}
						}
					}
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			global::CP.LogUtility.LogError("ログデータの型が不正です");
			return;
			IL_0572:
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(string.Format(format, array));
			string text = stringBuilder.ToString();
			object[] args = global::System.Array.Empty<object>();
			if (!isError)
			{
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, text, args);
			}
			else
			{
				global::CP.LogUtility.LogError(text, args);
			}
		}

		public int GetServerBreakTimePoint()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserEventBreakTime()?.currentPoint ?? 0;
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loopCancellationTokenSource);
		}
	}
}
