using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ChangeSiteLowerState : NPCLowerStateBase
	{
		private const float PLAYER_DOOR_DISTANCE = 0.7f;

		private const int SHOW_TWEET_TIME = 3000;

		private bool _isActionCompleted;

		private bool _isSiteCommitted;

		private global::UnityEngine.Vector3 _animationStartPosition;

		private global::System.Threading.CancellationTokenSource _cts;

		public override bool CanInterrupt => !_isSiteCommitted;

		public ChangeSiteLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			NPCAvatarPresenter presenter = _presenter;
			_isActionCompleted = false;
			_isSiteCommitted = false;
			presenter.ChangeStateTypeOnly(NPCActionStateType.ChangeSite);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cts);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSite, OnPlayerChangeSite);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnCompleteChangedSite, OnPlayerChangeSite);
			PerformChangeSiteAsync().Forget();
		}

		protected override void OnUpdate()
		{
			if (_isActionCompleted)
			{
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSite, OnPlayerChangeSite);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnCompleteChangedSite, OnPlayerChangeSite);
			_cts.SafeCancel();
			_model.SetSiteChangingFlag(isSiteChanging: false);
			_presenter.SetMeshRendererUpdateWhenOffScreen(isEnable: false);
			_presenter.SetEnableTransformView(enable: true);
			_presenter.SetTransparencyEnabled(isShow: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid PerformChangeSiteAsync()
		{
			try
			{
				if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
					NPCAvatarPresenter presenter = _presenter;
					if (instance.CurrentSiteType == presenter.TargetMoveSiteType)
					{
						goto IL_018d;
					}
				}
				else
				{
					PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
					if (playerAvatarPresenter != null)
					{
						global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> place = playerAvatarPresenter.AudienceAvatarInfo.Place;
						_presenter.SetChangeSiteData(place.Value);
						goto IL_018d;
					}
				}
				goto end_IL_007c;
				IL_018d:
				_model.SetSiteChangingFlag(isSiteChanging: true);
				_presenter.SetMeshRendererUpdateWhenOffScreen(isEnable: true);
				global::Sekai.MysekaiSiteType targetMoveSiteType = _presenter.TargetMoveSiteType;
				if (targetMoveSiteType == global::Sekai.MysekaiSiteType.home_site)
				{
					await HomeSiteEnterAsync(_cts.Token);
				}
				else if ((uint)(targetMoveSiteType + -1) <= 2u)
				{
					await FloorEnterAsync(_cts.Token);
				}
				_presenter.SetMeshRendererUpdateWhenOffScreen(isEnable: false);
				_model.SetSiteChangingFlag(isSiteChanging: false);
				end_IL_007c:;
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
				}
			}
			_isActionCompleted = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask FloorEnterAsync(global::System.Threading.CancellationToken ct)
		{
			if (_presenter.TargetMoveSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				_presenter.Stop();
				await WaitForPlayerLeaveDoorAsync(ct);
				await WaitForOtherNPCLeaveDoorAsync(ct);
				await WaitForNotMoveModeEndAsync(ct);
				await HomeSiteExitAsync(ct);
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(_presenter.TargetMoveSiteType);
				if (global::CP.GameObjectUtility.IsNull(site))
				{
					_presenter.SetTransparencyEnabled(isShow: true);
					NPCAvatarPresenter presenter = _presenter;
					presenter.UpdateCurrentSiteType(presenter.TargetMoveSiteType);
					_isSiteCommitted = true;
				}
				else
				{
					RoomController room = site.SiteView.Room;
					global::UnityEngine.Vector3 position = room.DoorActionPoint.position;
					NPCAvatarPresenter presenter2 = _presenter;
					_animationStartPosition = position;
					presenter2.ForceSetPosition(position);
					NPCAvatarPresenter presenter3 = _presenter;
					presenter3.UpdateCurrentSiteType(presenter3.TargetMoveSiteType);
					NPCAvatarPresenter presenter4 = _presenter;
					_isSiteCommitted = true;
					presenter4.SetTransparencyEnabled(isShow: false);
					global::UnityEngine.Vector3 position2 = _presenter.Position;
					global::UnityEngine.Vector3 forward = room.DoorActionPoint.forward;
					global::UnityEngine.Vector3 movedPosition = new global::UnityEngine.Vector3
					{
						x = position2.x + forward.x * 0.01f,
						y = position2.y + forward.y * 0.01f,
						z = position2.z + forward.z * 0.01f
					};
					await WaitForNotMoveModeEndAsync(ct);
					await _presenter.DoLookAtAsync(movedPosition, 0f, ct);
					if (_model.CurrentSiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
					{
						await PlayKnockDoorSEAsync(ct);
					}
					await room.OpenDoorAsync(ct);
					_presenter.ChangeBrightnessAsync(0f, 1f, 1f, ct).Forget();
					_presenter.SetTransparencyEnabled(isShow: true);
					await _presenter.PlayAnimation("mov_cw_all_house_in_outside_O", 1f, 0f, ct);
					room.CloseDoorAsync().Forget();
				}
				await OnEntrySiteAsync(ct);
			}
			else
			{
				_cts?.SafeCancel();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask HomeSiteEnterAsync(global::System.Threading.CancellationToken ct)
		{
			if (_presenter.TargetMoveSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				_cts?.SafeCancel();
				return;
			}
			HouseView homeObjView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			_animationStartPosition = homeObjView.OutsideDoorActionPoint.position;
			global::UnityEngine.Vector3 doorRotation = homeObjView.OutsideDoorActionPoint.forward;
			_presenter.Stop();
			await WaitForPlayerLeaveDoorAsync(ct);
			await WaitForOtherNPCLeaveDoorAsync(ct);
			await WaitForNotMoveModeEndAsync(ct);
			await FloorExitAsync(ct);
			_presenter.ForceSetPosition(_animationStartPosition);
			NPCAvatarPresenter presenter = _presenter;
			presenter.UpdateCurrentSiteType(presenter.TargetMoveSiteType);
			NPCAvatarPresenter presenter2 = _presenter;
			_isSiteCommitted = true;
			presenter2.SetTransparencyEnabled(isShow: false);
			global::UnityEngine.Vector3 position = _presenter.Position;
			float x = doorRotation.x;
			float y = doorRotation.y;
			float z = doorRotation.z;
			NPCAvatarPresenter presenter3 = _presenter;
			await presenter3.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(presenter3, new global::UnityEngine.Vector3
			{
				x = position.x + x * 0.01f,
				y = position.y + y * 0.01f,
				z = position.z + z * 0.01f
			}), token: ct, towards: new global::UnityEngine.Vector3
			{
				x = position.x + x * 0.01f,
				y = position.y + y * 0.01f,
				z = position.z + z * 0.01f
			});
			homeObjView.SetAnimationTrigger("NPCOn");
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_presenter.PlayAnimation("mov_cw_all_house_open_011_O", 1f, 0f, ct), ShowAfterOneFrameAsync(ct));
		}

		private async global::Cysharp.Threading.Tasks.UniTask HomeSiteExitAsync(global::System.Threading.CancellationToken ct)
		{
			if (_presenter.CurrentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				_cts?.SafeCancel();
				return;
			}
			_presenter.SetEnableTransformView(enable: false);
			HouseView homeView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			global::UnityEngine.Vector3 forward = homeView.InsideDoorActionPoint.forward;
			HouseView houseView = homeView;
			global::UnityEngine.Vector3 doorRotation = forward;
			global::UnityEngine.Vector3 position = houseView.InsideDoorActionPoint.position;
			global::UnityEngine.Vector3 position2 = _presenter.Position;
			float tILE_SCALE = MysekaiConstants.TILE_SCALE;
			if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) > tILE_SCALE)
			{
				global::UnityEngine.Vector3 eulerAngles = homeView.InsideDoorActionPoint.eulerAngles;
				global::UnityEngine.Quaternion targetRotation = global::UnityEngine.Quaternion.Euler(0f, eulerAngles.y, 0f);
				NPCAvatarModel model = _model;
				await NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync(_presenter, speed: model.GetMoveSpeed(NPCAvatarMoveSpeedType.Walk), ct: ct, targetRotation: targetRotation, targetPosition: position);
				ct.ThrowIfCancellationRequested();
			}
			global::UnityEngine.Vector3 position3 = _presenter.Position;
			float x = doorRotation.x;
			float y = doorRotation.y;
			float z = doorRotation.z;
			NPCAvatarPresenter presenter = _presenter;
			await presenter.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(presenter, new global::UnityEngine.Vector3
			{
				x = position3.x + x * 0.01f,
				y = position3.y + y * 0.01f,
				z = position3.z + z * 0.01f
			}), token: ct, towards: new global::UnityEngine.Vector3
			{
				x = position3.x + x * 0.01f,
				y = position3.y + y * 0.01f,
				z = position3.z + z * 0.01f
			});
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_presenter.PlayAnimation("mov_cw_all_house_open_013_O", 1f, 0f, ct), DelayOpenDoorAsync(homeView, ct));
		}

		private async global::Cysharp.Threading.Tasks.UniTask DelayOpenDoorAsync(HouseView homeObjView, global::System.Threading.CancellationToken ct)
		{
			await homeObjView.PlayAnimationAsync("NPCOffState", ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FloorExitAsync(global::System.Threading.CancellationToken ct)
		{
			RoomController room = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(_presenter.CurrentSiteType).SiteView.Room;
			if (_presenter.CurrentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				_presenter.SetEnableTransformView(enable: false);
				global::UnityEngine.Vector3 position = _presenter.Position;
				global::UnityEngine.Vector3 forward = room.DoorActionPoint.forward;
				NPCAvatarPresenter presenter = _presenter;
				await presenter.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(presenter, new global::UnityEngine.Vector3
				{
					x = position.x - forward.x * 0.01f,
					y = position.y - forward.y * 0.01f,
					z = position.z - forward.z * 0.01f
				}), token: ct, towards: new global::UnityEngine.Vector3
				{
					x = position.x - forward.x * 0.01f,
					y = position.y - forward.y * 0.01f,
					z = position.z - forward.z * 0.01f
				});
				room.OpenDoorAsync(ct).Forget();
				await _presenter.PlayAnimation("mov_cw_all_house_out_inside_O", 1f, 0f, ct);
				room.CloseDoorAsync().Forget();
			}
			else
			{
				_cts?.SafeCancel();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowAfterOneFrameAsync(global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_presenter.SetTransparencyEnabled(isShow: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForPlayerLeaveDoorAsync(global::System.Threading.CancellationToken ct)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				PlayerAvatarPresenter playerAvatarPresenter = player;
				if (playerAvatarPresenter != null)
				{
					global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
					ChangeSiteLowerState changeSiteLowerState = this;
					float x = changeSiteLowerState._animationStartPosition.x;
					float y = changeSiteLowerState._animationStartPosition.y;
					float z = changeSiteLowerState._animationStartPosition.z;
					return (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 0.7f;
				}
				return true;
			}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForOtherNPCLeaveDoorAsync(global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> npcList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) =>
			{
				NPCAvatarModel model = _model;
				return npc.CharacterUnitId != model.CharacterUnitId;
			});
			global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> func2 = default;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				global::System.Func<global::Sekai.Mysekai.NPCAvatarPresenter, bool> func = func2;
				global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> source = npcList;
				if (func == null)
				{
					func = (func2 = (NPCAvatarPresenter npc) =>
					{
						global::UnityEngine.Vector3 position = npc.Position;
						ChangeSiteLowerState changeSiteLowerState = this;
						float x = changeSiteLowerState._animationStartPosition.x;
						float y = changeSiteLowerState._animationStartPosition.y;
						float z = changeSiteLowerState._animationStartPosition.z;
						return (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 0.7f;
					});
				}
				return source.All(func);
			}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForNotMoveModeEndAsync(global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(CanShowEntryReaction, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private bool CanShowEntryReaction()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Edit)
			{
				return false;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.LevelUpMyRoomSite;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayKnockDoorSEAsync(global::System.Threading.CancellationToken ct)
		{
			uint playBackId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_knock_door", 1f, 0f, 1);
			global::CriWare.CriAtomExPlayback? playBack = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(playBackId);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => playBack.Value.status == global::CriWare.CriAtomExPlayback.Status.Removed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnEntrySiteAsync(global::System.Threading.CancellationToken ct)
		{
			await ShowTweetAsync(ct);
			if (_presenter.CurrentStateType != NPCActionStateType.Talk)
			{
				_presenter.ResetFacial();
			}
			_presenter.ActionModel?.SetSkipNextRest(skip: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowTweetAsync(global::System.Threading.CancellationToken ct)
		{
			if (!CanShowEntryReaction())
			{
				return;
			}
			_presenter.Stop();
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
			if (playerAvatarPresenter != null)
			{
				await _presenter.DoLookAtAsync(playerAvatarPresenter.GetViewTransform().position, MysekaiUtility.GetRotateTime(_presenter, playerAvatarPresenter.GetViewTransform().position), ct);
			}
			global::System.Collections.Generic.IEnumerable<int> relatedTalkIds = from entry in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMasterMysekaiCharacterTalkTweetHousingRoomSiteEntry()
				select entry.mysekaiCharacterTalkTweetWithoutRelatedTalkId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk[] array = (from withoutRelatedTalk in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalkByCharacterUnitId(_model.CharacterUnitId)
				where relatedTalkIds.Contains(withoutRelatedTalk.id)
				select withoutRelatedTalk).ToArray();
			if (!array.Any())
			{
				return;
			}
			int mysekaiCharacterTalkTweetId = array.RandomPick().mysekaiCharacterTalkTweetId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(mysekaiCharacterTalkTweetId);
			if (masterMysekaiCharacterTalkTweet != null)
			{
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(targetTransform: _presenter.GetViewTransform(), type: MysekaiEventType.TweetUI, characterUnitId: model.CharacterUnitId, content: masterMysekaiCharacterTalkTweet.text, state: true, siteType: _model.CurrentSiteType));
				_presenter.ChangeEyePattern(masterMysekaiCharacterTalkTweet.expressionEyeName);
				_presenter.ChangeLipSyncPattern(masterMysekaiCharacterTalkTweet.expressionMouthName);
				string emoticonName = masterMysekaiCharacterTalkTweet.emoticonName;
				if (emoticonName != null)
				{
					await _presenter.ShowEmoticonAsync(emoticonName);
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(3000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				HideTweet();
			}
		}

		private void HideTweet()
		{
			EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
			NPCAvatarModel model = _model;
			instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(targetTransform: _presenter.GetViewTransform(), type: MysekaiEventType.TweetUI, characterUnitId: model.CharacterUnitId, content: string.Empty, state: false, siteType: _model.CurrentSiteType));
		}

		private void OnPlayerChangeSite(MysekaiEventDataBase eventData)
		{
			if (_isSiteCommitted || _model.CurrentSiteType == _presenter.TargetMoveSiteType || eventData == null)
			{
				return;
			}
			if (eventData is global::Sekai.Mysekai.Event.ChangeSiteEventData)
			{
				global::Sekai.Mysekai.Event.ChangeSiteEventData changeSiteEventData = eventData as global::Sekai.Mysekai.Event.ChangeSiteEventData;
				NPCAvatarPresenter presenter = _presenter;
				if (changeSiteEventData.NextType != presenter.TargetMoveSiteType)
				{
					_cts.SafeCancel();
					_isActionCompleted = true;
				}
			}
			if (eventData is global::Sekai.Mysekai.Event.OnCompleteChangedSiteEventData && eventData is global::Sekai.Mysekai.Event.OnCompleteChangedSiteEventData onCompleteChangedSiteEventData)
			{
				NPCAvatarPresenter presenter2 = _presenter;
				if (onCompleteChangedSiteEventData.CurrentType != presenter2.TargetMoveSiteType)
				{
					_cts.SafeCancel();
					_isActionCompleted = true;
				}
			}
		}

		private void CancelPerforming()
		{
			_cts.SafeCancel();
			_isActionCompleted = true;
		}
	}
}
