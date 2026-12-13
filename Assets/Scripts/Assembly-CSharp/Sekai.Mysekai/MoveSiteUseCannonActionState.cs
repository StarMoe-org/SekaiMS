using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MoveSiteUseCannonActionState : ISiteMoveActionState
	{
		private const int LANDING_FAILURE_RATE_DENOMINATOR = 100;

		private const int LANDING_FAILURE_RATE_NUMERATOR = 3;

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _config;

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMovePreAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Stop("PlayerFootEffect");
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite.SiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
			{
				MysekaiDropItemManager.Instance.AllCollectCollisionDropItemAsync().Forget();
			}
			else if (currentSite.SiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.housing_home)
			{
				HarvestUtility.SaveHarvestPoint(getEventExp: HarvestUtility.GetCurrentEventPoint(), playerExp: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.totalExp);
			}
			await currentSite.CleanupCurrentSite(token);
			token.ThrowIfCancellationRequested();
			await global::Sekai.Mysekai.Site.SiteManager.Instance.AddSite(eventData.NextType);
			token.ThrowIfCancellationRequested();
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
			site.ShowSite();
			await site.PrepareForNextSite(token);
			HideTutorialNavigateIcon();
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnMoveActionCore(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			float landingTime = 0.65f;
			float inCannonTime = 2f / 3f;
			float outCannonTime = 7f / 12f;
			float readyTime = 0.1f;
			float flyTime = 1f / 6f;
			ISiteController nextSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextSiteId);
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			global::UnityEngine.Transform environmentRoot = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance.ViewControllerTransform;
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			MysekaiUtility.HideMysekaiMultiplayUI();
			PlayerActionState enterSiteCharacterState = GetEnterSiteCharacterState(nextSite.SiteModel);
			if (enterSiteCharacterState != PlayerActionState.None)
			{
				playerAvatarPresenter.ChangeState(enterSiteCharacterState);
			}
			fieldCamera.ChangeState(CameraStateType.PreSiteMoveAction);
			playerAvatarPresenter.PlayerAvatarView.PlayerHud.SetNameTextVisible(isVisible: false);
			playerAvatarPresenter.LookAt(nextSite.SiteModel.SitePosition);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_move_site_set");
			playerAvatarPresenter.ChangeState(PlayerActionState.Idle);
			playerAvatarPresenter.SetMoveEnabled(state: false);
			fieldCamera.ChangeState(CameraStateType.SiteMoveAction);
			SetRenderingEnabled(nextSite, enabled: false);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.19999998807907104), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			token.ThrowIfCancellationRequested();
			SiteMoveCannon cannon = await CreateCannon(playerAvatarPresenter.GetViewTransform(), token);
			cannon.PlayAnimation(SiteMoveCannon.CannonAnimation.Start);
			playerAvatarPresenter.ChangeAnimation("mov_u000_site_cannon01_s", 0f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(inCannonTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			playerAvatarPresenter.ChangeAnimation("mov_u000_site_cannon01_s2", 0f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(readyTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			ISiteController siteController = nextSite;
			float num = outCannonTime;
			float num2 = flyTime;
			float num3 = landingTime;
			playerAvatarPresenter.Move(GetArrivePosition(siteController.SiteModel), num + num2 + num3 + -1f, global::DG.Tweening.Ease.OutSine);
			float envDefaultPositionY = environmentRoot.position.y;
			global::DG.Tweening.DOVirtual.Float(0f, 1f, num + num2 + num3 + -1f, (float _) =>
			{
				global::UnityEngine.Transform step = playerAvatarPresenter.PlayerAvatarView.Step;
				environmentRoot.position = step.position;
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_move_site_firing");
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.SetConcentrationLineActive(isActive: true);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(outCannonTime - readyTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			ChangeEnvironment(eventData);
			MysekaiBGMManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
			int nextSiteId = eventData.NextSiteId;
			instance.PlayBGMAsync(nextSiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(nextSiteId)).Forget();
			playerAvatarPresenter.ChangeAnimation("mov_u000_site_cannon01_l", 0f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(flyTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			cannon.PlayAnimation(SiteMoveCannon.CannonAnimation.End);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCameraEffectController.SetConcentrationLineActive(isActive: false);
			SetRenderingEnabled(nextSite, enabled: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideAllTransparentBlock(eventData.NextType);
			int num4 = UnityEngine.Random.Range(1, 101);
			bool isLandingFailure = num4 < 4;
			string animationName = ((num4 >= 4) ? "mov_u000_site_cannon01_e" : "mov_u000_site_cannon02_e");
			playerAvatarPresenter.ChangeAnimation(animationName);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(landingTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			global::UnityEngine.Transform transform = environmentRoot;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Transform transform2 = environmentRoot;
			float y = envDefaultPositionY;
			global::UnityEngine.Vector3 position2 = transform2.position;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = y,
				z = position2.z
			};
			if (isLandingFailure)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.SiteMoveFailedPlayerEffect, playerAvatarPresenter.GetViewTransform().position);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_move_site_failed");
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.SiteMoveEndPlayerEffect, playerAvatarPresenter.GetViewTransform().position);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_move_site_landing");
			}
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			ShowTutorialNavigateIcon(eventData.NextType);
			PlayerActionState exitSiteCharacterState = GetExitSiteCharacterState(nextSite.SiteModel);
			if (exitSiteCharacterState != PlayerActionState.None)
			{
				playerAvatarPresenter.ChangeState(exitSiteCharacterState);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(playerAvatarPresenter.GetAnimationTime(animationName) - landingTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			playerAvatarPresenter.SetMoveEnabled(state: true);
			playerAvatarPresenter.PlayerAvatarView.PlayerHud.SetNameTextVisible(isVisible: true);
			playerAvatarPresenter.OnMoveFinish();
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnSiteMoveEndAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			ISiteController nextSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(eventData.NextType);
			ISiteController prevSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			ISiteController siteController = prevSite;
			global::Sekai.MysekaiSiteType prevSiteType = currentSiteType;
			await siteController.CleanupCurrentSite(token);
			token.ThrowIfCancellationRequested();
			await prevSite.OnExitSite();
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CanRemoveSite(prevSiteType))
			{
				await global::Sekai.Mysekai.Site.SiteManager.Instance.RemoveSite(prevSiteType);
			}
			global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeCurrentSiteOnlyData(eventData.NextType);
			await nextSite.OnEnterSite();
			nextSite.SetupLockAtCameraBounds();
			if (nextSite.SiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.housing_home)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
				token.ThrowIfCancellationRequested();
				HarvestUtility.ShowHarvestPointSummary();
			}
		}

		private PlayerActionState GetEnterSiteCharacterState(MysekaiSiteModel nextSiteModel)
		{
			if (!global::Sekai.Mysekai.Site.SiteManager.Instance.IsInHarvestSite() && nextSiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
			{
				return PlayerActionState.EnterHarvestSite;
			}
			if (!global::Sekai.Mysekai.Site.SiteManager.Instance.IsDeliverySite())
			{
				if (nextSiteModel.SiteCategory != global::Sekai.MysekaiSiteCategory.delivery)
				{
					return PlayerActionState.None;
				}
				return PlayerActionState.EnterDeliverySite;
			}
			return PlayerActionState.None;
		}

		private PlayerActionState GetExitSiteCharacterState(MysekaiSiteModel nextSiteModel)
		{
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.IsInHarvestSite() && nextSiteModel.SiteCategory != global::Sekai.MysekaiSiteCategory.harvest)
			{
				return PlayerActionState.ExitHarvestSite;
			}
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.IsDeliverySite())
			{
				if (nextSiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.delivery)
				{
					return PlayerActionState.None;
				}
				return PlayerActionState.ExitDeliverySite;
			}
			return PlayerActionState.None;
		}

		private global::UnityEngine.Vector3 GetArrivePosition(MysekaiSiteModel nextSiteModel)
		{
			float z;
			float y2;
			float x2;
			if (nextSiteModel.SiteCategory != global::Sekai.MysekaiSiteCategory.housing_home)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(nextSiteModel.SiteType);
				if (nextSiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.delivery)
				{
					if (site == null)
					{
						goto IL_01b8;
					}
					if (!(site is DeliverySiteController))
					{
						global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
						float x = sitePosition.x;
						float y = sitePosition.y;
						z = sitePosition.z;
						y2 = y;
						x2 = x;
					}
					else
					{
						global::UnityEngine.Vector3 arrivePosition = (site as DeliverySiteController).GetArrivePosition();
						float x3 = arrivePosition.x;
						float y3 = arrivePosition.y;
						z = arrivePosition.z;
						y2 = y3;
						x2 = x3;
					}
				}
				else
				{
					if (site == null)
					{
						goto IL_01b8;
					}
					global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
					float x4 = sitePosition.x;
					float y4 = sitePosition.y;
					z = sitePosition.z;
					y2 = y4;
					x2 = x4;
				}
			}
			else
			{
				global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().InsideDoorActionPoint.position;
				float x5 = position.x;
				float y5 = position.y;
				z = position.z;
				y2 = y5;
				x2 = x5;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			IL_01b8:
			global::CP.LogUtility.LogError($"SiteController not found for type: {nextSiteModel.SiteType}");
			x2 = global::UnityEngine.Vector3.zero.x;
			y2 = global::UnityEngine.Vector3.zero.y;
			z = global::UnityEngine.Vector3.zero.z;
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private void SetRenderingEnabled(ISiteController site, bool enabled)
		{
			global::UnityEngine.Transform transform = FindParentSiteController(site.SiteView.transform);
			if (transform == null)
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = transform.gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
				if (!renderer.name.Contains("mdl_sd_"))
				{
					renderer.enabled = enabled;
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private global::UnityEngine.Transform FindParentSiteController(global::UnityEngine.Transform child)
		{
			global::UnityEngine.Transform transform = child;
			ISiteController component;
			do
			{
				if (!(transform.parent == null))
				{
					component = transform.parent.GetComponent<ISiteController>();
					transform = transform.parent;
					continue;
				}
				transform = null;
				break;
			}
			while (component == null);
			return transform;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.SiteMoveCannon> CreateCannon(global::UnityEngine.Transform transform, global::System.Threading.CancellationToken token)
		{
			string mysekaiSiteMoveObjectAssetBundleName = global::Sekai.AssetBundleNames.GetMysekaiSiteMoveObjectAssetBundleName("cannon");
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(mysekaiSiteMoveObjectAssetBundleName, null);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => loader != null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			SiteMoveCannon component = UnityEngine.Object.Instantiate(loader.LoadResource<global::UnityEngine.GameObject>("cannon"), transform).GetComponent<SiteMoveCannon>();
			component.transform.localPosition = global::UnityEngine.Vector3.zero;
			component.transform.localRotation = global::UnityEngine.Quaternion.identity;
			component.transform.parent = null;
			return component;
		}

		private void ChangeEnvironment(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(eventData.NextType);
			object[] args;
			string formatMessage;
			if (masterMysekaiSite != null)
			{
				if (masterMysekaiSite2 != null)
				{
					if (_config is null)
					{
						_config = MysekaiGraphicsConfigLoader.LoadFromResource();
					}
					int id = masterMysekaiSite2.id;
					int nextPhenomenaId = eventData.NextPhenomenaId;
					int id2 = masterMysekaiSite.id;
					SiteEnvironmentManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
					global::Sekai.Mysekai.Data.MysekaiGraphicsConfig.SiteTransitionData siteTransition = _config.SiteTransition;
					int currentPhenomenaId = instance.CurrentPhenomenaId;
					float crossFadeDuration = siteTransition.CrossFadeDuration;
					SiteEnvironmentManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
					if (instance2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					instance2.CrossFade(new EnvironmentCrossFieldParam
					{
						PrevSiteId = id2,
						PrevPhenomenaId = currentPhenomenaId,
						NextSiteId = id,
						NextPhenomenaId = nextPhenomenaId,
						FadeAnimationDuration = crossFadeDuration
					}).Forget();
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "nextSiteのサイトが存在しません";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "currentSiteのサイトが存在しません";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void ShowTutorialNavigateIcon(global::Sekai.MysekaiSiteType siteType)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				MysekaiTutorialUtility.FileterNavigateIcon(siteType);
			}
		}

		private void HideTutorialNavigateIcon()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				MysekaiTutorialUtility.HideNavigationIcon();
			}
		}

		private float FrameToTime(int frame)
		{
			return (float)frame / 60f;
		}
	}
}
