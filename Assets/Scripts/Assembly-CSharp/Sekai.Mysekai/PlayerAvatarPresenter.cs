using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarPresenter : global::System.IDisposable
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CPlayFixtureTimelineAsync_003Ed__109 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MysekaiUniqueID uniqueID;

			public PlayerAvatarPresenter _003C_003E4__this;

			internal PlayerAvatarPresenter _003Cplayer_003E5__2;

			internal global::System.Threading.CancellationToken _003Ctoken_003E5__3;

			internal global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag3 = default;
				try
				{
					int num = _003C_003E1__state;
					PlayerAvatarPresenter playerAvatarPresenter = _003C_003E4__this;
					global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter2 = default;
					bool flag = default;
					int num2;
					global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter3 = default;
					bool flag2 = default;
					if ((uint)num < 2u)
					{
						global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						if (num != 0)
						{
							awaiter2 = awaiter;
							flag = true;
							num2 = 1;
						}
						else
						{
							awaiter3 = awaiter;
							flag2 = true;
							num2 = 2;
						}
					}
					else
					{
						if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uniqueID) != null)
						{
							num2 = 0;
							goto IL_009b;
						}
						goto end_IL_0006;
					}
					IL_009b:
					global::System.Exception ex2;
					try
					{
						PlayerAvatarPresenter playerAvatarPresenter3;
						global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter5;
						global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter6;
						switch (num2)
						{
						default:
						{
							flag3 = (uint)num >> 31 != 0;
							playerAvatarPresenter._isTimelinePlaying = true;
							flag3 = (uint)num >> 31 != 0;
							AvatarDataStore instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance;
							flag3 = (uint)num >> 31 != 0;
							_003Cplayer_003E5__2 = instance.Player;
							flag3 = (uint)num >> 31 != 0;
							PlayerAvatarPresenter playerAvatarPresenter2 = _003Cplayer_003E5__2;
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							playerAvatarPresenter2.ChangeStateUseTimelineFixture();
							global::System.Threading.CancellationTokenSource playFixtureTimelineCts = playerAvatarPresenter._playFixtureTimelineCts;
							if (playFixtureTimelineCts != null)
							{
								flag3 = (uint)num >> 31 != 0;
								playFixtureTimelineCts.Cancel();
								global::System.Threading.CancellationTokenSource playFixtureTimelineCts2 = playerAvatarPresenter._playFixtureTimelineCts;
								flag3 = (uint)num >> 31 != 0;
								flag3 = (uint)num >> 31 != 0;
								playFixtureTimelineCts2.Dispose();
							}
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							playerAvatarPresenter._playFixtureTimelineCts = new global::System.Threading.CancellationTokenSource();
							flag3 = (uint)num >> 31 != 0;
							global::System.Threading.CancellationTokenSource playFixtureTimelineCts3 = playerAvatarPresenter._playFixtureTimelineCts;
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							_003Ctoken_003E5__3 = playFixtureTimelineCts3.Token;
							flag3 = (uint)num >> 31 != 0;
							flag3 = (uint)num >> 31 != 0;
							goto IL_044c;
						}
						case 2:
						{
							global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter4 = awaiter3;
							flag3 = flag2;
							awaiter4.GetResult();
							flag3 = flag2;
							goto IL_044c;
						}
						case 1:
							{
								global::Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter7 = awaiter2;
								flag3 = flag;
								awaiter7.GetResult();
								playerAvatarPresenter3 = _003Cplayer_003E5__2;
								flag3 = flag;
								goto IL_0595;
							}
							IL_0595:
							if (playerAvatarPresenter3._playerAvatarStateMachine.CurrentState != PlayerActionState.UseTimelineFixture)
							{
								playerAvatarPresenter._playFixtureTimelineCts.Dispose();
								playerAvatarPresenter._playFixtureTimelineCts = null;
								_003Cplayer_003E5__2 = null;
								break;
							}
							_003Ctoken_003E5__3.ThrowIfCancellationRequested();
							awaiter5 = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
							if (awaiter5.IsCompleted)
							{
								awaiter2 = awaiter5;
								flag = flag3;
								goto case 1;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = awaiter5;
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							return;
							IL_044c:
							playerAvatarPresenter3 = _003Cplayer_003E5__2;
							if (playerAvatarPresenter3._playerAvatarStateMachine.CurrentState == PlayerActionState.UseTimelineFixture)
							{
								goto IL_0595;
							}
							_003Ctoken_003E5__3.ThrowIfCancellationRequested();
							awaiter6 = global::Cysharp.Threading.Tasks.UniTask.Yield().GetAwaiter();
							if (awaiter6.IsCompleted)
							{
								awaiter3 = awaiter6;
								flag2 = flag3;
								goto case 2;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter6;
							flag3 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							return;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (flag3)
						{
							goto IL_07f0;
						}
						goto IL_0804;
					}
					_003Ctoken_003E5__3 = default;
					if (flag3)
					{
						ex2 = null;
						goto IL_07f0;
					}
					ex2 = null;
					IL_0804:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_0006;
					IL_07f0:
					playerAvatarPresenter._isTimelinePlaying = false;
					goto IL_0804;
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

		private bool _isJoyStickInputEnabled = true;

		private bool _isJoyStickInput;

		private int _showEnemyUIDistance = 1;

		private global::UnityEngine.Vector3 _joyStickMoveDirection = global::UnityEngine.Vector3.zero;

		internal readonly PlayerAvatarStateMachine _playerAvatarStateMachine = new PlayerAvatarStateMachine();

		private global::System.Action<global::Sekai.Mysekai.ICollisionObject> _onEnterCollision;

		private global::System.Action<global::Sekai.Mysekai.ICollisionObject> _onExitCollision;

		private MysekaiAudienceAvatarInfo _audienceAvatarInfo;

		private bool _isTimelinePlaying;

		private global::System.Threading.CancellationTokenSource _playFixtureTimelineCts;

		public PlayerAvatarView PlayerAvatarView { get; private set; }

		public HarvestPlayerPresenter HarvestPlayerPresenter { get; private set; }

		public PlayerStateActionData ActionData { get; private set; } = new PlayerStateActionData();

		public PlayerActionState CurrentState => _playerAvatarStateMachine.CurrentState;

		public PlayerActionState CurrentSubState => _playerAvatarStateMachine.CurrentSubStatus;

		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent => PlayerAvatarView.NavMeshAgent;

		public global::UnityEngine.Animator Animator => PlayerAvatarView.Animator;

		public global::Sekai.Mysekai.Timeline.ITimelinePlayerView TimelinePlayerView => PlayerAvatarView;

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				return PlayerAvatarView.transform.position;
			}
			private set
			{
				PlayerAvatarView.transform.position = value;
			}
		}

		public global::UnityEngine.Vector3 Forward => PlayerAvatarView.transform.forward;

		public global::UnityEngine.Vector3 Right => PlayerAvatarView.transform.right;

		public global::UnityEngine.Quaternion Rotation
		{
			get
			{
				return PlayerAvatarView.transform.rotation;
			}
			set
			{
				PlayerAvatarView.transform.rotation = value;
			}
		}

		public MysekaiAudienceAvatarInfo AudienceAvatarInfo => _audienceAvatarInfo;

		public bool IsDashMode { get; set; }

		public string UserId => _audienceAvatarInfo.UserId;

		public bool IsVisible => PlayerAvatarView.IsVisible;

		public bool IsMine => _audienceAvatarInfo.IsMine;

		public float DefaultMoveSpeed => PlayerAvatarView.DefaultMoveSpeed;

		public bool IsAnimation => PlayerAvatarView.IsAnimation;

		public async global::Cysharp.Threading.Tasks.UniTask SetUp(MysekaiAudienceAvatarInfo audienceAvatarInfo, PlayerAvatarView playerView, global::UnityEngine.Transform parent, global::System.Threading.CancellationToken ct)
		{
			_audienceAvatarInfo = audienceAvatarInfo;
			PlayerAvatarView = playerView;
			if (!ct.IsCancellationRequested)
			{
				await global::Sekai.Utility.AvatarUtility.SetupPlayerAvatarView(playerView, audienceAvatarInfo, ct);
				_playerAvatarStateMachine.Setup(this, PlayerAvatarView, ActionData, audienceAvatarInfo.IsMine);
				HarvestPlayerPresenter = new HarvestPlayerPresenter(PlayerAvatarView);
				PlayerAvatarView.onEnterCollision = OnEnterCollision;
				PlayerAvatarView.onExitCollision = OnExitCollision;
				if (_audienceAvatarInfo.IsMine)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.SetPlayer(this);
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.AddPlayer(this);
				}
				if (_audienceAvatarInfo.IsMine)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.JoyStick, OnReceiveJoyStickEventData);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterCollisionOwner(PlayerAvatarView);
					PlayerAvatarView.NavMeshAgent.obstacleAvoidanceType = global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.PlayerFlyingEffect, OnReceiveFlyingEffect);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SaveLayout, OnReceiveSaveLayoutEvent);
			}
		}

		private void OnReceiveSaveLayoutEvent(MysekaiEventDataBase _)
		{
			TeleportIfCurrentPositionIsNotMovable().Forget();
		}

		public async global::Cysharp.Threading.Tasks.UniTask TeleportIfCurrentPositionIsNotMovable()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
			global::UnityEngine.Vector3 sitePosition = siteModel.SitePosition;
			global::UnityEngine.Vector3 position = Position;
			if (!siteModel.WalkableGridPositionList.Contains(new global::UnityEngine.Vector3
			{
				x = position.x - sitePosition.x,
				y = position.y - sitePosition.y,
				z = position.z - sitePosition.z
			}.ToGridPosition()))
			{
				TeleportToNearestMovablePosition();
			}
		}

		private void TeleportToNearestMovablePosition()
		{
			MysekaiSiteModel siteModel = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteModel.WalkableGridPositionList;
			if (!walkableGridPositionList.Any())
			{
				return;
			}
			global::UnityEngine.Vector3 position = Position;
			global::UnityEngine.Vector3 sitePosition = siteModel.SitePosition;
			GridPosition currentGridPosition = new global::UnityEngine.Vector3
			{
				x = position.x - sitePosition.x,
				y = position.y - sitePosition.y,
				z = position.z - sitePosition.z
			}.ToGridPosition();
			GridPosition[] array = walkableGridPositionList.OrderBy((GridPosition pos) =>
			{
				sbyte x = ((GridPosition)currentGridPosition).X;
				sbyte z = ((GridPosition)currentGridPosition).Z;
				return (float)(pos.X - x) * (float)(pos.X - x) + (float)(pos.Z - z) * (float)(pos.Z - z);
			}).Take(24).ToArray();
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteModel.SiteType);
			if (masterMysekaiSite == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (array.Length < 1)
			{
				return;
			}
			int positionX = masterMysekaiSite.positionX;
			int positionY = masterMysekaiSite.positionY;
			int positionZ = masterMysekaiSite.positionZ;
			long num = 0L;
			global::UnityEngine.AI.NavMeshHit hit;
			while (true)
			{
				global::UnityEngine.Vector3 vector = array[(nint)num].ToFieldPosition().ToVector3();
				if (global::UnityEngine.AI.NavMesh.SamplePosition(maxDistance: MysekaiConstants.TILE_SCALE, sourcePosition: new global::UnityEngine.Vector3
				{
					x = vector.x + (float)positionX,
					y = vector.y + (float)positionY,
					z = vector.z + (float)positionZ
				}, hit: out hit, areaMask: -1))
				{
					break;
				}
				if (num + 1L >= array.Length)
				{
					return;
				}
				num++;
			}
			if (!(PlayerAvatarView.NavMeshAgent == null))
			{
				bool flag = PlayerAvatarView.NavMeshAgent.Warp(((global::UnityEngine.AI.NavMeshHit)hit).position);
			}
		}

		public void OnFootSEAnimationEvent()
		{
			if (!PlayerAvatarView.IsVisible)
			{
				return;
			}
			MysekaiAudienceAvatarInfo audienceAvatarInfo = _audienceAvatarInfo;
			if (!audienceAvatarInfo.IsMine && audienceAvatarInfo.Place.Value != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player._audienceAvatarInfo.Place.Value)
			{
				return;
			}
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite == null || currentSite.FootSeController == null)
			{
				return;
			}
			PlayerActionState currentState = _playerAvatarStateMachine.CurrentState;
			if ((uint)currentSite.SiteModel.SiteCategory <= 1u)
			{
				global::UnityEngine.Vector3 position = PlayerAvatarView.Transform.position;
				global::UnityEngine.Vector3 position2 = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteView.transform.position;
				int groundFixture = currentSite.FootSeController.GetGroundFixture(new global::UnityEngine.Vector3
				{
					x = position.x - position2.x,
					y = position.y - position2.y,
					z = position.z - position2.z
				});
				if (groundFixture == -1)
				{
					PlayFootGroundSe(currentSite, currentState == PlayerActionState.Dash);
				}
				else
				{
					PlayFootFixtureSE(groundFixture, currentState == PlayerActionState.Dash);
				}
			}
			else
			{
				PlayFootGroundSe(currentSite, currentState == PlayerActionState.Dash);
			}
			global::UnityEngine.Vector3 position3 = PlayerAvatarView.transform.position;
			PlayerActionState currentState2 = _playerAvatarStateMachine.CurrentState;
			bool flag = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().FootSeController.IsWater(position3);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Stop("PlayerFootEffect");
			if (flag)
			{
				global::UnityEngine.Vector3 position4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
				float x = global::UnityEngine.Vector3.up.x;
				float y = global::UnityEngine.Vector3.up.y;
				float z = global::UnityEngine.Vector3.up.z;
				if (global::UnityEngine.Physics.Raycast(direction: global::UnityEngine.Vector3.down, origin: new global::UnityEngine.Vector3
				{
					x = position4.x + x * 3f,
					y = position4.y + y * 3f,
					z = position4.z + z * 3f
				}, hitInfo: out var hitInfo, maxDistance: 3f))
				{
					global::UnityEngine.Vector3 position5 = PlayerAvatarView.transform.position;
					global::UnityEngine.Vector3 point = ((global::UnityEngine.RaycastHit)hitInfo).point;
					EffectManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					global::UnityEngine.Transform transform = PlayerAvatarView.transform;
					float num = point.y - position5.y;
					float z2 = 0f;
					float y2 = num;
					float x2 = 0f;
					ManagedEffect managedEffect = instance.EmitFollowTargetTransForm(EffectType.WalkWater, transform, new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					}, inhertRotate: false, rotateFreezeX: false, rotateFreezeY: false, rotateFreezeZ: false, "PlayerFootEffect");
				}
			}
			else if (currentState2 == PlayerActionState.Dash)
			{
				EffectManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
				global::UnityEngine.Transform transform = PlayerAvatarView.transform;
				float y2 = global::UnityEngine.Vector3.zero.y;
				float z2 = global::UnityEngine.Vector3.zero.z;
				float x2 = global::UnityEngine.Vector3.zero.x;
				ManagedEffect managedEffect = instance.EmitFollowTargetTransForm(EffectType.Dash, transform, new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				}, inhertRotate: false, rotateFreezeX: false, rotateFreezeY: false, rotateFreezeZ: false, "PlayerFootEffect");
			}
		}

		public void Move(global::UnityEngine.Vector3 position, float moveTime, global::DG.Tweening.Ease ease)
		{
			PlayerAvatarView.transform.DOMove(position, moveTime).SetEase(ease);
		}

		public void OnAvatarItemUseEvent(AvatarItemUseAnimationEventData data)
		{
			if (!PlayerAvatarView.Animator.IsInTransition(0))
			{
				CreateAvatarItem(data);
			}
		}

		private void CreateAvatarItem(AvatarItemUseAnimationEventData data)
		{
			string fileNameForAvatarItem = GetFileNameForAvatarItem(data.Item);
			PlayerAvatarView.UpdateAvatarItem(item: data.Item, handDirection: data.HandsDirection, assetBundleName: "mysekai/player_tool_model/", fileName: fileNameForAvatarItem);
		}

		private static string GetFileNameForAvatarItem(AvatarItem item)
		{
			return ((uint)(item + -1) >= 9u) ? string.Empty : (item switch
			{
				AvatarItem.Hammer => "tonkachi", 
				AvatarItem.Saw => "saw", 
				AvatarItem.Kanna => "planer", 
				AvatarItem.Spray => "spray", 
				AvatarItem.Brush => "brush", 
				AvatarItem.Memo => "memo", 
				AvatarItem.Pencil => "pencil", 
				AvatarItem.DrawingBoard => "mdl_site_tool_drawingboard01", 
				_ => "mdl_site_tool_pencil01", 
			});
		}

		private void PlayFootFixtureSE(int fixtureId, bool isDash)
		{
			int mysekaiFixtureFootstepId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId).mysekaiFixtureFootstepId;
			global::Sekai.ApiData.MasterMysekaiFixtureFootstep masterMysekaiFixtureFootStep = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureFootStep(mysekaiFixtureFootstepId);
			string text;
			string text2;
			if (isDash)
			{
				if (masterMysekaiFixtureFootStep == null)
				{
					text = "se_run_";
					text2 = null;
					goto IL_00de;
				}
				text2 = masterMysekaiFixtureFootStep.runCue;
				text = "se_run_";
			}
			else
			{
				if (masterMysekaiFixtureFootStep == null)
				{
					text = "se_walk_";
					text2 = null;
					goto IL_00de;
				}
				text2 = masterMysekaiFixtureFootStep.walkCue;
				text = "se_walk_";
			}
			IL_00de:
			string cueName = text + text2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(cueName);
			}
		}

		private void PlayFootGroundSe(ISiteController site, bool isDash)
		{
			global::UnityEngine.Color nearestVertexColor = site.FootSeController.GetNearestVertexColor(PlayerAvatarView.Transform.position);
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			int r;
			if (nearestVertexColor.r * 255f == float.PositiveInfinity)
			{
				r = int.MinValue;
			}
			else
			{
				float num = nearestVertexColor.r * 255f;
				r = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			int g;
			if (nearestVertexColor.g * 255f == float.PositiveInfinity)
			{
				g = int.MinValue;
			}
			else
			{
				float num2 = nearestVertexColor.g * 255f;
				g = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			int b;
			if (nearestVertexColor.b * 255f == float.PositiveInfinity)
			{
				b = int.MinValue;
			}
			else
			{
				float num3 = nearestVertexColor.b * 255f;
				b = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			global::Sekai.ApiData.MasterMysekaiSiteFootstep masterMysekaiSiteFootStep = instance.GetMasterMysekaiSiteFootStep(r, g, b);
			string text;
			string text2;
			if (isDash)
			{
				if (masterMysekaiSiteFootStep == null)
				{
					text = "se_run_";
					text2 = null;
					goto IL_02ab;
				}
				text2 = masterMysekaiSiteFootStep.runCue;
				text = "se_run_";
			}
			else
			{
				if (masterMysekaiSiteFootStep == null)
				{
					text = "se_walk_";
					text2 = null;
					goto IL_02ab;
				}
				text2 = masterMysekaiSiteFootStep.walkCue;
				text = "se_walk_";
			}
			IL_02ab:
			string cueName = text + text2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(cueName);
			}
		}

		public void SetupCollisionEvent(global::System.Action<global::Sekai.Mysekai.ICollisionObject> enter, global::System.Action<global::Sekai.Mysekai.ICollisionObject> exit)
		{
			_onEnterCollision = enter;
			_onExitCollision = exit;
		}

		private void OnEnterCollision(ICollisionObject target)
		{
			if (target.CollisionType == MysekaiCollisionType.Harvest && global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
			{
				HarvestPlayerPresenter.OnCollisionEnter(target);
			}
			else
			{
				_onEnterCollision?.Invoke(target);
			}
		}

		public void LookAt(global::UnityEngine.Vector3 target)
		{
			PlayerAvatarView.transform.LookAt(target);
		}

		public void DoLookAt(global::UnityEngine.Vector3 target, float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear)
		{
			PlayerAvatarView.transform.DOLookAt(target, duration).SetEase(ease);
		}

		private void OnExitCollision(ICollisionObject target)
		{
			if (target.CollisionType == MysekaiCollisionType.Harvest)
			{
				HarvestPlayerPresenter.OnCollisionExit(target);
			}
			else
			{
				_onExitCollision?.Invoke(target);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask DebugSetupAsync(string path, MysekaiAudienceAvatarInfo audienceAvatarInfo, global::UnityEngine.Transform parent, global::System.Threading.CancellationToken ct)
		{
			_audienceAvatarInfo = audienceAvatarInfo;
			PlayerAvatarView = await global::Sekai.Utility.AvatarUtility.DebugCreateAndSetupPlayerAvatarView(path, parent, ct);
			MysekaiAudienceAvatarInfo audienceAvatarInfo2 = _audienceAvatarInfo;
			_playerAvatarStateMachine.Setup(this, PlayerAvatarView, ActionData, audienceAvatarInfo2.IsMine);
			PlayerAvatarView.onEnterCollision = OnEnterCollision;
			PlayerAvatarView.onExitCollision = OnExitCollision;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.SetPlayer(this);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.JoyStick, OnReceiveJoyStickEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterCollisionOwner(PlayerAvatarView);
			PlayerAvatarView.NavMeshAgent.obstacleAvoidanceType = global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
		}

		private global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.PlayerAvatarView> DebugCreateViewObject(string path, global::UnityEngine.Transform parent, global::System.Threading.CancellationToken ct)
		{
			return global::Sekai.Utility.AvatarUtility.DebugCreateAndSetupPlayerAvatarView(path, parent, ct);
		}

		public void OnUpdate()
		{
			UpdateController();
			HarvestPlayerPresenter?.OnUpdate();
		}

		private void UpdateController()
		{
			if (global::CP.GameObjectUtility.IsNull(_playerAvatarStateMachine))
			{
				return;
			}
			_playerAvatarStateMachine.OnUpdate();
			global::UnityEngine.Vector3 moveDirection = GetMoveDirection(out var isInput);
			PlayerAvatarStateMachine playerAvatarStateMachine = _playerAvatarStateMachine;
			PlayerActionState currentState = playerAvatarStateMachine.CurrentState;
			if ((uint)currentState <= 23u && (((((uint)(1 << (int)currentState) >> 1) & 3) << 1) | ((((uint)(1 << (int)currentState) >> 23) & 1) << 23)) != 0)
			{
				if (!isInput)
				{
					playerAvatarStateMachine.ChangeStatus(PlayerActionState.Idle);
					return;
				}
			}
			else if (!isInput)
			{
				return;
			}
			playerAvatarStateMachine.MoveTo(moveDirection);
		}

		private global::UnityEngine.Vector3 GetMoveDirection(out bool isInput)
		{
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			isInput = false;
			if (_isJoyStickInputEnabled)
			{
				if (_isJoyStickInput)
				{
					isInput = true;
					x = _joyStickMoveDirection.x;
					y = _joyStickMoveDirection.y;
					z = _joyStickMoveDirection.z;
				}
				else if (!global::Sekai.MSPlayer.MSKeys.Typing)
				{
					// SekaiMS: on a desktop the keys (WASD, arrows) walk like the stick, relative to the camera (the game's own GetKeyMoveDirection).
					global::UnityEngine.Vector3 key = GetKeyMoveDirection();
					if (key.sqrMagnitude > 0.0001f)
					{
						key = global::UnityEngine.Vector3.ClampMagnitude(key, 1f);
						isInput = true;
						x = key.x;
						y = key.y;
						z = key.z;
					}
				}
			}
			else
			{
				isInput = false;
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private global::UnityEngine.Vector3 GetKeyMoveDirection()
		{
			float axis = global::Sekai.MSPlayer.MSKeys.Axis("Horizontal");
			float axis2 = global::Sekai.MSPlayer.MSKeys.Axis("Vertical");
			global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
			global::UnityEngine.Vector3 forward = view.transform.forward;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f))) > 1E-05f)
			{
				float num = forward.x / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				float num2 = forward.y * 0f / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				num3 = forward.z / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 right = view.transform.right;
			return new global::UnityEngine.Vector3
			{
				x = axis2 * num5 + axis * right.x,
				y = axis2 * num4 + axis * right.y,
				z = axis2 * num3 + axis * right.z
			};
		}

		public global::UnityEngine.Transform GetViewTransform()
		{
			return PlayerAvatarView.transform;
		}

		public void ChangeState(PlayerActionState state)
		{
			_playerAvatarStateMachine.ChangeStatus(state);
		}

		public void ChangeSubState(PlayerActionState state)
		{
			_playerAvatarStateMachine.ChangeSubStatus(state);
		}

		public void ChangeStateAutoMove(global::UnityEngine.Vector3 targetPosition, float destinationThreshold)
		{
			ActionData.SetDestinationThreshold(destinationThreshold);
			ActionData.SetTargetPos(targetPosition);
			_playerAvatarStateMachine.ChangeStatus(PlayerActionState.AutoMove);
		}

		public void ChangeStateAutoMove(global::UnityEngine.Vector3 targetPosition, float destinationThreshold, bool isStoppedNoPositionChangeOverPeriod)
		{
			ActionData.SetIsStoppedNoPositionChangeOverPeriod(isStoppedNoPositionChangeOverPeriod);
			ChangeStateAutoMove(targetPosition, destinationThreshold);
		}

		public void ChangeStateUseTimelineFixture()
		{
			_playerAvatarStateMachine.ChangeStatus(PlayerActionState.UseTimelineFixture);
		}

		public void ChangeStateUseTimelineFixture(FixtureController fixture, global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData payloadLocateData)
		{
			PlayerAvatarStateBase stateBehaviour = _playerAvatarStateMachine.GetStateBehaviour(PlayerActionState.UseTimelineFixture);
			if (stateBehaviour != null)
			{
				if (!(stateBehaviour is PlayerAvatarUseTimelineFixtureState))
				{
					throw new global::System.Exception("家具反応ステートが取得できませんでした");
				}
				(stateBehaviour as PlayerAvatarUseTimelineFixtureState).SetupMulti(fixture, payloadLocateData);
				return;
			}
			throw new global::System.Exception("家具反応ステートが取得できませんでした");
		}

		public void ChangeStateUseTimelineFixtureEnd()
		{
			PlayerAvatarStateBase stateBehaviour = _playerAvatarStateMachine.GetStateBehaviour(PlayerActionState.UseTimelineFixture);
			if (stateBehaviour != null)
			{
				if (!(stateBehaviour is PlayerAvatarUseTimelineFixtureState))
				{
					throw new global::System.Exception("家具反応ステートが取得できませんでした");
				}
				(stateBehaviour as PlayerAvatarUseTimelineFixtureState).ChangeFixtureTimelineLoopFlagAsync().Forget();
				return;
			}
			throw new global::System.Exception("家具反応ステートが取得できませんでした");
		}

		public void RestorePlayerAvatarUseTimelineFixtureState()
		{
			PlayerAvatarStateBase stateBehaviour = _playerAvatarStateMachine.GetStateBehaviour(PlayerActionState.UseTimelineFixture);
			if (stateBehaviour != null)
			{
				if (!(stateBehaviour is PlayerAvatarUseTimelineFixtureState))
				{
					throw new global::System.Exception("家具反応ステートが取得できませんでした");
				}
				(stateBehaviour as PlayerAvatarUseTimelineFixtureState).RestorePlayerAvatarUseTimelineFixtureState().Forget();
				return;
			}
			throw new global::System.Exception("家具反応ステートが取得できませんでした");
		}

		public void SetMoveEnabled(bool state)
		{
			PlayerAvatarView.NavMeshAgent.enabled = state;
		}

		public void ChangeAnimation(string animationName, float fadeTime = 0.25f, float animationSpeed = 1f)
		{
			PlayerAvatarView.PlayAnimation(animationName, fadeTime, animationSpeed);
		}

		public void ChangeAnimation(global::Sekai.MasterAvatarMotion motion)
		{
			PlayerAvatarView.PlayAnimation(motion);
		}

		public void ChangeAnimation(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0.25f)
		{
			PlayerAvatarView.PlayAnimation(motion, fadeTime);
		}

		public float GetAnimationTime(string animationName)
		{
			return PlayerAvatarView.GetAnimationTime(animationName);
		}

		public string GetCurrentAnimationName()
		{
			return PlayerAvatarView.GetCurrentAnimationName();
		}

		public void OnMoveFinish()
		{
			_playerAvatarStateMachine.ChangeStatus(PlayerActionState.Idle);
		}

		public void SetEnableObstacleAvoidance(bool enable)
		{
			if (!(PlayerAvatarView == null))
			{
				PlayerAvatarView.SetEnableObstacleAvoidance(enable);
			}
		}

		private void OnReceiveJoyStickEventData(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is JoyStickEventData && eventData is JoyStickEventData { State: var state } joyStickEventData)
			{
				switch (state)
				{
				case InputState.UPDATE:
					OnTouchJoyStick(joyStickEventData);
					break;
				case InputState.END:
					_isJoyStickInput = false;
					break;
				}
			}
		}

		private void OnReceiveFlyingEffect(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is PlayerEffectEventData)
			{
				PlayerEffectEventData playerEffectEventData = eventData as PlayerEffectEventData;
				switch (playerEffectEventData.Type)
				{
				case PlayerEffectEventData.PlayerEffectEventType.Play:
					StartFlyingEffect(playerEffectEventData);
					break;
				case PlayerEffectEventData.PlayerEffectEventType.End:
					EndFlyingEffect(playerEffectEventData);
					break;
				}
			}
		}

		private void StartFlyingEffect(MysekaiEventDataBase eventData)
		{
			global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.transform;
			ManagedEffect managedEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.EmitFollowTargetTransForm(EffectType.Flying, transform, global::UnityEngine.Vector3.zero, inhertRotate: true);
			global::UnityEngine.Vector3 eulerAngles = managedEffect.transform.eulerAngles;
			managedEffect.transform.eulerAngles = new global::UnityEngine.Vector3
			{
				x = eulerAngles.x,
				y = eulerAngles.y + 180f,
				z = eulerAngles.z
			};
		}

		private void EndFlyingEffect(MysekaiEventDataBase eventData)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Stop(EffectType.Flying);
		}

		private void OnTouchJoyStick(JoyStickEventData JoyStickEventData)
		{
			if (_isJoyStickInputEnabled)
			{
				global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
				global::UnityEngine.Vector3 forward = view.transform.forward;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f))) > 1E-05f)
				{
					float num = forward.x / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
					float num2 = forward.y * 0f / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
					num3 = forward.z / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num4 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				float y = JoyStickEventData.Direction.y;
				global::UnityEngine.Vector3 right = view.transform.right;
				float x = JoyStickEventData.Direction.x;
				_isJoyStickInput = true;
				_joyStickMoveDirection = new global::UnityEngine.Vector3
				{
					x = num5 * y + right.x * x,
					y = num4 * y + right.y * x,
					z = num3 * y + right.z * x
				};
			}
		}

		private void OnTouchEndJoyStick(JoyStickEventData joyStickEventData)
		{
			_isJoyStickInput = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimation(string animationName, float animationSpeed = 1f)
		{
			PlayerAvatarView.PlayAnimation(animationName, 0.25f, animationSpeed);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => PlayerAvatarView.IsAnimation);
		}

		public void Dispose()
		{
			if (_audienceAvatarInfo.IsMine)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.UnregisterCollisionOwner();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.JoyStick, OnReceiveJoyStickEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.PlayerFlyingEffect, OnReceiveFlyingEffect);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RequestSaveLayout, OnReceiveSaveLayoutEvent);
			PlayerAvatarView.onExitCollision = null;
			PlayerAvatarView.onEnterCollision = null;
			HarvestPlayerPresenter?.Dispose();
			_playerAvatarStateMachine?.Dispose();
			if (PlayerAvatarView != null)
			{
				PlayerAvatarView.Dispose();
			}
			global::System.Threading.CancellationTokenSource playFixtureTimelineCts = _playFixtureTimelineCts;
			if (playFixtureTimelineCts != null)
			{
				playFixtureTimelineCts.Cancel();
				_playFixtureTimelineCts.Dispose();
				_playFixtureTimelineCts = null;
			}
		}

		public void SetDitherValue(float value)
		{
			PlayerAvatarView.UpdateDitherValue(value);
		}

		public float GetDitherValue()
		{
			return PlayerAvatarView.GetDitherValue();
		}

		public void SetVisible(bool isVisible)
		{
			PlayerAvatarView.SetVisible(isVisible);
		}

		public async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureTimelineButtonAsync(MysekaiUniqueID uniqueID)
		{
			if (_isTimelinePlaying)
			{
				PlayFixtureTimelineEndAsync();
			}
			else
			{
				await PlayFixtureTimelineAsync(uniqueID);
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CPlayFixtureTimelineAsync_003Ed__109))]
		private global::Cysharp.Threading.Tasks.UniTask PlayFixtureTimelineAsync(MysekaiUniqueID uniqueID)
		{
			_003CPlayFixtureTimelineAsync_003Ed__109 obj = new _003CPlayFixtureTimelineAsync_003Ed__109
			{
				_003C_003E1__state = -1,
				uniqueID = uniqueID,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void PlayFixtureTimelineEndAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeStateUseTimelineFixtureEnd();
		}

		public void Hide()
		{
			if (PlayerAvatarView.NavMeshAgent != null)
			{
				PlayerAvatarView.NavMeshAgent.enabled = false;
			}
			PlayerAvatarView.SetVisible(isVisible: false);
		}

		public void Show()
		{
			if (PlayerAvatarView.NavMeshAgent != null)
			{
				PlayerAvatarView.NavMeshAgent.enabled = true;
			}
			PlayerAvatarView.SetVisible(isVisible: true);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowEmoticonAsync(string label, bool isPlaySE = true)
		{
			IAvatarEmoticonView avatarEmoticonView = await EmoticonFactory.CreateEmoticonAsync(label);
			if (avatarEmoticonView.AvatarEmoticonViewType != AvatarEmoticonViewType.Particle)
			{
				PlayerAvatarView playerAvatarView = PlayerAvatarView;
				FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
				if (fieldCamera is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (playerAvatarView is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(avatarEmoticonView is AvatarEmoticonSpriteView))
				{
					throw new global::System.InvalidCastException();
				}
				playerAvatarView.ShowEmoticon(avatarEmoticonView as AvatarEmoticonSpriteView, fieldCamera.ViewCamera, isPlaySE);
			}
			else
			{
				global::CP.LogUtility.LogError("エモティコン" + label + "は豆腐に適用できません");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideEmoticonAsync()
		{
			await PlayerAvatarView.DeleteEmoticon();
		}

		public void UpdatePlayerNameText()
		{
			string nickName = _audienceAvatarInfo.NickName;
			PlayerAvatarView.PlayerHud.UpdatePlayerNameText(nickName);
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays = true)
		{
			PlayerAvatarView.transform.SetParent(parent, worldPositionStays);
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays, global::UnityEngine.Vector3 localPosition)
		{
			PlayerAvatarView.SetParent(parent, worldPositionStays, localPosition);
		}

		public void SetIsJoyStickInputEnabled(bool isEnabled)
		{
			_isJoyStickInputEnabled = isEnabled;
		}

		public GridPosition GetCurrentSiteGridPosition()
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite != null)
			{
				global::UnityEngine.Vector3 sitePosition = currentSite.SiteModel.SitePosition;
				global::UnityEngine.Vector3 position = Position;
				return new global::UnityEngine.Vector3
				{
					x = position.x - sitePosition.x,
					y = position.y - sitePosition.y,
					z = position.z - sitePosition.z
				}.ToGridPosition();
			}
			return GridPosition.INVALID_VALUE;
		}

		public PlayerAvatarStateBase GetStateBehaviour(PlayerActionState nextStatus)
		{
			return _playerAvatarStateMachine.GetStateBehaviour(nextStatus);
		}

		public void SetNavMeshAgentActive(bool isActive)
		{
			PlayerAvatarView.SetNavMeshAgentActive(isActive);
		}

		public void ClearAvatarItem()
		{
			PlayerAvatarView.ClearAvatarItem();
		}

		public void UpdateAnimationSpeed(float animationSpeed)
		{
			PlayerAvatarView.UpdateAnimationSpeed(animationSpeed);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DisplaySiteWarpEffectIfRequired(bool showsAvatar)
		{
			await PlayerAvatarView.DisplaySiteWarpEffectIfRequired(showsAvatar);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowWarpEffect(bool showsAvatar)
		{
			await PlayerAvatarView.ShowWarpEffect(showsAvatar);
		}
	}
}
