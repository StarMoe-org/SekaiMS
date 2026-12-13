using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai.Site
{
	public static class SiteActionExecutor
	{
		private const float DEFAULT_FADE_OUT_TIME = 0.25f;

		private const float DEFAULT_FADE_IN_TIME = 0.75f;

		public const float END_FADE_IN_TIME = 1.5f;

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> PlaySiteExpansionCutSceneIfNeeded(int siteId)
		{
			bool result;
			if (IsNeedSiteExpansionAction(siteId))
			{
				int mysekaiRank = global::Sekai.Mysekai.MysekaiUtility.GetMysekaiRank();
				global::Sekai.ApiData.MasterMysekaiSiteLevel unlockMysekaiSiteLevel = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetUnlockMasterMysekaiSiteLevel(mysekaiRank, siteId);
				if (unlockMysekaiSiteLevel != null)
				{
					global::System.Threading.CancellationTokenSource cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
					try
					{
						await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationTokenSource.Token);
						await global::Sekai.Mysekai.MysekaiUtility.PlayUnlockSiteLevelCutScene(unlockMysekaiSiteLevel);
						await global::Sekai.Mysekai.MysekaiRankUtility.OpenCurrentMysekaiSiteLevelReleaseDialogAsync(siteId, mysekaiRank, cancellationTokenSource.Token);
						result = true;
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						result = true;
					}
					finally
					{
						cancellationTokenSource.Dispose();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveSiteExpansionTopic();
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(siteId);
					}
					return result;
				}
			}
			result = false;
			return result;
		}

		public static bool IsNeedSiteExpansionAction(int siteId)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(global::Sekai.Mysekai.MysekaiTopicEnum.SiteExpansion))
				{
					return false;
				}
				int mysekaiRank = global::Sekai.Mysekai.MysekaiUtility.GetMysekaiRank();
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.GetUnlockMasterMysekaiSiteLevel(mysekaiRank, siteId) != null;
			}
			return false;
		}

		public static bool IsNeedSiteExpansionAction(global::Sekai.MysekaiSiteCategory siteCategory)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiSite> enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSites(siteCategory).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::Sekai.ApiData.MasterMysekaiSite current = enumerator.Current;
					if (current != null && IsNeedSiteExpansionAction(current.id))
					{
						goto IL_00b9;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00ef;
			}
			ex2 = null;
			IL_00ef:
			if (enumerator != null)
			{
				flag = false;
				goto IL_0119;
			}
			flag = false;
			goto IL_0128;
			IL_00b9:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0119;
			}
			ex2 = null;
			IL_0128:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_0119:
			enumerator.Dispose();
			goto IL_0128;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask RankUpMyRoomAction(int siteId, int level, global::System.Threading.CancellationToken token)
		{
			SiteManager instance = SiteManager.Instance;
			if (instance == null)
			{
				return;
			}
			global::Sekai.Mysekai.ISiteController site = instance.GetSite(siteId);
			global::Sekai.Mysekai.MyRoomSiteController myRoomSiteController;
			if (site != null)
			{
				myRoomSiteController = site as global::Sekai.Mysekai.MyRoomSiteController;
				if (site is global::Sekai.Mysekai.MyRoomSiteController)
				{
				}
			}
			else
			{
				myRoomSiteController = null;
			}
			if (!(myRoomSiteController == null))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(global::Sekai.Mysekai.GameStateType.LevelUpMyRoomSite);
				await UpdateRoomView(myRoomSiteController, level);
				global::Sekai.Mysekai.MyRoomSiteController myRoomSiteController2 = myRoomSiteController;
				await global::Sekai.Mysekai.SiteLayoutLoader.ReloadPlayerLayoutDataAsync(myRoomSiteController2.SiteView, myRoomSiteController2.SiteModel);
				await FadeInMyRoomAsync(token);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask UpdateRoomView(global::Sekai.Mysekai.MyRoomSiteController siteController, int level)
		{
			global::Sekai.Mysekai.FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera != null)
			{
				global::Sekai.Mysekai.MysekaiSiteView siteView = siteController.SiteView;
				global::Sekai.Mysekai.FieldCameraModel model = fieldCamera.Model;
				model.LookAt = siteView.transform.position;
				fieldCamera.UpdatePosition();
				global::UnityEngine.Transform transform = fieldCamera.ViewCamera.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z = model.LookAt.z;
				float z2 = model.Offset.z;
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float x2 = model.Offset.x;
				float y2 = model.Offset.y;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = x + x2,
					y = y + y2,
					z = z + z2
				});
				await siteController.UpdateRoomView(level);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask FadeOutMyRoomAsync(global::System.Threading.CancellationToken token, float fadeTime = 0.25f)
		{
			bool isFade = false;
			global::Sekai.ScreenManager.Instance.FadeOut(duration: fadeTime, onFinish: () =>
			{
				isFade = true;
			}, color: new global::UnityEngine.Color
			{
				a = 1f
			}, delay: 0f);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFade, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask FadeInMyRoomAsync(global::System.Threading.CancellationToken token, float fadeTime = 0.75f)
		{
			bool isFade = false;
			global::Sekai.ScreenManager.Instance.FadeIn(0f, fadeTime, () =>
			{
				isFade = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFade, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
		}
	}
}
