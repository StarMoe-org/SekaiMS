using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteMoveActionExecutor : MysekaiSingletonMonoBehaviour<SiteMoveActionExecutor>
	{
		private const float STACK_CHECK_TIME = 2f;

		private bool _isStackChecking;

		private global::System.Threading.CancellationTokenSource _onChangeSiteCancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		public override void OnInitialize()
		{
			base.OnInitialize();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSite, (MysekaiEventDataBase eventData) =>
			{
				OnChangeSite(eventData).Forget();
			});
		}

		public override void OnFinalize()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSite, (MysekaiEventDataBase eventData) =>
			{
				OnChangeSite(eventData).Forget();
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnChangeSite(MysekaiEventDataBase eventData)
		{
			if (eventData == null || !(eventData is global::Sekai.Mysekai.Event.ChangeSiteEventData))
			{
				return;
			}
			global::Sekai.Mysekai.Event.ChangeSiteEventData changeSiteEventData = eventData as global::Sekai.Mysekai.Event.ChangeSiteEventData;
			if (changeSiteEventData.NextType != global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
			{
				ISiteMoveActionState actionState = GetActionState(changeSiteEventData);
				if (actionState != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.SiteMove);
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _onChangeSiteCancellationTokenSource);
					await ChangeSiteProcessAsync(actionState, changeSiteEventData, _onChangeSiteCancellationTokenSource.Token);
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _onChangeSiteCancellationTokenSource);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeSiteProcessAsync(ISiteMoveActionState actionState, global::Sekai.Mysekai.Event.ChangeSiteEventData data, global::System.Threading.CancellationToken token)
		{
			ISiteController siteController = null;
			object obj = null;
			try
			{
				siteController = await ChangeSiteCore(actionState, data, token);
			}
			catch (global::System.Exception exception)
			{
				try
				{
					global::CP.LogUtility.LogException(exception);
					throw;
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is object))
					{
						throw ex;
					}
					obj = ex;
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			ISiteController siteController2 = siteController;
			if (siteController2 != null)
			{
				await siteController2.OnFinishEnterAsync();
			}
			object obj2 = obj;
			if (obj2 == null)
			{
				return;
			}
			if (obj2 is global::System.Exception)
			{
				global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
				/*Error near IL_033d: leave MoveNext - await not detected correctly*/;
			}
			throw (global::System.Exception)obj2;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.ISiteController> ChangeSiteCore(ISiteMoveActionState actionState, global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token)
		{
			await actionState.OnSiteMovePreAction(eventData, token);
			token.ThrowIfCancellationRequested();
			_isStackChecking = false;
			await actionState.OnMoveActionCore(eventData, token);
			token.ThrowIfCancellationRequested();
			await actionState.OnSiteMoveEndAction(eventData, token);
			token.ThrowIfCancellationRequested();
			global::Sekai.Mysekai.Event.ChangeSiteEventData nextEvent = eventData.NextEvent;
			if (nextEvent != null)
			{
				await OnChangeSite(nextEvent);
			}
			return global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
		}

		private async global::Cysharp.Threading.Tasks.UniTask TryStackCheck(global::Sekai.MysekaiSiteType beforeSite, global::System.Threading.CancellationToken token)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (!(await WaitForPlayerIdleOrTimeout(token, player)))
			{
				_onChangeSiteCancellationTokenSource.SafeCancel();
				player.ActionData.SetInterceptFlag(flag: true);
				player.ChangeState(PlayerActionState.Idle);
				await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(beforeSite);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitForPlayerIdleOrTimeout(global::System.Threading.CancellationToken token, PlayerAvatarPresenter player)
		{
			_isStackChecking = true;
			global::UnityEngine.Vector3 lastPosition = player.PlayerAvatarView.transform.position;
			float elapsedTime = 0f;
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			bool result;
			while (true)
			{
				if (elapsedTime < 2f)
				{
					if (player.CurrentState != PlayerActionState.AutoMove || !_isStackChecking)
					{
						result = true;
						break;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.10000000149011612), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
					elapsedTime += 0.1f;
					PlayerAvatarView playerAvatarView = player.PlayerAvatarView;
					float x = lastPosition.x;
					float y = lastPosition.y;
					float z = lastPosition.z;
					global::UnityEngine.Vector3 position = playerAvatarView.transform.position;
					if ((float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y))) > 0.01f)
					{
						lastPosition = player.PlayerAvatarView.transform.position;
						elapsedTime = 0f;
					}
					continue;
				}
				result = false;
				break;
			}
			return result;
		}

		private void StopStackCheck()
		{
			_isStackChecking = false;
		}

		private ISiteMoveActionState GetActionState(global::Sekai.Mysekai.Event.ChangeSiteEventData data)
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			if ((uint)currentSiteType <= 8u)
			{
				switch (currentSiteType)
				{
				case global::Sekai.MysekaiSiteType.festival_garden:
					return CaseDeliverySite(data);
				case global::Sekai.MysekaiSiteType.grassland:
				case global::Sekai.MysekaiSiteType.shore:
				case global::Sekai.MysekaiSiteType.flower_garden:
				case global::Sekai.MysekaiSiteType.memorial_place:
					return CaseHarvestSite(data);
				case global::Sekai.MysekaiSiteType.first_floor:
				case global::Sekai.MysekaiSiteType.second_floor:
				case global::Sekai.MysekaiSiteType.third_floor:
					return CaseMyRoomSite(data);
				default:
					return CaseHomeSite(data);
				}
			}
			return null;
		}

		private ISiteMoveActionState CaseHomeSite(global::Sekai.Mysekai.Event.ChangeSiteEventData data)
		{
			global::Sekai.MysekaiSiteType nextType = data.NextType;
			if ((uint)(nextType + -1) >= 3u)
			{
				if ((uint)(nextType + -4) < 5u)
				{
					return new MoveSiteUseCannonActionState();
				}
				return null;
			}
			return new HomeToMyRoomActionState();
		}

		private ISiteMoveActionState CaseMyRoomSite(global::Sekai.Mysekai.Event.ChangeSiteEventData data)
		{
			global::Sekai.MysekaiSiteType nextType = data.NextType;
			object[] args;
			string formatMessage;
			if ((uint)nextType <= 8u)
			{
				switch (nextType)
				{
				case global::Sekai.MysekaiSiteType.festival_garden:
					args = global::System.Array.Empty<object>();
					formatMessage = "マイルームから納品に飛ぶことはない";
					goto IL_00c4;
				case global::Sekai.MysekaiSiteType.grassland:
				case global::Sekai.MysekaiSiteType.shore:
				case global::Sekai.MysekaiSiteType.flower_garden:
				case global::Sekai.MysekaiSiteType.memorial_place:
					args = global::System.Array.Empty<object>();
					formatMessage = "マイルームから採取に飛ぶことはない";
					goto IL_00c4;
				case global::Sekai.MysekaiSiteType.first_floor:
				case global::Sekai.MysekaiSiteType.second_floor:
				case global::Sekai.MysekaiSiteType.third_floor:
					return new MyRoomToMyRoomActionState();
				default:
					{
						return new MyRoomToHomeActionState();
					}
					IL_00c4:
					global::CP.LogUtility.LogError(formatMessage, args);
					return null;
				}
			}
			return null;
		}

		private ISiteMoveActionState CaseHarvestSite(global::Sekai.Mysekai.Event.ChangeSiteEventData data)
		{
			global::Sekai.MysekaiSiteType nextType = data.NextType;
			if ((uint)nextType <= 8u)
			{
				if ((((1 << (int)nextType) & 1) | (int)((((uint)(1 << (int)nextType) >> 4) & 0x1F) << 4)) != 0)
				{
					return new MoveSiteUseCannonActionState();
				}
				global::CP.LogUtility.LogError("採取からマイルームに飛ぶことはない");
				return null;
			}
			return null;
		}

		private ISiteMoveActionState CaseDeliverySite(global::Sekai.Mysekai.Event.ChangeSiteEventData data)
		{
			global::Sekai.MysekaiSiteType nextType = data.NextType;
			if ((uint)nextType <= 8u)
			{
				if ((((1 << (int)nextType) & 1) | (int)((((uint)(1 << (int)nextType) >> 4) & 0x1F) << 4)) != 0)
				{
					return new MoveSiteUseCannonActionState();
				}
				global::CP.LogUtility.LogError("納品からマイルームに飛ぶことはない");
				return null;
			}
			return null;
		}

		protected override void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _onChangeSiteCancellationTokenSource);
			base.OnDestroy();
		}
	}
}
