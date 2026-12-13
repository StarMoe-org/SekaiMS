using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiGateInvitationPresenter : global::System.IDisposable
	{
		private ScreenLayerMysekaiGateInvitationView _view;

		private ScreenLayerMysekaiGateInvitationModel _model;

		private global::System.Threading.CancellationToken _ct;

		public void Setup(ScreenLayerMysekaiGateInvitationView view, global::System.Threading.CancellationToken ct)
		{
			_ct = ct;
			_view = view;
			_model = new ScreenLayerMysekaiGateInvitationModel();
			_model.Setup();
			_model.CreateViewModel(OnSelectCharacter, OnRefreshReserveWaitingTime, OnReserve, OnCancelReserve, OnClickInfo, OnSwitchUnit);
			ScreenLayerMysekaiGateInvitationModel model = _model;
			_view.Setup(model.ViewModel);
		}

		public void SetupAnimation()
		{
			_view.SetupAnimation();
		}

		public void PlayViewInAnimationWithSE()
		{
			_view.PlayViewInAnimationWithSE();
		}

		public void ShowTutorialSlide(bool ignoreTopic)
		{
			
		}

		private void Refresh()
		{
			_model.Refresh();
			_view.Refresh();
		}

		private void OnSelectCharacter(int gameCharacterUnitId)
		{
			ScreenLayerMysekaiGateInvitationModel model = _model;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = model.ViewModel;
			model.SetSelectedGameCharacterUnitId(gameCharacterUnitId);
			_view.RefreshSelectCharacter();
		}

		private void OnRefreshReserveWaitingTime()
		{
			_model.RefreshReserveWaitingTime();
			ScreenLayerMysekaiGateInvitationView view = _view;
			view.RefreshReserveWaitingTimeBalloon();
			view.RefreshUnitTabListVisible();
		}

		private void OnReserve()
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				MysekaiGateUtility.ShowSendInvitationConfirmDialog(_model.SelectedGameCharacterUnitId, () =>
				{
					ReserveProcessAsync(_ct).Forget();
				}, null);
			}
			else
			{
				MysekaiGateUtility.ShowNotInvitationExpiredPassDialog(Close);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReserveProcessAsync(global::System.Threading.CancellationToken ct)
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse response = await MysekaiGateUtility.ExecutePostUserMysekaiGateReserveApi(_model.SelectedGameCharacterUnitId);
				if (response == null)
				{
					return;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(_model.SelectedGameCharacterUnitId))
				{
					ScreenLayerMysekaiGateInvitationModel model = _model;
					_ = model.ViewModel;
					model.SetSelectedGameCharacterUnitId(0);
					Refresh();
					await _view.FadeInAsync();
					return;
				}
				SceneMysekai.BootData?.AddGateCharacters(response.userMysekaiGateCharacters);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateTalkList(new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory>(), response.mysekaiCharacterTalkWithReadHistories, new global::System.Collections.Generic.List<int>());
				_view.SetEnableViewAnimator(enable: false);
				await _view.FadeOutAsync();
				ScreenLayerMysekaiGateInvitationModel model2 = _model;
				await MysekaiGateUtility.ShowSendInvitationDialog(model2.SelectedGameCharacterUnitId, model2.IsShuffleGate ? MysekaiGateViewType.Shuffle : MysekaiGateViewType.Unit);
				object obj = null;
				try
				{
					await PlayInviteCutSceneAsync(_model.SelectedGameCharacterUnitId, () => OnEndCutScene(response));
				}
				catch (global::System.Exception exception)
				{
					try
					{
						global::CP.LogUtility.LogException(exception);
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
				global::Sekai.ScreenManager.Instance.WhiteIn(0f, 0.2f);
				if (await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow())
				{
					global::CP.LogUtility.LogError("WhiteIn待機キャンセルされた！");
				}
				ScreenLayerMysekaiGateInvitationModel model3 = _model;
				_ = model3.ViewModel;
				model3.SetSelectedGameCharacterUnitId(0);
				Refresh();
				_view.SetEnableViewAnimator(enable: true);
				await _view.FadeInAsync();
				object obj2 = obj;
				if (obj2 != null)
				{
					if (obj2 is global::System.Exception)
					{
						global::System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(obj2 as global::System.Exception).Throw();
						/*Error near IL_09d9: leave MoveNext - await not detected correctly*/;
					}
					throw (global::System.Exception)obj2;
				}
			}
			else
			{
				MysekaiGateUtility.ShowNotInvitationExpiredPassDialog(Close);
			}
		}

		private void ApplyNPCVisitCount(int characterUnitId, int visitCount)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId).SetVisitCount(visitCount);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnEndCutScene(global::Sekai.ApiData.UserMysekaiGateCharacterVisitResponse response)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPC(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_model.SelectedGameCharacterUnitId));
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::Sekai.ApiData.UserMysekaiGateCharacter userMysekaiGateCharacter = response.userMysekaiGateCharacters.FirstOrDefault((global::Sekai.ApiData.UserMysekaiGateCharacter character) =>
			{
				ScreenLayerMysekaiGateInvitationModel model = _model;
				return character.mysekaiGameCharacterUnitGroupId == model.SelectedGameCharacterUnitId;
			});
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ActionPoints.First().EndLoc.transform.position;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.Euler(0f, 180f, 0f);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.CreateNPC(_model.SelectedGameCharacterUnitId, 1, position, rotation, userMysekaiGateCharacter.visitCount);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPCAll(new int[1] { _model.SelectedGameCharacterUnitId }), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcSpawnFlagPayload(_model.SelectedGameCharacterUnitId, npcSpawnFlag: true);
			NPCAvatarPresenter targetNpc = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_model.SelectedGameCharacterUnitId);
			if (targetNpc != null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !targetNpc.IsInitialized(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct);
				if (!targetNpc.TryCancelCurrentObjective())
				{
					return;
				}
				targetNpc.ForceUpdateObjective();
				targetNpc.Show();
			}
			global::Sekai.ScreenManager.Instance.WhiteOut(0f, 0f);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayInviteCutSceneAsync(int selectedGameCharacterUnitId, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onEndCutScene)
		{
			global::Sekai.ApiData.MasterMysekaiCutScene masterMysekaiCutScene = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCutScene(selectedGameCharacterUnitId, global::Sekai.MysekaiCutSceneConditionType.mysekai_character_talk_character_invite_game_character_unit_id);
			if (masterMysekaiCutScene != null)
			{
				await CutSceneExecutor.PlayAsync(cutSceneId: masterMysekaiCutScene.id, startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, useAlreadyExistCharacter: false, characterUnitIds: new int[1] { selectedGameCharacterUnitId }, hidePlayer: true, showUI: true, onStartFadeInCallBack: null, onEndFadeOutCallback: onEndCutScene);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "{selectedGameCharacterUnitId}のキャラクターの招待状カットシーンを再生しようとしましたが、マスターがありませんでした");
			}
		}

		private void OnCancelReserve()
		{
			if (MysekaiUtility.HasMysekaiColorfulPass())
			{
				MysekaiGateUtility.ShowCancelInvitationConfirmDialog(_model.GameCharacterUnitIdInInvitation, () =>
				{
					CancelReserveProcessAsync().Forget();
				}, null);
			}
			else
			{
				MysekaiGateUtility.ShowNotCancelInvitationExpiredPassDialog(Close);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CancelReserveProcessAsync()
		{
			if (!MysekaiUtility.HasMysekaiColorfulPass())
			{
				MysekaiGateUtility.ShowNotCancelInvitationExpiredPassDialog(Close);
			}
			else if (await MysekaiGateUtility.ExecuteMysekaiGateReserveCancelApiAsync())
			{
				MysekaiGateUtility.ShowCancelInvitationCompleteDialog();
				Refresh();
			}
		}

		private void OnClickInfo()
		{
			ShowTutorialSlide(ignoreTopic: true);
		}

		private void OnSwitchUnit(int index)
		{
			ScreenLayerMysekaiGateInvitationModel model = _model;
			global::Sekai.ScreenLayerMysekaiGateInvitationViewModel viewModel = model.ViewModel;
			model.SetSelectedGameCharacterUnitId(0);
			if (viewModel != null)
			{
				model = _model;
			}
			model.SwitchToUnit(index);
			_view.Refresh();
			_view.PlayViewInAnimationWithSE();
		}

		private void Close()
		{
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}

		public void Dispose()
		{
			_view.Dispose();
			_model.ViewModel?.Dispose();
		}
	}
}
