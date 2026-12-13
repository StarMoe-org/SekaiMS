using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;

using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiNotice : global::Sekai.ScreenLayer
	{
		private const int COLLECT_ITEM_PARALLEL_COUNT = 5;

		private const int COLLECT_ITEM_MAX_QUEUE_COUNT = 8;

		private const int COLLECT_ITEM_VIEW_DATA_MAX_POOL = 64;

		private const int RIGHT_MESSAGE_PARALLEL_COUNT = 1;

		private const int RIGHT_MESSAGEMAX_QUEUE_COUNT = 8;

		private const int CRIGHT_MESSAGE_VIEW_DATA_MAX_POOL = 8;

		private const int HOME_LEFT_MESSAGE_PARALLEL_COUNT = 3;

		private const int HARVEST_LEFT_MESSAGE_PARALLEL_COUNT = 1;

		private const int MISSION_MESSAGE_PARALLEL_COUNT = 1;

		private const int LEFT_MESSAGEMAX_QUEUE_COUNT = 10;

		private const int LEFT_MESSAGE_VIEW_DATA_MAX_POOL = 10;

		private const int MISSION_NOTICE_DATA_MAX_POOL = 8;

		private static readonly global::UnityEngine.Vector2 CharacterNoticeImageSize = new global::UnityEngine.Vector2
		{
			x = 112f,
			y = 112f
		};

		private const int NOTICE_HOME_INDEX = 0;

		private const int NOTICE_HARVEST_INDEX = 1;

		private const int NOTICE_MISSION_INDEX = 2;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform collectItemRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject collectItemCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject missionCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rightUpperMessageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject rightUpperMessageCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rightUnderMessageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject rightUnderMessageCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform homeLeftUpperMessageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform LeftUpperMessageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject leftUpperMessageCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject homeLeftUpperMessageCellCountObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh homeLeftUpperMessageCellCountText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _phenomenaRoot;

		[global::UnityEngine.SerializeField]
		private SiteMapPhenomenaView _phenomenaView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _topNoticeBack;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _otherMysekaiNameNoticeRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _otherMysekaiNameNoticeText;

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.HarvestCollectItemNoticeViewData> collectItemViewDataPool;

		private SlideNoticeContoller<HarvestCollectItemNoticeCell, HarvestCollectItemNoticeViewData> collectItemNoticeController;

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData> rightUpperMessageViewDataPool;

		private SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData> rightUpperMessageNoticeController;

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData> rightUnderMessageViewDataPool;

		private SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData> rightUnderMessageNoticeController;

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData> leftUpperMessageViewDataPool;

		private SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData> homeLeftUpperMessageNoticeController;

		private SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData> harvestLeftUpperMessageNoticeController;

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiMissionNoticeViewData> _missionNoticeViewDataPool;

		private SlideNoticeContoller<MySekaiMissionNoticeCell, MySekaiMissionNoticeViewData> _missionMessageNoticeController;

		private SlideNoticeRelationController<NoticeViewDataBase> _leftUpperNoticeRelationController;

		private bool _isWaitMissionNotice;

		private new void Awake()
		{
			SetupCollectItem();
			SetupRightUpperMessage();
			SetupRightUnderMessage();
			SetupLeftUpperMessageNoticeController();
			SetupTopMessage();
		}

		private void SetupCollectItem()
		{
			collectItemViewDataPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.HarvestCollectItemNoticeViewData>(64);
			int num = 64;
			while (true)
			{
				collectItemViewDataPool.Add(new HarvestCollectItemNoticeViewData());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			collectItemNoticeController = new SlideNoticeContoller<HarvestCollectItemNoticeCell, HarvestCollectItemNoticeViewData>();
			collectItemNoticeController.Initialize(parallelCount: 5, maxQueueCount: 8, cellPrefab: collectItemCellPrefab, objectRoot: collectItemRoot, actionType: SlideNoticeDefine.ActionType.SlideInLeft);
		}

		private void SetupRightUpperMessage()
		{
			rightUpperMessageViewDataPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData>(8);
			int num = 64;
			while (true)
			{
				rightUpperMessageViewDataPool.Add(new MySekaiCommonNoticeViewData());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			rightUpperMessageNoticeController = new SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData>();
			rightUpperMessageNoticeController.Initialize(parallelCount: 1, maxQueueCount: 8, cellPrefab: rightUpperMessageCellPrefab, objectRoot: rightUpperMessageRoot, actionType: SlideNoticeDefine.ActionType.SlideInRight);
		}

		private void SetupRightUnderMessage()
		{
			rightUnderMessageViewDataPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData>(8);
			int num = 8;
			while (true)
			{
				rightUnderMessageViewDataPool.Add(new MySekaiCommonNoticeViewData());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			rightUnderMessageNoticeController = new SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData>();
			rightUnderMessageNoticeController.Initialize(parallelCount: 1, maxQueueCount: 8, cellPrefab: rightUnderMessageCellPrefab, objectRoot: rightUnderMessageRoot, actionType: SlideNoticeDefine.ActionType.SlideInRight);
		}

		private void SetupLeftUpperMessageNoticeController()
		{
			leftUpperMessageViewDataPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiCommonNoticeViewData>(10);
			int num = 10;
			while (true)
			{
				leftUpperMessageViewDataPool.Add(new MySekaiCommonNoticeViewData());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
			_missionNoticeViewDataPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiMissionNoticeViewData>(8);
			int num2 = 8;
			while (true)
			{
				_missionNoticeViewDataPool.Add(new MySekaiMissionNoticeViewData());
				if (num2 == 1)
				{
					break;
				}
				num2 += -1;
			}
			homeLeftUpperMessageNoticeController = new SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData>();
			homeLeftUpperMessageNoticeController.Initialize(parallelCount: 3, maxQueueCount: 10, cellPrefab: leftUpperMessageCellPrefab, objectRoot: homeLeftUpperMessageRoot, actionType: SlideNoticeDefine.ActionType.SlideInLeft);
			harvestLeftUpperMessageNoticeController = new SlideNoticeContoller<MySekaiCommonNoticeCell, MySekaiCommonNoticeViewData>();
			harvestLeftUpperMessageNoticeController.Initialize(parallelCount: 1, maxQueueCount: 10, cellPrefab: leftUpperMessageCellPrefab, objectRoot: LeftUpperMessageRoot, actionType: SlideNoticeDefine.ActionType.SlideInLeft);
			_missionMessageNoticeController = new SlideNoticeContoller<MySekaiMissionNoticeCell, MySekaiMissionNoticeViewData>();
			_missionMessageNoticeController.Initialize(parallelCount: 1, maxQueueCount: 10, cellPrefab: missionCellPrefab, objectRoot: LeftUpperMessageRoot, actionType: SlideNoticeDefine.ActionType.SlideInLeft);
			_leftUpperNoticeRelationController = new SlideNoticeRelationController<NoticeViewDataBase>();
			SlideNoticeRelationController<NoticeViewDataBase> leftUpperNoticeRelationController = _leftUpperNoticeRelationController;
			ISlideNoticeController[] array = new ISlideNoticeController[3] { homeLeftUpperMessageNoticeController, harvestLeftUpperMessageNoticeController, null };
			SlideNoticeContoller<MySekaiMissionNoticeCell, MySekaiMissionNoticeViewData> missionMessageNoticeController = _missionMessageNoticeController;
			if (missionMessageNoticeController != null)
			{
				array[2] = missionMessageNoticeController;
				leftUpperNoticeRelationController.SetRelationNoticeContoller(array);
			}
			else
			{
				array[2] = missionMessageNoticeController;
				leftUpperNoticeRelationController.SetRelationNoticeContoller(array);
			}
		}

		private void SetupTopMessage()
		{
			_phenomenaRoot.gameObject.SetActive(value: false);
			_topNoticeBack.gameObject.SetActive(value: false);
		}

		public void NoticeCollectItem(string itemName, string assetBundleName, string resourceName, int getCount, bool isLimit, bool isNew, bool isRare)
		{
			HarvestCollectItemNoticeViewData resource = collectItemViewDataPool.GetResource();
			resource.ItemName = itemName;
			resource.ImageAssetBundleName = assetBundleName;
			resource.ImageResourceName = resourceName;
			resource.GetCount = getCount;
			resource.IsLimit = isLimit;
			resource.IsNew = isNew;
			resource.IsRare = isRare;
			resource.NoticeDuration = ((!isNew && !isRare) ? 1.5f : 2.5f);
			collectItemNoticeController.Enqueue(resource);
		}

		public void NoticeWearOutTool(global::Sekai.ApiData.MasterMysekaiTool mysekaiTool)
		{
			if (mysekaiTool != null)
			{
				SetupToolNotice(mysekaiTool, MysekaiNoticeType.WearOutTool);
			}
		}

		public void NoticeBrokenTool(global::Sekai.ApiData.MasterMysekaiTool mysekaiTool)
		{
			if (mysekaiTool != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_broken_tool");
				SetupToolNotice(mysekaiTool, MysekaiNoticeType.BrokenTool);
			}
		}

		public void NoticeSaveLayout()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_housing_finish");
			MySekaiCommonNoticeViewData resource = rightUpperMessageViewDataPool.GetResource();
			resource.ImageAssetBundleName = "mysekai/icon/system_icon/icon_editmode_wh";
			resource.ImageResourceName = "icon_editmode_wh";
			resource.ImageColor = global::uPalette.Generated.ColorEntry.text_dbl;
			resource.NoticeType = MysekaiNoticeType.SaveLayout;
			resource.NoticeDuration = 1.5f;
			resource.TextColor = global::uPalette.Generated.ColorEntry.text_dbl;
			resource.Description = global::Sekai.WordingManager.Get("MSG_MYSEKAI_SITE_EDIT_SAVE");
			rightUnderMessageNoticeController.Enqueue(resource);
		}

		private void SetupToolNotice(global::Sekai.ApiData.MasterMysekaiTool mysekaiTool, MysekaiNoticeType noticeType)
		{
			MySekaiCommonNoticeViewData resource = rightUpperMessageViewDataPool.GetResource();
			string arg = string.Empty;
			resource.NoticeType = noticeType;
			resource.NoticeDuration = 1.5f;
			resource.ImageColor = global::uPalette.Generated.ColorEntry.base_wh;
			resource.ImageSize = new global::UnityEngine.Vector2
			{
				x = 56f,
				y = 56f
			};
			if (mysekaiTool != null)
			{
				resource.ImageAssetBundleName = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnail(mysekaiTool.assetbundleName);
				resource.ImageResourceName = global::Sekai.AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(mysekaiTool.spriteName);
				switch (mysekaiTool.MysekaiToolType)
				{
				case global::Sekai.MysekaiToolType.pickaxe:
					arg = global::Sekai.WordingManager.Get("WORD_PICKAXE");
					break;
				case global::Sekai.MysekaiToolType.axe:
					arg = global::Sekai.WordingManager.Get("WORD_AXE");
					break;
				}
				string key;
				if (noticeType == MysekaiNoticeType.BrokenTool)
				{
					resource.TextColor = global::uPalette.Generated.ColorEntry.text_rd;
					key = "MSG_BROKEN_TOOL";
				}
				else
				{
					resource.TextColor = global::uPalette.Generated.ColorEntry.text_dbl;
					key = "MSG_WEAR_OUT_TOOL";
				}
				resource.Description = string.Format(global::Sekai.WordingManager.Get(key), arg);
				rightUpperMessageNoticeController.Enqueue(resource);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask NoticeMissionProgress(global::Sekai.ApiData.MasterMysekaiNormalMission mission, int before, int after)
		{
			if (mission == null)
			{
				return;
			}
			MySekaiMissionNoticeViewData data = GetPlayingMissionData(mission.id);
			MySekaiMissionNoticeViewData mySekaiMissionNoticeViewData = data;
			if (mySekaiMissionNoticeViewData != null)
			{
				mySekaiMissionNoticeViewData.NoticeDuration += 2f;
				mySekaiMissionNoticeViewData.IsUpdate = true;
				mySekaiMissionNoticeViewData.AfterProgress = after;
				_missionMessageNoticeController.RefreshDriver(0, mySekaiMissionNoticeViewData);
				return;
			}
			data = _missionNoticeViewDataPool.GetResource();
			MySekaiMissionNoticeViewData mySekaiMissionNoticeViewData2 = data;
			mySekaiMissionNoticeViewData2.MissionId = mission.id;
			mySekaiMissionNoticeViewData2.MissionName = mission.sentence;
			MySekaiMissionNoticeViewData mySekaiMissionNoticeViewData3 = data;
			mySekaiMissionNoticeViewData3.MaxProgress = mission.requirement1;
			mySekaiMissionNoticeViewData3.NoticeDuration = 2f;
			mySekaiMissionNoticeViewData3.IsUpdate = false;
			mySekaiMissionNoticeViewData3.BeforeProgress = before;
			mySekaiMissionNoticeViewData3.AfterProgress = after;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isWaitMissionNotice);
			_leftUpperNoticeRelationController.Enqueue(2, (int index) =>
			{
				_missionMessageNoticeController.Enqueue(data);
			}).Forget();
		}

		private MySekaiMissionNoticeViewData GetPlayingMissionData(int missionId)
		{
			global::Sekai.ResourcePool<global::Sekai.Mysekai.MySekaiMissionNoticeViewData> missionNoticeViewDataPool = _missionNoticeViewDataPool;
			for (int num = 0; num < missionNoticeViewDataPool.Count; num++)
			{
				if (_missionNoticeViewDataPool[num].IsPlaying && _missionNoticeViewDataPool[num].MissionId == missionId)
				{
					return _missionNoticeViewDataPool[num];
				}
				missionNoticeViewDataPool = _missionNoticeViewDataPool;
			}
			return null;
		}

		public void DefaultNotice(string description, string assetBundleName, string resourceName, global::uPalette.Generated.ColorEntry colorEntry, string seName)
		{
			MySekaiCommonNoticeViewData data = leftUpperMessageViewDataPool.GetResource();
			data.Description = description;
			data.ImageAssetBundleName = assetBundleName;
			data.ImageResourceName = resourceName;
			MySekaiCommonNoticeViewData mySekaiCommonNoticeViewData = data;
			mySekaiCommonNoticeViewData.SeName = seName;
			mySekaiCommonNoticeViewData.NoticeDuration = 1.5f;
			mySekaiCommonNoticeViewData.ImageColor = colorEntry;
			homeLeftUpperMessageCellCountObject.SetActive(value: false);
			if (!global::Sekai.Mysekai.Site.SiteManager.Instance.IsInHarvestSite() && !collectItemNoticeController.IsPlaying() && !harvestLeftUpperMessageNoticeController.IsPlaying())
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask = _leftUpperNoticeRelationController.Enqueue(0, (int index) =>
				{
					ScreenLayerMysekaiNotice screenLayerMysekaiNotice = this;
					screenLayerMysekaiNotice.homeLeftUpperMessageNoticeController.Enqueue(data, screenLayerMysekaiNotice.UpdateMessageCount);
				});
				UpdateMessageCount();
			}
			else
			{
				_leftUpperNoticeRelationController.Enqueue(1, (int index) =>
				{
					harvestLeftUpperMessageNoticeController.Enqueue(data);
				});
			}
		}

		public void NoticeEventBreakTimeReachBorder()
		{
			MysekaiUtility.DefaultNotice(global::Sekai.WordingManager.Get("WORD_EVENT_BREAK_TIME_REFRESH_GAUGE_NEARLY_FULL"), "mysekai/icon/event_icon", "icon_refresh_h72_wh", global::uPalette.Generated.ColorEntry.text_dbl);
		}

		public void NoticeEventBreakTimeMaxPoint()
		{
			MysekaiUtility.DefaultNotice(global::Sekai.WordingManager.Get("WORD_EVENT_BREAK_TIME_REFRESH_GAUGE_FULL"), "mysekai/icon/event_icon", "icon_refresh_h72_wh", global::uPalette.Generated.ColorEntry.text_dbl);
		}

		private void UpdateMessageCount()
		{
			int enqueueViewDataCount = homeLeftUpperMessageNoticeController.EnqueueViewDataCount;
			global::UnityEngine.GameObject gameObject = homeLeftUpperMessageCellCountObject;
			if (enqueueViewDataCount + -3 >= 1)
			{
				gameObject.SetActive(value: true);
				homeLeftUpperMessageCellCountText.text = string.Format(global::Sekai.WordingManager.Get("MSG_MISSION_NOTICE_COUNT"), homeLeftUpperMessageNoticeController.EnqueueViewDataCount + -3);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
			collectItemNoticeController?.Dispose();
			rightUpperMessageNoticeController?.Dispose();
			rightUnderMessageNoticeController?.Dispose();
			homeLeftUpperMessageNoticeController?.Dispose();
			harvestLeftUpperMessageNoticeController?.Dispose();
			_missionMessageNoticeController?.Dispose();
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddMysekaiMissionHandler(RefreshMissionContent);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveMysekaiMissionHandler(RefreshMissionContent);
		}

		public void RefreshMissionContent()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> childMissions = MysekaiMissionUtility.GetChildMissions(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId);
			if (childMissions == null || childMissions.Count < 1)
			{
				return;
			}
			foreach (global::Sekai.ApiData.MasterMysekaiNormalMission item in childMissions)
			{
				global::Sekai.ApiData.MasterMysekaiNormalMission mission = item;
				global::Sekai.ApiData.UserMysekaiNormalMission userMysekaiNormalMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissions?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiNormalMission x) =>
				{
					global::Sekai.ApiData.MasterMysekaiNormalMission masterMysekaiNormalMission = mission;
					return x.mysekaiNormalMissionId == masterMysekaiNormalMission.id;
				});
				global::Sekai.ApiData.UserMysekaiNormalMission[] beforeUserMysekaiNormalMissions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BeforeUserMysekaiNormalMissions;
				if (beforeUserMysekaiNormalMissions == null)
				{
					continue;
				}
				global::Sekai.ApiData.UserMysekaiNormalMission userMysekaiNormalMission2 = beforeUserMysekaiNormalMissions.FirstOrDefault((global::Sekai.ApiData.UserMysekaiNormalMission x) =>
				{
					global::Sekai.ApiData.MasterMysekaiNormalMission masterMysekaiNormalMission = mission;
					return x.mysekaiNormalMissionId == masterMysekaiNormalMission.id;
				});
				if (userMysekaiNormalMission != null && userMysekaiNormalMission2 != null)
				{
					int progress = userMysekaiNormalMission.progress;
					int progress2 = userMysekaiNormalMission2.progress;
					if (progress > progress2)
					{
						NoticeMissionProgress(mission, progress2, progress).Forget();
					}
				}
			}
		}

		public void SetMissionNoticeWait(bool isWait)
		{
			_isWaitMissionNotice = isWait;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowSiteEnvironmentInfo(float delay, float duration)
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			_topNoticeBack.Alpha = 0f;
			if (mysekaiPhenomena != null)
			{
				_phenomenaRoot.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = 256f
				};
				_phenomenaRoot.gameObject.SetActive(value: true);
				_topNoticeBack.gameObject.SetActive(value: true);
				_phenomenaView.Setup();
				_phenomenaView.UpdatePhenomena(mysekaiPhenomena);
				_topNoticeBack.DOFade(0.5f, duration).SetDelay(delay);
				await _phenomenaRoot.DOAnchorPosY(0f, duration).SetDelay(delay).SetEase(global::DG.Tweening.Ease.OutQuart)
					.ToAwaiter();
			}
			else
			{
				global::CP.LogUtility.LogError($"{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId)}の環境がマスターデータに存在しません。");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideSiteEnvironmentInfo(float delay, float duration)
		{
			_topNoticeBack.DOFade(0f, duration).SetDelay(delay);
			global::System.Threading.CancellationToken ct = _phenomenaRoot.gameObject.GetCancellationTokenOnDestroy();
			await _phenomenaRoot.DOAnchorPosY(256f, duration).SetDelay(delay).SetEase(global::DG.Tweening.Ease.OutQuart)
				.ToAwaiter(ct);
			if (!ct.IsCancellationRequested)
			{
				_phenomenaRoot.gameObject.SetActive(value: false);
				_topNoticeBack.gameObject.SetActive(value: false);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowOtherMysekaiNameNotice(float delay, float duration)
		{
			string mysekaiName = GetMysekaiName();
			if (string.IsNullOrEmpty(mysekaiName))
			{
				global::CP.LogUtility.LogError("マイセカイ名が取得できません。");
				return;
			}
			_topNoticeBack.Alpha = 0f;
			_otherMysekaiNameNoticeRoot.anchoredPosition = new global::UnityEngine.Vector2
			{
				y = 256f
			};
			_otherMysekaiNameNoticeRoot.gameObject.SetActive(value: true);
			_topNoticeBack.gameObject.SetActive(value: true);
			_otherMysekaiNameNoticeText.SetText(mysekaiName);
			_topNoticeBack.DOFade(0.5f, duration).SetDelay(delay);
			await _otherMysekaiNameNoticeRoot.DOAnchorPosY(0f, duration).SetDelay(delay).SetEase(global::DG.Tweening.Ease.OutQuart)
				.ToAwaiter();
		}

		private string GetMysekaiName()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.ExistsInstance)
			{
				
				return string.Format(global::Sekai.WordingManager.Get("MSG_OTHER_MYSEKAI_NAME"), global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiUserName);
			}
			global::CP.LogUtility.LogError("MysekaiMultiplayControllerが存在しません。");
			return string.Empty;
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideOtherMysekaiNameNotice(float delay, float duration)
		{
			_topNoticeBack.DOFade(0f, duration).SetDelay(delay);
			global::System.Threading.CancellationToken ct = _otherMysekaiNameNoticeRoot.gameObject.GetCancellationTokenOnDestroy();
			await _otherMysekaiNameNoticeRoot.DOAnchorPosY(256f, duration).SetDelay(delay).SetEase(global::DG.Tweening.Ease.OutQuart)
				.ToAwaiter(ct);
			if (!ct.IsCancellationRequested)
			{
				_otherMysekaiNameNoticeRoot.gameObject.SetActive(value: false);
			}
		}
	}
}
