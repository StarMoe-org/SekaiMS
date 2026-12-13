using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Mysekai.Service;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTutorialManager : global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>
	{
		private MysekaiTutorialProcessor _processor;

		private global::Sekai.Mysekai.Service.MysekaiTutorialService _service;

		private MysekaiTutorialStaminaLimited _staminaLimited;

		private global::System.Threading.CancellationTokenSource _processCts = new global::System.Threading.CancellationTokenSource();

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public static bool IsTutorial { get; private set; }

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public int Seq { get; private set; }

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public int SectionId { get; private set; }

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public int RecoverySectionId { get; private set; }

		public bool IsRecoveryPoint => SectionId == RecoverySectionId;

		public MysekaiTutorialStaminaLimited StaminaLimited => _staminaLimited;

		public static void Initialize(int sectionId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits, int staminaLimitGroupId)
		{
			if (sectionId >= 1)
			{
				IsTutorial = true;
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance.Create<MysekaiTutorialManager>();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.InitializeManager(sectionId, staminaLimits, staminaLimitGroupId);
			}
			else
			{
				IsTutorial = false;
			}
		}

		public void SetupMysekai()
		{
		}

		public void CancelProcess()
		{
			global::System.Threading.CancellationTokenSource processCts = _processCts;
			if (processCts != null)
			{
				processCts.Cancel();
				_processCts.Dispose();
			}
			_processCts = null;
		}

		public void ExitMysekai()
		{
			CancelProcess();
			if (_processor != null)
			{
				_processor = null;
			}
		}

		public void InitializeManager(int sectionId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits, int staminaLimitGroupId)
		{
			SectionId = sectionId;
			RecoverySectionId = sectionId;
			Seq = 1;
			_processor = new MysekaiTutorialProcessor();
			_processCts = new global::System.Threading.CancellationTokenSource();
			_service = new global::Sekai.Mysekai.Service.MysekaiTutorialService();
			_staminaLimited = new MysekaiTutorialStaminaLimited();
			_staminaLimited.Initialize(staminaLimits);
			_staminaLimited.SetSection(staminaLimitGroupId);
		}

		public global::Sekai.ApiData.UserMysekaiResponse CreateTutorialMysekaiResponse()
		{
			global::Sekai.ApiData.UserMysekaiResponse userMysekaiResponse = new global::Sekai.ApiData.UserMysekaiResponse();
			userMysekaiResponse.mysekaiPhenomenaSchedules = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiPhenomenaSchedules;
			userMysekaiResponse.isRefreshed = false;
			userMysekaiResponse.userMysekaiGateCharacterVisit = new global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse();
			userMysekaiResponse.userMysekaiGateCharacterVisit.userMysekaiGateCharacters = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter>();
			userMysekaiResponse.userMysekaiGateCharacterVisit.mysekaiCharacterTalkWithReadHistories = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>();
			userMysekaiResponse.userMysekaiGateCharacterVisit.updatedResources = null;
			userMysekaiResponse.userMysekaiGateCharacterVisit.userMysekaiGate = new global::Sekai.ApiData.UserMysekaiGate();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates != null)
			{
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGates.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGate x) => x.isSettingAtHomeSite);
				if (userMysekaiGate == null)
				{
					userMysekaiResponse.updatedResources = null;
					return userMysekaiResponse;
				}
				global::Sekai.ApiData.UserMysekaiGate userMysekaiGate2 = userMysekaiResponse.userMysekaiGateCharacterVisit.userMysekaiGate;
				int mysekaiGateId = userMysekaiGate.mysekaiGateId;
				userMysekaiGate2.isSettingAtHomeSite = true;
				userMysekaiGate2.mysekaiGateId = mysekaiGateId;
			}
			userMysekaiResponse.updatedResources = null;
			return userMysekaiResponse;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteProcess(int sectionId, int seq, global::UnityEngine.Object argObject = null)
		{
			global::System.Threading.CancellationTokenSource processCts = _processCts;
			await _processor.Execute(sectionId, seq, argObject, processCts.Token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SectionNext()
		{
			if (!(await _service.Execute(SectionId)))
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiTutorialResponse response = _service.Response;
			int mysekaiTutorialSectionId = response.mysekaiTutorialSectionId;
			Seq = 1;
			SectionId = mysekaiTutorialSectionId;
			global::System.Collections.Generic.List<int> spawnedMysekaiSiteIds = response.spawnedMysekaiSiteIds;
			if (spawnedMysekaiSiteIds != null && spawnedMysekaiSiteIds.Count >= 1)
			{
				foreach (int item in spawnedMysekaiSiteIds)
				{
					ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(item);
					HarvestSiteController harvestSiteController = ((site == null || !(site is HarvestSiteController)) ? null : (site as HarvestSiteController));
					if (harvestSiteController != null)
					{
						harvestSiteController.RespawnFixtures(((HarvestSiteModel)harvestSiteController.SiteModel).SiteId).Forget();
					}
				}
			}
			global::Sekai.Mysekai.Service.MysekaiTutorialService service = _service;
			bool isRefreshed = service.Response.isRefreshed;
			MysekaiTutorialStaminaLimited staminaLimited = _staminaLimited;
			if (isRefreshed)
			{
				staminaLimited.Reset();
				service = _service;
				staminaLimited = _staminaLimited;
			}
			staminaLimited.SetSection(service.Response.mysekaiTutorialMysekaiStaminaLimitGroupId);
			if (_service.IsMissionComplete)
			{
				await MysekaiMissionUtility.ShowMissionComoplete(_service.CachedMissionSheetId);
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
				list.AddRange(_service.Response.obtainedMysekaiNormalMissionRewards);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TryGetTemporaryCache<global::System.Collections.Generic.List<global::Sekai.UserResource>>(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_INNER_REWAREDS, out var cacheObject))
				{
					list.AddRange(cacheObject);
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_INNER_REWAREDS);
				}
				global::System.Collections.Generic.List<global::Sekai.UserResource> list2 = RemoveIgnoreItemByObtains(list);
				await _processor.ShowRewardPopup(list2.ToArray());
			}
			if (_service.IsObtainResoureces)
			{
				global::System.Collections.Generic.List<global::Sekai.UserResource> list3 = this.RemoveIgnoreItemByObtains(_service.Response.obtainedResources);
				await _processor.ShowRewardPopup(list3.ToArray());
			}
			if (_service.IsSekaiRankUp)
			{
				await MysekaiRankUtility.OpenMysekaiRankUpDialogAsync(_service.CachedGameData.mysekaiRank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank);
				await MysekaiUtility.PlaySiteMapOpenDirectionIfNeeded();
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.UserResource> RemoveIgnoreItemByObtains(global::System.Collections.Generic.List<global::Sekai.UserResource> obtains)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			foreach (global::Sekai.UserResource obtain in obtains)
			{
				if (obtain.ResourceType != global::Sekai.Constants.ResourceType.mysekai_music_record && (obtain.ResourceType != global::Sekai.Constants.ResourceType.mysekai_material || global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(obtain.resourceId).MysekaiMaterialType != global::Sekai.MysekaiMaterialType.game_character))
				{
					list.Add(obtain);
				}
			}
			return list;
		}

		public void SeqNext()
		{
			Seq++;
		}

		public void ForceSetSectionId(int sectionId)
		{
			SectionId = sectionId;
		}

		public void ForceSetSeq(int seq)
		{
			Seq = seq;
		}

		private void InitializeSection(int sectionId)
		{
			SectionId = sectionId;
			RecoverySectionId = sectionId;
			Seq = 1;
		}

		private void ResetSeq()
		{
			Seq = 1;
		}

		public bool IsOpenChest()
		{
			int num = SectionId;
			if ((uint)(num + -5) >= 3u)
			{
				return (uint)(num + -9) < 17u;
			}
			return true;
		}

		public bool IsOpenMusicPlayer()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicRecords != null)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicRecords.Length == 0)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public bool TryExecuteProcess(int sectionId, int seq)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId == sectionId)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != seq)
				{
					return false;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(sectionId, seq).Forget();
				return true;
			}
			return false;
		}
	}
}
