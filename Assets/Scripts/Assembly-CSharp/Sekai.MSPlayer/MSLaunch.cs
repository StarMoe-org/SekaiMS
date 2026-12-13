using System;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// What the start panel asked OutGame to do. OutGameController hands control here instead of building the home screen:
	/// go to one's own MySEKAI the way the home screen's MySEKAI button does, or go back to the panel.
	/// </summary>
	public static class MSLaunch
	{
		public enum Kind
		{
			None,
			Enter
		}

		public static Kind Pending { get; private set; }

		/// <summary>Weather and time of day (master mysekaiPhenomenas id) for the next entry.</summary>
		public static int PhenomenaId { get; private set; } = 1;

		private static UserDataManager Users => CP.SingletonMonoBehaviour<UserDataManager>.Instance;

		public static void RequestEnter(int phenomenaId)
		{
			Pending = Kind.Enter;
			PhenomenaId = phenomenaId;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.OutGame);
		}

		public static void BackToPanel()
		{
			Pending = Kind.None;
			ScreenManager.Instance.OnBackUIScreenOverride = null;
			CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
		}

		/// <summary>Called by OutGameController.CreateScreen once OutGame is up.</summary>
		public static void OnOutGameReady()
		{
			Kind kind = Pending;
			Pending = Kind.None;
			if (kind == Kind.Enter)
			{
				Enter();
			}
			else
			{
				// Back from MySEKAI (leaving it requests OutGame): return to the start panel.
				BackToPanel();
			}
		}

		/// <summary>
		/// Port of MysekaiUtility.JoinSelectMysekai for one's own MySEKAI in solo mode (game 7.1.0). Left out: the module
		/// maintenance check (an API), the tutorial and prologue, the housing competition notices and the expired preset slot
		/// confirmation. LoginHelper.Execute's PostUserMysekaiApi answer comes from MSMock.LoginResponse; what LoginHelper does
		/// with it is kept (weather schedule, EnabledMysekai). Ownership: MysekaiMultiplayRoomController.GetMysekaiOwnerId gives
		/// the offline room an owner only when EnabledMysekai(true) and BootData.EnabledMysekaiOwnerId are set, as the game
		/// does for a solo room it enters while enabled.
		/// </summary>
		private static void Enter()
		{
			try
			{
				MysekaiTutorialManager.Initialize(0, null, 0);
				UserMysekaiResponse result = MSMock.LoginResponse(MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion), PhenomenaId);
				Users.UpdateMysekaiTodayPhenomena(result.mysekaiPhenomenaSchedules);
				Users.EnabledMysekai(result.isEnabled);

				UserMysekaiGateCharacterVisitResponse visit = result.userMysekaiGateCharacterVisit;
				SceneMysekai.BootData = new MysekaiBootData(isRefreshed: result.isRefreshed, userMysekaiGate: visit.userMysekaiGate,
					userMysekaiGateCharacters: visit.userMysekaiGateCharacters, talkIds: visit.mysekaiCharacterTalkWithReadHistories,
					screenType: MenuScreenType.MysekaiHome, siteType: MysekaiSiteType.home_site, gameStateType: GameStateType.Normal,
					isOfflineMode: true, visitType: MysekaiVisitType.id_search, hasReturnedFromOtherRoom: false);
				SceneMysekai.BootData.EnabledMysekaiOwnerId = Users.Information.UserId;
				CP.SingletonMonoBehaviour<MysekaiTopicsManager>.Instance.AddTopicIfNeeded(result);

				// StartSelectRoomMatching in solo mode: the organizer sets up and reports joined at once.
				new MultiRoomMatchingOrganizer().StartSelectRoomMatching(Users.Information.UserId, () => OnJoinComplete().Forget(), () =>
				{
					Debug.LogError("[SekaiMS] solo room setup failed, back to the panel");
					BackToPanel();
				}, MultiRoomMatchingOrganizer.Mode.Solo);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				BackToPanel();
			}
		}

		/// <summary>Port of MysekaiUtility.OnJoinComplete without the prologue's white transition.</summary>
		private static async UniTaskVoid OnJoinComplete()
		{
			CP.LogUtility.WriteLog((CP.LogFilterType)0, "マイセカイのマッチング完了.");
			await UniTask.Delay(TimeSpan.FromSeconds(MysekaiConstants.WARP_DELAY_TIME));
			UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.Live, () =>
			{
				CP.SingletonMonoBehaviour<SoundManager>.Instance.StopBGM(0.25f);
				CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Mysekai);
			}, "SE_AREA_TRANSITION_SEKAI", showsLoading: true, 300f);
		}
	}
}
