using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using UnityEngine;

namespace Sekai
{
	public class TutorialManager : global::CP.SingletonMonoBehaviour<global::Sekai.TutorialManager>
	{
		public enum Status
		{
			start,
			opening_1,
			gameplay,
			opening_2,
			unit_select,
			light_sound_opening,
			idol_opening,
			street_opening,
			theme_park_opening,
			school_refusal_opening,
			summary,
			end
		}

		public enum NavigatinType
		{
			live,
			mission,
			story,
			end,
			liveBonus,
			virtual_live_top
		}

		public class HighlightContent
		{
			public global::UnityEngine.GameObject TargetObject;

			public global::UnityEngine.Transform OrigTrans { get; set; }

			public HighlightContent(global::UnityEngine.Transform orig, global::UnityEngine.GameObject obj)
			{
				OrigTrans = orig;
				TargetObject = obj;
			}
		}

		public const int MUSIC_ID = 1;

		public const string BGM_UNIT_SELECT = "BGM_TUTORIAL";

		public const string SE_UNIT_CHOICE = "SE_TUTORIAL_CHOICE";

		public const string SE_UNIT_CHOICE_END = "SE_TUTORIAL_CHOICE_END";

		public const string SE_TUTORIAL_WHITE_OUT = "SE_TUTORIAL_WHITE_OUT";

		public const string SLIDE_BUNDLENAME_AREA_TALK = "area_talk";

		public const string SLIDE_BUNDLENAME_SUMMARY = "summary";

		public const string OPENING_BUNDLE_NAME = "scenario/tutorial_story";

		public const string OPENING1_SCENARIO_ID = "op_00";

		public const string OPENING2_SCENARIO_ID = "op_01";

		public const string OPENING3_SCENARIO_ID = "op_02";

		public const string VIRTUALLIVE_TUTORIAL_SCENARIO_ID = "virtual_live_tutorial";

		public const string CHEERFUL_CARNIVAL_SCENARIO_ID = "cheerful_carnival_tutorial";

		public const int EPISODE_ID_LIGHT_SOUND = 50000;

		public const int EPISODE_ID_IDOL = 30000;

		public const int EPISODE_ID_STREET = 40000;

		public const int EPISODE_ID_THEME_PARK = 20000;

		public const int EPISODE_ID_SCHOOL_REFUSAL = 60000;

		public const int MUSIC_SHOP_HIGHLIHGT_AREA = 4;

		public const int MUSIC_SHOP_ID = 2;

		private UIPartsFillCover uiCover;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.TutorialManager.HighlightContent> highlightObjects = new global::System.Collections.Generic.Dictionary<string, global::Sekai.TutorialManager.HighlightContent>();

		private UIPartsTutorialCursor cursor;

		private global::System.Action scenarioCallBack;

		private UserStoryResponse userStoryResponse;

		private Status nextStatus;

		private MasterUnitStoryEpisode masterUnitySyoryEpisode;

		public int Seq { get; private set; }

		public static Status CurrentStatus { get; private set; }

		public static NavigatinType CurrentNavigation { get; set; }

		public global::System.Action OnReceiveScenarioReward { get; set; }

		public static bool IsTutorial => CurrentStatus != Status.end;

		public static bool IsRequireDownloadSelect => (uint)(CurrentStatus + -5) < 5u;

		public static void Initialize(Status status)
		{
			CurrentStatus = status;
			if (CurrentStatus != Status.end)
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.TutorialManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance.Create<TutorialManager>();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.TutorialManager>.Instance.Seq = 0;
			}
		}

		public static void SkipTutorial(Status targetStatus, int seq)
		{
			Status status = CurrentStatus;
			if (status == Status.end)
			{
				return;
			}
			if (targetStatus > status)
			{
				Status status2 = targetStatus;
				if (status + 1 > status2)
				{
					return;
				}
				Status status3 = status + 1;
				while (true)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.TutorialManager>.Instance.ChangeStatus(onSuccess: () =>
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Tutorial.TutorialStatus == targetStatus)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
						}
					}, status: (status3 != Status.light_sound_opening) ? status3 : (((uint)(status2 + -6) >= 4u) ? Status.light_sound_opening : status2));
					Status status4 = targetStatus;
					if (((((status3 != Status.light_sound_opening) ? status3 : (((uint)(status2 + -6) >= 4u) ? Status.light_sound_opening : status2)) != Status.light_sound_opening) ? (((status3 != Status.light_sound_opening) ? status3 : (((uint)(status2 + -6) >= 4u) ? Status.light_sound_opening : status2)) + 1) : Status.summary) > status4)
					{
						break;
					}
					Status num = ((((status3 != Status.light_sound_opening) ? status3 : (((uint)(status2 + -6) >= 4u) ? Status.light_sound_opening : status2)) != Status.light_sound_opening) ? (((status3 != Status.light_sound_opening) ? status3 : (((uint)(status2 + -6) >= 4u) ? Status.light_sound_opening : status2)) + 1) : Status.summary);
					status2 = status4;
					status3 = num;
				}
			}
			else
			{
				global::UnityEngine.Debug.Log("以前のステータスへは戻れません");
			}
		}

		private static void OnFinishSkipTutorialAPI(APICore<UserTutorialRequest, SuiteUserCommonResponse> core)
		{
			if (core.CurrentState == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateBootScreen()
		{
			if ((uint)CurrentStatus >> 1 << 1 == 10)
			{
				ScreenManager.Instance.AddScreen(MenuScreenType.Area);
			}
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle("sound/tutorial"))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle("sound/tutorial");
			}
			ScreenManager.Instance.AddScreen(MenuScreenType.Header);
			
			
			Status status = CurrentStatus;
			if ((uint)status > 10u)
			{
				return;
			}
			OutGameBootData bootData;
			switch (status)
			{
			case Status.summary:
				bootData = OutGameController.BootData;
				break;
			case Status.light_sound_opening:
			case Status.idol_opening:
			case Status.street_opening:
			case Status.theme_park_opening:
			case Status.school_refusal_opening:
				bootData = OutGameController.BootData;
				break;
			case Status.unit_select:
				OutGameController.BootData.BootScreenType = MenuScreenType.TutorialUnitQuestion;
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_TUTORIAL");
				return;
			case Status.opening_2:
				OutGameController.BootData.BootScreenType = MenuScreenType.Blank;
				PlayScenario("scenario/tutorial_story", AssetBundleNames.GetTutorialStoryVoiceBundleName("op_01"), "op_01", MenuScreenType.None, () =>
				{
					ChangeStatus(Status.unit_select);
					ScreenManager.Instance.ChangeUIScreen(MenuScreenType.TutorialUnitQuestion);
				});
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_TUTORIAL");
				return;
			case Status.gameplay:
				OutGameController.BootData.BootScreenType = MenuScreenType.Blank;
				if (Seq != 0)
				{
					ChangeStatus(Status.opening_2);
					PlayScenario("scenario/tutorial_story", AssetBundleNames.GetTutorialStoryVoiceBundleName("op_01"), "op_01", MenuScreenType.None, () =>
					{
						ChangeStatus(Status.unit_select);
						ScreenManager.Instance.ChangeUIScreen(MenuScreenType.TutorialUnitQuestion);
					});
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_TUTORIAL");
					
				}
				else
				{
					StartInGame();
				}
				return;
			default:
				ChangeStatus(Status.opening_1);
				goto case Status.opening_1;
			case Status.opening_1:
			{
				OutGameController.BootData.BootScreenType = MenuScreenType.Blank;
				global::System.Action action2 = default;
				PlayScenario("scenario/tutorial_story", AssetBundleNames.GetTutorialStoryVoiceBundleName("op_00"), "op_00", MenuScreenType.None, () =>
				{
					global::System.Action action = action2;
					TutorialManager tutorialManager = this;
					if (action == null)
					{
						action = (action2 = () =>
						{
							StartInGame();
						});
					}
					tutorialManager.ChangeStatus(Status.gameplay, executeAPI: true, action);
					
				});
				
				
				return;
			}
			}
			bootData.BootScreenType = MenuScreenType.Home;
		}

		public void ExecuteTurorialAPI(Status status, global::System.Action<bool> onFinish)
		{
			if (CurrentStatus == Status.end)
			{
				return;
			}
			
			
		}

		public void ShowUICover(DisplayLayerType displayLayer = DisplayLayerType.Layer_Header)
		{
			if (uiCover == null)
			{
				uiCover = global::CP.GameObjectUtility.Instantiate<UIPartsFillCover>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("UI/UIParts/UIPartsFillCover"), ScreenManager.Instance.GetLayerObject(displayLayer).transform);
			}
		}

		public void HideUICover()
		{
			if (uiCover != null)
			{
				UnityEngine.Object.Destroy(uiCover.gameObject);
				uiCover = null;
			}
		}

		public void HighlightObject(string objectName, global::UnityEngine.GameObject gameObject, DisplayLayerType displayLayer = DisplayLayerType.Layer_Header)
		{
			if (!highlightObjects.ContainsKey(objectName))
			{
				global::UnityEngine.GameObject layerObject = ScreenManager.Instance.GetLayerObject(displayLayer);
				highlightObjects.Add(objectName, new HighlightContent(gameObject.transform.parent, gameObject));
				gameObject.transform.SetParent(layerObject.transform);
				gameObject.transform.SetAsLastSibling();
			}
		}

		public void LowlightObject(string objectName)
		{
			if (highlightObjects.ContainsKey(objectName))
			{
				HighlightContent highlightContent = highlightObjects[objectName];
				highlightContent.TargetObject.transform.SetParent(highlightContent.OrigTrans);
				highlightObjects.Remove(objectName);
			}
		}

		public void LowlightObjectAll()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string key in highlightObjects.Keys)
			{
				list.Add(key);
			}
			foreach (string item in list)
			{
				LowlightObject(item);
			}
		}

		public void DisableHeader()
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.EnableButton = false;
				layerComponent.VisiblePlayerInfoCover(visible: true);
				layerComponent.EnableBackUIScreen = false;
			}
		}

		public void EnableHeader()
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.EnableButton = true;
				layerComponent.VisiblePlayerInfoCover(visible: false);
				layerComponent.EnableBackUIScreen = true;
			}
		}

		public void ChangeStatus(Status status, bool executeAPI = true, global::System.Action onSuccess = null)
		{
			if (executeAPI)
			{
				ExecuteTurorialAPI(status, (bool isSuccess) =>
				{
					if (isSuccess)
					{
						onSuccess?.Invoke();
					}
				});
			}
			else
			{
				CurrentStatus = status;
				Seq = 0;
				onSuccess?.Invoke();
			}
			if (status == Status.end)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle("sound/tutorial");
			}
		}

		public void ChangeSeq(int seq)
		{
			Seq = seq;
		}

		public UIPartsTutorialCursor CreateTutorialCursor(DisplayLayerType displayLayer, global::UnityEngine.Vector3 worldPosition)
		{
			DestroyTutorialCursor();
			
			return cursor;
		}

		public void DestroyTutorialCursor()
		{
			if (cursor != null)
			{
				UnityEngine.Object.Destroy(cursor.gameObject);
				cursor = null;
			}
		}

		public void StartInGame()
		{
			// SekaiMS: the tutorial live is cropped (the tutorial never runs).
		}

		public void PlayScenario(int unitStoryEpisodeId, MenuScreenType backgroundTransitionScreen = MenuScreenType.None, global::System.Action onFinished = null)
		{
			masterUnitySyoryEpisode = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisode(unitStoryEpisodeId);
			MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(masterUnitySyoryEpisode.unitStoryEpisodeGroupId);
			MasterUnitStoryChapter masterUnitStoryChapter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(masterUnitStoryEpisodeGroup.unit).chapters.Where((MasterUnitStoryChapter x) =>
			{
				MasterUnitStoryEpisode masterUnitStoryEpisode2 = masterUnitySyoryEpisode;
				return x.chapterNo == masterUnitStoryEpisode2.chapterNo;
			}).FirstOrDefault();
			MasterUnitStoryEpisode masterUnitStoryEpisode = masterUnitySyoryEpisode;
			string assetbundleName = masterUnitStoryChapter.assetbundleName;
			string scenarioId = masterUnitStoryEpisode.scenarioId;
			PlayScenario(AssetBundleNames.GetUnitStoryScenarioBundleName(assetbundleName), AssetBundleNames.GetUnitStoryVoiceBundleName(scenarioId), scenarioId, backgroundTransitionScreen, onFinished);
		}

		public void PlayScenario(string assetBundleName, string voiceBundleName, string scenarioId, MenuScreenType backgroundTransitionScreen = MenuScreenType.None, global::System.Action onFinished = null)
		{
			scenarioCallBack = onFinished;
			userStoryResponse = null;
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.HideScreen();
			}
			ScreenManager.Instance.AddScreen(MenuScreenType.Scenario);
			ScreenManager.Instance.HideBackground(null, isPlayArea: false);
			ScreenManager.Instance.ActiveArea(isActive: false);
			ScreenManager.Instance.FadeOutLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			
			
			
			if ((uint)CurrentStatus <= 1u)
			{
				
			}
		}

		private void OnExitStartScenario()
		{
			ScreenLayerHeader layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerHeader>(MenuScreenType.Header);
			if (layerComponent != null)
			{
				layerComponent.ShowScreen();
			}
			ScreenManager.Instance.FadeInLayer(DisplayLayerType.Layer_UI, 0f, 0.2f);
			scenarioCallBack?.Invoke();
		}

		private void ExecuteEpisodeAPI(int episodeId)
		{
			
			
		}

		private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
		{
			if (apiCore.CurrentState != APIState.SuccessComplete)
			{
				return;
			}
			if (CurrentStatus != Status.opening_1)
			{
				userStoryResponse = apiCore.Response;
				global::System.Action action = OnReceiveScenarioReward;
				if (action == null)
				{
					ChangeStatus(nextStatus);
					return;
				}
				action();
			}
			ChangeStatus(nextStatus);
		}

		public void ShowScenarioRewardDialog(global::System.Action onFinished)
		{
			if (userStoryResponse == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			int[] rewardResourceBoxIds = masterUnitySyoryEpisode.rewardResourceBoxIds;
			if (rewardResourceBoxIds.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					int id = rewardResourceBoxIds[(nint)num];
					MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("episode_reward", id);
					if (masterResourceBox.IsExistDetails())
					{
						ResourceBoxDetail[] details = masterResourceBox.details;
						if (details.Length >= 1)
						{
							long num2 = 0L;
							while (true)
							{
								list.Add(new UserResource(details[(nint)num2]));
								if (num2 + 1L >= details.Length)
								{
									break;
								}
								num2++;
							}
						}
					}
					if (num + 1L >= rewardResourceBoxIds.Length)
					{
						break;
					}
					num++;
				}
			}
			ChainDialogPlayer chainDialogPlayer = UIUtility.ShowRewardDialog(list.ToArray(), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), onFinished);
			userStoryResponse = null;
		}

		public void ResetSeq()
		{
			Seq = 0;
		}

		public DownloadConfirmDialog ShowDownloadDialog(global::System.Action onSelectOK)
		{
			DownloadConfirmDialog downloadConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<DownloadConfirmDialog>(DialogType.DownloadConfirmDialog, onSelectOK, () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(SceneManager.Scene.Title);
			}, DisplayLayerType.Layer_Overlay, DialogSize.Manual, allowCloseExternal: false);
			downloadConfirmDialog.Setup();
			return downloadConfirmDialog;
		}
	}
}
