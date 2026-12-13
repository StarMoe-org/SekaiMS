using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiMission : ScreenLayer
	{
		public enum SiteExpandStatus
		{
			PlayExpand = 1,
			FinishExpand
		}

		private const float NEXT_PAGE_X = 2580f;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionPage> _pageDataList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _tutorialNaviImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _tapCoverCollider;

		private global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> _receiveItemList = new global::System.Collections.Generic.List<global::Sekai.MasterResourceBox>();

		private global::System.Collections.Generic.List<int> _bulkReceiveMissionIds;

		private int _currentPageIndex;

		private global::Sekai.Mysekai.MysekaiMissionPage _currentPage;

		private global::Sekai.Mysekai.MysekaiMissionPage _nextPage;

		private global::Sekai.Mysekai.MysekaiMissionService _service = new global::Sekai.Mysekai.MysekaiMissionService();

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			InitializePage();
			SetupEvent();
			RefreshScreenView(_currentPage);
			UpdateCurrentPageStatus();
			SetupTutorial();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TryGetTemporaryCache<SiteExpandStatus>(TemporaryCacheKey.MYSEKAI_MISSION_RETURN, out var cacheObject))
			{
				if (cacheObject == SiteExpandStatus.FinishExpand)
				{
					ContinueNextMission().Forget();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveTemporaryCache(TemporaryCacheKey.MYSEKAI_MISSION_RETURN);
			}
		}

		private void SetupTutorial()
		{
			_tutorialNaviImage.gameObject.SetActive(value: false);
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId == 2 && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq == 1)
			{
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/mysekai_mission");
				if (assetBundleLoader != null)
				{
					_tutorialNaviImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>("balloon_tutorial_mission");
					_tutorialNaviImage.gameObject.SetActive(value: true);
				}
			}
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			foreach (global::Sekai.Mysekai.MysekaiMissionPage pageData in _pageDataList)
			{
				pageData.Dispose();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.ForceDispose("mysekai/mysekai_mission");
		}

		protected override void OnExitScene()
		{
		}

		private void InitializePage()
		{
			foreach (global::Sekai.Mysekai.MysekaiMissionPage pageData in _pageDataList)
			{
				pageData.Setup();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionPage> pageDataList = _pageDataList;
			_currentPageIndex = 0;
			_currentPage = pageDataList[0];
			_nextPage = _pageDataList[(((_currentPageIndex & 1) == 0) ? 1 : 0) & 1];
			_currentPage.SetX(0f);
			_currentPage.stampRoot.gameObject.SetActive(value: false);
			_nextPage.SetX(2580f);
			_nextPage.stampRoot.gameObject.SetActive(value: false);
			_currentPage.mysekaiMissionView.Initialize(global::Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(), OnClickMysekaiMissionCell);
		}

		private int GetNextPageIndex()
		{
			return (((_currentPageIndex & 1) == 0) ? 1 : 0) & 1;
		}

		private void SetupEvent()
		{
			_currentPage.missionListButton.RemoveAllAndAddListener(OnClickMissionListButton);
			_currentPage.bulkReceiveButton.RemoveAllAndAddListener(OnClickBulkReceiveButton);
			_nextPage.missionListButton.RemoveAllAndAddListener(OnClickMissionListButton);
			_nextPage.bulkReceiveButton.RemoveAllAndAddListener(OnClickBulkReceiveButton);
		}

		private void OnClickMissionListButton()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> missionViewList = CreateMissionAllList();
			ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Mysekai.MysekaiMissionListDialog>(DialogType.MysekaiMissionListDialog, null).Setup(missionViewList);
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> CreateMissionAllList()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiNormalMissionSheet> masterMysekaiNormalMissionSheets = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiNormalMissionSheets();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData>();
			foreach (global::Sekai.ApiData.MasterMysekaiNormalMissionSheet item in masterMysekaiNormalMissionSheets.OrderBy((global::Sekai.ApiData.MasterMysekaiNormalMissionSheet x) => x.seq))
			{
				global::Sekai.Mysekai.MysekaiMissionViewData completeMissionData = global::Sekai.Mysekai.MysekaiMissionUtility.CreateViewData(global::Sekai.Mysekai.MysekaiMissionUtility.GetParentMission(item.id));
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> childMissions = global::Sekai.Mysekai.MysekaiMissionUtility.GetChildMissions(item.id);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData>();
				foreach (global::Sekai.ApiData.MasterMysekaiNormalMission item2 in childMissions)
				{
					list2.Add(global::Sekai.Mysekai.MysekaiMissionUtility.CreateViewData(item2));
				}
				list.Add(new global::Sekai.Mysekai.MysekaiMissionListViewData(item, completeMissionData, list2));
			}
			return list;
		}

		private async global::Cysharp.Threading.Tasks.UniTask TurnPage(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			float panelScale = 0.9f;
			ScreenManager.Instance.DisableTapScreen(gameObject);
			_nextPage.mysekaiMissionView.Initialize(global::Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(), OnClickMysekaiMissionCell);
			RefreshScreenView(_nextPage);
			global::UnityEngine.Transform transform = _nextPage.rootTransform.transform;
			float num = panelScale;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = num,
				y = num,
				z = num
			};
			await global::Cysharp.Threading.Tasks.UniTask.Delay(125, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_currentPage.rootTransform.DOScale(panelScale, 0.125f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(125, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_nextPage.rootTransform.DOAnchorPosX(0f, 0.2f, snapping: true).SetEase(global::DG.Tweening.Ease.OutCubic).ToAwaiter();
			await _currentPage.rootTransform.DOAnchorPosX(-2580f, 0.2f, snapping: true).SetEase(global::DG.Tweening.Ease.OutCubic).ToAwaiter();
			_nextPage.rootTransform.DOScale(1f, 0.125f);
			_currentPage.stampRoot.gameObject.SetActive(value: false);
			_currentPage.rootTransform.transform.localScale = global::UnityEngine.Vector3.one;
			int currentPageIndex = _currentPageIndex;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionPage> pageDataList = _pageDataList;
			_currentPageIndex = (((currentPageIndex & 1) == 0) ? 1 : 0) & 1;
			_currentPage = pageDataList[(((currentPageIndex & 1) == 0) ? 1 : 0) & 1];
			_nextPage = _pageDataList[(((_currentPageIndex & 1) == 0) ? 1 : 0) & 1];
			_nextPage.SetX(2580f);
			ScreenManager.Instance.EnableTapScreen(gameObject);
		}

		private void OnClickMysekaiMissionCell(global::Sekai.Mysekai.MysekaiMissionViewData viewData, bool isAchieved)
		{
			if (isAchieved)
			{
				if (viewData.MasterNormalMission.NormalMissionType == MysekaiNormalMissionType.complete_sheet)
				{
					if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
					{
						ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Mysekai.MysekaiMissionDetailDialog>(DialogType.MysekaiMissionDetailDialog, null, null).SetupProgress(viewData);
					}
					else
					{
						OnClickBulkReceiveButton();
					}
				}
				else
				{
					_service.Receive(global::Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(), viewData.MasterNormalMission.id, OnFinishReceive);
				}
			}
			else
			{
				ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Mysekai.MysekaiMissionDetailDialog>(DialogType.MysekaiMissionDetailDialog, null, null).SetupProgress(viewData);
			}
		}

		private void OnClickBulkReceiveButton()
		{
			global::System.Collections.Generic.List<int> bulkReceiveMissionIds = _bulkReceiveMissionIds;
			if (bulkReceiveMissionIds != null && bulkReceiveMissionIds.Count >= 1)
			{
				_service.BulkReceive(global::Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(), _bulkReceiveMissionIds, OnFinishReceive);
			}
		}

		private void OnFinishReceive(bool isSuccess, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse response)
		{
			if (isSuccess)
			{
				ShowRewards(response, _service, OnFinishReceiveDialog).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowRewards(global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse response, global::Sekai.Mysekai.MysekaiMissionService service, global::System.Action<bool> onFinished, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			while (ScreenManager.Instance.GetActiveDialog<global::Sekai.Mysekai.MysekaiMissionCompleteDialog>() != null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
			}
			_tapCoverCollider.SetActive(value: true);
			bool popupFinished = false;
			UIUtility.ShowRewardDialog(response.obtainedRewards.ToArray(), global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), () =>
			{
				popupFinished = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => popupFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
			ChainDialogPlayer chainDialogPlayer = ScreenManager.Instance.CreateChainDialogPlayer();
			if (service.IsTracdeMachineLevelUp)
			{
				global::Sekai.Mysekai.MysekaiResourceUtility.CreateChainPlayerStatusUpdateDialog(chainDialogPlayer, MysekaiNormalMissionRewardType.mysekai_convert_fixture_level, WordingManager.Get("WORD_LV") + service.CachedGameData.mysekaiConvertFixtureLevel, WordingManager.Get("WORD_LV") + global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiConvertFixtureLevel);
			}
			if (service.IsMaterialPossessionLevelUp)
			{
				global::Sekai.Mysekai.MysekaiResourceUtility.CreateChainPlayerStatusUpdateDialog(chainDialogPlayer, MysekaiNormalMissionRewardType.mysekai_material_possession, MysekaiUserDataUtility.GetMaterialMaxCount(service.CachedGameData.mysekaiMaterialPossessionLevel).ToString(), MysekaiUserDataUtility.GetMaterialMaxCount(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiMaterialPossessionLevel).ToString());
			}
			if (service.IsFixturePossessionLevelUp)
			{
				global::Sekai.Mysekai.MysekaiResourceUtility.CreateChainPlayerStatusUpdateDialog(chainDialogPlayer, MysekaiNormalMissionRewardType.mysekai_fixture_possession, MysekaiUserDataUtility.GetFixtureMaxCount(service.CachedGameData.mysekaiFixturePossessionLevel).ToString(), MysekaiUserDataUtility.GetFixtureMaxCount(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiFixturePossessionLevel).ToString());
			}
			if (service.IsSekaiRankUp)
			{
				SetupSiteExpand(service);
				if (chainDialogPlayer.DialogCount >= 1)
				{
					chainDialogPlayer.Play(null, () =>
					{
						onFinished?.Invoke(service.IsCompleteSheet);
					});
				}
				await global::Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankUpDialogAsync(service.CachedGameData.mysekaiRank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank, ct);
				await global::Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync(service.CachedGameData.mysekaiRank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank, ct);
				onFinished?.Invoke(service.IsCompleteSheet);
			}
			else if (chainDialogPlayer.DialogCount >= 1)
			{
				chainDialogPlayer.Play(null, () =>
				{
					onFinished?.Invoke(service.IsCompleteSheet);
				});
			}
			else
			{
				onFinished?.Invoke(service.IsCompleteSheet);
			}
			_tapCoverCollider.SetActive(value: false);
		}

		private void SetupSiteExpand(global::Sekai.Mysekai.MysekaiMissionService service)
		{
			try
			{
				global::Sekai.ApiData.MasterMysekaiSite siteExpandUnlock = global::Sekai.Mysekai.MysekaiRankUtility.GetSiteExpandUnlock(service.CachedGameData.mysekaiRank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank);
				global::Sekai.Mysekai.MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
				if ((uint)siteExpandUnlock.SiteCategory < 2u && siteModel.SiteCategory == siteExpandUnlock.SiteCategory)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(TemporaryCacheKey.MYSEKAI_MISSION_RETURN, SiteExpandStatus.PlayExpand);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnFinishReceiveDialog(bool isComplete)
		{
			if (isComplete)
			{
				if (!global::Sekai.Mysekai.MysekaiMissionUtility.IsAllCompleted())
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ContainsTemporaryCache(TemporaryCacheKey.MYSEKAI_MISSION_RETURN))
					{
						ScreenManager.Instance.BackUIScreen();
					}
					else
					{
						StartNextMission().Forget();
					}
				}
				else
				{
					ScreenManager.Instance.BackUIScreen();
				}
				return;
			}
			ScreenManager.Instance.DisableTapScreen(this);
			global::Sekai.Mysekai.MysekaiMissionView mysekaiMissionView = _currentPage.mysekaiMissionView;
			UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			mysekaiMissionView.UpdateMissionSheetId(instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId);
			this.RefreshScreenView(_currentPage);
			UpdateCurrentPageStatus();
			ScreenManager.Instance.EnableTapScreen(this);
			if (!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				global::Sekai.Mysekai.MysekaiMissionViewData parentMission = _currentPage.mysekaiMissionView.ParentMission;
				if (parentMission != null && parentMission.UserMissionStatusData.MissionStatus == MysekaiMissionStatus.achieved)
				{
					int currentMissionSheetId = global::Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId();
					ShowMissionComplete(currentMissionSheetId).Forget();
					int id = _currentPage.mysekaiMissionView.ParentMission.MasterNormalMission.id;
					_service.Receive(currentMissionSheetId, id, OnFinishReceive);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowMissionComplete(int missionSheetId)
		{
			await global::Sekai.Mysekai.MysekaiMissionUtility.ShowMissionComoplete(missionSheetId);
			_currentPage.stampRoot.gameObject.SetActive(value: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartNextMission(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await TurnPage(ct);
			await global::Sekai.Mysekai.MysekaiMissionUtility.ShowMissionStart(_currentPage.mysekaiMissionView.MissionSheetId, ct);
			CheckAndShowRuleSlide();
			UpdateCurrentPageStatus();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ContinueNextMission(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await global::Sekai.Mysekai.MysekaiMissionUtility.ShowMissionStart(_currentPage.mysekaiMissionView.MissionSheetId, ct);
			CheckAndShowRuleSlide();
			UpdateCurrentPageStatus();
		}

		private void RefreshScreenView(global::Sekai.Mysekai.MysekaiMissionPage page)
		{
			page.mysekaiMissionView.CreateMissionList();
			page.mysekaiMissionView.Refresh();
		}

		private void UpdateCurrentPageStatus()
		{
			_bulkReceiveMissionIds = _currentPage.mysekaiMissionView.GetReceivableMissionAll(ref _receiveItemList);
			global::Sekai.Mysekai.MysekaiMissionPage currentPage = _currentPage;
			global::System.Collections.Generic.List<int> bulkReceiveMissionIds = _bulkReceiveMissionIds;
			currentPage.bulkReceiveButton.enabled = bulkReceiveMissionIds.Count > 0;
		}

		private void CheckAndShowRuleSlide()
		{
			try
			{
				int missionSheetId = _currentPage.mysekaiMissionView.MissionSheetId;
				if (missionSheetId == ClientConfig.Mysekai.MissionCanvas)
				{
					
				}
				else if (missionSheetId == ClientConfig.Mysekai.MissionGoods)
				{
					
				}
				else if (missionSheetId == ClientConfig.Mysekai.MissionPhoto)
				{
					
				}
				else if (missionSheetId == ClientConfig.Mysekai.MissionSketch)
				{
					
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
