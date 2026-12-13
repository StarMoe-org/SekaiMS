using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using MagicaCloth;
using ResoDynamix.Runtime.Scripts;
using Sekai.ApiData;
using Sekai.Core.Rendering;
using Sekai.Mysekai.HUD;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.NPCAloneAction;
using Sekai.Mysekai.Notification;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.SomeCharacterCommunication;
using Sekai.Mysekai.Talk;
using Sekai.Rendering.Mysekai;
using Sekai.Scripts.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SceneMysekai : MysekaiSceneEntryPoint
	{
		private class StreamingSettings
		{
			public bool streamingMipmapsActive;

			public bool streamingMipmapsAddAllCameras;

			public int streamingMipmapsMaxFileIORequests;

			public int streamingMipmapsMaxLevelReduction;

			public float streamingMipmapsMemoryBudget;

			public int streamingMipmapsRenderersPerFrame;
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<bool> _003C_003E9__12_0;

			public static global::System.Func<bool> _003C_003E9__13_1;

			public static global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> _003C_003E9__14_1;

			public static global::System.Func<bool> _003C_003E9__14_0;

			public static global::System.Action _003C_003E9__15_0;

			public static global::System.Action _003C_003E9__24_0;

			internal bool _003CSetupForTutorialAsync_003Eb__12_0()
			{
				return global::Sekai.ScreenManager.Instance.IsExistInScreenMap(global::Sekai.MenuScreenType.MysekaiCommon);
			}

			internal bool _003CSetupAsync_003Eb__13_1()
			{
				return global::Sekai.ScreenManager.Instance.IsExistInScreenMap(global::Sekai.MenuScreenType.MysekaiCommon);
			}

			internal bool _003CWaitCharacterSpawnedAsync_003Eb__14_0()
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Any())
				{
					return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.All((NPCAvatarPresenter npc) => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasNpcSpawned(npc.CharacterUnitId));
				}
				return false;
			}

			internal bool _003CWaitCharacterSpawnedAsync_003Eb__14_1(NPCAvatarPresenter npc)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasNpcSpawned(npc.CharacterUnitId);
			}

			internal void _003CSetupHeader_003Eb__15_0()
			{
				global::Sekai.DialogUtility.ShowMysekaiMenu().Forget();
			}

			internal void _003COnDataMismatchError_003Eb__24_0()
			{
				global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::ResoDynamix.Runtime.Scripts.ResoDynamixController _resoDynamixController;

		private global::UnityEngine.GameObject _avatarRoot;

		private StreamingSettings _defaultStreamingSettings = new StreamingSettings();

		public static global::Sekai.MysekaiBootData BootData;

		private MysekaiGateController _mysekaiGateController;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		protected override void Start()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "マイセカイシーンの開始処理を実行.");
			base.Start();
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DeleteMasterResourceBoxExceptMysekai();
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.DeleteCostumeMastersForMysekai();
			global::CP.SystemUtility.GCCollect();
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "不要なマスターの削除完了.");
			global::Sekai.ScreenManager.Instance.EnableMysekaiBackKeyProcess = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.AddUnloadIgnoreSoundBundle("sound/menu/menu_common");
			TileDataPool.CreateInstance();
			MysekaiResourceUtility.Initialize();
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsRenderCharacterEyebrow = true;
			SetupTextureMipmapStreaming();
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess.Reset();
			MysekaiQualitySettings.SetQuality(global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiOptionSettingData, forceUpdate: true);
			SetupVolume();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateBlockFixtureViewManager();
			global::Sekai.Mysekai.HUD.MysekaiGridManager.Settings.CreateMaterialClone();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.RegisterEvents();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.Initialize();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Initialize();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			bool isTutorial = MysekaiTutorialManager.IsTutorial;
			global::System.Threading.CancellationToken token = cancellationTokenSource.Token;
			((!isTutorial) ? SetupAsync(token) : SetupForTutorialAsync(token)).Forget();
		}

		private void SetupVolume()
		{
			try
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				if (applicationLocalSettings.SystemVolume == null)
				{
					applicationLocalSettings.SystemVolume = applicationLocalSettings.SetupSystemVolume();
				}
				global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				global::Sekai.VolumeSettingData systemVolume = applicationLocalSettings.SystemVolume;
				instance.SetupVolume(1f, systemVolume.Bgm * 0.7f, systemVolume.Se, systemVolume.Voice);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void SetupTextureMipmapStreaming()
		{
			global::UnityEngine.QualitySettings.streamingMipmapsActive = false;
			_defaultStreamingSettings.streamingMipmapsActive = global::UnityEngine.QualitySettings.streamingMipmapsActive;
			_defaultStreamingSettings.streamingMipmapsAddAllCameras = global::UnityEngine.QualitySettings.streamingMipmapsAddAllCameras;
			_defaultStreamingSettings.streamingMipmapsMaxFileIORequests = global::UnityEngine.QualitySettings.streamingMipmapsMaxFileIORequests;
			_defaultStreamingSettings.streamingMipmapsMaxLevelReduction = global::UnityEngine.QualitySettings.streamingMipmapsMaxLevelReduction;
			_defaultStreamingSettings.streamingMipmapsMemoryBudget = global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget;
			_defaultStreamingSettings.streamingMipmapsRenderersPerFrame = global::UnityEngine.QualitySettings.streamingMipmapsRenderersPerFrame;
			global::UnityEngine.QualitySettings.streamingMipmapsActive = true;
			if (global::UnityEngine.SystemInfo.systemMemorySize < 3501)
			{
				global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget = global::Sekai.ClientConfig.Mysekai.TextureMipmapStreamingMemoryBudgetLowDevice;
				if (global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget < 5f)
				{
					global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget = 64f;
				}
			}
			else
			{
				global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget = global::Sekai.ClientConfig.Mysekai.TextureMipmapStreamingMemoryBudgetMiddleDevice;
				if (global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget < 5f)
				{
					global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget = 264f;
				}
			}
			if (global::UnityEngine.QualitySettings.streamingMipmapsActive)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendLine("TextureStreamingを有効化しました");
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsActive", global::UnityEngine.QualitySettings.streamingMipmapsActive));
				global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsAddAllCameras", global::UnityEngine.QualitySettings.streamingMipmapsAddAllCameras));
				global::System.Text.StringBuilder stringBuilder5 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsMaxFileIORequests", global::UnityEngine.QualitySettings.streamingMipmapsMaxFileIORequests));
				global::System.Text.StringBuilder stringBuilder6 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsMaxLevelReduction", global::UnityEngine.QualitySettings.streamingMipmapsMaxLevelReduction));
				global::System.Text.StringBuilder stringBuilder7 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsMemoryBudget", global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget));
				global::System.Text.StringBuilder stringBuilder8 = stringBuilder.AppendLine(string.Format("{0} = {1}", "streamingMipmapsRenderersPerFrame", global::UnityEngine.QualitySettings.streamingMipmapsRenderersPerFrame));
			}
		}

		private void RestoreTextureMipmapStreaming()
		{
			global::UnityEngine.QualitySettings.streamingMipmapsActive = _defaultStreamingSettings.streamingMipmapsActive;
			global::UnityEngine.QualitySettings.streamingMipmapsAddAllCameras = _defaultStreamingSettings.streamingMipmapsAddAllCameras;
			global::UnityEngine.QualitySettings.streamingMipmapsMaxFileIORequests = _defaultStreamingSettings.streamingMipmapsMaxFileIORequests;
			global::UnityEngine.QualitySettings.streamingMipmapsMaxLevelReduction = _defaultStreamingSettings.streamingMipmapsMaxLevelReduction;
			global::UnityEngine.QualitySettings.streamingMipmapsMemoryBudget = _defaultStreamingSettings.streamingMipmapsMemoryBudget;
			global::UnityEngine.QualitySettings.streamingMipmapsRenderersPerFrame = _defaultStreamingSettings.streamingMipmapsRenderersPerFrame;
		}

		private void Update()
		{
			MysekaiDropItemManager.Instance.OnUpdate();
			UpdateResolution();
		}

		private void UpdateResolution()
		{
			_resoDynamixController.RenderScale = global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.RenderScale;
			_resoDynamixController.ResultRenderScale = global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.ScreenRenderScale;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupForTutorialAsync(global::System.Threading.CancellationToken ct)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Core.Rendering.RenderConfig).TypeHandle);
			global::Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP((global::CP.LogFilterType)0);
			global::Sekai.SoundUtility.SetupGlobalSeSettings(global::Sekai.GlobalSeSettings.Mysekai);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.Preload(gameObject.GetCancellationTokenOnDestroy());
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.Setup(useAssetBundle: true, ct);
			MysekaiMenuUIContent.ResetCachedButtonEvent();
			if (MysekaiTutorialManager.IsTutorial && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId == 1 && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq == 1)
			{
				global::Sekai.ScreenManager.Instance.FadeOut(new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				}, 0f, 0f);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Setup();
			global::Sekai.ScreenManager.Instance.SetupLayerBackgroundChanger(new global::Sekai.OutGameBackgroundPlayer());
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiCommon);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiHUD);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiNotice);
			SetupHeader();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::Sekai.ScreenManager.Instance.IsExistInScreenMap(global::Sekai.MenuScreenType.MysekaiCommon), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			HarvestUserDataManager.Instance.StartProcess();
			HarvestUserDataManager.Instance.OnDataMismatchError = OnDataMismatchError;
			EventBreakTimeNotificationManager.Initialize();
			global::Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv();
			global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.InitializeEnv();
			global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.InitializeEnv();
			CreateCutSceneRoot();
			await SetupSiteRootAsync(ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.Setup(isOffline: true);
			_avatarRoot = CreateAvatarRoot();
			if (await CreatePlayerAsync(ct))
			{
				await global::Sekai.Mysekai.Site.SiteManager.Instance.Initialize(null);
				if (MysekaiTutorialManager.IsTutorial)
				{
					global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiEditTutorialNavigate);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SetupMysekai();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId, 1).Forget();
				}
				global::CP.SystemUtility.GCCollect();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteMoveActionExecutor>.Instance.SetupInstance();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(BootData.GameStateType);
				LoadCommonSe();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateForTutorialTalkList();
				await JoinMysekaiActionExecutor.JoinMysekai();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMagicaClothManager>.Instance.RequestReset();
				global::Sekai.ScreenManager.Instance.EnableMysekaiBackKeyProcess = true;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateCurrentJoinSceneTimeStamp(global::Sekai.TimeUtility.GetCurrentTimestamp());
			}
			else
			{
				OnDataMismatchError();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::System.Threading.CancellationToken ct)
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "マイセカイのセットアップを開始.");
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Core.Rendering.RenderConfig).TypeHandle);
			global::Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP((global::CP.LogFilterType)0);
			global::Sekai.SoundUtility.SetupGlobalSeSettings(global::Sekai.GlobalSeSettings.Mysekai);
			MysekaiMenuUIContent.ResetCachedButtonEvent();
			if (await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HarvestSiteResourceManager>.Instance.Preload(gameObject.GetCancellationTokenOnDestroy()).SuppressCancellationThrow())
			{
				OnDataMismatchError();
				return;
			}
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "採取サイト用のリソースの事前読み込み完了.");
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.Setup(useAssetBundle: true, ct);
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "道の初期化完了.");
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Setup();
			global::Sekai.ScreenManager.Instance.SetupLayerBackgroundChanger(new global::Sekai.OutGameBackgroundPlayer());
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiCommon);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiHUD);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiNotice);
			SetupHeader();
			if (await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::Sekai.ScreenManager.Instance.IsExistInScreenMap(global::Sekai.MenuScreenType.MysekaiCommon), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow())
			{
				OnDataMismatchError();
				return;
			}
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "共通ScreenLayerのセットアップ完了.");
			_mysekaiGateController = new MysekaiGateController();
			HarvestUserDataManager.Instance.StartProcess();
			HarvestUserDataManager.Instance.OnDataMismatchError = OnDataMismatchError;
			EventBreakTimeNotificationManager.Initialize();
			global::Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv();
			global::Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.InitializeEnv();
			global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.InitializeEnv();
			NPCAvatarChangeSiteController.StartChangeSiteLoop(_cancellationTokenSource.Token).Forget();
			CreateCutSceneRoot();
			if (await SetupSiteRootAsync(ct))
			{
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "サイトのRootのセットアップ完了.");
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.Setup(BootData.IsOfflineMode);
					await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.ExecuteEntryMysekaiRoomApi();
				}
				_avatarRoot = CreateAvatarRoot();
				if (await CreatePlayerAsync(ct))
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "Playerのセットアップ完了.");
					if (await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RequestSyncRoom(global::CP.Realtime.Room.RoomSyncType.Simple, ct))
					{
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "Roomの同期完了.");
						await global::Sekai.Mysekai.Site.SiteManager.Instance.Initialize(() => OnLoadEnvironment(ct));
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "ホームサイトの追加完了.");
						global::CP.SystemUtility.GCCollect();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SyncOtherPlayerFixtureTimelineOccured();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SyncMysekaiPhotoModeTripod();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.SyncNPCFixtureTimelineOccured();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteMoveActionExecutor>.Instance.SetupInstance();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(BootData.GameStateType);
						await WaitCharacterSpawnedAsync(ct);
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "キャラクターの出現待機完了.");
						LoadCommonSe();
						await JoinMysekaiActionExecutor.JoinMysekai();
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "接続処理完了.");
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMagicaClothManager>.Instance.RequestReset();
						global::Sekai.ScreenManager.Instance.EnableMysekaiBackKeyProcess = true;
						global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateCurrentJoinSceneTimeStamp(global::Sekai.TimeUtility.GetCurrentTimestamp());
						ExecuteAppealReadAPI().Forget();
					}
					else
					{
						OnDataMismatchError();
					}
				}
				else
				{
					OnDataMismatchError();
				}
			}
			else
			{
				OnDataMismatchError();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask WaitCharacterSpawnedAsync(global::System.Threading.CancellationToken ct)
		{
			using global::System.Threading.CancellationTokenSource linkedTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, new global::Cysharp.Threading.Tasks.TimeoutController().Timeout(global::System.TimeSpan.FromSeconds(3.0)));
			global::System.Threading.CancellationToken token = linkedTokenSource.Token;
			global::System.Func<bool> func = _003C_003Ec._003C_003E9__14_0;
			global::System.Func<bool> predicate = default;
			int num;
			_003C_003Ec obj = default;
			if (func != null)
			{
				predicate = func;
				num = 0;
			}
			else
			{
				obj = _003C_003Ec._003C_003E9;
				num = 1;
			}
			try
			{
				global::Cysharp.Threading.Tasks.UniTask<bool> uniTask = default;
				switch (num)
				{
				case 1:
					predicate = (_003C_003Ec._003C_003E9__14_0 = obj._003CWaitCharacterSpawnedAsync_003Eb__14_0);
					goto default;
				default:
					uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(predicate, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
					break;
				case 2:
					break;
				}
				await uniTask;
			}
			catch (global::System.Exception ex)
			{
				int num2;
				if (ex is global::System.OperationCanceledException)
				{
					num2 = 9;
				}
				else
				{
					if (!(ex is global::System.TimeoutException))
					{
						throw ex;
					}
					num2 = 10;
				}
				if (num2 != 9)
				{
					global::CP.LogUtility.LogError("キャラのセットアップがタイムアウトしました");
				}
				else
				{
					global::CP.LogUtility.LogError("キャラのセットアップ待機をキャンセルしました");
				}
			}
		}

		private void SetupHeader()
		{
			global::Sekai.ScreenLayerHeader.BoostData bootArg = new global::Sekai.ScreenLayerHeader.BoostData(() =>
			{
				global::Sekai.DialogUtility.ShowMysekaiMenu().Forget();
			});
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.Header, bootArg);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnLoadEnvironment(global::System.Threading.CancellationToken ct)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() && BootData.TalkIds.Count >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.SetTalkList(BootData.TalkIds);
			}
			await CreateNPCs(visitingFromGate: false, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateNPCs(bool visitingFromGate, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.MysekaiBootData bootData = BootData;
			await _mysekaiGateController.SetupNpcVisitingAsync(visitingFromGate, bootData.UserMysekaiGateCharacters, ct, InitializeSomeCharacterCommunicationController, BootData.HasReturnedFromOtherRoom);
		}

		public async global::Cysharp.Threading.Tasks.UniTask RestoreNpcAsync(global::System.Threading.CancellationToken ct)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters = BootData.UserMysekaiGateCharacters;
				await _mysekaiGateController.SetupNpcVisitingAsync(visitingFromGate: false, userMysekaiGateCharacters, ct, InitializeSomeCharacterCommunicationController, hasReturnedFromOtherRoom: true);
			}
			else
			{
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_ERROR_TO_TITLE", "WORD_OK", MysekaiUtility.TransitionToTitle, global::Sekai.DisplayLayerType.Layer_Overlay);
			}
		}

		private void InitializeSomeCharacterCommunicationController()
		{
			NPCAvatarSomeCharacterCommunicationExecutor.Initialize(_cancellationTokenSource.Token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> SetupSiteRootAsync(global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetMysekaiSiteRootObjectAssetBundleName(), global::Sekai.AssetBundleNames.GetMysekaiSiteRootObjectAssetName());
			bool result;
			if (!global::CP.GameObjectUtility.IsNull(gameObject))
			{
				global::UnityEngine.GameObject clone = global::CP.GameObjectUtility.Instantiate(gameObject.gameObject);
				clone.name = gameObject.name;
				FieldCameraManager fieldCameraManager = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance;
				if (await fieldCameraManager.SetupFieldCamera())
				{
					fieldCameraManager.FieldCamera.transform.SetParent(clone.transform);
					fieldCameraManager.RegisterParent(clone.transform);
					global::UnityEngine.Camera baseCamera = fieldCameraManager.View;
					global::Sekai.ScreenManager.Instance.SetBaseCamera(baseCamera);
					MysekaiMaterialWarmupDrawer mysekaiMaterialWarmupDrawer = MysekaiMaterialWarmupDrawer.Create(transform);
					if (mysekaiMaterialWarmupDrawer != null)
					{
						await mysekaiMaterialWarmupDrawer.ExecuteWarmup(baseCamera, ct);
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.Setup(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.Instance.Setup(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera);
					_resoDynamixController.BaseCamera = baseCamera;
					global::ResoDynamix.Runtime.Scripts.ResoDynamixController resoDynamixController = _resoDynamixController;
					if (resoDynamixController is null)
					{
						throw new global::System.NullReferenceException();
					}
					resoDynamixController.RenderScale = global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.RenderScale;
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}

		private global::UnityEngine.GameObject CreateAvatarRoot()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.name = "AvatarRoot";
			return gameObject;
		}

		private global::UnityEngine.GameObject CreateCutSceneRoot()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.name = "CutSceneRoot";
			gameObject.transform.position = global::UnityEngine.Vector3.zero;
			return gameObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> CreatePlayerAsync(global::System.Threading.CancellationToken ct)
		{
			return await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.CreatePlayerAsync(ct);
		}

		private void OnDataMismatchError()
		{
			global::Sekai.UIUtility.DestroyLiveTransition();
			MysekaiUtility.ShowSimpleMessageDialog("WORD_ERROR", "MSG_ERROR_TO_HOME", () =>
			{
				global::Sekai.OutGameController.BootData.BootScreenType = global::Sekai.MenuScreenType.Home;
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
			});
		}

		private void OnExitLoadingScreen()
		{
			global::Sekai.ScreenManager.Instance.FadeOut(0f, 0f);
			global::Sekai.ScreenManager.Instance.FadeIn(0f, 1f);
		}

		protected override void ExitScene()
		{
			ExecuteReviewIfNeeded();
			base.ExitScene();
			Dispose();
			global::Sekai.ScreenManager.Instance.RemoveSceneBackKeyHandler(global::Sekai.SceneManager.Scene.Mysekai);
		}

		private void ExecuteReviewIfNeeded()
		{
			MysekaiMultiplayController instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance;
			if (instance is not null)
			{
				
				
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteAppealReadAPI()
		{
			await global::Sekai.AppealUtility.GetUserAppealRequestAsync(global::Sekai.AppealUtility.FilterForReadAPI(global::Sekai.AppealUtility.GetAppealListByTargetType(global::Sekai.MasterAppeal.TargetType.mysekai), global::Sekai.MasterAppeal.TargetType.mysekai));
		}

		private void Dispose()
		{
			SaveCharacterPositions();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.HUD.MysekaiGridManager>.Instance.DisposeEvents();
			_mysekaiGateController?.Dispose();
			NPCAvatarChangeSiteController.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeAvatarAll();
			DisposeSingletonInstances();
			global::Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Dispose();
			HarvestObjectDataManager.Instance.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.Dispose();
			global::Sekai.Mysekai.Talk.MySekaiTalkEngine.DisposeEnv();
			global::Sekai.Mysekai.Talk.MySekaiTalkEngine.DisposeFixture();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExitMysekai();
			}
			HarvestUserDataManager.Instance.ResetLocalBreakTimePointIncrease();
			HarvestUserDataManager.Instance.HasVisitedHarvestSiteInCurrentSession = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.DisposeAll();
			global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.DisposeEnv();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDisposeMysekaiAll();
			global::MagicaCloth.CreateSingleton<global::MagicaCloth.MagicaPhysicsManager>.Instance.enabled = false;
			RestoreTextureMipmapStreaming();
			TileDataPool.Instance.Dispose();
			global::Sekai.Core.Rendering.RenderConfig.ApplyURP((global::CP.LogFilterType)0);
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			global::System.GC.Collect();
			global::System.GC.WaitForPendingFinalizers();
			global::System.GC.Collect();
		}

		private void SaveCharacterPositions()
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3> dictionary = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3>();
			foreach (NPCAvatarPresenter nPC in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList)
			{
				dictionary.Add(nPC.CharacterUnitId, nPC.Position);
			}
			MysekaiCharacterPositionCacheData mysekaiCharacterPositionCacheData = new MysekaiCharacterPositionCacheData();
			mysekaiCharacterPositionCacheData.CharacterPositionData = dictionary;
			MysekaiCharacterPositionCacheData.SaveToStorage(mysekaiCharacterPositionCacheData);
		}

		private void DisposeSingletonInstances()
		{
			HarvestUserDataManager.Instance.Dispose();
			EventBreakTimeNotificationManager.Dispose();
			global::Sekai.Mysekai.Notification.NotificationStore.ResetInstanceIfNeeded();
			UnloadCommonSe();
			foreach (global::CP.ISingletonMonoBehaviour item in MysekaiSingletonDictionary.Dictionary)
			{
				UnityEngine.Object.Destroy(item.MonoBehaviour.gameObject);
			}
			MysekaiSingletonDictionary.Clear();
		}

		private void LoadCommonSe()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.AddUnloadIgnoreSoundBundle("mysekai/sound/se/se_mysekai");
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle("mysekai/sound/se/se_mysekai");
		}

		private void UnloadCommonSe()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.RemoveUnloadIgnoreSoundBundle("mysekai/sound/se/se_mysekai");
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle("mysekai/sound/se/se_mysekai");
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			SaveCharacterPositions();
		}

		private void OnApplicationQuit()
		{
			Dispose();
		}
	}
}
