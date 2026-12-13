using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Avatar;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarUseTimelineFixtureState : PlayerAvatarStateBase
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CAutoMoveTargetAsync_003Ed__54 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public FixtureAttachPoint actionPoint;

			public PlayerAvatarUseTimelineFixtureState _003C_003E4__this;

			public global::System.Threading.CancellationToken ct;

			internal global::UnityEngine.Vector3 _003ChitPosPosition_003E5__2;

			internal global::UnityEngine.Quaternion _003CbeforeQuaternion_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				global::UnityEngine.Vector3 velocity = default;
				float positionUnchangedTime = default;
				try
				{
					int num = _003C_003E1__state;
					PlayerAvatarUseTimelineFixtureState playerAvatarUseTimelineFixtureState = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
					float num2;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						num2 = 0f;
						goto IL_0338;
					}
					global::UnityEngine.Vector3 position = actionPoint.StartLoc.transform.position;
					if (!(playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent == null))
					{
						if (!global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, 3f, -1))
						{
							throw new global::System.Exception("家具反応の開始地点が見つかりませんでした。");
						}
						if (!(playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent == null))
						{
							playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.SetNavMeshAgentActive(isActive: true);
							_003ChitPosPosition_003E5__2 = ((global::UnityEngine.AI.NavMeshHit)hit).position;
							bool flag = playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.SetDestination(_003ChitPosPosition_003E5__2);
							if (playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.isOnNavMesh)
							{
								_003CbeforeQuaternion_003E5__3 = playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.transform.rotation;
								playerAvatarUseTimelineFixtureState._positionUnchangedTime = 0f;
								num2 = 0f;
								goto IL_034d;
							}
						}
					}
					goto end_IL_0006;
					IL_0cee:
					_003CbeforeQuaternion_003E5__3 = playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.transform.rotation;
					global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
					if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
						num2 = ((!(positionUnchangedTime >= 0.5f)) ? (velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) : num2);
						awaiter = awaiter2;
						goto IL_0338;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
					IL_034d:
					global::UnityEngine.Vector3 position2 = playerAvatarUseTimelineFixtureState.playerAvatarPresenter.Position;
					global::UnityEngine.Vector3 velocity2 = playerAvatarUseTimelineFixtureState.CalcVelocity(position2);
					playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.velocity = velocity2;
					velocity = playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.velocity;
					playerAvatarUseTimelineFixtureState.UpdateTimePositionUnchanged();
					positionUnchangedTime = playerAvatarUseTimelineFixtureState._positionUnchangedTime;
					if (positionUnchangedTime >= 0.5f)
					{
						bool flag2 = playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.SetDestination(_003ChitPosPosition_003E5__2);
						throw new global::System.Exception("キャラクターが一定時間移動しなかったため、家具反応の再生をキャンセルしました。");
					}
					float x = _003ChitPosPosition_003E5__2.x;
					float y = _003ChitPosPosition_003E5__2.y;
					float z = _003ChitPosPosition_003E5__2.z;
					if (!(((!(positionUnchangedTime >= 0.5f)) ? (velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) : num2) <= 0.01f) || !((float)global::System.Math.Sqrt((z - position2.z) * (z - position2.z) + ((x - position2.x) * (x - position2.x) + (y - position2.y) * (y - position2.y))) < 0.1f))
					{
						if (!ct.IsCancellationRequested)
						{
							global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(playerAvatarUseTimelineFixtureState.PlayerNavMeshAgent.velocity).eulerAngles;
							global::UnityEngine.Vector3 vector2 = vector;
							global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, vector2.y, 0f);
							float x2 = _003CbeforeQuaternion_003E5__3.x;
							float y2 = _003CbeforeQuaternion_003E5__3.y;
							float z2 = _003CbeforeQuaternion_003E5__3.z;
							float w = _003CbeforeQuaternion_003E5__3.w;
							float num3 = global::System.Math.Abs(quaternion.w * w + (quaternion.z * z2 + (quaternion.x * x2 + quaternion.y * y2)));
							float num4 = 1f;
							float num5 = num3;
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							if (!(((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 < num4)) ? num4 : num5)))))) > 0.999999f))
							{
								float num8 = global::System.Math.Abs(quaternion.w * w + (quaternion.z * z2 + (quaternion.x * x2 + quaternion.y * y2)));
								float num9 = 1f;
								float num10 = num8;
								uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
								uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
								float num13 = global::ReSekai.Decompiler.NativeImports.acosf((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 < num9)) ? num9 : num10))))));
								if ((num13 + num13) * 57.29578f > 0.027f)
								{
									global::UnityEngine.Transform transform = playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.transform;
									global::UnityEngine.Quaternion a = _003CbeforeQuaternion_003E5__3;
									float deltaTime = global::UnityEngine.Time.deltaTime;
									global::UnityEngine.Quaternion b = quaternion;
									float t;
									if (!(deltaTime / 0.04f < 0f))
									{
										float num14 = deltaTime / 0.04f;
										float num15 = 1f;
										float num16 = num14;
										uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
										uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
										t = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
									}
									else
									{
										t = 0f;
									}
									transform.rotation = global::UnityEngine.Quaternion.Slerp(a, b, t);
									goto IL_0cee;
								}
							}
							playerAvatarUseTimelineFixtureState.playerAvatarPresenter.PlayerAvatarView.transform.rotation = quaternion;
							goto IL_0cee;
						}
						throw new global::System.Exception("家具反応の再生がキャンセルされました。");
					}
					goto end_IL_0006;
					IL_0338:
					awaiter.GetResult();
					goto IL_034d;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private const int MAX_TIMEOUT_TIME = 100000000;

		private const float MOVE_ACTION_POINT_SPEED = 0.4f;

		private const float TIMELINE_FIXTURE_USE_REQUEST_TIME_OUT_SEC = 10f;

		private const float THRESHOLD_DISTANCE_POSITION_CHANGE = 0.001f;

		private const float DESTINATION_THRESHOLD_ACTION_POINT = 0.1f;

		private const float POSITION_UNCHANGED_TIMEOUT_TIME = 0.5f;

		public const float EXIT_SEARCH_DISTANCE = 3f;

		private const float ROTATION_THRESHOLD = 0.027f;

		private const float ROTATION_DURATION = 0.04f;

		private const float POSITION_THRESHOLD = 0.01f;

		private global::UnityEngine.Vector3 _lastPosition;

		private float _positionUnchangedTime;

		private global::Sekai.Mysekai.Timeline.PlayerFixtureTimelineView _timelineView;

		private FixtureController _targetFixture;

		private global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData _payloadLocateData;

		private global::System.Collections.Generic.List<string> _loadSoundBundles;

		private global::UnityEngine.Transform _beforeParent;

		private global::System.Threading.CancellationTokenSource _fixtureTimelineCts;

		private global::System.Threading.CancellationTokenSource _fixtureTimelineUseRequestCts;

		private bool _isPlayingFixtureTimeline;

		private bool _isPlaying;

		private bool _isNeedRetry;

		private global::System.Threading.CancellationToken _ct;

		private int _locateIndex;

		private bool _isReserveEndFixtureTimeline;

		private global::UnityEngine.Vector3 _endEulerAngles;

		private global::UnityEngine.Vector3 _endPosition;

		private global::Sekai.AssetBundleLoader _timelineAssetBundleLoader;

		public override PlayerActionState CurrentActionState => PlayerActionState.UseTimelineFixture;

		private bool IsMine => playerAvatarPresenter.AudienceAvatarInfo.IsMine;

		private global::UnityEngine.AI.NavMeshAgent PlayerNavMeshAgent => playerAvatarPresenter.PlayerAvatarView.NavMeshAgent;

		public PlayerAvatarUseTimelineFixtureState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public void SetupMulti(FixtureController targetFixture, global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData payloadLocateData)
		{
			_targetFixture = targetFixture;
			_payloadLocateData = payloadLocateData;
			ActionData.SetTargetUniqueID(targetFixture.UId);
			Setup();
		}

		public async global::Cysharp.Threading.Tasks.UniTask RestorePlayerAvatarUseTimelineFixtureState()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => playerAvatarPresenter._playerAvatarStateMachine.CurrentState == PlayerActionState.Idle);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isPlaying);
			RetryFixtureTimeline();
		}

		public override void Initialize()
		{
			if (IsMine)
			{
				Setup();
			}
		}

		private void Setup()
		{
			nextStatus = PlayerActionState.None;
			_positionUnchangedTime = 0f;
			if (PlayerNavMeshAgent != null)
			{
				playerAvatarPresenter.PlayerAvatarView.SetNavMeshAgentActive(isActive: true);
				bool flag = PlayerNavMeshAgent.SetDestination(ActionData.TargetPosition);
			}
			try
			{
				TryPlayFixtureTimelineAsync(ActionData.TargetUID).Forget();
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("家具反応の再生に失敗しました。: " + ex.Message + ", " + ex.StackTrace);
				playerAvatarPresenter.ChangeState(PlayerActionState.Idle);
			}
		}

		private void ChangeFixtureTimelineLoopFlag(MysekaiEventDataBase eventDataBase)
		{
			ChangeFixtureTimelineLoopFlagAsync().Forget();
		}

		public void ChangeFixtureTimelineLoopFlag()
		{
			ChangeFixtureTimelineLoopFlagAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask TryPlayFixtureTimelineAsync(MysekaiUniqueID uniqueID)
		{
			try
			{
				if (!_isPlaying)
				{
					FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uniqueID);
					if (fixture != null)
					{
						global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData fixtureActionLocateData = GetFixtureActionLocateData(fixture);
						if (!fixtureActionLocateData.Equals(null))
						{
							if (!fixture.IsUsingActionSlotFromLocateIndex(fixtureActionLocateData.index))
							{
								if (IsMine)
								{
									_targetFixture = fixture;
									_payloadLocateData = fixtureActionLocateData;
								}
								PlayerStateActionData actionData = ActionData;
								_isPlaying = true;
								actionData.SetInterceptFlag(flag: false);
								global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fixtureTimelineCts);
								_ct = _fixtureTimelineCts.Token;
								if (!(await CheckLastUseTimelineFixtureRequest()))
								{
									throw new global::System.Exception("家具反応の再生がキャンセルされました。");
								}
								await PlayFixtureTimelineAsync();
								await PlayerAvatarUseTimelineFixtureEnd();
								return;
							}
							throw new global::System.Exception($"家具反応をしようとしましたが、対象の家具のロケーターが使用中です。 TargetUID: {uniqueID}, Index: {fixtureActionLocateData.index}");
						}
						throw new global::System.Exception($"家具反応をしようとしましたが、対象の家具のロケーターが存在しません。 TargetUID: {uniqueID}");
					}
					throw new global::System.Exception($"家具反応をしようとしましたが、対象の家具が存在しません。 TargetUID: {uniqueID}");
				}
				throw new global::System.Exception($"家具反応をしようとしましたが、現在家具反応の再生中です。 TargetUID: {uniqueID}");
			}
			catch (global::System.Exception)
			{
			}
			finally
			{
				ChangeStateIdle();
				if (_isPlaying)
				{
					PlayFixtureTimelineFinally();
				}
			}
		}

		private void ChangeStateIdle()
		{
			try
			{
				ActionData.SetInterceptFlag(flag: true);
				playerAvatarPresenter.ChangeState(PlayerActionState.Idle);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("ステートをIdleに変更出来ませんでした。: " + ex.Message + ", " + ex.StackTrace);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayerAvatarUseTimelineFixtureEnd()
		{
			try
			{
				if (!(await _timelineView.WaitPlayEndForPlayer(_ct)))
				{
					_isNeedRetry = true;
				}
				global::UnityEngine.Transform transform = playerAvatarPresenter.PlayerAvatarView.transform;
				playerAvatarPresenter.SetParent(_beforeParent);
				if (global::UnityEngine.AI.NavMesh.SamplePosition(transform.position, out var hit, 3f, -1))
				{
					await TryMoveEndPoint(hit, transform);
					return;
				}
				throw new global::System.Exception("家具反応の終了地点が見つかりませんでした。");
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					throw new global::System.OperationCanceledException("家具反応のタイムラインがキャンセルされました\n" + ex.Message + "\n" + ex.StackTrace);
				}
				throw ex;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask TryMoveEndPoint(global::UnityEngine.AI.NavMeshHit hitPos, global::UnityEngine.Transform avatarTransform)
		{
			global::UnityEngine.Vector3 position = hitPos.position;
			global::UnityEngine.Vector3 position2 = avatarTransform.position;
			if (!((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) >= 0.01f))
			{
				playerAvatarPresenter.GetViewTransform().DORotate(_endEulerAngles, 0f);
				return;
			}
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.WalkMotion);
			if (playerAvatarPresenter.IsMine)
			{
				await MoveEndPoint(avatarTransform);
			}
			else
			{
				await WaitMoveAsync();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveEndPoint(global::UnityEngine.Transform avatarTransform)
		{
			if (!global::UnityEngine.AI.NavMesh.SamplePosition(_endPosition, out var hit, 3f, -1))
			{
				throw new global::System.Exception("家具反応の終了地点が見つかりませんでした。");
			}
			await MoveUtility.NoUseNavmeshMoveAsync(avatarTransform, ((global::UnityEngine.AI.NavMeshHit)hit).position, 0.4f, _ct);
			_ct.ThrowIfCancellationRequested();
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitMoveAsync()
		{
			global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
			float x = _endPosition.x;
			float y = _endPosition.y;
			float z = _endPosition.z;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.01f))
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
				{
					global::UnityEngine.Vector3 position2 = playerAvatarPresenter.Position;
					float x2 = _endPosition.x;
					float y2 = _endPosition.y;
					float z2 = _endPosition.z;
					return (float)global::System.Math.Sqrt((position2.z - z2) * (position2.z - z2) + ((position2.x - x2) * (position2.x - x2) + (position2.y - y2) * (position2.y - y2))) < 0.01f;
				}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct);
				_ct.ThrowIfCancellationRequested();
			}
		}

		internal async global::Cysharp.Threading.Tasks.UniTask ChangeFixtureTimelineLoopFlagAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isPlayingFixtureTimeline, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct);
			_ct.ThrowIfCancellationRequested();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _timelineView?.IsLoopStarted() ?? false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _ct);
			_ct.ThrowIfCancellationRequested();
			if (IsMine)
			{
				global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
				MysekaiAudienceAvatarInfo audienceAvatarInfo = playerAvatarPresenter.AudienceAvatarInfo;
				room.SendPlayerFixtureTimelineLoopEndOccuredMessage(audienceAvatarInfo.UserId, ActionData.TargetUID.ToString());
			}
			global::Sekai.Mysekai.Timeline.PlayerFixtureTimelineView timelineView = _timelineView;
			_isReserveEndFixtureTimeline = true;
			timelineView?.ChangeLoopFlag(state: false);
		}

		private global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData GetFixtureActionLocateData(FixtureController fixture)
		{
			return fixture.GetNearestPlayerLocatorIndex(playerAvatarPresenter.Position, fixture.UId);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayFixtureTimelineAsync()
		{
			try
			{
				if (IsMine)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_targetFixture.FixtureId);
					global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
					MysekaiAudienceAvatarInfo audienceAvatarInfo = playerAvatarPresenter.AudienceAvatarInfo;
					FixtureController targetFixture = _targetFixture;
					if (targetFixture == null)
					{
						throw new global::System.NullReferenceException();
					}
					room.SendPlayerFixtureTimelineOccuredMessage(audienceAvatarInfo.UserId, masterFixture.assetbundleName, _payloadLocateData, targetFixture.UId);
				}
				await SetupAndPlayTimelineAsync();
			}
			catch (global::System.Exception ex)
			{
				ActionData.SetInterceptFlag(flag: true);
				playerAvatarPresenter.ChangeState(PlayerActionState.Idle);
				throw new global::System.Exception("家具反応の再生に失敗しました。: " + ex.Message + ", " + ex.StackTrace);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupAndPlayTimelineAsync()
		{
			playerAvatarPresenter.SetIsJoyStickInputEnabled(isEnabled: false);
			int index = _payloadLocateData.index;
			FixtureController targetFixture = _targetFixture;
			_locateIndex = index;
			targetFixture.SetActionSlotFromLocateIndex(index, flag: true);
			_targetFixture.SetPlayerActionPointUsingState(_locateIndex, isUsing: true);
			try
			{
				string timelineAssetBundleName = string.Concat("mysekai/fixture_timeline/", "mdl_" + TimelineExtractFixtureName(_payloadLocateData.assetName));
				FixtureAttachPoint actionPoint = _targetFixture.ActionPoints[_locateIndex];
				global::UnityEngine.Transform transform = actionPoint.EndLoc.transform;
				global::UnityEngine.Vector3 vector = transform.rotation.eulerAngles;
				_endEulerAngles = vector;
				global::UnityEngine.Vector3 position = transform.position;
				string assetName = _payloadLocateData.assetName;
				global::System.Threading.CancellationToken ct = _ct;
				_endPosition = position;
				await SetupPlayFixtureTimelineAsync(timelineAssetBundleName, assetName, ct);
				playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.RunMotion);
				bool isMine = IsMine;
				FixtureAttachPoint actionPoint2 = actionPoint;
				global::System.Threading.CancellationToken ct2 = _ct;
				if (!isMine)
				{
					await WaitMoveAsync(actionPoint2, ct2);
				}
				else
				{
					await AutoMoveTargetAsync(actionPoint2, ct2);
					await NoUseNavmeshMoveLerpAsync(actionPoint, _ct);
				}
				SetEnableNavMeshAgent(state: false);
				SetStartLocPosition(actionPoint);
				_timelineView.PlayForPlayer(100000000f, startedFixtureTimelineOccured: false, _ct);
				_isPlayingFixtureTimeline = true;
			}
			catch (global::System.Exception ex)
			{
				throw new global::System.Exception("家具反応の再生に失敗しました。: " + ex.Message + ", " + ex.StackTrace);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPlayFixtureTimelineAsync(string timelineAssetBundleName, string timelineFileName, global::System.Threading.CancellationToken ct)
		{
			try
			{
				UnloadExistingAssetBundle();
				_timelineAssetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(timelineAssetBundleName, global::System.Threading.CancellationToken.None);
				if (_timelineAssetBundleLoader != null)
				{
					ct.ThrowIfCancellationRequested();
					global::UnityEngine.GameObject gameObject = _timelineAssetBundleLoader.LoadResource<global::UnityEngine.GameObject>(timelineFileName);
					bool flag = gameObject == null;
					if (!flag)
					{
						_ct.ThrowIfCancellationRequested();
						global::CP.GameObjectUtility.Instantiate(prefab: (!flag) ? gameObject : null, parent: _targetFixture.ViewObject.transform, isWorldSpace: false).TryGetComponent<global::Sekai.Mysekai.Timeline.PlayerFixtureTimelineView>(out _timelineView);
						_timelineView.Setup();
						FixtureController targetFixture = _targetFixture;
						_timelineView.BindFixture((FixtureView)targetFixture.CollisionObject);
						PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
						_timelineView.BindPlayer(playerAvatarPresenter.PlayerAvatarView);
						_loadSoundBundles = _timelineView.CollectSeBundle();
						LoadSound();
						return;
					}
					throw new global::System.Exception("Timelineアセットの取得に失敗しました。: " + timelineAssetBundleName + ", " + timelineFileName);
				}
				throw new global::System.Exception("Timelineの読み込みに失敗しました。: " + timelineAssetBundleName);
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					UnloadExistingAssetBundle();
					throw;
				}
				throw ex;
			}
		}

		private void UnloadExistingAssetBundle()
		{
			global::Sekai.AssetBundleLoader timelineAssetBundleLoader = _timelineAssetBundleLoader;
			if (timelineAssetBundleLoader != null)
			{
				global::Sekai.AssetBundleUtility.UnloadAssetBundle(timelineAssetBundleLoader.BundleName);
				_timelineAssetBundleLoader = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> CheckLastUseTimelineFixtureRequest()
		{
			bool result;
			if (IsMine)
			{
				try
				{
					global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
					MysekaiAudienceAvatarInfo audienceAvatarInfo = playerAvatarPresenter.AudienceAvatarInfo;
					room.SendLastUseTimelineFixtureRequest(audienceAvatarInfo.UserId, _targetFixture.UId.ToString(), _payloadLocateData.slotId);
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fixtureTimelineUseRequestCts);
					global::System.Threading.CancellationToken token = _fixtureTimelineUseRequestCts.Token;
					if (!SceneMysekai.BootData.IsOfflineMode && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).Count > 1)
					{
						string fixtureUid = _targetFixture.UId.ToString();
						await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(10.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token), global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.HasLastUseTimelineFixtureData(fixtureUid, _payloadLocateData.slotId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token));
						if (token.IsCancellationRequested)
						{
							result = false;
							return result;
						}
						global::Sekai.Mysekai.Multi.UseTimelineFixtureResponsePayload lastUseTimelineFixtureData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetLastUseTimelineFixtureData(fixtureUid, _payloadLocateData.slotId);
						global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fixtureTimelineUseRequestCts);
						string userId = playerAvatarPresenter.AudienceAvatarInfo.UserId;
						result = lastUseTimelineFixtureData.userId == userId;
						return result;
					}
				}
				catch (global::System.Exception ex)
				{
					global::CP.LogUtility.LogError("家具反応のタイムライン再生に失敗しました。" + ex.Message + "\n" + ex.StackTrace);
					result = false;
					return result;
				}
			}
			result = true;
			return result;
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CAutoMoveTargetAsync_003Ed__54))]
		private global::Cysharp.Threading.Tasks.UniTask AutoMoveTargetAsync(FixtureAttachPoint actionPoint, global::System.Threading.CancellationToken ct)
		{
			_003CAutoMoveTargetAsync_003Ed__54 obj = new _003CAutoMoveTargetAsync_003Ed__54
			{
				_003C_003E1__state = -1,
				actionPoint = actionPoint,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private global::UnityEngine.Vector3 CalcVelocity(global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.Vector3 steeringTarget = PlayerNavMeshAgent.steeringTarget;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y))) > 1E-05f)
			{
				float num = (steeringTarget.z - position.z) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				float num2 = (steeringTarget.x - position.x) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				num3 = (steeringTarget.y - position.y) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			float speed = PlayerNavMeshAgent.speed;
			return (!((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)) > num5 * speed * (num5 * speed) + (num4 * speed * (num4 * speed) + num3 * speed * (num3 * speed)))) ? new global::UnityEngine.Vector3
			{
				x = num4 * speed,
				y = num3 * speed,
				z = num5 * speed
			} : new global::UnityEngine.Vector3
			{
				x = steeringTarget.x - position.x,
				y = steeringTarget.y - position.y,
				z = steeringTarget.z - position.z
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTask NoUseNavmeshMoveLerpAsync(FixtureAttachPoint actionPoint, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Transform transform = actionPoint.StartLoc.transform;
			global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
			global::UnityEngine.Vector3 position2 = transform.position;
			if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 0.01f || await MoveUtility.NoUseNavmeshMoveLerpAsync(playerAvatarPresenter.PlayerAvatarView.transform, transform.position, playerAvatarPresenter.PlayerAvatarView.DefaultMoveSpeed, ct) != AvatarMoveStatus.InValid)
			{
				return;
			}
			throw new global::System.Exception("家具反応の再生がキャンセルされました。");
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitMoveAsync(FixtureAttachPoint actionPoint, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Transform startPoint = actionPoint.StartLoc.transform;
			global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
			global::UnityEngine.Vector3 position2 = startPoint.position;
			if (!((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 0.01f))
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
				{
					global::UnityEngine.Vector3 position3 = playerAvatarPresenter.Position;
					global::UnityEngine.Vector3 position4 = startPoint.position;
					return (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y))) < 0.01f;
				}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
		}

		private static string TimelineExtractFixtureName(string fixtureTimelineAssetName)
		{
			if (!string.IsNullOrEmpty(fixtureTimelineAssetName))
			{
				int num = fixtureTimelineAssetName.IndexOf('_');
				if (num == -1)
				{
					return string.Empty;
				}
				int num2 = fixtureTimelineAssetName.IndexOf('_', num + 1);
				if (num2 == -1)
				{
					return string.Empty;
				}
				int num3 = fixtureTimelineAssetName.IndexOf('_', num2 + 1);
				if (num3 == -1)
				{
					return string.Empty;
				}
				int num4 = fixtureTimelineAssetName.IndexOf('_', num3 + 1);
				if (num4 == -1)
				{
					return string.Empty;
				}
				return fixtureTimelineAssetName.Substring(num + 1, num4 + ~num);
			}
			return string.Empty;
		}

		public override void UpdateState()
		{
		}

		private void UpdateTimePositionUnchanged()
		{
			global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
			float x = _lastPosition.x;
			float y = _lastPosition.y;
			float z = _lastPosition.z;
			float positionUnchangedTime = (((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.001f) ? (_positionUnchangedTime + global::UnityEngine.Time.deltaTime) : 0f);
			_lastPosition = position;
			_positionUnchangedTime = positionUnchangedTime;
		}

		private void ResetTimePositionUnchanged()
		{
			_positionUnchangedTime = 0f;
		}

		private bool IsPositionUnchangedTimeOut()
		{
			return _positionUnchangedTime >= 0.5f;
		}

		private void SetEnableNavMeshAgent(bool state)
		{
			if (!(PlayerNavMeshAgent == null))
			{
				PlayerNavMeshAgent.enabled = state;
			}
		}

		private void SetStartLocPosition(FixtureAttachPoint actionPoint)
		{
			_beforeParent = base.playerAvatarPresenter.PlayerAvatarView.transform.parent;
			global::UnityEngine.GameObject startLoc = actionPoint.StartLoc;
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			global::UnityEngine.Transform transform = startLoc.transform;
			playerAvatarPresenter.PlayerAvatarView.SetParent(transform, worldPositionStays: false, global::UnityEngine.Vector3.zero);
			global::UnityEngine.GameObject startLoc2 = actionPoint.StartLoc;
			base.playerAvatarPresenter.Rotation = startLoc2.transform.rotation;
		}

		private void LoadSound()
		{
			global::System.Collections.Generic.List<string> loadSoundBundles = _loadSoundBundles;
			if (loadSoundBundles == null)
			{
				return;
			}
			foreach (string item in loadSoundBundles)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleRefCount(item);
			}
		}

		private void DisposeSound()
		{
			global::System.Collections.Generic.List<string> loadSoundBundles = _loadSoundBundles;
			if (loadSoundBundles == null)
			{
				return;
			}
			foreach (string item in loadSoundBundles)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(item);
			}
			global::System.Collections.Generic.List<string> loadSoundBundles2 = _loadSoundBundles;
			int count = loadSoundBundles2.Count;
			loadSoundBundles2.Clear();
		}

		public override void Dispose()
		{
			PlayFixtureTimelineFinally();
		}

		private void PlayFixtureTimelineFinally()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fixtureTimelineCts);
			DisposeSound();
			UnloadExistingAssetBundle();
			_payloadLocateData = default;
			playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.IdleMotion);
			ActionData.SetTargetUniqueID(null);
			SetEnableNavMeshAgent(state: true);
			ActionData.SetInterceptFlag(flag: true);
			MysekaiUtility.EnableJoyStick(isEnable: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance?.Player?.SetIsJoyStickInputEnabled(isEnabled: true);
			bool isPlayingFixtureTimeline = _isPlayingFixtureTimeline;
			_isPlaying = false;
			if (isPlayingFixtureTimeline)
			{
				global::Sekai.Mysekai.Timeline.PlayerFixtureTimelineView timelineView = _timelineView;
				_isPlayingFixtureTimeline = false;
				timelineView?.ChangeLoopFlag(state: false);
			}
			_timelineView?.Dispose();
			FixtureController targetFixture = _targetFixture;
			_isReserveEndFixtureTimeline = false;
			if (targetFixture != null)
			{
				int locateIndex = _locateIndex;
				try
				{
					targetFixture.SetActionSlotFromLocateIndex(locateIndex, flag: false);
					_targetFixture.SetPlayerActionPointUsingState(_locateIndex, isUsing: false);
				}
				catch (global::System.Exception ex)
				{
					global::CP.LogUtility.LogError("家具反応のタイムライン破棄に失敗しました。" + ex.Message + "\n" + ex.StackTrace);
				}
				_targetFixture = null;
			}
			if (_isNeedRetry)
			{
				RetryFixtureTimeline();
			}
		}

		private void RetryFixtureTimeline()
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(base.playerAvatarPresenter.AudienceAvatarInfo.UserId);
			if (playerAvatarPresenter != null && global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.IsConnected && base.playerAvatarPresenter.AudienceAvatarInfo.UserId != global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Room.MyPlayer.UserId)
			{
				global::Sekai.Mysekai.Multi.PlayerFixtureTimelineOccuredPayload playerFixtureTimelineOccuredPayload = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPlayerFixtureTimelineOccuredPayload(playerAvatarPresenter);
				if (playerFixtureTimelineOccuredPayload.fixtureUniqueId != null && playerFixtureTimelineOccuredPayload.userId != null && !playerFixtureTimelineOccuredPayload.isEnd)
				{
					FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(playerFixtureTimelineOccuredPayload.fixtureUniqueId));
					if (fixture != null)
					{
						fixture.SetActionSlotFromLocateIndex(playerFixtureTimelineOccuredPayload.locateData.index, flag: false);
						fixture.SetPlayerActionPointUsingState(playerFixtureTimelineOccuredPayload.locateData.index, isUsing: false);
					}
					playerAvatarPresenter.ChangeState(PlayerActionState.UseTimelineFixture);
					playerAvatarPresenter.ChangeStateUseTimelineFixture(fixture, playerFixtureTimelineOccuredPayload.locateData);
				}
			}
			_isNeedRetry = false;
		}
	}
}
