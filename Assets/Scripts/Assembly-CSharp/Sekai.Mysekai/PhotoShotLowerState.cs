using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PhotoShotLowerState : NPCLowerStateBase
	{
		private const float AVOID_OVERLAP_MAX_MOVE_DISTANCE = 1f;

		private int _currentSeqNo;

		private int _maxSeqNo;

		private global::UnityEngine.Vector3? _lastCameraPosition;

		private global::System.Threading.CancellationTokenSource _reactionCts;

		private bool _isBirthdayPending;

		private bool _isAvoidingOverlap;

		public override bool CanInterrupt => true;

		public PhotoShotLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
			: base(presenter, model, arrivalContext)
		{
		}

		protected override void OnEnter()
		{
			NPCAvatarPresenter presenter = _presenter;
			_isBirthdayPending = false;
			_currentSeqNo = 0;
			_lastCameraPosition = null;
			presenter.ChangeStateTypeOnly(NPCActionStateType.PhotoShot);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.PhotoShotCallCharacter, OnReceiveCallCharacterEventData);
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> masterMysekaiPhotoGameCharacterUnitCall = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoGameCharacterUnitCall(_model.CharacterUnitId);
			PhotoShotLowerState photoShotLowerState;
			int maxSeqNo;
			if (masterMysekaiPhotoGameCharacterUnitCall == null)
			{
				photoShotLowerState = this;
				maxSeqNo = 0;
			}
			else if (masterMysekaiPhotoGameCharacterUnitCall.Count >= 1)
			{
				maxSeqNo = masterMysekaiPhotoGameCharacterUnitCall.Max((global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall seq) => seq.seq);
				photoShotLowerState = ((masterMysekaiPhotoGameCharacterUnitCall != null) ? this : null);
			}
			else
			{
				photoShotLowerState = this;
				maxSeqNo = 0;
			}
			photoShotLowerState._maxSeqNo = maxSeqNo;
		}

		protected override void OnUpdate()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.PhotoShot)
			{
				_model.AIModel.SetPhotoShotMode(isPhotoShotMode: false);
				_isBirthdayPending = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday);
				IsComplete = true;
			}
		}

		protected override void OnExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.PhotoShotCallCharacter, OnReceiveCallCharacterEventData);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _reactionCts);
			_presenter.ReservedMovePosition = null;
			_presenter.ResetFacial();
			_presenter.Stop();
			if (_isBirthdayPending)
			{
				DeferredBirthdayTransitionAsync().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid DeferredBirthdayTransitionAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			_presenter.ForceUpdateBirthdayWaitTalk();
		}

		private void OnReceiveCallCharacterEventData(MysekaiEventDataBase data)
		{
			if (data != null && data is PhotoShotCallCharacterEventData && data is PhotoShotCallCharacterEventData photoShotCallCharacterEventData)
			{
				NPCAvatarModel model = _model;
				if (photoShotCallCharacterEventData.CharacterUnitId == model.CharacterUnitId)
				{
					CallCharacterEventExecuteAsync().Forget();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CallCharacterEventExecuteAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _reactionCts);
			global::System.Threading.CancellationToken ct = _reactionCts.Token;
			int currentSeqNo = _currentSeqNo;
			int maxSeqNo = _maxSeqNo;
			_currentSeqNo = ((currentSeqNo + 1 > maxSeqNo) ? 1 : (currentSeqNo + 1));
			int seqNo = ((currentSeqNo + 1 > maxSeqNo) ? 1 : (currentSeqNo + 1));
			SendPhotoShotCallSync((currentSeqNo + 1 > maxSeqNo) ? 1 : (currentSeqNo + 1));
			await _presenter.HideEmoticonAsync();
			if (!ct.IsCancellationRequested)
			{
				await MoveToAvoidOverlapAsync(ct);
				if (!ct.IsCancellationRequested)
				{
					await ReactionCharacterAsync(ct);
					await PlayCallAnimation(seqNo, playsEmoticon: true, ct);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToAvoidOverlapAsync(global::System.Threading.CancellationToken ct)
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() || _isAvoidingOverlap)
			{
				return;
			}
			global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
			if (viewTransform == null || !_presenter.TryFindPositionToAvoidOverlap(0.46f, 1f, out var movePosition))
			{
				return;
			}
			_lastCameraPosition = null;
			NPCAvatarPresenter presenter = _presenter;
			global::UnityEngine.Vector3? reservedMovePosition = movePosition;
			if (presenter == null)
			{
				throw new global::System.NullReferenceException();
			}
			try
			{
				presenter.ReservedMovePosition = reservedMovePosition;
				_isAvoidingOverlap = true;
				await NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync(_presenter, targetRotation: viewTransform.rotation, speed: _model.GetMoveSpeed(NPCAvatarMoveSpeedType.Walk), targetPosition: movePosition, ct: ct, alignRotationInstantly: true).SuppressCancellationThrow();
			}
			finally
			{
				NPCAvatarPresenter presenter2 = _presenter;
				_isAvoidingOverlap = false;
				presenter2.ReservedMovePosition = null;
			}
		}

		private int AdvanceSeqNo()
		{
			int currentSeqNo = _currentSeqNo;
			int maxSeqNo = _maxSeqNo;
			_currentSeqNo = ((currentSeqNo + 1 > maxSeqNo) ? 1 : (currentSeqNo + 1));
			return (currentSeqNo + 1 > maxSeqNo) ? 1 : (currentSeqNo + 1);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReactionCharacterAsync(global::System.Threading.CancellationToken ct)
		{
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = fieldCamera.transform.position;
			global::UnityEngine.Vector3 currentCameraPosition = position;
			if (((global::UnityEngine.Vector3?)_lastCameraPosition).HasValue)
			{
				float x = ((global::UnityEngine.Vector3?)_lastCameraPosition).GetValueOrDefault().x;
				float y = ((global::UnityEngine.Vector3?)_lastCameraPosition).GetValueOrDefault().y;
				float z = ((global::UnityEngine.Vector3?)_lastCameraPosition).GetValueOrDefault().z;
				if ((z - position.z) * (z - position.z) + ((y - position.y) * (y - position.y) + (x - position.x) * (x - position.x)) < 9.9999994E-11f)
				{
					goto IL_04c7;
				}
			}
			_presenter.Stop();
			_presenter.SetIKEnabled(isOn: true);
			await _presenter.SetIKTargetAsync(fieldCamera.transform, ct);
			global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
			if (viewTransform == null)
			{
				return;
			}
			float x2 = currentCameraPosition.x;
			float z2 = currentCameraPosition.z;
			global::UnityEngine.Vector3 position2 = viewTransform.position;
			NPCAvatarPresenter presenter = _presenter;
			await presenter.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(presenter, new global::UnityEngine.Vector3
			{
				x = x2,
				y = position2.y,
				z = z2
			}), token: ct, towards: new global::UnityEngine.Vector3
			{
				x = x2,
				y = position2.y,
				z = z2
			});
			_presenter.SetIKEnabled(isOn: false);
			_lastCameraPosition = currentCameraPosition;
			IL_04c7:
			_presenter.Stop();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayCallAnimation(int seqNo, bool playsEmoticon, global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall> masterMysekaiPhotoGameCharacterUnitCall = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoGameCharacterUnitCall(_model.CharacterUnitId);
			if (masterMysekaiPhotoGameCharacterUnitCall != null)
			{
				global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall masterMysekaiPhotoGameCharacterUnitCall2 = masterMysekaiPhotoGameCharacterUnitCall.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall seq) => seq.seq == seqNo);
				if (masterMysekaiPhotoGameCharacterUnitCall2 != null)
				{
					_presenter.ChangeEyePattern(masterMysekaiPhotoGameCharacterUnitCall2.expressionEyeName);
					_presenter.ChangeLipSyncPattern(masterMysekaiPhotoGameCharacterUnitCall2.expressionMouthName);
					if (!playsEmoticon)
					{
						await _presenter.ChangeAnimation(masterMysekaiPhotoGameCharacterUnitCall2.motionName, hasExitTime: true);
					}
					else
					{
						await global::Cysharp.Threading.Tasks.UniTask.WhenAll(PlayEmoticon(masterMysekaiPhotoGameCharacterUnitCall2, default), _presenter.ChangeAnimation(masterMysekaiPhotoGameCharacterUnitCall2.motionName, hasExitTime: true));
					}
				}
			}
			if (playsEmoticon)
			{
				await _presenter.HideEmoticonAsync();
			}
		}

		private void SendPhotoShotCallSync(int seqNo)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
			{
				FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
				if (!(fieldCamera == null))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcPhotoShotCall(_model.CharacterUnitId, fieldCamera.transform.position, seqNo);
				}
			}
		}

		public void PlayRemoteCall(global::UnityEngine.Vector3 ownerCameraPosition, int seqNo)
		{
			_currentSeqNo = seqNo;
			RemoteCallExecuteAsync(ownerCameraPosition, seqNo).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask RemoteCallExecuteAsync(global::UnityEngine.Vector3 ownerCameraPosition, int seqNo)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _reactionCts);
			global::System.Threading.CancellationToken ct = _reactionCts.Token;
			await _presenter.HideEmoticonAsync();
			if (!ct.IsCancellationRequested)
			{
				global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
				if (!(viewTransform == null))
				{
					_presenter.Stop();
					float x = ownerCameraPosition.x;
					float z = ownerCameraPosition.z;
					global::UnityEngine.Vector3 position = viewTransform.position;
					NPCAvatarPresenter presenter = _presenter;
					await presenter.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(presenter, new global::UnityEngine.Vector3
					{
						x = x,
						y = position.y,
						z = z
					}), token: ct, towards: new global::UnityEngine.Vector3
					{
						x = x,
						y = position.y,
						z = z
					});
					_presenter.Stop();
					await PlayCallAnimation(seqNo, playsEmoticon: false, ct);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayEmoticon(global::Sekai.ApiData.MasterMysekaiPhotoGameCharacterUnitCall animationData, global::System.Threading.CancellationToken ct)
		{
			string emoticonName = animationData.emoticonName;
			if (emoticonName != null)
			{
				await _presenter.ShowEmoticonAsync(emoticonName);
			}
		}
	}
}
