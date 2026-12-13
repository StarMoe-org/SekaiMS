using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.SomeCharacterCommunication;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class NPCAvatarPresenter : global::System.IDisposable, ITalkCharacter
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass380_0
		{
			public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> allFixture;
		}

		private const float NAVMESH_ACCELERATION = 8f;

		private const float PLAYER_LOOK_COOL_TIME = 6f;

		private const float DECELERATION_DISTANCE = 0.3f;

		private const float PLAYER_LOOK_IK_DISTANCE = 1.5f;

		private const float INITIAL_TALK_DELAY_SECONDS = 5f;

		private const float AUTO_MOVE_IDLE_RETURN_GUARD_SECONDS = 0.5f;

		private float _autoMoveEnterTime;

		private const int CHARACTER_OVERLAP_TELEPORT_SEARCH_GRID_SIZE = 4;

		private const float TIMELINE_FIXTURE_SELECT_RATE = 0.85f;

		private const float TIMELINE_CANCEL_WAIT_TIMEOUT_SECONDS = 2f;

		private const int COMMON_SOME_CHARACTER_ON_COMMUNICATION_PERCENT = 50;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _timelineFixtureCandidates = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _normalFixtureCandidates = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		private global::UnityEngine.AI.NavMeshPath _nearFixtureReachabilityPath;

		private global::UnityEngine.AI.NavMeshPath _agentReachabilityPath;

		private float _elapsedTimeSinceInitialized;

		private const float POSITION_JUMP_LOG_THRESHOLD = 1f;

		private global::UnityEngine.Vector3 _lastFramePosition;

		private bool _hasLastFramePosition;

		private const float ROTATION_JUMP_LOG_THRESHOLD_DEGREES = 45f;

		private const float ROTATE_MOTION_SKIP_ANGLE_DEGREES = 5f;

		private const float ROTATE_DEGREES_PER_SECOND = 60f;

		private bool? _usesMaleRotateMotionCache;

		private static readonly string[] FemaleRotateMotionsRight = new string[3] { "mov_cw_normal_turn45_r", "mov_cw_normal_turn90_r", "mov_cw_normal_turn180_r" };

		private static readonly string[] FemaleRotateMotionsLeft = new string[3] { "mov_cw_normal_turn45_l", "mov_cw_normal_turn90_l", "mov_cw_normal_turn180_l" };

		private static readonly string[] MaleRotateMotionsRight = new string[3] { "mov_cm_normal_turn45_r", "mov_cm_normal_turn90_r", "mov_cm_normal_turn180_r" };

		private static readonly string[] MaleRotateMotionsLeft = new string[3] { "mov_cm_normal_turn45_l", "mov_cm_normal_turn90_l", "mov_cm_normal_turn180_l" };

		private float _lastFrameYRotation;

		private float _fixtureActionEndFacingY = float.NaN;

		private global::System.Threading.CancellationTokenSource _fixtureTimelineCts;

		private bool _isPathGenerated;

		private bool _isInitialized;

		private int _characterUnitId;

		private readonly global::System.Collections.Generic.HashSet<int> _tempFixtureIdSet = new global::System.Collections.Generic.HashSet<int>();

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup> _tempFixtureGroupsSet = new global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup>();

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> _tempFixtureCommonSet = new global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>();

		private float _currentCharacterOverlapTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> _tempFixtureList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private NPCAvatarView _collisionObject;

		private NPCAvatarModel _model = new NPCAvatarModel();

		private global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		private NPCAvatarEmoticonPresenter _currentNpcAvatarEmoticonPresenter;

		private global::System.Threading.CancellationTokenSource _moveAsyncCts = new global::System.Threading.CancellationTokenSource();

		private global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController _npcAvatarSomeCharacterCommunicationLuaController;

		private int _inlineTweetExpressionCharacterUnitId;

		private global::UnityEngine.GameObject _guestCentralTweetTransform;

		internal global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion _masterMysekaiCharacterTalkMotion;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private static readonly (float minIKTime, float maxIKTime) _rangeIKTime;

		private float _playerStackElapsedTime;

		private int _avoidanceCount;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _tempNearNpcList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private NPCHFSMController _hfsmController;

		private global::UnityEngine.Transform _freeLookIKTarget;

		private float _freePlayerLookIKCoolTime;

		private float _elapsedFreeLookIKTime;

		private bool _isFreeLookIKSuppressed;

		public ICollisionObject CollisionObject => _collisionObject;

		public NPCActionModel ActionModel => _hfsmController?.ActionModel;

		public NpcBehaviourEditorDebugData NpcAvatarDebugData => new NpcBehaviourEditorDebugData(null, _collisionObject, _model);

		public bool IsTweetExpressionLocked { get; private set; }

		public string CurrentObjectiveName => _hfsmController?.CurrentLowerState?.GetType().Name;

		public global::UnityEngine.Vector3 Back
		{
			get
			{
				global::UnityEngine.Vector3 forward = _collisionObject.transform.forward;
				return new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				};
			}
		}

		public NPCHFSMController HFSMController => _hfsmController;

		public NPCAvatarModel Model => _model;

		public MysekaiUniqueID UniqueID
		{
			get
			{
				if (_collisionObject == null)
				{
					return MysekaiUniqueID.InValid;
				}
				return _collisionObject.UniqueId;
			}
		}

		public string Name { get; private set; }

		public int CharacterUnitId => _characterUnitId;

		public NPCActionStateType CurrentStateType
		{
			get
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					return hfsmController.ActionModel?.CurrentStateType ?? NPCActionStateType.Idle;
				}
				return NPCActionStateType.Idle;
			}
		}

		public NPCActionStateType BeforeStateType
		{
			get
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					return hfsmController.ActionModel?.BeforeStateType ?? NPCActionStateType.Idle;
				}
				return NPCActionStateType.Idle;
			}
		}

		public NPCObjectiveType CurrentObjectiveType => NPCObjectiveType.Invalid;

		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent
		{
			get
			{
				if (!(_collisionObject != null))
				{
					return null;
				}
				return _collisionObject.NavMeshAgent;
			}
		}

		public global::Sekai.MysekaiSiteType CurrentSiteType => _model.AIModel.CurrentSiteType;

		public NPCAvatarAITalkData TalkData => _model.AIModel.AITalkData;

		public NPCAvatarAITalkData PrevAITalkData => _model.AIModel.PrevAITalkData;

		public int TweetId => _model.AIModel.TweetId;

		public global::Sekai.Mysekai.Timeline.ITimelineNPCView TimelineNpcCollisionObject => _collisionObject;

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				if (_collisionObject == null)
				{
					global::CP.LogUtility.LogError("CollisionObjectが何故かnullです");
					return global::UnityEngine.Vector3.zero;
				}
				return _collisionObject.transform.position;
			}
		}

		public FixtureController TargetFixture
		{
			get
			{
				return _hfsmController?.ActionModel?.TargetFixture;
			}
			set
			{
				_hfsmController?.ActionModel?.SetTargetFixture(value);
			}
		}

		public bool EnableTalk => _model.IsEnableTalk;

		public bool IsTalking => _model.AIModel.IsTalking;

		public global::Sekai.MysekaiSiteType TargetMoveSiteType => _model.TargetMoveSiteType;

		public bool IsVisible => _model.IsVisible;

		public bool IsInFixtureTimeline
		{
			get
			{
				return _model.IsInFixtureTimeline;
			}
			set
			{
				_model.IsInFixtureTimeline = value;
			}
		}

		public global::UnityEngine.Vector3? ReservedMovePosition { get; set; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiUniqueID> UnmovableFixtureList => (global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>)_model.UnmovableFixtureList;

		public bool IsTweeting => _model.IsTweeting;

		public global::UnityEngine.Transform HipTransform => _collisionObject.HipObject;

		private global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView TransformView => _collisionObject.TransformView;

		public float ElapsedTimeSinceInitialized => _elapsedTimeSinceInitialized;

		public bool IsEnableTalkIK { get; private set; }

		public string BirthDayLua => _model.BirthdayLua;

		public bool IsEntryStandby
		{
			get
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
					if (currentLowerState == null)
					{
						return false;
					}
					bool flag = currentLowerState is EntryStandbyLowerState;
					if (!flag)
					{
						return false;
					}
					EntryStandbyLowerState entryStandbyLowerState = currentLowerState as EntryStandbyLowerState;
					return flag;
				}
				return false;
			}
		}

		public FixtureController LastActionFixture
		{
			get
			{
				return _hfsmController?.ActionModel?.LastActionFixture;
			}
			set
			{
				_hfsmController?.ActionModel?.SetLastActionFixture(value);
			}
		}

		public void SetUpForMulti(int characterId, NPCAvatarView npcAvatarView, int visitCount)
		{
			_collisionObject = npcAvatarView;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterId) != null)
			{
				_masterMysekaiCharacterTalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkMotion(characterId);
				if (_masterMysekaiCharacterTalkMotion == null)
				{
					_masterMysekaiCharacterTalkMotion = CreateDummyTalkMotion(characterId);
				}
				_characterUnitId = characterId;
				Name = GetNameFromMaster(characterId);
				global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = _masterMysekaiCharacterTalkMotion;
				_model.Setup(_characterUnitId, pauseSeconds: masterMysekaiCharacterTalkMotion.PauseSeconds, updateInterval: masterMysekaiCharacterTalkMotion.ChangeMotionSeconds, talkCharacter: this, masterMysekaiCharacterTalkMotion: masterMysekaiCharacterTalkMotion, visitCount: visitCount);
				if (!MysekaiTutorialManager.IsTutorial)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId)
					{
						InitializeHFSM();
					}
					else
					{
						InitializeHFSMForGuest();
					}
				}
				else
				{
					InitializeHFSM();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.SetNpc(this);
				_model.SetTalkEnable(state: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TweetUI, OnReceiveTweetUI);
				_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
				_isInitialized = true;
				ResetMagicaBoneCloth();
			}
			else
			{
				int characterId2 = characterId;
				global::UnityEngine.Debug.LogError("指定されたキャラクターは存在しませんでした : CharacterId : " + characterId2 + "\u3000ダミーのマスターを作成します");
				_masterMysekaiCharacterTalkMotion = CreateDummyTalkMotion(characterId2);
			}
		}

		public bool IsInitialized()
		{
			if (!(_collisionObject == null))
			{
				if (!_collisionObject.Initialized)
				{
					return false;
				}
				if (!_isInitialized)
				{
					return false;
				}
				return _hfsmController != null;
			}
			return false;
		}

		public void ResetMagicaBoneCloth()
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.ResetMagicaBoneCloth();
			}
		}

		private void OnReceiveTweetUI(MysekaiEventDataBase obj)
		{
			TweetHUDEvent tweetEvent;
			if (obj != null)
			{
				tweetEvent = obj as TweetHUDEvent;
				if (obj is TweetHUDEvent)
				{
					TweetHUDEvent tweetHUDEvent = obj as TweetHUDEvent;
				}
			}
			else
			{
				tweetEvent = null;
			}
			if (tweetEvent != null)
			{
				NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
				if (aITalkData != null && !aITalkData.NPCAvatarCharacters.IsNullOrEmpty() && !_model.AIModel.AITalkData.NPCAvatarCharacters.All((NPCAvatarPresenter npc) =>
				{
					TweetHUDEvent tweetHUDEvent3 = tweetEvent;
					return npc._characterUnitId != tweetHUDEvent3.CharacterUnitId;
				}))
				{
					TweetHUDEvent tweetHUDEvent2 = tweetEvent;
					_model.SetIsTweeting(tweetHUDEvent2.State);
				}
			}
		}

		private global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion CreateDummyTalkMotion(int characterId)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = new global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion();
			masterMysekaiCharacterTalkMotion.id = 0;
			masterMysekaiCharacterTalkMotion.gameCharacterUnitId = characterId;
			masterMysekaiCharacterTalkMotion.walkMotion = null;
			masterMysekaiCharacterTalkMotion.idleMotion = null;
			masterMysekaiCharacterTalkMotion.runMotion = null;
			masterMysekaiCharacterTalkMotion.pauseMilliSeconds = 1;
			masterMysekaiCharacterTalkMotion.changeMotionMilliSeconds = 1;
			masterMysekaiCharacterTalkMotion.walkSpeed = 1f;
			masterMysekaiCharacterTalkMotion.runSpeed = 1f;
			masterMysekaiCharacterTalkMotion.runOccurRate = 1f;
			return masterMysekaiCharacterTalkMotion;
		}

		private string GetNameFromMaster(int characterUnitId)
		{
			global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterUnitId);
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId).FullName + masterGameCharacterUnit.unit;
		}

		public bool TryCancelCurrentObjective()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return false;
				}
				if (!hfsmController.TryCancel())
				{
					return false;
				}
				RestartAfterCancelAsync().Forget();
				return true;
			}
			return false;
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid RestartAfterCancelAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			if (!IsDisposed() && _hfsmController != null && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController.CurrentPhase == HFSMPhase.Inactive && !hfsmController.IsStoppedIntentionally && CurrentStateType != NPCActionStateType.Talk)
				{
					_hfsmController.Start();
				}
			}
		}

		public void EnterEntryStandby()
		{
			_hfsmController?.ForceTransitionToLower(new EntryStandbyLowerState(this, _model, null));
		}

		public NPCObjectivePlan TryDecideObjectivePlan()
		{
			return _hfsmController?.TryDecideObjectivePlan();
		}

		public void StartWithPlan(NPCObjectivePlan plan)
		{
			_hfsmController?.StartWithPlan(plan);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ForceCancelFixtureAction()
		{
			if (CurrentStateType == NPCActionStateType.FixtureAction || CurrentStateType == NPCActionStateType.FixtureActionIdle || CurrentStateType == NPCActionStateType.MainSomeNpcFixtureAction)
			{
				if (!TryCancelCurrentObjective())
				{
					_hfsmController?.ForceStopToInactive();
				}
				float waitStartTime = global::UnityEngine.Time.realtimeSinceStartup;
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList, (global::Sekai.Mysekai.Timeline.FixtureTimelineData data) => data.ActionPresenters.Contains(this)) && global::UnityEngine.Time.realtimeSinceStartup - waitStartTime < 2f);
			}
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
		}

		private bool IsEnabledCancelCondition()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				return actionModel.CurrentStateType != NPCActionStateType.Talk;
			}
			return true;
		}

		public void UpdateCurrentSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			_model.AIModel.UpdateCurrentSiteType(siteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcPlace(_characterUnitId, (int)siteType);
		}

		public void SetNavMesh(bool state)
		{
			if (!global::CP.GameObjectUtility.IsNull(_collisionObject) && !global::CP.GameObjectUtility.IsNull(_collisionObject.NavMeshAgent))
			{
				_collisionObject.NavMeshAgent.enabled = state;
			}
		}

		private NPCAvatarView SetupViewObject(int characterUnitId, int categoryId, global::UnityEngine.Transform parent)
		{
			return global::Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView(characterUnitId, categoryId, parent);
		}

		public void OnUpdate()
		{
			if (!_isInitialized || _collisionObject == null)
			{
				return;
			}
			NPCAvatarModel model = _model;
			if (!model.IsDisposed && model.IsVisible)
			{
				_elapsedTimeSinceInitialized += global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Vector3 position = Position;
				if (_hasLastFramePosition)
				{
				}
				global::UnityEngine.Transform viewTransform = GetViewTransform();
				float lastFrameYRotation;
				if (viewTransform is not null)
				{
					global::UnityEngine.Vector3 vector = viewTransform.rotation.eulerAngles;
					lastFrameYRotation = vector.y;
				}
				else
				{
					lastFrameYRotation = _lastFrameYRotation;
				}
				NPCAvatarView collisionObject = _collisionObject;
				_lastFrameYRotation = lastFrameYRotation;
				_lastFramePosition = position;
				_hasLastFramePosition = true;
				collisionObject.UpdateCollisionBox2D();
				_collisionObject.UpdateView();
				_hfsmController?.OnUpdate();
				HFSMInlineStateUpdate();
				NavMeshAgent.obstacleAvoidanceType = global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
				UpdateNpcDither();
				UpdateIK();
				bool flag = TryResetNavMesh();
				if (!TryCancelIfCharacterOverlap() && TrySomeCharacterCommunication() != NPCAvatarUpdateActionType.Executing)
				{
					TryGreeting();
				}
			}
		}

		private bool TryResetNavMesh()
		{
			if (!global::CP.GameObjectUtility.IsNull(_collisionObject))
			{
				if (global::CP.GameObjectUtility.IsNull(_collisionObject.NavMeshAgent))
				{
					return false;
				}
				if ((global::System.BitConverter.SingleToInt32Bits(NavMeshAgent.destination.x) & 0x7FFFFFFF) != 2139095040)
				{
					return false;
				}
				_collisionObject.SetNavMeshAgentActive(isActive: false);
				_collisionObject.SetNavMeshAgentActive(isActive: true);
				return true;
			}
			return false;
		}

		public void OnMultiPlayUpdate()
		{
			if (!_isInitialized || _collisionObject == null)
			{
				return;
			}
			NPCAvatarModel model = _model;
			if (!model.IsDisposed && model.IsVisible)
			{
				_collisionObject.UpdateCollisionBox2D();
				_collisionObject.UpdateView();
				if (!global::CP.GameObjectUtility.IsNull(NavMeshAgent))
				{
					NavMeshAgent.obstacleAvoidanceType = global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
				}
				UpdateNpcDither();
				UpdateIK();
			}
		}

		private bool TryCancelIfCharacterOverlap()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				if (_model.AIModel.IsOverPrioritySomeCharacter)
				{
					_currentCharacterOverlapTime = 0f;
					return false;
				}
				if (IsSomeCharacterTalkData())
				{
					_currentCharacterOverlapTime = 0f;
					return false;
				}
				if (!IsOverlapOtherNpc())
				{
					_currentCharacterOverlapTime = 0f;
					return false;
				}
				if (_currentCharacterOverlapTime < global::Sekai.ClientConfig.Mysekai.CharacterOverlapTime)
				{
					_currentCharacterOverlapTime += global::UnityEngine.Time.deltaTime;
					return false;
				}
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return false;
				}
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel != null)
				{
					NPCActionStateType currentStateType = actionModel.CurrentStateType;
					if ((uint)currentStateType > 20u)
					{
						_currentCharacterOverlapTime = 0f;
						return false;
					}
					if ((((1 << (int)currentStateType) & 3) | (int)((((uint)(1 << (int)currentStateType) >> 7) & 1) << 7) | (int)((((uint)(1 << (int)currentStateType) >> 20) & 1) << 20)) == 0)
					{
						_currentCharacterOverlapTime = 0f;
						return false;
					}
				}
				if (hfsmController.TryCancel())
				{
					_hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
					_currentCharacterOverlapTime = 0f;
					return true;
				}
				return false;
			}
			_currentCharacterOverlapTime = 0f;
			return false;
		}

		private bool IsOverlapOtherNpc()
		{
			float characterOverlapDistance = global::Sekai.ClientConfig.Mysekai.CharacterOverlapDistance;
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					NPCAvatarPresenter current = enumerator.Current;
					if (current != this)
					{
						global::UnityEngine.Vector3 position = Position;
						global::UnityEngine.Vector3 position2 = current.Position;
						if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < characterOverlapDistance)
						{
							num = 4;
							break;
						}
					}
				}
			}
			return flag && num == 4;
		}

		private bool IsUnrecruitableUpperPhase()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				if (hfsmController.CurrentPhase != HFSMPhase.Upper)
				{
					return false;
				}
				return !hfsmController.CanBeRecruited;
			}
			return false;
		}

		private bool IsGatheringForMultiCharacterAction()
		{
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData == null || aITalkData.NpcAvatarAITalkType != NPCAvatarAITalkType.CommunicationWhileDoingWait)
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return false;
				}
				if (hfsmController.CurrentPhase == HFSMPhase.Upper && !hfsmController.CanBeRecruited)
				{
					NPCAvatarAITalkData aITalkData2 = _model.AIModel.AITalkData;
					if (aITalkData2 != null && aITalkData2.NpcAvatarAITalkType == NPCAvatarAITalkType.CommonSomeCharacter)
					{
						return true;
					}
					NPCHFSMController hfsmController2 = _hfsmController;
					if (hfsmController2 != null)
					{
						NPCActionModel actionModel = hfsmController2.ActionModel;
						if (actionModel != null)
						{
							NPCAvatarAITalkData pendingTalkData = actionModel.PendingTalkData;
							if (pendingTalkData != null)
							{
								NPCAvatarAITalkType npcAvatarAITalkType = pendingTalkData.NpcAvatarAITalkType;
								NPCAvatarAITalkType? nPCAvatarAITalkType = null;
								nPCAvatarAITalkType = npcAvatarAITalkType;
								if ((long)(uint)nPCAvatarAITalkType.GetValueOrDefault() == 19L && nPCAvatarAITalkType.HasValue)
								{
									return true;
								}
							}
							hfsmController2 = _hfsmController;
							if (hfsmController2 == null)
							{
								return false;
							}
						}
						NPCActionModel actionModel2 = hfsmController2.ActionModel;
						if (actionModel2 != null)
						{
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> pendingRecruitedSubCharacters = actionModel2.PendingRecruitedSubCharacters;
							if (pendingRecruitedSubCharacters != null)
							{
								int count = pendingRecruitedSubCharacters.Count;
								int? num = null;
								num = count;
								if (num.HasValue && num.GetValueOrDefault() > 0)
								{
									return true;
								}
							}
						}
					}
				}
				return false;
			}
			return true;
		}

		private bool IsSomeCharacterTalkData()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState != null)
				{
					bool isMultiCharacterAction = currentLowerState.IsMultiCharacterAction;
					bool? flag = null;
					flag = isMultiCharacterAction;
					if (flag.HasValue && (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u)
					{
						return true;
					}
				}
			}
			if (IsGatheringForMultiCharacterAction())
			{
				return true;
			}
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData != null)
			{
				NPCAvatarAITalkType npcAvatarAITalkType = aITalkData.NpcAvatarAITalkType;
				return (npcAvatarAITalkType == NPCAvatarAITalkType.CommunicationWhileDoingWait) | (npcAvatarAITalkType == NPCAvatarAITalkType.MultipleCharacterFixture);
			}
			return false;
		}

		private NPCAvatarUpdateActionType TrySomeCharacterCommunication()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				if (!CanExecuteSomeCharacterCommunicationMain())
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				if (!NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(_tempNearNpcList, _characterUnitId))
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				int num = _tempNearNpcList.RemoveAll((NPCAvatarPresenter npc) =>
				{
					NPCHFSMController hfsmController = npc._hfsmController;
					return hfsmController == null || !hfsmController.CanBeRecruited;
				});
				int num2 = _tempNearNpcList.RemoveAll((NPCAvatarPresenter npc) =>
				{
					NPCActionModel actionModel = npc.ActionModel;
					return actionModel != null && actionModel.TalkReservation != null;
				});
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> tempNearNpcList = _tempNearNpcList;
				if (tempNearNpcList.Count == 0)
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				bool flag = tempNearNpcList.Any((NPCAvatarPresenter npc) => npc.IsValidSomeCharacterCommunicationTime());
				bool flag2 = NPCAvatarSomeCharacterCommunicationExecutor.IsAnyCharacterExecuting(_tempNearNpcList.ToArray());
				bool flag3 = _tempNearNpcList.All((NPCAvatarPresenter npc) => npc._characterUnitId > _characterUnitId && npc.GetViewTransform().gameObject.activeSelf);
				if (!flag)
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				if (!flag2)
				{
					if (!_tempNearNpcList.All((NPCAvatarPresenter npc) => npc._characterUnitId > _characterUnitId && npc.GetViewTransform().gameObject.activeSelf))
					{
						return NPCAvatarUpdateActionType.NotExecutable;
					}
					if (TryStartCommonSomeCharacterTalkOnCommunication())
					{
						return NPCAvatarUpdateActionType.Executing;
					}
				}
				if (!TryCancelCurrentObjective())
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				MainCommunicationLowerState mainCommunicationLowerState = new MainCommunicationLowerState(this, _model, null);
				mainCommunicationLowerState.SetSubCharacters(_tempNearNpcList);
				_hfsmController.ForceTransitionToLower(mainCommunicationLowerState);
				return NPCAvatarUpdateActionType.Executing;
			}
			return NPCAvatarUpdateActionType.Ignore;
		}

		private bool CanExecuteSomeCharacterCommunicationMain()
		{
			NPCAvatarAIModel aIModel = _model.AIModel;
			NPCAvatarInterruptData canInterruptTalkData = aIModel.CanInterruptTalkData;
			bool isOverPrioritySomeCharacter = aIModel.IsOverPrioritySomeCharacter;
			NPCObjectiveType nPCObjectiveType2;
			bool flag;
			if (canInterruptTalkData != null)
			{
				NPCObjectiveType npcObjectiveType = canInterruptTalkData.NpcObjectiveType;
				NPCObjectiveType? nPCObjectiveType = null;
				nPCObjectiveType = npcObjectiveType;
				bool hasValue = nPCObjectiveType.HasValue;
				nPCObjectiveType2 = nPCObjectiveType.GetValueOrDefault();
				flag = hasValue;
			}
			else
			{
				flag = false;
				nPCObjectiveType2 = NPCObjectiveType.Invalid;
			}
			NPCHFSMController hfsmController = _hfsmController;
			int num;
			if (hfsmController != null)
			{
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState != null && currentLowerState is MainCommunicationLowerState)
				{
					MainCommunicationLowerState mainCommunicationLowerState = currentLowerState as MainCommunicationLowerState;
					num = 1;
				}
				else
				{
					NPCLowerStateBase currentLowerState2 = hfsmController.CurrentLowerState;
					if (currentLowerState2 == null)
					{
						num = 0;
					}
					else
					{
						bool flag2 = currentLowerState2 is SubCommunicationLowerState;
						if (!flag2)
						{
							num = 0;
						}
						else
						{
							SubCommunicationLowerState subCommunicationLowerState = currentLowerState2 as SubCommunicationLowerState;
							num = (flag2 ? 1 : 0) & 1;
						}
					}
				}
			}
			else
			{
				num = 0;
			}
			bool flag3 = IsValidSomeCharacterCommunicationMainStateType();
			bool flag4 = IsValidSomeCharacterCommunicationTalkType();
			bool flag5 = IsValidSomeCharacterCommunicationEntryGate();
			float elapsedTimeSinceInitialized = _elapsedTimeSinceInitialized;
			bool flag6 = IsValidSomeCharacterCommunicationTime();
			if ((num | (((isOverPrioritySomeCharacter ? 1 : 0) & 1) | (((flag && (uint)(nPCObjectiveType2 + -7) < 2u) ? 1 : 0) & 1))) != 0 || !flag3 || !flag4 || !flag5 || !(elapsedTimeSinceInitialized >= 1f) || !flag6)
			{
				int frameCount = global::UnityEngine.Time.frameCount;
			}
			return (num | (((isOverPrioritySomeCharacter ? 1 : 0) & 1) | (((flag && (uint)(nPCObjectiveType2 + -7) < 2u) ? 1 : 0) & 1))) == 0 && flag3 && flag4 && flag5 && elapsedTimeSinceInitialized >= 1f && flag6;
		}

		public bool CanExecuteSomeCharacterCommunicationSub()
		{
			if (!_model.AIModel.IsOverPrioritySomeCharacter)
			{
				if (!IsValidSomeCharacterCommunicationSubStateType())
				{
					return false;
				}
				if (!IsValidSomeCharacterCommunicationTalkType())
				{
					return false;
				}
				if (!IsValidSomeCharacterCommunicationEntryGate())
				{
					return false;
				}
				if (!IsValidSomeCharacterCommunicationSubSingleFixture())
				{
					return false;
				}
				if (_elapsedTimeSinceInitialized < 1f)
				{
					return false;
				}
				return !IsChangingSite();
			}
			return false;
		}

		private bool IsChangingSite()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCUpperStateBase currentUpperState = hfsmController.CurrentUpperState;
				if (currentUpperState != null && currentUpperState is ChangeSiteUpperState)
				{
					ChangeSiteUpperState changeSiteUpperState = currentUpperState as ChangeSiteUpperState;
					return true;
				}
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState == null)
				{
					return false;
				}
				bool flag = currentLowerState is ChangeSiteLowerState;
				if (!flag)
				{
					return false;
				}
				ChangeSiteLowerState changeSiteLowerState = currentLowerState as ChangeSiteLowerState;
				return flag;
			}
			return false;
		}

		private bool IsValidSomeCharacterCommunicationMainStateType()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState != null)
				{
					bool flag = currentLowerState is SingleFixtureActionLowerState;
					if (flag && flag)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState2 = hfsmController.CurrentLowerState;
				if (currentLowerState2 != null)
				{
					bool flag2 = currentLowerState2 is MultiFixtureActionLowerState;
					if (flag2 && flag2)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState3 = hfsmController.CurrentLowerState;
				if (currentLowerState3 != null)
				{
					bool flag3 = currentLowerState3 is SubFixtureActionLowerState;
					if (flag3 && flag3)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState4 = hfsmController.CurrentLowerState;
				if (currentLowerState4 != null)
				{
					bool flag4 = currentLowerState4 is SubCommunicationLowerState;
					if (flag4)
					{
						if (hfsmController == null)
						{
							return !flag4;
						}
						if (flag4)
						{
							return !flag4;
						}
					}
				}
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				NPCActionStateType currentStateType = actionModel.CurrentStateType;
				if (currentStateType > NPCActionStateType.AutoMove)
				{
					if ((uint)(currentStateType + -5) >= 6u)
					{
						return false;
					}
					return ((37u >> (int)(currentStateType + -5)) & 1) != 0;
				}
				if ((uint)currentStateType >= 2u)
				{
					return false;
				}
				return true;
			}
			return true;
		}

		private bool IsValidSomeCharacterCommunicationSubStateType()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState != null)
				{
					bool flag = currentLowerState is SingleFixtureActionLowerState;
					if (flag && flag)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState2 = hfsmController.CurrentLowerState;
				if (currentLowerState2 != null)
				{
					bool flag2 = currentLowerState2 is MultiFixtureActionLowerState;
					if (flag2 && flag2)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState3 = hfsmController.CurrentLowerState;
				if (currentLowerState3 != null)
				{
					bool flag3 = currentLowerState3 is SubFixtureActionLowerState;
					if (flag3 && flag3)
					{
						return false;
					}
				}
				NPCLowerStateBase currentLowerState4 = hfsmController.CurrentLowerState;
				if (currentLowerState4 != null)
				{
					bool flag4 = currentLowerState4 is SubCommunicationLowerState;
					if (flag4)
					{
						if (hfsmController == null)
						{
							return !flag4;
						}
						if (flag4)
						{
							return !flag4;
						}
					}
				}
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				NPCActionStateType currentStateType = actionModel.CurrentStateType;
				if ((uint)currentStateType > 20u)
				{
					return false;
				}
				return ((1050275u >> (int)currentStateType) & 1) != 0;
			}
			return true;
		}

		private bool IsValidSomeCharacterCommunicationTalkType()
		{
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData != null)
			{
				NPCAvatarAITalkType npcAvatarAITalkType = aITalkData.NpcAvatarAITalkType;
				if ((uint)npcAvatarAITalkType <= 9u && (((((uint)(1 << (int)npcAvatarAITalkType) >> 1) & 3) << 1) | ((((uint)(1 << (int)npcAvatarAITalkType) >> 5) & 1) << 5) | ((((uint)(1 << (int)npcAvatarAITalkType) >> 8) & 3) << 8)) != 0)
				{
					return true;
				}
				return npcAvatarAITalkType == NPCAvatarAITalkType.RandomWalk;
			}
			return true;
		}

		private bool IsValidSomeCharacterCommunicationEntryGate()
		{
			NPCAvatarModel model = _model;
			NPCAvatarAITalkData aITalkData = model.AIModel.AITalkData;
			if (aITalkData != null)
			{
				if (aITalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.ImmediatelyFixture)
				{
					if (aITalkData.TargetFixture == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture())
					{
						return false;
					}
					model = _model;
				}
				NPCAvatarAITalkType npcAvatarAITalkType = model.AIModel.AITalkData.NpcAvatarAITalkType;
				if (npcAvatarAITalkType == NPCAvatarAITalkType.MultipleCharacterFixture)
				{
					return false;
				}
				return npcAvatarAITalkType != NPCAvatarAITalkType.EntrySite;
			}
			return true;
		}

		private bool IsValidSomeCharacterCommunicationSubSingleFixture()
		{
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData != null)
			{
				if (aITalkData.NpcAvatarAITalkType != NPCAvatarAITalkType.SingleCharacterFixture)
				{
					return true;
				}
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return true;
				}
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				NPCActionStateType currentStateType = actionModel.CurrentStateType;
				if ((uint)(currentStateType + -9) > 3u)
				{
					return true;
				}
				return (((currentStateType & NPCActionStateType.PhotoShot) + 7) & NPCActionStateType.PhotoShot) == NPCActionStateType.AutoMove;
			}
			return true;
		}

		private bool IsValidSomeCharacterCommunicationTime()
		{
			if (!(_model.LastSomeCharacterCommunicationTime <= global::UnityEngine.Time.time))
			{
				return false;
			}
			return _model.LastSomeCharacterCommunicationTime + global::Sekai.ClientConfig.Mysekai.CharacterCommunicationRefreshTime < global::UnityEngine.Time.time;
		}

		private void UpdateIK()
		{
			if (!_collisionObject.IsWaitMoveIK)
			{
				if (_freeLookIKTarget != null)
				{
					_elapsedFreeLookIKTime += global::UnityEngine.Time.deltaTime;
				}
				float freePlayerLookIKCoolTime = _freePlayerLookIKCoolTime;
				if (freePlayerLookIKCoolTime > 0f)
				{
					_freePlayerLookIKCoolTime = freePlayerLookIKCoolTime - global::UnityEngine.Time.deltaTime;
				}
				UpdateIKState();
			}
		}

		private void UpdateIKState()
		{
			if (IsValidIKState())
			{
				UpdateFreeLockOnIK();
			}
			else
			{
				SetIKEnabled(isOn: false);
			}
		}

		private bool IsValidIKState()
		{
			if (IsFixtureActionState())
			{
				return _collisionObject.IsEnabledIK;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				NPCActionStateType currentStateType = actionModel.CurrentStateType;
				if ((uint)currentStateType <= 20u)
				{
					return ((1050131u >> (int)currentStateType) & 1) != 0;
				}
				return false;
			}
			return true;
		}

		private bool IsFixtureActionState()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return false;
				}
				if (actionModel.CurrentStateType != NPCActionStateType.FixtureActionIdle)
				{
					if (actionModel.CurrentStateType == NPCActionStateType.FixtureAction)
					{
						return true;
					}
					if (actionModel.CurrentStateType == NPCActionStateType.SomeNpcFixtureAction)
					{
						return true;
					}
					if (actionModel.CurrentStateType == NPCActionStateType.MainSomeNpcFixtureAction)
					{
						return true;
					}
					return actionModel.CurrentStateType == NPCActionStateType.MainSomeNpcFixtureActionIdle;
				}
				return true;
			}
			return false;
		}

		private void UpdateFreeLockOnIK()
		{
			if (_collisionObject == null)
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel != null && actionModel.CurrentStateType == NPCActionStateType.Talk)
				{
					return;
				}
			}
			if (_isFreeLookIKSuppressed)
			{
				SetIKEnabled(isOn: false);
				return;
			}
			SetIKEnabled(isOn: true);
			NPCHFSMController hfsmController2 = _hfsmController;
			if (hfsmController2 != null)
			{
				NPCActionModel actionModel2 = hfsmController2.ActionModel;
				if (actionModel2 != null && actionModel2.CurrentStateType == NPCActionStateType.PhotoShot)
				{
					SetFreeLookIKTarget(null);
					return;
				}
			}
			bool flag = TrySetIKTargetPlayer();
			TryResetFreeLockOnIK();
			if (IsEnableFreeLockOnIK() && !SetIKTargetNpc())
			{
				SetIKTargetFixture();
			}
		}

		private bool IsEnableFreeLockOnIK()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.CutScene)
			{
				if (_freeLookIKTarget != null)
				{
					return false;
				}
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					NPCActionModel actionModel = hfsmController.ActionModel;
					if (actionModel == null)
					{
						return true;
					}
					if (actionModel.CurrentStateType == NPCActionStateType.SomeNpcFixtureAction)
					{
						return false;
					}
					if (actionModel.CurrentStateType == NPCActionStateType.SomeNpcFixtureActionIdle)
					{
						return false;
					}
					if (actionModel.CurrentStateType == NPCActionStateType.MainSomeNpcFixtureAction)
					{
						return false;
					}
					if (actionModel.CurrentStateType != NPCActionStateType.MainSomeNpcFixtureActionIdle)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void TryResetFreeLockOnIK()
		{
			if (_freeLookIKTarget == null || _model.AIModel.IsTalking)
			{
				return;
			}
			if (_freeLookIKTarget == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform())
			{
				global::UnityEngine.Vector3 position = Position;
				global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1.5f)
				{
					SetFreeLookIKTarget(null);
					_freePlayerLookIKCoolTime = 6f;
					return;
				}
				if (_elapsedFreeLookIKTime > _rangeIKTime.maxIKTime)
				{
					SetFreeLookIKTarget(null);
					_freePlayerLookIKCoolTime = 6f;
					return;
				}
			}
			if (!(_freeLookIKTarget != null) || !(_elapsedFreeLookIKTime > _rangeIKTime.maxIKTime))
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel != null && actionModel.CurrentStateType == NPCActionStateType.SomeCharacterCommunication && _freeLookIKTarget != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform())
				{
					return;
				}
			}
			if (!(_freeLookIKTarget != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform()))
			{
				SetFreeLookIKTarget(null);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeBrightnessAsync(float startBrightness, float endBrightness, float duration, global::System.Threading.CancellationToken ct)
		{
			await _collisionObject.ChangeMaterialBrightnessAsync(startBrightness, endBrightness, duration, ct);
		}

		private bool SetIKTargetFixture()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return false;
				}
				if (actionModel.CurrentStateType != NPCActionStateType.AutoMove)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> tempFixtureList = _tempFixtureList;
				int count = tempFixtureList.Count;
				tempFixtureList.Clear();
				if (count > 0)
				{
					tempFixtureList = _tempFixtureList;
				}
				GetFixtureTalkList(tempFixtureList);
				global::UnityEngine.Vector3 position = Position;
				global::UnityEngine.Transform iKTarget = _collisionObject.GetIKTarget();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator enumerator;
				if (iKTarget != null)
				{
					FixtureController fixtureController = FindFixtureAtSamePosition(_tempFixtureList, iKTarget.position);
					if (fixtureController == null)
					{
						enumerator = _tempFixtureList.GetEnumerator();
					}
					else
					{
						bool flag = _tempFixtureList.Remove(fixtureController);
						enumerator = _tempFixtureList.GetEnumerator();
					}
				}
				else
				{
					enumerator = _tempFixtureList.GetEnumerator();
				}
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Vector3 globalPosition = enumerator.Current.GlobalPosition;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return false;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private static FixtureController FindFixtureAtSamePosition(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureList, global::UnityEngine.Vector3 position)
		{
			foreach (FixtureController fixture in fixtureList)
			{
				global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
				if (!((globalPosition.z - position.z) * (globalPosition.z - position.z) + ((globalPosition.x - position.x) * (globalPosition.x - position.x) + (globalPosition.y - position.y) * (globalPosition.y - position.y)) < 9.9999994E-11f))
				{
					continue;
				}
				return fixture;
			}
			return null;
		}

		private bool TrySetIKTargetPlayer()
		{
			PlayerAvatarPresenter nearPlayer = GetNearPlayer();
			if (!(_freePlayerLookIKCoolTime > 0f))
			{
				if (!(_freeLookIKTarget == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform()))
				{
					if (!(_freeLookIKTarget != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform()))
					{
						return nearPlayer != null;
					}
					SetFreeLookIKTarget(nearPlayer?.GetViewTransform());
					return nearPlayer != null;
				}
				return nearPlayer != null;
			}
			return false;
		}

		private bool SetIKTargetNpc()
		{
			NPCAvatarPresenter nearNPC = GetNearNPC();
			SetFreeLookIKTarget(nearNPC?.GetViewTransform());
			return nearNPC != null;
		}

		private void GetFixtureTalkList(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> result)
		{
			_tempFixtureCommonSet.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(_tempFixtureCommonSet, _model.CharacterUnitId);
			global::System.Collections.Generic.HashSet<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon> tempFixtureCommonSet = _tempFixtureCommonSet;
			if (tempFixtureCommonSet.Count == 0)
			{
				return;
			}
			foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon item in tempFixtureCommonSet)
			{
				_tempFixtureGroupsSet.Clear();
				global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(_tempFixtureGroupsSet, item.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId);
				if (_tempFixtureGroupsSet.Count == 0)
				{
					continue;
				}
				_tempFixtureIdSet.Clear();
				foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup item2 in _tempFixtureGroupsSet)
				{
					bool flag = _tempFixtureIdSet.Add(item2.mysekaiFixtureId);
				}
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AnyExistsFixturesNonAlloc(_tempFixtureIdSet, CurrentSiteType))
				{
					continue;
				}
				foreach (global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup item3 in _tempFixtureGroupsSet)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixtures(result, item3.mysekaiFixtureId);
				}
			}
			_tempFixtureGroupsSet.Clear();
			_tempFixtureCommonSet.Clear();
			_tempFixtureIdSet.Clear();
		}

		private PlayerAvatarPresenter GetNearPlayer()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList;
			if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)list).Count != 0)
			{
				return list.Where((PlayerAvatarPresenter x) => x.IsVisible).Where((PlayerAvatarPresenter player) =>
				{
					global::UnityEngine.Vector3 position = player.GetViewTransform().position;
					global::UnityEngine.Vector3 position2 = _collisionObject.transform.position;
					return (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 1.5f;
				}).FirstOrDefault();
			}
			return null;
		}

		private NPCAvatarPresenter GetNearNPC()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator();
			float num = 1.5f;
			NPCAvatarPresenter result = null;
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (current != this)
					{
						global::UnityEngine.Vector3 position = _collisionObject.transform.position;
						global::UnityEngine.Vector3 position2 = current.Position;
						if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < num)
						{
							float num2 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
							result = current;
							num = num2;
						}
					}
				}
				return result;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void UpdateNpcDither()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance || _graphicsConfig == null)
			{
				return;
			}
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			if (!(viewCamera == null))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.CutScene)
				{
					_collisionObject.SetDitherAlpha(1f);
				}
				else if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
				{
					_collisionObject.UpdateDitherAlpha(viewCamera, _graphicsConfig);
				}
			}
		}

		private void UpdateStateMachine()
		{
			HFSMInlineStateUpdate();
		}

		private void HFSMInlineStateEnter(NPCActionStateType stateType)
		{
			switch (stateType)
			{
			case NPCActionStateType.Tweet:
				HFSMInlineTweetEnter();
				return;
			case NPCActionStateType.Talk:
				Stop();
				_model.AIModel.SetIsTalking(input: true);
				return;
			}
			NPCTweetUtility.ResetTweetExpression(_inlineTweetExpressionCharacterUnitId);
			_inlineTweetExpressionCharacterUnitId = 0;
			if ((uint)stateType > 20u)
			{
				return;
			}
			NPCHFSMController hfsmController;
			NPCLowerStateBase lowerState;
			switch (stateType)
			{
			case NPCActionStateType.Rotate:
				return;
			case NPCActionStateType.LockOn:
				return;
			case NPCActionStateType.Talk:
				return;
			case NPCActionStateType.Walk:
				return;
			case NPCActionStateType.MoveTarget:
				return;
			case NPCActionStateType.None:
				return;
			case NPCActionStateType.Tweet:
				return;
			case NPCActionStateType.FixtureAction:
				return;
			case NPCActionStateType.CutScene:
				return;
			case NPCActionStateType.MainSomeNpcFixtureAction:
				return;
			case NPCActionStateType.SomeNpcFixtureAction:
				return;
			case NPCActionStateType.SomeCharacterCommunication:
				ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.InProgress);
				Stop();
				PlaySomeCharacterCommunication();
				return;
			case NPCActionStateType.PhotoShot:
			{
				if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					return;
				}
				hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
					if (currentLowerState != null && currentLowerState is PhotoShotLowerState)
					{
						PhotoShotLowerState photoShotLowerState = currentLowerState as PhotoShotLowerState;
						return;
					}
				}
				NPCAvatarModel model = _model;
				if (model.IsInFixtureTimeline || hfsmController == null)
				{
					return;
				}
				lowerState = new PhotoShotLowerState(this, model, null);
				goto IL_02ff;
			}
			case NPCActionStateType.ChangeSite:
				if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					return;
				}
				hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return;
				}
				lowerState = new ChangeSiteLowerState(this, _model, null);
				goto IL_02ff;
			case NPCActionStateType.FixtureActionIdle:
			case NPCActionStateType.MainSomeNpcFixtureActionIdle:
			case NPCActionStateType.SomeNpcFixtureActionIdle:
				ChangeAnimation("mov_cw_normal_idle001", hasExitTime: false, 0.5f, 1f, playEndAnimation: false).Forget();
				return;
			case NPCActionStateType.Greeting:
				HFSMInlineGreetingEnter();
				return;
			case NPCActionStateType.Rest:
				Stop();
				return;
			case NPCActionStateType.AutoMove:
				{
					ResetFacial();
					return;
				}
				IL_02ff:
				hfsmController.ForceTransitionToLower(lowerState);
				return;
			}
			if (_model.EnableStopWhenIdleState)
			{
				Stop();
				if (IsOnNavMesh())
				{
					NavMeshAgent.destination = Position;
				}
			}
		}

		private void HFSMInlineStateExit(NPCActionStateType stateType, NPCActionStateType nextStateType)
		{
			if (stateType > NPCActionStateType.Talk)
			{
				if ((uint)(stateType + -9) <= 11u)
				{
					switch (stateType + -9)
					{
					case NPCActionStateType.Rotate:
						break;
					case NPCActionStateType.Talk:
						break;
					case NPCActionStateType.Walk:
						break;
					case NPCActionStateType.MoveTarget:
						break;
					case NPCActionStateType.Rest:
						break;
					case NPCActionStateType.Tweet:
						break;
					case NPCActionStateType.FixtureAction:
						EndSomeCharacterCommunicationOnLeaveCore(nextStateType == NPCActionStateType.Talk);
						break;
					case NPCActionStateType.LockOn:
					case NPCActionStateType.None:
					case NPCActionStateType.Greeting:
						SetNavMesh(state: true);
						break;
					case NPCActionStateType.AutoMove:
						NPCTweetUtility.HideTweet(this, _model);
						ResetFacial();
						HideEmoticonAsync().Forget();
						SetIKTarget(null);
						_model.AIModel.SetGreeting(isGreeting: false);
						_model.SetCompleteFirstTalk();
						break;
					default:
						NPCTweetUtility.HideTweet(this, _model);
						DestroyGuestCentralTweetTransform();
						break;
					}
				}
				return;
			}
			switch (stateType)
			{
			case NPCActionStateType.Talk:
				_model.AIModel.SetIsTalking(input: false);
				break;
			case NPCActionStateType.AutoMove:
				if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
				{
					ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true).Forget();
				}
				break;
			}
		}

		private static bool KeepsTweetExpression(NPCActionStateType stateType)
		{
			return (stateType == NPCActionStateType.Tweet) | (stateType == NPCActionStateType.Talk);
		}

		private void HFSMInlineTweetEnter()
		{
			NPCTweetUtility.ResetTweetExpression(_inlineTweetExpressionCharacterUnitId);
			_inlineTweetExpressionCharacterUnitId = 0;
			if (!TryShowGuestCentralTweet())
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = NPCTweetUtility.ShowTweet(this, _model);
				if (masterMysekaiCharacterTalkTweet == null)
				{
					return;
				}
				NPCTweetUtility.PlayTweetAnimation(this, masterMysekaiCharacterTalkTweet);
			}
			ApplyInlineCommonTalkTweetExpression();
		}

		private void ApplyInlineCommonTalkTweetExpression()
		{
			NPCAvatarAITalkData talkData = TalkData;
			if (talkData != null && talkData.NpcAvatarAITalkType == NPCAvatarAITalkType.CommonSomeCharacter)
			{
				_inlineTweetExpressionCharacterUnitId = NPCTweetUtility.ApplyCommonSomeCharacterTweetExpression(masterTweet: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(_model.AIModel.TweetId), masterTalk: TalkData.MasterMysekaiCharacterTalk);
			}
		}

		private void HFSMInlineTweetExit()
		{
			NPCTweetUtility.HideTweet(this, _model);
			DestroyGuestCentralTweetTransform();
		}

		private bool TryShowGuestCentralTweet()
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				if (!IsGuestCentralTweetTalkType())
				{
					return false;
				}
				if (_model.AIModel.TweetId == 0)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(_model.AIModel.TweetId);
				if (masterMysekaiCharacterTalkTweet == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = TalkData.NPCAvatarCharacters?.Where((NPCAvatarPresenter member) => member != null).ToList();
				if (list.IsNullOrEmpty())
				{
					return false;
				}
				DestroyGuestCentralTweetTransform();
				global::UnityEngine.Vector3 centerPosition = MysekaiTalkUtility.GetCenterPosition(list);
				_guestCentralTweetTransform = new global::UnityEngine.GameObject($"guest_tweet_transform tweet_id{_model.AIModel.TweetId}");
				_guestCentralTweetTransform.transform.position = centerPosition;
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(targetTransform: _guestCentralTweetTransform.transform, type: MysekaiEventType.TweetUI, characterUnitId: model.CharacterUnitId, content: masterMysekaiCharacterTalkTweet.text, state: true, siteType: _model.AIModel.CurrentSiteType));
				return true;
			}
			return false;
		}

		private bool IsGuestCentralTweetTalkType()
		{
			NPCAvatarAITalkData talkData = TalkData;
			if (talkData != null)
			{
				NPCAvatarAITalkType npcAvatarAITalkType = talkData.NpcAvatarAITalkType;
				NPCAvatarAITalkType? nPCAvatarAITalkType = null;
				nPCAvatarAITalkType = npcAvatarAITalkType;
				if (!nPCAvatarAITalkType.HasValue)
				{
					return false;
				}
				if (nPCAvatarAITalkType == NPCAvatarAITalkType.CommunicationWhileDoingWait)
				{
					return true;
				}
				if (nPCAvatarAITalkType == NPCAvatarAITalkType.CommonSomeCharacter)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		private void DestroyGuestCentralTweetTransform()
		{
			if (!(_guestCentralTweetTransform == null))
			{
				UnityEngine.Object.Destroy(_guestCentralTweetTransform);
				_guestCentralTweetTransform = null;
			}
		}

		private void HFSMInlineGreetingEnter()
		{
			_model.AIModel.SetTweetType(NPCAvatarTweetStateType.InProgress);
			Stop();
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting> allMysekaiGreeting = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiGreeting();
			if (allMysekaiGreeting != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting masterMysekaiCharacterTalkTweetGreeting = allMysekaiGreeting.Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting g) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk masterMysekaiCharacterTalkTweetWithoutRelatedTalk2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(g.mysekaiCharacterTalkTweetWithoutRelatedTalkId);
					if (masterMysekaiCharacterTalkTweetWithoutRelatedTalk2 == null)
					{
						return false;
					}
					NPCAvatarModel model = _model;
					return masterMysekaiCharacterTalkTweetWithoutRelatedTalk2.gameCharacterUnitId == model.CharacterUnitId;
				}).Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreeting g) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition masterMysekaiGreetingConditon = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGreetingConditon(g.mysekaiCharacterTalkTweetGreetingConditionId);
					if (masterMysekaiGreetingConditon == null)
					{
						return false;
					}
					NPCAvatarModel model = _model;
					string mysekaiCharacterTalkTweetGreetingConditionType = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionType;
					int visitCount = model.VisitCount;
					if (mysekaiCharacterTalkTweetGreetingConditionType == "mysekai_character_visit_count")
					{
						int mysekaiCharacterTalkTweetGreetingConditionValue = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue1;
						int mysekaiCharacterTalkTweetGreetingConditionValue2 = masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue2;
						if (mysekaiCharacterTalkTweetGreetingConditionValue2 == 0)
						{
							return mysekaiCharacterTalkTweetGreetingConditionValue <= visitCount;
						}
						return visitCount < mysekaiCharacterTalkTweetGreetingConditionValue2 && mysekaiCharacterTalkTweetGreetingConditionValue <= visitCount;
					}
					return mysekaiCharacterTalkTweetGreetingConditionType == "mysekai_phenomena_time_period" && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId == masterMysekaiGreetingConditon.mysekaiCharacterTalkTweetGreetingConditionValue1;
				}).RandomPick();
				if (masterMysekaiCharacterTalkTweetGreeting != null)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk masterMysekaiCharacterTalkTweetWithoutRelatedTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(masterMysekaiCharacterTalkTweetGreeting.mysekaiCharacterTalkTweetWithoutRelatedTalkId);
					if (masterMysekaiCharacterTalkTweetWithoutRelatedTalk != null)
					{
						_model.AIModel.SetTweetId(masterMysekaiCharacterTalkTweetWithoutRelatedTalk.mysekaiCharacterTalkTweetId);
					}
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = NPCTweetUtility.ShowTweet(this, _model);
			if (masterMysekaiCharacterTalkTweet != null)
			{
				NPCTweetUtility.PlayTweetAnimation(this, masterMysekaiCharacterTalkTweet);
			}
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				SetIKTarget(player.GetViewTransform());
				DoLookAtAsync(player.GetViewTransform().position, 1f).Forget();
			}
		}

		private void HFSMInlineStateUpdate()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController == null)
			{
				return;
			}
			NPCActionModel actionModel = hfsmController.ActionModel;
			if (actionModel == null || actionModel.CurrentStateType != NPCActionStateType.AutoMove || !global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			NPCHFSMController hfsmController2 = _hfsmController;
			if (hfsmController2 != null)
			{
				NPCActionModel actionModel2 = hfsmController2.ActionModel;
				if (actionModel2 != null && actionModel2.IsRotating)
				{
					return;
				}
			}
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = NavMeshAgent;
			if (navMeshAgent == null || !navMeshAgent.isOnNavMesh)
			{
				return;
			}
			string currentOriginalAnimationName = _collisionObject.CurrentOriginalAnimationName;
			if (string.IsNullOrEmpty(currentOriginalAnimationName))
			{
				return;
			}
			string currentMoveTypeMotionName = _model.GetCurrentMoveTypeMotionName();
			global::UnityEngine.Vector3 velocity = navMeshAgent.velocity;
			if (!((float)global::System.Math.Sqrt(velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y)) > 0.01f) || !(currentOriginalAnimationName != currentMoveTypeMotionName))
			{
				if (global::UnityEngine.Time.time - _autoMoveEnterTime > 0.5f)
				{
					global::UnityEngine.Vector3 velocity2 = navMeshAgent.velocity;
					if ((float)global::System.Math.Sqrt(velocity2.z * velocity2.z + (velocity2.x * velocity2.x + velocity2.y * velocity2.y)) < 0.01f && !currentOriginalAnimationName.Contains("idle"))
					{
						ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
					}
				}
			}
			else
			{
				ChangeAnimation(currentMoveTypeMotionName, hasExitTime: false, 0.5f, 1f, playEndAnimation: false).Forget();
			}
			if (navMeshAgent.obstacleAvoidanceType != global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance)
			{
				_collisionObject.LookAtNavMeshCorner(1.2f);
			}
		}

		public global::UnityEngine.Transform GetViewTransform()
		{
			if (_collisionObject == null)
			{
				return null;
			}
			return _collisionObject.transform;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarMoveResult> MoveToTargetAsync(global::System.Threading.CancellationToken destroyCancellationToken)
		{
			NPCAvatarMoveResult result;
			if (!destroyCancellationToken.IsCancellationRequested && NavMeshAgent.isOnNavMesh)
			{
				NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
				if (aITalkData != null)
				{
					float x = aITalkData.TargetPosition.x;
					float y = aITalkData.TargetPosition.y;
					float z = aITalkData.TargetPosition.z;
					global::UnityEngine.Vector3 destination = NavMeshAgent.destination;
					if (!((float)global::System.Math.Sqrt((z - destination.z) * (z - destination.z) + ((x - destination.x) * (x - destination.x) + (y - destination.y) * (y - destination.y))) < 0.01f))
					{
						_moveAsyncCts.SafeCancel();
						global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _moveAsyncCts);
						global::System.Threading.CancellationToken moveToken = _moveAsyncCts.Token;
						SetupMoveNavMesh();
						if (TryGeneratePath())
						{
							while (!IsDisposed() && _collisionObject.HasNextCorner())
							{
								if (moveToken.IsCancellationRequested)
								{
									result = NPCAvatarMoveResult.Canceled;
									return result;
								}
								MovePositionData nextPosition = _collisionObject.StepNextPosition();
								if (!destroyCancellationToken.IsCancellationRequested)
								{
									await MoveNextPosition(nextPosition, moveToken, destroyCancellationToken);
									if (((MovePositionData)nextPosition).DataType == MovePositionDataType.Rest)
									{
										ChangeState(NPCActionStateType.Rest);
										float pauseSeconds = _masterMysekaiCharacterTalkMotion.PauseSeconds;
										global::System.Threading.CancellationToken cancellationToken = moveToken;
										int millisecondsDelay;
										if (pauseSeconds == float.PositiveInfinity)
										{
											millisecondsDelay = 0;
										}
										else
										{
											float num = pauseSeconds;
											millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) * 1000;
										}
										await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
									}
									continue;
								}
								result = NPCAvatarMoveResult.Invalid;
								return result;
							}
							if (IsDisposed())
							{
								result = NPCAvatarMoveResult.Invalid;
								return result;
							}
							ChangeState(NPCActionStateType.Idle);
							result = NPCAvatarMoveResult.Success;
						}
						else
						{
							result = NPCAvatarMoveResult.NoneRoute;
						}
					}
					else
					{
						result = NPCAvatarMoveResult.AlreadyMovingToTarget;
					}
					return result;
				}
			}
			result = NPCAvatarMoveResult.Invalid;
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveNextPosition(MovePositionData nextPosition, global::System.Threading.CancellationToken moveStackCancellationToken, global::System.Threading.CancellationToken ct)
		{
			_model.AIModel.SetRecalcucatePathAndMove(isReCalcucatePathAndMove: false);
			ChangeState(NPCActionStateType.AutoMove);
			SetupMoveNavMesh();
			SetDestinationIfMoving(nextPosition);
			while (!moveStackCancellationToken.IsCancellationRequested && !ct.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
				if (_collisionObject == null)
				{
					break;
				}
				global::UnityEngine.Vector3 position = _collisionObject.transform.position;
				float x = ((MovePositionData)nextPosition).Position.x;
				float y = ((MovePositionData)nextPosition).Position.y;
				float z = ((MovePositionData)nextPosition).Position.z;
				if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.1f || !NavMeshAgent.isOnNavMesh)
				{
					break;
				}
				NavMeshAgent.autoBraking = NavMeshAgent.remainingDistance < 0.3f;
			}
		}

		private bool TryGeneratePath()
		{
			if (!global::CP.GameObjectUtility.IsNull(_collisionObject))
			{
				if (global::CP.GameObjectUtility.IsNull(_collisionObject.NavMeshAgent))
				{
					return false;
				}
				_collisionObject.ClearMovePositions();
				NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
				if (aITalkData == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = GeneratePath(aITalkData.TargetPosition);
				if (list.Count == 0)
				{
					return false;
				}
				global::UnityEngine.Vector3 position = _collisionObject.Position;
				global::UnityEngine.Vector3 position2 = _collisionObject.Position;
				global::UnityEngine.Vector3 position3 = _collisionObject.Position;
				list.Insert(0, new global::UnityEngine.Vector3
				{
					x = position.x,
					y = position2.y,
					z = position3.z
				});
				float distance = GetDistance(list);
				int num = UnityEngine.Random.Range(3, 5);
				double num4;
				if (!(distance / (float)num >= 0f))
				{
					if ((((double)(distance / (float)num) != global::System.Math.Truncate(distance / (float)num)) ? ((double)(distance / (float)num) - global::System.Math.Truncate(distance / (float)num)) : (((double)(distance / (float)num) == 0.0) ? ((double)(distance / (float)num)) : ((!((double)(distance / (float)num) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(distance / (float)num);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(distance / (float)num) + num2) : global::System.Math.Truncate(distance / (float)num));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)(distance / (float)num) + -0.5);
					}
				}
				else if ((((double)(distance / (float)num) != global::System.Math.Truncate(distance / (float)num)) ? ((double)(distance / (float)num) - global::System.Math.Truncate(distance / (float)num)) : (((double)(distance / (float)num) == 0.0) ? ((double)(distance / (float)num)) : ((!((double)(distance / (float)num) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(distance / (float)num);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(distance / (float)num) + num2) : global::System.Math.Truncate(distance / (float)num));
				}
				else
				{
					num4 = global::System.Math.Floor((double)(distance / (float)num) + 0.5);
				}
				int divisions;
				if (num4 == double.PositiveInfinity)
				{
					divisions = int.MinValue;
				}
				else
				{
					double num6 = num4;
					divisions = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
				}
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> candidatePositions = GetCandidatePositions(DividePath(list, divisions), GetViewTransform().forward);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData>();
				foreach (global::UnityEngine.Vector3 item in list)
				{
					MovePositionData movePositionData = default;
					list2.Add(new MovePositionData(MovePositionDataType.CheckPoint, item));
				}
				MovePositionData movePositionData2 = list2[1];
				foreach (global::UnityEngine.Vector3 item2 in candidatePositions)
				{
					global::UnityEngine.Vector3 position4 = Position;
					global::UnityEngine.Vector3 position5 = Position;
					if ((float)global::System.Math.Sqrt((position4.z - item2.z) * (position4.z - item2.z) + ((position4.x - item2.x) * (position4.x - item2.x) + (position4.y - item2.y) * (position4.y - item2.y))) > (float)global::System.Math.Sqrt((position5.z - movePositionData2.Position.z) * (position5.z - movePositionData2.Position.z) + ((position5.x - movePositionData2.Position.x) * (position5.x - movePositionData2.Position.x) + (position5.y - movePositionData2.Position.y) * (position5.y - movePositionData2.Position.y))))
					{
						MovePositionData movePositionData3 = default;
						list2.Add(new MovePositionData(MovePositionDataType.Rest, item2));
					}
				}
				_collisionObject.UpdateMovePositionList(list2);
				return true;
			}
			return false;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetCandidatePositions(global::System.Collections.Generic.List<global::UnityEngine.Vector3> currentPositions, global::UnityEngine.Vector3 forwardDirection)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3>.Enumerator enumerator = currentPositions.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Vector3 current = enumerator.Current;
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
					global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(0f, -45f, 0f) * forwardDirection;
					global::UnityEngine.Vector3 vector2 = global::UnityEngine.Quaternion.Euler(0f, 45f, 0f) * forwardDirection;
					float num = 0.2f;
					while (true)
					{
						if (IsNavigable(new global::UnityEngine.Vector3
						{
							x = current.x + vector.x * num,
							y = current.y + vector.y * num,
							z = current.z + vector.z * num
						}))
						{
							list2.Add(new global::UnityEngine.Vector3
							{
								x = current.x + vector.x * num,
								y = current.y + num * vector.y,
								z = current.z + num * vector.z
							});
						}
						if (IsNavigable(new global::UnityEngine.Vector3
						{
							x = current.x + vector2.x * num,
							y = current.y + vector2.y * num,
							z = current.z + vector2.z * num
						}))
						{
							list2.Add(new global::UnityEngine.Vector3
							{
								x = current.x + vector2.x * num,
								y = current.y + num * vector2.y,
								z = current.z + num * vector2.z
							});
						}
						if (!(num + 0.1f <= 0.5f))
						{
							break;
						}
						num += 0.1f;
					}
					if (list2.Count == 0)
					{
						list.Add(current);
					}
					list.Add(list2.RandomPick());
				}
				return list;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static bool IsNavigable(global::UnityEngine.Vector3 position)
		{
			if (global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, MysekaiConstants.TILE_SCALE, -1))
			{
				return ((global::UnityEngine.AI.NavMeshHit)hit).hit;
			}
			return false;
		}

		private float GetDistance(global::System.Collections.Generic.List<global::UnityEngine.Vector3> positions)
		{
			if (positions.Count + -1 >= 1)
			{
				int num = 0;
				float num2 = 0f;
				global::UnityEngine.Vector3 vector;
				global::UnityEngine.Vector3 vector2;
				global::UnityEngine.Vector3 vector3;
				global::UnityEngine.Vector3 vector4;
				while (true)
				{
					vector = positions[num];
					vector2 = positions[num];
					vector3 = positions[num + 1];
					vector4 = positions[num + 1];
					if (num + 1 >= positions.Count + -1)
					{
						break;
					}
					int num3 = num + 1;
					num2 += (float)global::System.Math.Sqrt((vector.x - vector3.x) * (vector.x - vector3.x) + 0f + (vector2.z - vector4.z) * (vector2.z - vector4.z));
					num = num3;
				}
				return num2 + (float)global::System.Math.Sqrt((vector.x - vector3.x) * (vector.x - vector3.x) + 0f + (vector2.z - vector4.z) * (vector2.z - vector4.z));
			}
			return 0f;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> DividePath(global::System.Collections.Generic.List<global::UnityEngine.Vector3> positions, int divisions)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>();
			float num4;
			if (positions.Count + -1 >= 1)
			{
				int num = 0;
				float num2 = 0f;
				global::UnityEngine.Vector3 vector;
				global::UnityEngine.Vector3 vector2;
				while (true)
				{
					vector = positions[num];
					vector2 = positions[num + 1];
					list2.Add((float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y))));
					if (num + 1 >= positions.Count + -1)
					{
						break;
					}
					int num3 = num + 1;
					num2 += (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
					num = num3;
				}
				num4 = num2 + (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
			}
			else
			{
				num4 = 0f;
			}
			if (divisions > 1)
			{
				int num5 = 1;
				while (true)
				{
					if (list2.Count >= 1)
					{
						int num6 = 0;
						float num7 = 0f;
						while (true)
						{
							float num8 = list2[num6];
							float num9 = list2[num6];
							if (!(num7 + num8 >= num4 / (float)divisions * (float)num5))
							{
								if (num6 + 1 >= list2.Count)
								{
									break;
								}
								num6++;
								num7 += num9;
								continue;
							}
							global::UnityEngine.Vector3 vector3 = positions[num6];
							global::UnityEngine.Vector3 vector4 = positions[num6 + 1];
							global::UnityEngine.Vector3 item = default;
							float x = vector3.x;
							float num15;
							if (!(0f > (num4 / (float)divisions * (float)num5 - num7) / num9))
							{
								float num10 = (num4 / (float)divisions * (float)num5 - num7) / num9;
								float num11 = 1f;
								float num12 = num10;
								uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
								uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
								num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
							}
							else
							{
								num15 = 0f;
							}
							item.x = x + num15 * (vector4.x - vector3.x);
							float y = vector3.y;
							float num21;
							if (!(0f > (num4 / (float)divisions * (float)num5 - num7) / num9))
							{
								float num16 = (num4 / (float)divisions * (float)num5 - num7) / num9;
								float num17 = 1f;
								float num18 = num16;
								uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
								uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
								num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
							}
							else
							{
								num21 = 0f;
							}
							item.y = y + num21 * (vector4.y - vector3.y);
							float z = vector3.z;
							float num27;
							if (!(0f > (num4 / (float)divisions * (float)num5 - num7) / num9))
							{
								float num22 = (num4 / (float)divisions * (float)num5 - num7) / num9;
								float num23 = 1f;
								float num24 = num22;
								uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
								uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
								num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
							}
							else
							{
								num27 = 0f;
							}
							item.z = z + num27 * (vector4.z - vector3.z);
							list.Add(item);
							break;
						}
					}
					if (num5 + 1 == divisions)
					{
						break;
					}
					num5++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> GeneratePath(global::UnityEngine.Vector3 target)
		{
			global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (_collisionObject.NavMeshAgent.CalculatePath(target, navMeshPath))
			{
				global::UnityEngine.Vector3[] corners = navMeshPath.corners;
				int num = corners.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(corners[(nint)num2]);
						int num4 = corners.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
				return list;
			}
			bool flag = global::UnityEngine.AI.NavMesh.SamplePosition(target, out var hit, 500f, -1);
			if (!_collisionObject.NavMeshAgent.CalculatePath(((global::UnityEngine.AI.NavMeshHit)hit).position, navMeshPath))
			{
				return list;
			}
			foreach (global::UnityEngine.Vector3 item in navMeshPath.corners.Skip(1))
			{
				list.Add(item);
			}
			return list;
		}

		private void SetDestinationIfMoving(MovePositionData target)
		{
			if (NavMeshAgent.isOnNavMesh && NavMeshAgent.enabled)
			{
				NavMeshAgent.SetDestination(target.Position);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeAnimation(string animName, bool hasExitTime, float animationBlendTime = 0.5f, float animationSpeed = 1f, bool playEndAnimation = true)
		{
			ActionModel?.IncrementAnimationChanging();
			try
			{
				if (_model == null)
				{
					throw new global::System.NullReferenceException();
				}
				await _collisionObject.ChangeAnimationAsync(0, animName, hasExitTime, null, animationSpeed, playEndAnimation, animationBlendTime);
			}
			finally
			{
				ActionModel?.DecrementAnimationChanging();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeAnimationWithSuffixAsync(string animName, bool hasExitTime, NPCAvatarMotioSuffixType type, float animationBlendTime = 0.5f, float animationSpeed = 1f, bool playEndAnimation = true)
		{
			if (_model == null)
			{
				throw new global::System.NullReferenceException();
			}
			await _collisionObject.ChangeAnimationWithSuffixAsync(0, animName, hasExitTime, type, null, animationSpeed, playEndAnimation, animationBlendTime);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimation(string animName, float animationSpeed = 1f, float animationBlendTime = 0.5f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _collisionObject.PlayAnimationAsync(animName, null, animationSpeed, animationBlendTime, ct);
		}

		public void ChangeState(NPCActionStateType stateType)
		{
			if (!_model.IsDisposed)
			{
				if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() && IsGuestLocalPerformanceInterrupted(stateType))
				{
					_hfsmController?.ForceStopToInactive();
				}
				NPCHFSMController hfsmController = _hfsmController;
				HFSMInlineStateExit((hfsmController != null) ? (hfsmController.ActionModel?.CurrentStateType ?? NPCActionStateType.Idle) : NPCActionStateType.Idle, stateType);
				UpdateCurrentStateType(stateType);
				HFSMInlineStateEnter(stateType);
				UpdateIKState();
			}
		}

		private bool IsGuestLocalPerformanceInterrupted(NPCActionStateType newStateType)
		{
			NPCHFSMController hfsmController = _hfsmController;
			bool flag;
			if (hfsmController == null)
			{
				flag = false;
				return newStateType != NPCActionStateType.PhotoShot && flag;
			}
			NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
			if (currentLowerState == null)
			{
				flag = false;
				return newStateType != NPCActionStateType.PhotoShot && flag;
			}
			if (currentLowerState is ChangeSiteLowerState)
			{
				ChangeSiteLowerState changeSiteLowerState = currentLowerState as ChangeSiteLowerState;
				return newStateType != NPCActionStateType.ChangeSite;
			}
			bool flag2 = currentLowerState is PhotoShotLowerState;
			if (!flag2)
			{
				flag = false;
				return newStateType != NPCActionStateType.PhotoShot && flag;
			}
			PhotoShotLowerState photoShotLowerState = currentLowerState as PhotoShotLowerState;
			flag = flag2;
			return newStateType != NPCActionStateType.PhotoShot && flag;
		}

		public void ChangeStateTypeOnly(NPCActionStateType stateType)
		{
			if (!_model.IsDisposed)
			{
				UpdateCurrentStateType(stateType);
				UpdateIKState();
			}
		}

		private void UpdateCurrentStateType(NPCActionStateType stateType)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController == null)
			{
				return;
			}
			NPCActionModel actionModel = hfsmController.ActionModel;
			if (actionModel == null)
			{
				return;
			}
			NPCActionStateType currentStateType = actionModel.CurrentStateType;
			actionModel.UpdateStateType(stateType);
			if (stateType == NPCActionStateType.AutoMove)
			{
				_autoMoveEnterTime = global::UnityEngine.Time.time;
			}
			if (currentStateType == _hfsmController.ActionModel.CurrentStateType)
			{
				return;
			}
			switch (currentStateType)
			{
			case NPCActionStateType.SomeCharacterCommunication:
				if (!IsInSomeCharacterCommunicationLowerState() && _npcAvatarSomeCharacterCommunicationLuaController != null)
				{
					EndSomeCharacterCommunicationOnLeaveCore(stateType == NPCActionStateType.Talk);
				}
				break;
			case NPCActionStateType.Talk:
				_model.AIModel.SetIsTalking(input: false);
				break;
			}
			if (ShouldRestoreNavMeshAgentOnLeave(currentStateType))
			{
				SetNavMesh(state: true);
			}
			if (_hfsmController.ActionModel.CurrentStateType == NPCActionStateType.AutoMove && HasAutoMoveIntent())
			{
				ChangeAnimation(_model.GetCurrentMoveTypeMotionName(), hasExitTime: true).Forget();
			}
			SendNPCStateChangesData();
			_hfsmController?.CurrentLowerState?.OnPresenterStateChanged(stateType);
		}

		public void StartNavMeshWalk(global::UnityEngine.Vector3 destination, NPCAvatarMoveSpeedType speedType = NPCAvatarMoveSpeedType.Walk)
		{
			SetupMoveNavMesh(speedType);
			ChangeState(NPCActionStateType.AutoMove);
			NavMeshAgent.SetDestination(destination);
		}

		private bool HasAutoMoveIntent()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				if (IsOnNavMesh())
				{
					return !NavMeshAgent.isStopped;
				}
				return false;
			}
			return true;
		}

		private void SendNPCStateChangesData()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
				if (!(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId != userId.ToString()) && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.IsSoloPlayer)
				{
					global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
					string userId2 = userId.ToString();
					NPCAvatarModel model = _model;
					NPCHFSMController hfsmController = _hfsmController;
					room.SendNPCStateChangesMessage(stateType: (hfsmController != null) ? (hfsmController.ActionModel?.CurrentStateType ?? NPCActionStateType.Idle) : NPCActionStateType.Idle, userId: userId2, characterId: model.CharacterUnitId);
				}
			}
		}

		public void ChangeState(NPCActionStateType stateType, global::System.Threading.CancellationToken objectiveCt)
		{
			if (!_model.IsDisposed)
			{
				ChangeState(stateType);
			}
		}

		public void ChangeEyePattern(string name)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.ChangeEyePattern(name);
			}
		}

		public void SetTweetExpressionLocked(bool isLocked)
		{
			IsTweetExpressionLocked = isLocked;
		}

		public void ChangeMouthState(bool state, global::CriWare.CriAtomExOutputAnalyzer analyzer = null)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.SetLipSyncEnabled(state, analyzer);
			}
		}

		public void ChangeLipSyncPattern(string name)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.ChangeLipSyncPattern(name);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowEmoticonAsync(string label, global::UnityEngine.Camera targetCamera = null, bool isPlaySE = true, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken), bool isSendMultiplay = true, bool useRootTransform = false)
		{
			global::System.Threading.CancellationToken token;
			if (ct == default(global::System.Threading.CancellationToken))
			{
				token = _cancellationTokenSource.Token;
			}
			else
			{
				using global::System.Threading.CancellationTokenSource cancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, _cancellationTokenSource.Token);
				token = cancellationTokenSource.Token;
			}
			_currentNpcAvatarEmoticonPresenter = new NPCAvatarEmoticonPresenter();
			if (isSendMultiplay && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcEmoticon(_characterUnitId, label, isHideEmoticon: false);
			}
			await _currentNpcAvatarEmoticonPresenter.ShowEmoticonAsync(label, _collisionObject, token, targetCamera, isPlaySE, useRootTransform);
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideEmoticonAsync(bool isSendMultiplay = true)
		{
			if (_currentNpcAvatarEmoticonPresenter != null)
			{
				if (isSendMultiplay && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNpcEmoticon(_characterUnitId, null, isHideEmoticon: true);
				}
				await _currentNpcAvatarEmoticonPresenter.HideEmoticon();
			}
		}

		private void InitializeHFSM()
		{
			_hfsmController = new NPCHFSMController(this, _model);
			_hfsmController.SetUpperStateFactory(CreateUpperState);
			_hfsmController.SetLowerStateFactory(CreateLowerState);
			if (MysekaiTutorialManager.IsTutorial)
			{
				SetupUpperStateWeights();
			}
			else
			{
				_hfsmController.SetObjectiveDecider(new NPCObjectiveDecider(this, _model));
			}
			NPCAvatarModel model = _model;
			model.AIModel.SetHFSMController(_hfsmController, this, model);
			if (MysekaiTutorialManager.IsTutorial)
			{
				TutorialWaitLowerState lowerState = new TutorialWaitLowerState(this, _model, null, 0);
				_hfsmController.ForceTransitionToLower(lowerState);
			}
			else
			{
				_hfsmController.Start();
			}
		}

		private void InitializeHFSMForGuest()
		{
			_hfsmController = new NPCHFSMController(this, _model);
			NPCHFSMController hfsmController = _hfsmController;
			hfsmController.SetDisplayOnly(isDisplayOnly: true);
			NPCAvatarModel model = _model;
			model.AIModel.SetHFSMController(hfsmController, this, model);
		}

		private NPCUpperStateBase CreateUpperState(NPCUpperStateType type)
		{
			if ((uint)type <= 6u)
			{
				switch (type)
				{
				case NPCUpperStateType.MoveToPosition:
					return new MoveToPositionUpperState(this, _model, Position);
				case NPCUpperStateType.Rest:
					return new RestUpperState(this, _model);
				case NPCUpperStateType.MoveToNPC:
				{
					NPCAvatarPresenter nPCAvatarPresenter = SelectTargetNPC();
					NPCAvatarModel model = _model;
					if (nPCAvatarPresenter == null)
					{
						return new RandomWalkUpperState(this, model);
					}
					return new MoveToNPCUpperState(this, model, nPCAvatarPresenter);
				}
				case NPCUpperStateType.MoveToPlayer:
				{
					PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
					bool flag = player?.PlayerAvatarView == null;
					NPCAvatarModel model = _model;
					if (flag)
					{
						return new RandomWalkUpperState(this, model);
					}
					return new MoveToPlayerUpperState(this, model, player.PlayerAvatarView.transform);
				}
				case NPCUpperStateType.MoveToFixture:
				{
					FixtureController fixtureController = SelectTargetFixture();
					if (fixtureController != null && fixtureController.TryReserve(this))
					{
						return new MoveToFixtureUpperState(actionPointPosition: GetFixtureActionPointPosition(fixtureController), presenter: this, model: _model, targetFixture: fixtureController);
					}
					break;
				}
				}
			}
			return new RandomWalkUpperState(this, _model);
		}

		private NPCLowerStateBase CreateLowerState(NPCUpperStateResult result)
		{
			if (MysekaiTutorialManager.IsTutorial && _model.AIModel.DefaultTutorialTalkId != 0)
			{
				global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(_model.AIModel.DefaultTutorialTalkId);
				if (masterMysekaiTutorialCharacterTalk != null)
				{
					NPCAvatarAITalkData talkData = NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(_model.AIModel, this, masterMysekaiTutorialCharacterTalk);
					_model.AIModel.ForceSetAITalkData(talkData);
				}
			}
			NPCUpperStateType stateType = result.StateType;
			if ((uint)stateType <= 7u)
			{
				return stateType switch
				{
					NPCUpperStateType.ChangeSite => new ChangeSiteLowerState(this, _model, result), 
					NPCUpperStateType.Rest => new RestLowerState(this, _model, result), 
					NPCUpperStateType.MoveToPlayer => new GreetingLowerState(this, _model, result), 
					NPCUpperStateType.MoveToFixture => CreateFixtureLowerState(result), 
					_ => new GeneralTalkLowerState(this, _model, result), 
				};
			}
			return new IdleLowerState(this, _model, result);
		}

		private NPCLowerStateBase CreateFixtureLowerState(NPCUpperStateResult result)
		{
			FixtureController targetFixture = result.TargetFixture;
			if (targetFixture != null)
			{
				NPCHFSMController hfsmController = _hfsmController;
				NPCAvatarAITalkData nPCAvatarAITalkData;
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk;
				if (hfsmController != null)
				{
					NPCActionModel actionModel = hfsmController.ActionModel;
					if (actionModel != null)
					{
						nPCAvatarAITalkData = actionModel.ConsumePendingTalkData();
						if (nPCAvatarAITalkData != null && nPCAvatarAITalkData.TargetFixture == targetFixture)
						{
							masterMysekaiCharacterTalk = nPCAvatarAITalkData.MasterMysekaiCharacterTalk;
							if (masterMysekaiCharacterTalk != null)
							{
								return CreateFixtureLowerStateFromTalkData(result, masterMysekaiCharacterTalk, nPCAvatarAITalkData);
							}
						}
					}
				}
				int num = LotteryFixtureTalkIdWithPriority(targetFixture.FixtureId);
				if (num != 0)
				{
					masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
					if (masterMysekaiCharacterTalk == null)
					{
						return new GeneralTalkLowerState(this, _model, result);
					}
					nPCAvatarAITalkData = null;
					return CreateFixtureLowerStateFromTalkData(result, masterMysekaiCharacterTalk, nPCAvatarAITalkData);
				}
				return new GeneralTalkLowerState(this, _model, result);
			}
			return new IdleLowerState(this, _model, result);
		}

		private NPCLowerStateBase CreateFixtureLowerStateFromTalkData(NPCUpperStateResult result, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				if (masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId != 0)
				{
					global::Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup mysekaiGameCharacterUnitGroup = masterTalk.GetMysekaiGameCharacterUnitGroup();
					if (mysekaiGameCharacterUnitGroup == null)
					{
						return new SingleFixtureActionLowerState(this, _model, result, masterTalk, talkData);
					}
					if (mysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds.Length < 2)
					{
						return new SingleFixtureActionLowerState(this, _model, result, masterTalk, talkData);
					}
					NPCHFSMController hfsmController = _hfsmController;
					if (hfsmController != null)
					{
						NPCActionModel actionModel = hfsmController.ActionModel;
						if (actionModel != null)
						{
							global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> pendingRecruitedSubCharacters = actionModel.PendingRecruitedSubCharacters;
							NPCTalkReservationPlan pendingReservationPlan = actionModel.PendingReservationPlan;
							if ((pendingRecruitedSubCharacters != null && pendingRecruitedSubCharacters.Count > 0) || (pendingReservationPlan != null && pendingReservationPlan.ReservedMembers.Count > 0))
							{
								return new MultiFixtureActionLowerState(this, _model, result, masterTalk, talkData);
							}
						}
					}
					if (talkData != null)
					{
						if (result == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (ValidateSubCharacters(talkData, null).Count > 0)
						{
							return new MultiFixtureActionLowerState(this, _model, result, masterTalk, talkData);
						}
					}
					else
					{
						int[] none0GameCharacterUnitIds = mysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
						int num = none0GameCharacterUnitIds.Length;
						if (num >= 1)
						{
							long num2 = 0L;
							uint num3 = (uint)num;
							while (true)
							{
								if ((uint)num2 >= num3)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								NPCAvatarModel model = _model;
								if (model == null)
								{
									throw new global::System.NullReferenceException();
								}
								int num4 = none0GameCharacterUnitIds[(nint)num2];
								if (num4 != model.CharacterUnitId)
								{
									NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(num4);
									if (nPCAvatarPresenter != null)
									{
										NPCAvatarAIModel aIModel = nPCAvatarPresenter._model.AIModel;
										NPCAvatarAIModel aIModel2 = _model.AIModel;
										if (aIModel.CurrentSiteType == aIModel2.CurrentSiteType)
										{
											NPCHFSMController hfsmController2 = nPCAvatarPresenter._hfsmController;
											if (hfsmController2 == null)
											{
												break;
											}
											NPCLowerStateBase currentLowerState = hfsmController2.CurrentLowerState;
											if (currentLowerState == null)
											{
												break;
											}
											bool flag = currentLowerState is SingleFixtureActionLowerState;
											if (!flag || !flag)
											{
												bool flag2 = currentLowerState is MultiFixtureActionLowerState;
												if (!flag2 || !flag2)
												{
													bool flag3 = currentLowerState is SubFixtureActionLowerState;
													if (!flag3 || !flag3)
													{
														break;
													}
												}
											}
										}
									}
								}
								int num5 = none0GameCharacterUnitIds.Length;
								if (num2 + 1L >= num5)
								{
									goto IL_05a8;
								}
								num2++;
								num3 = (uint)num5;
							}
							return new MultiFixtureActionLowerState(this, _model, result, masterTalk, talkData);
						}
					}
					goto IL_05a8;
				}
				if (!masterMysekaiCharacterTalkPreActionByTalkId.IsWaitWithCommunication)
				{
					return new SingleFixtureActionLowerState(this, _model, result, masterTalk, talkData);
				}
				return new CommunicationWhileDoingWaitLowerState(this, _model, result, masterTalk, talkData);
			}
			return new SingleFixtureActionLowerState(this, _model, result, masterTalk, talkData);
			IL_05a8:
			NPCHFSMController hfsmController3 = _hfsmController;
			if (hfsmController3 != null)
			{
				NPCActionModel actionModel2 = hfsmController3.ActionModel;
				if (actionModel2 == null)
				{
					return new GeneralTalkLowerState(this, _model, result);
				}
				actionModel2.DissolvePendingRecruitedSubCharacters("Multi成立不可");
				return new GeneralTalkLowerState(this, _model, result);
			}
			return new GeneralTalkLowerState(this, _model, result);
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> ValidateSubCharacters(NPCAvatarAITalkData talkData, FixtureController fixture)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			foreach (NPCAvatarPresenter nPCAvatarCharacter in talkData.NPCAvatarCharacters)
			{
				if (nPCAvatarCharacter == null)
				{
					continue;
				}
				NPCAvatarModel model = _model;
				if (nPCAvatarCharacter._characterUnitId == model.CharacterUnitId)
				{
					continue;
				}
				NPCAvatarAIModel aIModel = nPCAvatarCharacter._model.AIModel;
				NPCAvatarAIModel aIModel2 = model.AIModel;
				if (aIModel.CurrentSiteType != aIModel2.CurrentSiteType)
				{
					continue;
				}
				NPCHFSMController hfsmController = nPCAvatarCharacter._hfsmController;
				if (hfsmController != null)
				{
					NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
					if (currentLowerState != null)
					{
						bool flag = currentLowerState is SingleFixtureActionLowerState;
						if (flag && flag)
						{
							continue;
						}
						bool flag2 = currentLowerState is MultiFixtureActionLowerState;
						if (flag2 && flag2)
						{
							continue;
						}
						bool flag3 = currentLowerState is SubFixtureActionLowerState;
						if (flag3 && flag3)
						{
							continue;
						}
					}
				}
				list.Add(nPCAvatarCharacter);
			}
			return list;
		}

		private bool TryNoTweetMultiFixtureInterrupt()
		{
			if (IsValidSomeCharacterCommunicationMainStateType())
			{
				if (!NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(_tempNearNpcList, _characterUnitId))
				{
					return false;
				}
				if (_tempNearNpcList.FirstOrDefault((NPCAvatarPresenter npc) =>
				{
					NPCAvatarAIModel aIModel = npc._model.AIModel;
					NPCAvatarAIModel aIModel2 = _model.AIModel;
					if (aIModel.CurrentSiteType == aIModel2.CurrentSiteType)
					{
						NPCHFSMController hfsmController = npc._hfsmController;
						if (hfsmController != null)
						{
							NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
							if (currentLowerState != null)
							{
								bool flag = currentLowerState is SingleFixtureActionLowerState;
								if (flag && flag)
								{
									return false;
								}
							}
							NPCLowerStateBase currentLowerState2 = hfsmController.CurrentLowerState;
							if (currentLowerState2 != null)
							{
								bool flag2 = currentLowerState2 is MultiFixtureActionLowerState;
								if (flag2 && flag2)
								{
									return false;
								}
							}
							NPCLowerStateBase currentLowerState3 = hfsmController.CurrentLowerState;
							if (currentLowerState3 == null)
							{
								return true;
							}
							bool flag3 = currentLowerState3 is SubFixtureActionLowerState;
							if (!flag3)
							{
								return true;
							}
							SubFixtureActionLowerState subFixtureActionLowerState = currentLowerState3 as SubFixtureActionLowerState;
							return !flag3;
						}
						return true;
					}
					return false;
				}) == null)
				{
					return false;
				}
				if (UnityEngine.Random.value >= 0.5f)
				{
					return false;
				}
				if (!HasNoTweetMultiCharTimeline())
				{
					return false;
				}
				if (!TryCancelCurrentObjective())
				{
					return false;
				}
				MainCommunicationLowerState mainCommunicationLowerState = new MainCommunicationLowerState(this, _model, null);
				mainCommunicationLowerState.SetSubCharacters(_tempNearNpcList);
				_hfsmController.ForceTransitionToLower(mainCommunicationLowerState);
				return true;
			}
			return false;
		}

		private bool HasNoTweetMultiCharTimeline()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTogetherCommunication(_characterUnitId) != null;
		}

		private int LotteryFixtureTalkIdWithPriority(int fixtureId)
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiTalkData>();
			for (int num = 0; num < talkList.Count; num++)
			{
				MysekaiTalkData mysekaiTalkData = talkList[num];
				if (MysekaiTalkUtility.MatchesLotteryConditions(this, fixtureId, mysekaiTalkData))
				{
					list.Add(mysekaiTalkData);
				}
			}
			if (list.Count != 0)
			{
				MysekaiTalkData[] array = list.Where((MysekaiTalkData t) => !t.IsRead).ToArray();
				int num2 = array.Length;
				if (num2 == 0)
				{
					global::System.Func<global::Sekai.Mysekai.MysekaiTalkData, global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction> getPreAction = (MysekaiTalkData t) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(t.MysekaiMasterCharacterTalkId);
					array = list.Where((MysekaiTalkData t) =>
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction = getPreAction(t);
						if (masterMysekaiCharacterTalkPreAction == null)
						{
							return false;
						}
						return masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkTweetId != 0 && masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkFixtureTimelineGroupId != 0;
					}).ToArray();
					num2 = array.Length;
					if (num2 == 0)
					{
						MysekaiTalkData[] array2 = list.Where((MysekaiTalkData t) =>
						{
							global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreAction = getPreAction(t);
							return masterMysekaiCharacterTalkPreAction != null && masterMysekaiCharacterTalkPreAction.mysekaiCharacterTalkTweetId != 0;
						}).ToArray();
						int num3 = array2.Length;
						if (num3 != 0)
						{
							return array2[UnityEngine.Random.Range(0, num3)].MysekaiMasterCharacterTalkId;
						}
						return list[UnityEngine.Random.Range(0, list.Count)].MysekaiMasterCharacterTalkId;
					}
					return array[UnityEngine.Random.Range(0, num2)].MysekaiMasterCharacterTalkId;
				}
				return array[UnityEngine.Random.Range(0, num2)].MysekaiMasterCharacterTalkId;
			}
			return 0;
		}

		private void SetupUpperStateWeights()
		{
			_hfsmController.SetUpperStateWeight(NPCUpperStateType.RandomWalk, 5f);
			_hfsmController.SetUpperStateWeight(NPCUpperStateType.MoveToFixture, 5f);
			_hfsmController.SetUpperStateWeight(NPCUpperStateType.Rest, 2f);
		}

		private FixtureController SelectTargetFixture()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> timelineFixtureCandidates = _timelineFixtureCandidates;
			int count = timelineFixtureCandidates.Count;
			timelineFixtureCandidates.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> normalFixtureCandidates = _normalFixtureCandidates;
			int count2 = normalFixtureCandidates.Count;
			normalFixtureCandidates.Clear();
			foreach (FixtureController item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture())
			{
				if (!item.IsReserved && (item.ActionPoints == null || item.ActionPoints.Count < 1 || item.IsPlayableActionPoints()) && !IsOtherNPCUsingOrMovingToFixture(item) && item != _hfsmController?.ActionModel?.LastActionFixture)
				{
					if (HasTimelineTalkForFixture(item.FixtureId))
					{
						_timelineFixtureCandidates.Add(item);
					}
					else
					{
						_normalFixtureCandidates.Add(item);
					}
				}
			}
			FixtureController fixtureController;
			if (PicksTimelineFixtureFirst())
			{
				fixtureController = PickFirstReachableTimelineFixture();
				if (fixtureController == null)
				{
					return PickFirstReachableNormalFixture();
				}
			}
			else
			{
				fixtureController = PickFirstReachableNormalFixture();
				if (fixtureController == null)
				{
					return PickFirstReachableTimelineFixture();
				}
			}
			return fixtureController;
		}

		private bool PicksTimelineFixtureFirst()
		{
			if (_timelineFixtureCandidates.Count != 0)
			{
				if (_normalFixtureCandidates.Count != 0)
				{
					return UnityEngine.Random.value < 0.85f;
				}
				return true;
			}
			return false;
		}

		private FixtureController PickFirstReachableTimelineFixture()
		{
			ShuffleFixtures(_timelineFixtureCandidates);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> timelineFixtureCandidates = _timelineFixtureCandidates;
			int num = 0;
			while (num < timelineFixtureCandidates.Count)
			{
				if (!CanReachFixtureActionPoint(timelineFixtureCandidates[num]))
				{
					timelineFixtureCandidates = _timelineFixtureCandidates;
					num++;
					continue;
				}
				return _timelineFixtureCandidates[num];
			}
			return null;
		}

		private FixtureController PickFirstReachableNormalFixture()
		{
			ShuffleFixtures(_normalFixtureCandidates);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> normalFixtureCandidates = _normalFixtureCandidates;
			int num = 0;
			while (num < normalFixtureCandidates.Count)
			{
				if (!CanReachNearFixture(normalFixtureCandidates[num]))
				{
					normalFixtureCandidates = _normalFixtureCandidates;
					num++;
					continue;
				}
				return _normalFixtureCandidates[num];
			}
			return null;
		}

		private static void ShuffleFixtures(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures)
		{
			int num = fixtures.Count;
			if (num + -1 < 1)
			{
				return;
			}
			while (true)
			{
				int index = UnityEngine.Random.Range(0, num);
				FixtureController value = fixtures[index];
				FixtureController value2 = fixtures[num + -1];
				fixtures[num + -1] = value;
				fixtures[index] = value2;
				if (num + -1 <= 1)
				{
					break;
				}
				num += -1;
			}
		}

		public bool CanReachFixtureActionPoint(FixtureController fixture)
		{
			if (fixture != null)
			{
				if (fixture.ActionPoints != null)
				{
					if (fixture.ActionPoints.Count == 0)
					{
						return CanReachNearFixture(fixture);
					}
					global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> actionPoints = fixture.ActionPoints;
					int num = 0;
					int count;
					while (true)
					{
						count = actionPoints.Count;
						if (num >= count)
						{
							return false;
						}
						if (CanReachActionPoint(fixture.ActionPoints[num]))
						{
							break;
						}
						actionPoints = fixture.ActionPoints;
						num++;
					}
					return num < count;
				}
				return CanReachNearFixture(fixture);
			}
			return false;
		}

		public bool CanReachNearFixture(FixtureController fixture)
		{
			if (fixture != null)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(fixture.LocatedSiteType);
				if (site == null)
				{
					return false;
				}
				MysekaiSiteModel siteModel = site.SiteModel;
				if (siteModel == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
				global::UnityEngine.Vector3 sitePosition = siteModel.SitePosition;
				GetFixtureFootprintHalfExtents(fixture, out var halfExtentX, out var halfExtentZ);
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
				{
					x = globalPosition.x,
					y = sitePosition.y,
					z = globalPosition.z
				}, out var hit, (float)global::System.Math.Sqrt(halfExtentX * halfExtentX + halfExtentZ * halfExtentZ) + 0.8f, -1))
				{
					return false;
				}
				if (_nearFixtureReachabilityPath == null)
				{
					_nearFixtureReachabilityPath = new global::UnityEngine.AI.NavMeshPath();
				}
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = NavMeshAgent;
				if (navMeshAgent == null)
				{
					return false;
				}
				if (!navMeshAgent.isActiveAndEnabled)
				{
					return false;
				}
				if (!navMeshAgent.isOnNavMesh)
				{
					return false;
				}
				if (!navMeshAgent.CalculatePath(((global::UnityEngine.AI.NavMeshHit)hit).position, _nearFixtureReachabilityPath))
				{
					return false;
				}
				global::UnityEngine.Vector3[] corners = _nearFixtureReachabilityPath.corners;
				int num = corners.Length;
				if (num == 0)
				{
					return false;
				}
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return GetHorizontalDistanceToFixtureFootprint(fixture, corners[num + -1]) <= 0.8f;
			}
			return false;
		}

		private float GetHorizontalDistanceToFixtureFootprint(FixtureController fixture, global::UnityEngine.Vector3 position)
		{
			GetFixtureFootprintHalfExtents(fixture, out var halfExtentX, out var halfExtentZ);
			global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
			float num = global::System.Math.Abs(position.x - globalPosition.x) - halfExtentX;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			float num7 = global::System.Math.Abs(position.x - globalPosition.x) - halfExtentX;
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float num12 = num6 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9))))));
			float num13 = global::System.Math.Abs(position.z - globalPosition.z) - halfExtentZ;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			float num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
			float num19 = global::System.Math.Abs(position.z - globalPosition.z) - halfExtentZ;
			float num20 = 0f;
			float num21 = num19;
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			return (float)global::System.Math.Sqrt(num12 + num18 * ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 > num20)) ? num20 : num21)))))));
		}

		private float GetFixtureFootprintRadius(FixtureController fixture)
		{
			GetFixtureFootprintHalfExtents(fixture, out var halfExtentX, out var halfExtentZ);
			return (float)global::System.Math.Sqrt(halfExtentX * halfExtentX + halfExtentZ * halfExtentZ);
		}

		private void GetFixtureFootprintHalfExtents(FixtureController fixture, out float halfExtentX, out float halfExtentZ)
		{
			global::UnityEngine.Vector3Int currentGridSize = fixture.CurrentGridSize;
			halfExtentX = MysekaiConstants.TILE_SIZE.x * (float)currentGridSize.x * 0.5f;
			halfExtentZ = MysekaiConstants.TILE_SIZE.z * (float)currentGridSize.z * 0.5f;
		}

		public bool CanReachAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData)
		{
			if (talkData != null)
			{
				return CanReachAssignedActionPoint(fixture, talkData, talkData.FixtureNpcActionLocateDataList != null);
			}
			return CanReachAssignedActionPoint(fixture, null, approachesActionPoint: false);
		}

		private bool ApproachesActionPointForTalk(NPCAvatarAITalkData talkData)
		{
			if (talkData != null)
			{
				return talkData.FixtureNpcActionLocateDataList != null;
			}
			return false;
		}

		public bool CanReachAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData, bool approachesActionPoint)
		{
			if (fixture != null)
			{
				if (approachesActionPoint)
				{
					if (fixture.ActionPoints == null)
					{
						return CanReachNearFixture(fixture);
					}
					if (fixture.ActionPoints.Count == 0)
					{
						return CanReachNearFixture(fixture);
					}
					FixtureAttachPoint fixtureAttachPoint = FindAssignedActionPoint(fixture, talkData);
					if (fixtureAttachPoint == null)
					{
						fixtureAttachPoint = fixture.ActionPoints[0];
					}
					return CanReachActionPoint(fixtureAttachPoint);
				}
				return CanReachNearFixture(fixture);
			}
			return false;
		}

		private FixtureAttachPoint FindAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData)
		{
			if (talkData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = talkData.FixtureNpcActionLocateDataList;
				if (fixtureNpcActionLocateDataList != null && fixture.ActionPoints != null && fixtureNpcActionLocateDataList.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList[num];
						if (_characterUnitId != fixtureNpcActionLocateData.gameCharacterUnitId)
						{
							if (num + 1 >= fixtureNpcActionLocateDataList.Count)
							{
								break;
							}
							num++;
							continue;
						}
						if ((uint)fixtureNpcActionLocateData.index >> 31 << 31 != 0 || fixture.ActionPoints.Count <= fixtureNpcActionLocateData.index)
						{
							break;
						}
						return fixture.ActionPoints[fixtureNpcActionLocateData.index];
					}
				}
			}
			return null;
		}

		private bool CanReachActionPoint(FixtureAttachPoint actionPoint)
		{
			if (actionPoint != null)
			{
				if (actionPoint.StartLoc == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 position = actionPoint.StartLoc.transform.position;
				if (global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, 0.5f, -1))
				{
					position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
				}
				return CanAgentReach(position);
			}
			return false;
		}

		private bool CanAgentReach(global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = NavMeshAgent;
			if (!(navMeshAgent == null))
			{
				if (!navMeshAgent.isActiveAndEnabled)
				{
					return false;
				}
				if (!navMeshAgent.isOnNavMesh)
				{
					return false;
				}
				global::UnityEngine.AI.NavMeshPath agentReachabilityPath = _agentReachabilityPath;
				if (agentReachabilityPath == null)
				{
					_agentReachabilityPath = new global::UnityEngine.AI.NavMeshPath();
					agentReachabilityPath = _agentReachabilityPath;
				}
				if (!navMeshAgent.CalculatePath(targetPosition, agentReachabilityPath))
				{
					return false;
				}
				return _agentReachabilityPath.status == global::UnityEngine.AI.NavMeshPathStatus.PathComplete;
			}
			return false;
		}

		private bool IsOtherNPCUsingOrMovingToFixture(FixtureController fixture)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					NPCAvatarPresenter current = enumerator.Current;
					if (current == this || current._hfsmController?.ActionModel?.TargetFixture != fixture)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private bool HasTimelineTalkForFixture(int fixtureId)
		{
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiTalkData> talkList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList;
			int num = 0;
			int count;
			while (true)
			{
				count = talkList.Count;
				if (num >= count)
				{
					break;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = talkList[num].MasterMysekaiCharacterTalk;
				if (masterMysekaiCharacterTalk != null)
				{
					global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition> mysekaiCharacterTalkConditions = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions();
					if (mysekaiCharacterTalkConditions != null && mysekaiCharacterTalkConditions.Count() >= 1)
					{
						int num2 = 0;
						while (true)
						{
							global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = mysekaiCharacterTalkConditions.ElementAt(num2);
							if (masterMysekaiCharacterTalkCondition.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id && masterMysekaiCharacterTalkCondition.mysekaiCharacterTalkConditionTypeValue == fixtureId)
							{
								global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterMysekaiCharacterTalk.id);
								if (masterMysekaiCharacterTalkPreActionByTalkId == null || masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId == 0)
								{
									break;
								}
								return num < count;
							}
							if (num2 + 1 >= mysekaiCharacterTalkConditions.Count())
							{
								break;
							}
							num2++;
						}
					}
				}
				num++;
			}
			return num < count;
		}

		private global::UnityEngine.Vector3? GetFixtureActionPointPosition(FixtureController fixture)
		{
			int num = LotteryFixtureTalkIdWithPriority(fixture.FixtureId);
			if (num != 0)
			{
				NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(_model.AIModel, num, this, fixture);
				if (nPCAvatarAITalkData != null)
				{
					NPCHFSMController hfsmController = _hfsmController;
					if (hfsmController == null)
					{
						return GetActionPointPositionFromTalkData(fixture, nPCAvatarAITalkData);
					}
					NPCActionModel actionModel = hfsmController.ActionModel;
					if (actionModel == null)
					{
						return GetActionPointPositionFromTalkData(fixture, nPCAvatarAITalkData);
					}
					actionModel.SetPendingTalkData(nPCAvatarAITalkData);
					return GetActionPointPositionFromTalkData(fixture, nPCAvatarAITalkData);
				}
				return GetActionPointPositionFromTalkData(fixture, nPCAvatarAITalkData);
			}
			return null;
		}

		internal global::UnityEngine.Vector3? GetActionPointPositionFromTalkData(FixtureController fixture, NPCAvatarAITalkData talkData)
		{
			FixtureAttachPoint fixtureAttachPoint = ResolveActionPointFromTalkData(fixture, talkData);
			global::UnityEngine.Vector3? vector;
			if (fixtureAttachPoint != null)
			{
				global::UnityEngine.Vector3 value = ((!global::UnityEngine.AI.NavMesh.SamplePosition(fixtureAttachPoint.StartLoc.transform.position, out var hit, 0.5f, -1)) ? fixture.GlobalPosition : ((global::UnityEngine.AI.NavMeshHit)hit).position);
				vector = null;
				vector = value;
			}
			else
			{
				vector = null;
			}
			return vector;
		}

		internal bool TryGetActionPointStartLocRotationY(FixtureController fixture, NPCAvatarAITalkData talkData, out float rotationY)
		{
			rotationY = 0f;
			FixtureAttachPoint fixtureAttachPoint = ResolveActionPointFromTalkData(fixture, talkData);
			if (fixtureAttachPoint != null)
			{
				rotationY = fixtureAttachPoint.StartLoc.transform.eulerAngles.y;
			}
			return fixtureAttachPoint != null;
		}

		private FixtureAttachPoint ResolveActionPointFromTalkData(FixtureController fixture, NPCAvatarAITalkData talkData)
		{
			if (fixture != null)
			{
				if (fixture.ActionPoints == null)
				{
					return null;
				}
				int count = fixture.ActionPoints.Count;
				if (talkData == null)
				{
					return null;
				}
				if (count == 0)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = talkData.FixtureNpcActionLocateDataList;
				if (fixtureNpcActionLocateDataList == null)
				{
					return null;
				}
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData d) => _model.CharacterUnitId == d.gameCharacterUnitId);
				if (fixtureNpcActionLocateData.gameCharacterUnitId != 0)
				{
					if (fixture.ActionPoints.Count <= fixtureNpcActionLocateData.index)
					{
						return fixture.ActionPoints[0];
					}
					return fixture.ActionPoints[fixtureNpcActionLocateData.index];
				}
				return fixture.ActionPoints[0];
			}
			return null;
		}

		private NPCAvatarPresenter SelectTargetNPC()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList;
			NPCAvatarPresenter nPCAvatarPresenter;
			if (nPCList.Count >= 2)
			{
				int num = 0;
				int num2 = 0;
				nPCAvatarPresenter = null;
				while (true)
				{
					NPCAvatarPresenter nPCAvatarPresenter2 = nPCList[num];
					if (nPCAvatarPresenter2 != this)
					{
						int num3 = UnityEngine.Random.Range(0, num2 + 1);
						int num4 = num2 + 1;
						nPCAvatarPresenter = ((num3 != 0) ? nPCAvatarPresenter : nPCAvatarPresenter2);
						num2 = num4;
					}
					if (num + 1 >= nPCList.Count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				nPCAvatarPresenter = null;
			}
			return nPCAvatarPresenter;
		}

		public void OnReservedFixtureDestroyed(FixtureController fixture)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController == null)
			{
				return;
			}
			NPCActionModel actionModel = hfsmController.ActionModel;
			if (actionModel != null && actionModel.TargetFixture == fixture)
			{
				actionModel.SetTargetFixture(null);
				hfsmController = _hfsmController;
				if (hfsmController == null)
				{
					return;
				}
			}
			NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
			if (currentLowerState != null)
			{
				bool flag = currentLowerState is TutorialWaitLowerState;
				if (!flag)
				{
					hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
				}
				else if (!flag)
				{
					hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
				}
			}
			else
			{
				hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
			}
		}

		public void Dispose()
		{
			_model.Dispose();
			EndSomeCharacterCommunication();
			_hfsmController?.Stop();
			_hfsmController = null;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> timelineFixtureCandidates = _timelineFixtureCandidates;
			int count = timelineFixtureCandidates.Count;
			timelineFixtureCandidates.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> normalFixtureCandidates = _normalFixtureCandidates;
			int count2 = normalFixtureCandidates.Count;
			normalFixtureCandidates.Clear();
			if (_collisionObject != null)
			{
				_collisionObject.Dispose();
				_collisionObject = null;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _moveAsyncCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TweetUI, OnReceiveTweetUI);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.AddRemoveTarget(_collisionObject);
			global::Sekai.Utility.AvatarUtility.DisposeNPCAvatarAssetBundle(_characterUnitId);
		}

		public void ResetFacial()
		{
			IsTweetExpressionLocked = false;
			ChangeLipSyncPattern(NPCAvatarDefaultFacialDataStore.FindBy(_characterUnitId).MouthPatternName);
			ChangeEyePattern(NPCAvatarDefaultFacialDataStore.FindBy(_characterUnitId).EyePatternName);
		}

		public void SetSiteChangeObjective(NPCAvatarPresenter npc)
		{
			_model.AIModel.SetSiteChangeObjective(npc);
		}

		public void ForceUpdateObjective()
		{
		}

		public void TutorialResetMoveRest()
		{
			_model.ResetMoveRestFlag();
		}

		public void ForceUpdateCutSceneObjective()
		{
			_model.AIModel.ForceUpdateCutSceneObjective();
		}

		public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			_model.AIModel.ForceUpdateObjectiveByImmediatelyFixtureTimeline(timelineAssetBundleName, timelineAssetName, fixtureUId, mainCharacter, npcAvatarPresenters, fixtureNpcActionLocateDataList);
		}

		public void ForceUpdateBirthdayWaitTalk()
		{
			_model.AIModel.UpdateObjectiveBirthdayParty(this);
		}

		public void PauseForEdit()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				ChangeState(NPCActionStateType.Idle);
				Stop();
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null)
				{
					hfsmController.Stop();
					_hfsmController?.ActionModel?.SetSkipNextRest(skip: false);
				}
			}
		}

		public void ResumeFromEdit()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				NPCHFSMController hfsmController = _hfsmController;
				if (hfsmController != null && hfsmController.IsStoppedIntentionally)
				{
					hfsmController.RestartWithRest();
				}
			}
		}

		public void HideAndCancelObjective()
		{
			_model.SetVisible(state: false);
			_collisionObject.Hide();
			TryCancelCurrentObjective();
		}

		public void Hide()
		{
			_model.SetVisible(state: false);
			_collisionObject.Hide();
		}

		public void Show()
		{
			_model.SetVisible(state: true);
			_collisionObject.Show();
			if (_collisionObject.Initialized)
			{
				if (IsNeedTeleportCurrentPosition())
				{
					TeleportToNearestMovablePosition();
				}
				if (MysekaiTutorialManager.IsTutorial)
				{
					TryTeleportToNearestCharacterPosition();
				}
			}
		}

		private void TryTeleportToNearestCharacterPosition()
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => npc._characterUnitId != _characterUnitId))
			{
				global::UnityEngine.Vector3 position = item.GetViewTransform().position;
				global::UnityEngine.Vector3 position2 = _collisionObject.Position;
				float radius = NavMeshAgent.radius;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < radius + radius)
				{
					TeleportToNearestMovablePositionWithoutOverlap();
				}
			}
		}

		public void ShowEditor()
		{
			_model.SetVisible(state: true);
			if (!global::CP.GameObjectUtility.IsNull(_collisionObject))
			{
				_collisionObject.ShowEditor();
			}
		}

		private bool IsNeedTeleportCurrentPosition()
		{
			MysekaiSiteModel siteModel;
			GridPosition gridPosition;
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.NPCAvatarPresenter> enumerator;
			bool flag;
			global::System.Exception ex2;
			int num;
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
				if (site != null)
				{
					siteModel = site.SiteModel;
					global::UnityEngine.Vector3 position = _collisionObject.Position;
					global::UnityEngine.Vector3 sitePosition = siteModel.SitePosition;
					gridPosition = new global::UnityEngine.Vector3
					{
						x = position.x - sitePosition.x,
						y = position.y - sitePosition.y,
						z = position.z - sitePosition.z
					}.ToGridPosition();
					if (!MysekaiTutorialManager.IsTutorial)
					{
						goto IL_03c3;
					}
					enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => npc._characterUnitId != _characterUnitId).GetEnumerator();
					try
					{
						while (true)
						{
							flag = enumerator.MoveNext();
							if (!flag)
							{
								break;
							}
							global::UnityEngine.Vector3 position2 = enumerator.Current.GetViewTransform().position;
							global::UnityEngine.Vector3 position3 = _collisionObject.Position;
							float radius = NavMeshAgent.radius;
							if ((float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) < radius)
							{
								goto IL_02e8;
							}
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (enumerator != null)
						{
							num = 0;
							flag = false;
							goto IL_036b;
						}
						num = 0;
						flag = false;
						goto IL_037a;
					}
					if (enumerator != null)
					{
						ex2 = null;
						num = 4;
						flag = false;
						goto IL_036b;
					}
					ex2 = null;
					num = 4;
					flag = false;
					goto IL_037a;
				}
				flag = false;
			}
			else
			{
				flag = false;
			}
			return flag;
			IL_037a:
			if (ex2 == null)
			{
				if ((num | 4) == 4)
				{
					goto IL_03c3;
				}
				return flag;
			}
			throw ex2;
			IL_02e8:
			if (enumerator != null)
			{
				ex2 = null;
				num = 7;
			}
			else
			{
				ex2 = null;
				num = 7;
				goto IL_037a;
			}
			IL_036b:
			enumerator.Dispose();
			goto IL_037a;
			IL_03c3:
			flag = !siteModel.WalkableGridPositionList.Contains(gridPosition) && !IsInTargetFixtureRange(gridPosition);
			return flag;
		}

		private bool IsInTargetFixtureRange(GridPosition gridPos)
		{
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData == null)
			{
				return false;
			}
			FixtureController targetFixture = aITalkData.TargetFixture;
			if (targetFixture == null)
			{
				return false;
			}
			if ((targetFixture.GetSettableLayoutType() | global::Sekai.MysekaiSettableLayoutType.wall_appearance) == global::Sekai.MysekaiSettableLayoutType.wall_appearance)
			{
				return false;
			}
			global::Sekai.MysekaiSystemFixtureType? systemFixtureType = targetFixture.SystemFixtureType;
			GridPosition gridPosition = default;
			gridPosition = new GridPosition((systemFixtureType.HasValue && (long)(uint)systemFixtureType.GetValueOrDefault() == 2L) ? 1 : 2, 0, (systemFixtureType.HasValue && (long)(uint)systemFixtureType.GetValueOrDefault() == 2L) ? 1 : 2);
			GridPosition gridPosition2 = targetFixture.BoundingBox.Min - gridPosition;
			GridPosition gridPosition3 = targetFixture.BoundingBox.Max + gridPosition;
			int num = ((gridPos.X >= gridPosition2.X) ? (((gridPos.X <= gridPosition3.X) ? 1 : 0) & 1) : 0);
			return (((gridPos.Z >= gridPosition2.Z) ? (((gridPos.Z <= gridPosition3.Z) ? 1 : 0) & 1) : 0) & num) != 0;
		}

		private void TeleportToNearestMovablePosition()
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
			if (site != null)
			{
				MysekaiSiteModel siteModel = site.SiteModel;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteModel.WalkableGridPositionList;
				if (!walkableGridPositionList.Any())
				{
					return;
				}
				GridPosition currentGridPosition = GetCurrentSiteGridPosition();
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
				ForceSetPosition(((global::UnityEngine.AI.NavMeshHit)hit).position);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"Siteが取得できませんでした {CurrentSiteType}");
			}
		}

		private void TeleportToNearestMovablePositionWithoutOverlap()
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
			if (site != null)
			{
				MysekaiSiteModel siteModel = site.SiteModel;
				if (siteModel == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "SiteModelが取得できませんでした");
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteModel.WalkableGridPositionList;
				object[] args;
				string formatMessage;
				if (walkableGridPositionList.Any())
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = CollectNearbyWalkableGrids(walkableGridPositionList);
					global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteModel.SiteType);
					if (masterMysekaiSite != null)
					{
						int positionX = masterMysekaiSite.positionX;
						int positionY = masterMysekaiSite.positionY;
						int positionZ = masterMysekaiSite.positionZ;
						{
							foreach (GridPosition item in list)
							{
								global::UnityEngine.Vector3 vector = item.ToFieldPosition().ToVector3();
								if (global::UnityEngine.AI.NavMesh.SamplePosition(maxDistance: MysekaiConstants.TILE_SCALE, sourcePosition: new global::UnityEngine.Vector3
								{
									x = vector.x + (float)positionX,
									y = vector.y + (float)positionY,
									z = vector.z + (float)positionZ
								}, hit: out var hit, areaMask: -1))
								{
									global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
									if (!IsOverlapWithOtherCharacter(navMeshHit.position, global::Sekai.ClientConfig.Mysekai.CharacterOverlapDistance))
									{
										bool flag = NavMeshAgent.Warp(navMeshHit.position);
										break;
									}
								}
							}
							return;
						}
					}
					args = global::System.Array.Empty<object>();
					formatMessage = "SiteMasterが取得できませんでした";
				}
				else
				{
					args = global::System.Array.Empty<object>();
					formatMessage = "WalkableGridPositionListが取得できませんでした";
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "SiteModelが取得できませんでした");
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> CollectNearbyWalkableGrids(global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> gridData)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.GridPosition>(gridData);
			GridPosition currentSiteGridPosition = GetCurrentSiteGridPosition();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>();
			GridPosition gridPosition = default;
			int num = -4;
			while (true)
			{
				int num2 = -4;
				while (true)
				{
					gridPosition = new GridPosition(num + currentSiteGridPosition.X, currentSiteGridPosition.Y, currentSiteGridPosition.Z + num2);
					if (hashSet.Contains(gridPosition))
					{
						list.Add(gridPosition);
					}
					if (num2 + 1 == 5)
					{
						break;
					}
					num2++;
				}
				if (num + 1 == 5)
				{
					break;
				}
				num++;
			}
			return list;
		}

		public bool TryFindPositionToAvoidOverlap(float requiredDistance, float maxMoveDistance, out global::UnityEngine.Vector3 movePosition)
		{
			movePosition = Position;
			bool result;
			if (!IsOverlapWithOtherCharacter(Position, requiredDistance))
			{
				result = false;
			}
			else
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
				if (site != null)
				{
					MysekaiSiteModel siteModel = site.SiteModel;
					if (siteModel == null)
					{
						result = false;
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteModel.WalkableGridPositionList;
						if (!walkableGridPositionList.Any())
						{
							result = false;
						}
						else
						{
							global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteModel.SiteType);
							if (masterMysekaiSite == null)
							{
								result = false;
							}
							else
							{
								int positionX = masterMysekaiSite.positionX;
								int positionY = masterMysekaiSite.positionY;
								int positionZ = masterMysekaiSite.positionZ;
								global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition>.Enumerator enumerator = CollectNearbyWalkableGrids(walkableGridPositionList).GetEnumerator();
								float num = float.MaxValue;
								result = false;
								try
								{
									while (enumerator.MoveNext())
									{
										global::UnityEngine.Vector3 vector = enumerator.Current.ToFieldPosition().ToVector3();
										if (global::UnityEngine.AI.NavMesh.SamplePosition(maxDistance: MysekaiConstants.TILE_SCALE, sourcePosition: new global::UnityEngine.Vector3
										{
											x = vector.x + (float)positionX,
											y = vector.y + (float)positionY,
											z = vector.z + (float)positionZ
										}, hit: out var hit, areaMask: -1))
										{
											global::UnityEngine.Vector3 position = Position;
											global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
											global::UnityEngine.Vector3 position2 = navMeshHit.position;
											if (!((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > maxMoveDistance) && !((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) >= num) && !global::UnityEngine.AI.NavMesh.Raycast(Position, navMeshHit.position, out var _, -1) && !IsOverlapWithOtherCharacter(navMeshHit.position, requiredDistance))
											{
												movePosition = navMeshHit.position;
												float num2 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
												result = true;
												num = num2;
											}
										}
									}
								}
								finally
								{
									enumerator.Dispose();
								}
							}
						}
					}
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		private bool IsOverlapWithOtherCharacter(global::UnityEngine.Vector3 position)
		{
			return IsOverlapWithOtherCharacter(position, global::Sekai.ClientConfig.Mysekai.CharacterOverlapDistance);
		}

		private bool IsOverlapWithOtherCharacter(global::UnityEngine.Vector3 position, float overlapDistance)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 6;
						break;
					}
					NPCAvatarPresenter current = enumerator.Current;
					if (current == this)
					{
						continue;
					}
					global::UnityEngine.Vector3 position2 = current.Position;
					if ((float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) < overlapDistance)
					{
						flag = true;
						num = 5;
						break;
					}
					bool hasValue = ((global::UnityEngine.Vector3?)current.ReservedMovePosition).HasValue;
					float x = ((global::UnityEngine.Vector3?)current.ReservedMovePosition).GetValueOrDefault().x;
					global::UnityEngine.Vector3? vector = current.ReservedMovePosition;
					if (hasValue)
					{
						global::UnityEngine.Vector3 value = vector.Value;
						if ((float)global::System.Math.Sqrt((value.z - position.z) * (value.z - position.z) + ((value.x - position.x) * (value.x - position.x) + (value.y - position.y) * (value.y - position.y))) < overlapDistance)
						{
							flag = true;
							num = 5;
							break;
						}
					}
				}
			}
			return flag && num == 5;
		}

		public void SetLipSyncEnabled(bool state, global::CriWare.CriAtomExOutputAnalyzer analyzer = null)
		{
			_collisionObject.SetLipSyncEnabled(state, analyzer);
		}

		public void SetBlink(string patternName, bool state)
		{
			_collisionObject.SetBlinkEnabled(patternName, state);
		}

		public void StopMotion()
		{
			_collisionObject.StopMotion();
		}

		public void SetIKTarget(global::UnityEngine.Transform target)
		{
			_freeLookIKTarget = null;
			_collisionObject.SetCharaIKTarget(target);
		}

		private void SetFreeLookIKTarget(global::UnityEngine.Transform target)
		{
			_freeLookIKTarget = target;
			_collisionObject.SetCharaIKTarget(target);
			_elapsedFreeLookIKTime = 0f;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> SetIKTargetAsync(global::UnityEngine.Transform target, global::System.Threading.CancellationToken ct)
		{
			return await _collisionObject.SetCharaIKTargetAsync(target, ct);
		}

		public void LookAtNavMeshCorner(float npcLookAtTime)
		{
			_collisionObject.LookAtNavMeshCorner(npcLookAtTime);
		}

		public void LookAt(global::UnityEngine.Vector3 targetPosition)
		{
			_collisionObject.LookAt(targetPosition);
			ResetMagicaBoneCloth();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DoLookAtAsync(global::UnityEngine.Vector3 towards, float duration, global::System.Threading.CancellationToken token, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.OutQuart, global::UnityEngine.Vector3? up = null)
		{
			float x = towards.x;
			float y = towards.y;
			float z = towards.z;
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			float z2 = global::UnityEngine.Vector3.zero.z;
			if ((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f)
			{
				return;
			}
			ActionModel?.IncrementRotating();
			global::UnityEngine.Vector3 targetPosition = towards;
			try
			{
				if (TryGetRotateMotionToTarget(targetPosition, out var motionName))
				{
					ChangeAnimation(motionName, hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
					duration = SyncRotateDurationToMotion(motionName, duration);
				}
				await _collisionObject.DoLookAtAsync(towards, duration, token, ease, up);
				await ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true, 0.5f, 1f, playEndAnimation: false);
				ResetMagicaBoneCloth();
			}
			finally
			{
				ActionModel?.DecrementRotating();
			}
		}

		public void RepinIdleMotion()
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.ClearLastPlayedAnimationName();
				ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
			}
		}

		public void StartPoseContinuityBlend(float durationSeconds, bool blendHipsPosition)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.StartPoseContinuityBlend(durationSeconds, blendHipsPosition);
			}
		}

		private float SyncRotateDurationToMotion(string rotateMotionName, float fallbackDuration)
		{
			if (!(_collisionObject != null))
			{
				return fallbackDuration;
			}
			float length;
			return (!_collisionObject.TryGetAnimationClipLength(rotateMotionName + "_S", out length)) ? fallbackDuration : length;
		}

		private bool TryGetRotateMotionToTarget(global::UnityEngine.Vector3 targetPosition, out string motionName)
		{
			motionName = string.Empty;
			global::UnityEngine.Transform transform = _collisionObject.transform;
			global::UnityEngine.Vector3 position = transform.position;
			if (!((targetPosition.z - position.z) * (targetPosition.z - position.z) + ((targetPosition.x - position.x) * (targetPosition.x - position.x) + 0f) < 0.0001f))
			{
				float num = global::UnityEngine.Vector3.SignedAngle(transform.forward, axis: global::UnityEngine.Vector3.up, to: new global::UnityEngine.Vector3
				{
					x = targetPosition.x - position.x,
					z = targetPosition.z - position.z
				});
				if (global::System.Math.Abs(num) < 5f)
				{
					return false;
				}
				float num7;
				if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
				{
					float num2 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
					float num3 = 360f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				float num14;
				if (num7 > 180f)
				{
					float num13;
					if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
					{
						float num8 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
						float num9 = 360f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						num13 = 0f;
					}
					num14 = num13 + -360f;
				}
				else if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
				{
					float num15 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
					float num16 = 360f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num14 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num14 = 0f;
				}
				bool isRightTurn = num14 >= 0f;
				float num25;
				if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
				{
					float num20 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
					float num21 = 360f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
				}
				else
				{
					num25 = 0f;
				}
				float value;
				if (num25 > 180f)
				{
					float num31;
					if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
					{
						float num26 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
						float num27 = 360f;
						float num28 = num26;
						uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
						uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
						num31 = ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
					}
					else
					{
						num31 = 0f;
					}
					value = num31 + -360f;
				}
				else if (!(num + (float)global::System.Math.Floor(num / 360f) * -360f < 0f))
				{
					float num32 = num + (float)global::System.Math.Floor(num / 360f) * -360f;
					float num33 = 360f;
					float num34 = num32;
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					value = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 < num33)) ? num33 : num34))))));
				}
				else
				{
					value = 0f;
				}
				motionName = GetRotateMotionName(isRightTurn, global::System.Math.Abs(value));
				return true;
			}
			return false;
		}

		private string GetRotateMotionFromTargetRotation(float angle)
		{
			float num6;
			if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
			{
				float num = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
				float num2 = 360f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float num13;
			if (num6 > 180f)
			{
				float num12;
				if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
				{
					float num7 = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
					float num8 = 360f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				num13 = num12 + -360f;
			}
			else if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
			{
				float num14 = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
				float num15 = 360f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num13 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
			}
			else
			{
				num13 = 0f;
			}
			bool isRightTurn = num13 >= 0f;
			float num24;
			if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
			{
				float num19 = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
				float num20 = 360f;
				float num21 = num19;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
			}
			else
			{
				num24 = 0f;
			}
			float value;
			if (num24 > 180f)
			{
				float num30;
				if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
				{
					float num25 = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
					float num26 = 360f;
					float num27 = num25;
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
					uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
				}
				else
				{
					num30 = 0f;
				}
				value = num30 + -360f;
			}
			else if (!(angle + (float)global::System.Math.Floor(angle / 360f) * -360f < 0f))
			{
				float num31 = angle + (float)global::System.Math.Floor(angle / 360f) * -360f;
				float num32 = 360f;
				float num33 = num31;
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				value = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
			}
			else
			{
				value = 0f;
			}
			return GetRotateMotionName(isRightTurn, global::System.Math.Abs(value));
		}

		private string GetRotateMotionName(bool isRightTurn, float absAngle)
		{
			return GetRotateMotionTable(isRightTurn)[(nint)((absAngle <= 60f) ? 0L : ((absAngle <= 120f) ? 1L : 2L))];
		}

		private string[] GetRotateMotionTable(bool isRightTurn)
		{
			if (UsesMaleRotateMotion())
			{
				if (isRightTurn)
				{
					return MaleRotateMotionsRight;
				}
				return MaleRotateMotionsLeft;
			}
			return (!isRightTurn) ? FemaleRotateMotionsLeft : FemaleRotateMotionsRight;
		}

		private static int GetRotateMotionStepIndex(float absAngle)
		{
			if (!(absAngle <= 60f))
			{
				if (!(absAngle <= 120f))
				{
					return 2;
				}
				return 1;
			}
			return 0;
		}

		private bool UsesMaleRotateMotion()
		{
			if (((bool?)_usesMaleRotateMotionCache).HasValue)
			{
				return _usesMaleRotateMotionCache.Value;
			}
			if (_collisionObject == null)
			{
				return false;
			}
			bool value = ResolveUsesMaleRotateMotion(_collisionObject);
			bool? flag = null;
			_usesMaleRotateMotionCache = value;
			return _usesMaleRotateMotionCache.Value;
		}

		private bool ResolveUsesMaleRotateMotion(NPCAvatarView npcAvatarView)
		{
			global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(_characterUnitId);
			if (masterGameCharacterUnit != null)
			{
				global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
				if (masterGameCharacter == null)
				{
					return false;
				}
				if (masterGameCharacter.Gender != global::Sekai.GenderType.Male)
				{
					return false;
				}
				if (!HasAllRotateMotions(npcAvatarView, MaleRotateMotionsRight))
				{
					return false;
				}
				return HasAllRotateMotions(npcAvatarView, MaleRotateMotionsLeft);
			}
			return false;
		}

		private bool HasAllRotateMotions(NPCAvatarView npcAvatarView, string[] motionTable)
		{
			int num = motionTable.Length;
			if (num < 1)
			{
				return num <= 0;
			}
			bool flag = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				if (!npcAvatarView.HasAnimation(motionTable[(nint)num2] + "_S"))
				{
					return !flag;
				}
				num3 = motionTable.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				flag = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L >= num3;
		}

		public async global::Cysharp.Threading.Tasks.UniTask DoLookAtAsync(global::UnityEngine.Vector3 towards, float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::UnityEngine.Vector3? up = null)
		{
			ActionModel?.IncrementRotating();
			try
			{
				if (TryGetRotateMotionToTarget(towards, out var motionName))
				{
					ChangeAnimation(motionName, hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
					duration = SyncRotateDurationToMotion(motionName, duration);
				}
				await _collisionObject.DoLookAtAsync(towards, duration, ease, up);
				await ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true, 0.5f, 1f, playEndAnimation: false);
				ResetMagicaBoneCloth();
			}
			finally
			{
				ActionModel?.DecrementRotating();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask DoLookAtNoMotionAsync(global::UnityEngine.Vector3 towards, float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::UnityEngine.Vector3? up = null)
		{
			await _collisionObject.DoLookAtAsync(towards, duration, ease, up);
			ResetMagicaBoneCloth();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DOLocalRotateAsync(global::UnityEngine.Vector3 endValue, global::System.Threading.CancellationToken ct, global::DG.Tweening.RotateMode mode = global::DG.Tweening.RotateMode.Fast, float time = 0f)
		{
			global::UnityEngine.Vector3 vector = _collisionObject.transform.rotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			float y = endValue.y;
			float num6;
			if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
			{
				float num = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
				float num2 = 360f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float value;
			if (num6 > 180f)
			{
				float num12;
				if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
				{
					float num7 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
					float num8 = 360f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				value = num12 + -360f;
			}
			else if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
			{
				float num13 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
				float num14 = 360f;
				float num15 = num13;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				value = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				value = 0f;
			}
			if (global::System.Math.Abs(value) >= 5f)
			{
				NPCAvatarPresenter nPCAvatarPresenter = this;
				float num23;
				if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
				{
					float num18 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
					float num19 = 360f;
					float num20 = num18;
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					num23 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
				}
				else
				{
					num23 = 0f;
				}
				float angle;
				if (num23 > 180f)
				{
					float num29;
					if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
					{
						float num24 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
						float num25 = 360f;
						float num26 = num24;
						uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
						uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
						num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
					}
					else
					{
						num29 = 0f;
					}
					angle = num29 + -360f;
				}
				else if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
				{
					float num30 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
					float num31 = 360f;
					float num32 = num30;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					angle = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					angle = 0f;
				}
				string rotateMotionFromTargetRotation = nPCAvatarPresenter.GetRotateMotionFromTargetRotation(angle);
				ChangeAnimation(rotateMotionFromTargetRotation, hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
				float num35 = time;
				if (num35 == 0f)
				{
					float num41;
					if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
					{
						float num36 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
						float num37 = 360f;
						float num38 = num36;
						uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
						uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
						num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
					}
					else
					{
						num41 = 0f;
					}
					float value2;
					if (num41 > 180f)
					{
						float num47;
						if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
						{
							float num42 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
							float num43 = 360f;
							float num44 = num42;
							uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
							uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
							num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 < num43)) ? num43 : num44))))));
						}
						else
						{
							num47 = 0f;
						}
						value2 = num47 + -360f;
					}
					else if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
					{
						float num48 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
						float num49 = 360f;
						float num50 = num48;
						uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
						uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
						value2 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
					}
					else
					{
						value2 = 0f;
					}
					time = global::System.Math.Abs(value2) / 60f;
					float num58;
					if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
					{
						float num53 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
						float num54 = 360f;
						float num55 = num53;
						uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
						uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
						num58 = ((num55 == num54) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(num55 < num54)) ? num54 : num55))))));
					}
					else
					{
						num58 = 0f;
					}
					float value3;
					if (num58 > 180f)
					{
						float num64;
						if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
						{
							float num59 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
							float num60 = 360f;
							float num61 = num59;
							uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
							uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
							num64 = ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(num61 < num60)) ? num60 : num61))))));
						}
						else
						{
							num64 = 0f;
						}
						value3 = num64 + -360f;
					}
					else if (!(y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f < 0f))
					{
						float num65 = y - vector2.y + (float)global::System.Math.Floor((y - vector2.y) / 360f) * -360f;
						float num66 = 360f;
						float num67 = num65;
						uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
						uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
						value3 = ((num67 == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : ((!(num67 < num66)) ? num66 : num67))))));
					}
					else
					{
						value3 = 0f;
					}
					num35 = global::System.Math.Abs(value3) / 60f;
				}
				time = SyncRotateDurationToMotion(rotateMotionFromTargetRotation, num35);
			}
			await _collisionObject.DOLocalRotateAsync(endValue, time, mode, ct);
			await ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true);
			ResetMagicaBoneCloth();
		}

		public void CaptureFixtureActionEndFacing()
		{
			if (!(_collisionObject == null))
			{
				global::UnityEngine.Transform hipObject = _collisionObject.HipObject;
				if (!(hipObject == null))
				{
					global::UnityEngine.Vector3 vector = hipObject.rotation.eulerAngles;
					_fixtureActionEndFacingY = vector.y;
				}
			}
		}

		public void ClearFixtureActionEndFacing()
		{
			_fixtureActionEndFacingY = float.NaN;
		}

		public bool TryConsumeFixtureActionEndFacing(out float facingY)
		{
			facingY = _fixtureActionEndFacingY;
			_fixtureActionEndFacingY = float.NaN;
			return (uint)(global::System.BitConverter.SingleToInt32Bits(facingY) & 0x7FFFFFFF) < 2139095041u;
		}

		public void KillRotationTween()
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.KillRotationTween();
			}
		}

		public void SetLocalRotation(global::UnityEngine.Quaternion euler)
		{
			_collisionObject.SetLocalRotation(euler);
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays, global::UnityEngine.Vector3 localPosition)
		{
			_collisionObject.SetParent(parent, worldPositionStays, localPosition);
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays = true)
		{
			if (_collisionObject != null)
			{
				_collisionObject.SetParent(parent, worldPositionStays);
			}
		}

		public void Stop()
		{
			if (_collisionObject != null)
			{
				_collisionObject.SetStopNavMeshAgent(stop: true);
			}
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = NavMeshAgent;
			if (navMeshAgent != null && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
			{
				navMeshAgent.ResetPath();
				navMeshAgent.velocity = global::UnityEngine.Vector3.zero;
			}
			ChangeAnimation(_masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true).Forget();
		}

		public void SetTalkEnabled(bool state)
		{
			_model.SetTalkEnable(state);
		}

		public void SetupMoveNavMesh(NPCAvatarMoveSpeedType moveSpeedType = NPCAvatarMoveSpeedType.Walk)
		{
			NPCAvatarModel model = _model;
			model.UpdateCurrentMoveSpeedType(moveSpeedType);
			float moveSpeed = model.GetMoveSpeed(moveSpeedType);
			if (NavMeshAgent.isOnNavMesh)
			{
				SetupMoveNavMeshParameter(moveSpeed);
			}
		}

		private void SetupMoveNavMeshParameter(float speed)
		{
			NavMeshAgent.isStopped = false;
			NavMeshAgent.acceleration = 8f;
			NavMeshAgent.speed = speed;
		}

		public void SetupMoveNonNavMesh(NPCAvatarMoveSpeedType moveSpeedType = NPCAvatarMoveSpeedType.Run)
		{
			_model.UpdateCurrentMoveSpeedType(moveSpeedType);
		}

		public void SetIKEnabled(bool isOn)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.SetCharacterIsEnableIK(isOn);
			}
		}

		public void SetFreeLookIKSuppressed(bool isSuppressed)
		{
			_isFreeLookIKSuppressed = isSuppressed;
		}

		public void UpdateNpcAvatarFixtureTimelineData(string fixtureAssetBundleName, string fixtureTimelineAssetName, MysekaiUniqueID fixtureUniqueId, int characterUnitId, bool isImmediately, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			_model.ForceUpdateObjective();
		}

		public void SetChangeSiteData(global::Sekai.MysekaiSiteType targetSiteType)
		{
			_model.UpdateTargetSiteType(targetSiteType);
		}

		public void ForceSetPosition(global::UnityEngine.Vector3 position)
		{
			if (!(_collisionObject == null))
			{
				_collisionObject.ForceSetPosition(position);
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = NavMeshAgent;
				if (navMeshAgent != null && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
				{
					navMeshAgent.ResetPath();
					navMeshAgent.velocity = global::UnityEngine.Vector3.zero;
				}
			}
		}

		public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
		{
			_model.AIModel.ForceUpdateSomeCharacterActionFixtureObjective(talkData);
		}

		public void PlaySomeCharacterCommunication()
		{
			EndSomeCharacterCommunication();
			_npcAvatarSomeCharacterCommunicationLuaController = new global::Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController();
			_npcAvatarSomeCharacterCommunicationLuaController.SetUpAndPlayAsync(_characterUnitId, OnCompleteSomeCharacterCommunication).Forget();
		}

		private void EndSomeCharacterCommunicationOnLeave(bool keepsTweetExpression)
		{
			if (_npcAvatarSomeCharacterCommunicationLuaController != null)
			{
				EndSomeCharacterCommunicationOnLeaveCore(keepsTweetExpression);
			}
		}

		private void EndSomeCharacterCommunicationOnLeaveCore(bool keepsTweetExpression)
		{
			ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.Done);
			EndSomeCharacterCommunication();
			if (!IsTweetExpressionLocked || !keepsTweetExpression)
			{
				ResetFacial();
			}
		}

		private void OnCompleteSomeCharacterCommunication()
		{
			HideEmoticonAsync().Forget();
			ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType.Done);
		}

		public void ForceCancelSomeCharacterCommunication()
		{
			if (IsInSomeCharacterCommunicationLowerState())
			{
				if (!TryCancelCurrentObjective())
				{
					_hfsmController?.ForceStopToInactive();
				}
			}
			else if (_npcAvatarSomeCharacterCommunicationLuaController != null)
			{
				EndSomeCharacterCommunicationOnLeaveCore(keepsTweetExpression: false);
			}
		}

		private bool IsInSomeCharacterCommunicationLowerState()
		{
			return _hfsmController?.CurrentLowerState is ISomeCharacterCommunicationLowerState;
		}

		private bool ShouldRestoreNavMeshAgentOnLeave(NPCActionStateType prev)
		{
			if ((uint)prev > 19u)
			{
				return false;
			}
			if ((((((uint)(1 << (int)prev) >> 12) & 1) << 12) | ((((uint)(1 << (int)prev) >> 17) & 1) << 17) | ((((uint)(1 << (int)prev) >> 19) & 1) << 19)) == 0)
			{
				return false;
			}
			return !_model.IsInFixtureTimeline;
		}

		private static bool IsFixtureActionIdleStateType(NPCActionStateType stateType)
		{
			if ((uint)(stateType + -12) <= 7u)
			{
				return ((161u >> (int)(stateType + -12)) & 1) != 0;
			}
			return false;
		}

		public void EndSomeCharacterCommunication()
		{
			_npcAvatarSomeCharacterCommunicationLuaController?.Dispose();
			_npcAvatarSomeCharacterCommunicationLuaController = null;
		}

		public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
		{
			_model.AIModel.SetSomeCharacterCommunicationStateType(type);
		}

		public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData aiModelAITalkData)
		{
			if (TryCancelCurrentObjective())
			{
				_model.AIModel.ForceUpdateCommunicationWhileDoingWaitObjective(aiModelAITalkData);
			}
		}

		public bool IsDisposed()
		{
			return _model.IsDisposed;
		}

		public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, global::System.Action onOverwriteTalk, bool restoreRotate = true)
		{
			_model.AIModel.ForceUpdateWaitingTutorialObjective(tutorialTalkId, onOverwriteTalk, restoreRotate);
		}

		public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId)
		{
			_model.AIModel.ForceUpdateWaitingTutorialObjective(tutorialTalkId);
		}

		public void ForceUpdateFreeWalkTutorialObjective(int defaultTalkId)
		{
			_model.AIModel.ForceUpdateTutorialRandomWalkObjective(defaultTalkId);
		}

		public void SetCompleteFirstTalk()
		{
			_model.SetCompleteFirstTalk();
		}

		private bool IsGreetingBeforeState()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel == null)
				{
					return true;
				}
				NPCActionStateType currentStateType = actionModel.CurrentStateType;
				if ((uint)currentStateType < 2u)
				{
					return true;
				}
				return ((int)(currentStateType & NPCActionStateType.AutoMove) | (int)((uint)currentStateType >> 2 << 2)) == 5;
			}
			return true;
		}

		private NPCAvatarUpdateActionType TryGreeting()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				if (_model.AIModel.IsOverPrioritySomeCharacter)
				{
					return NPCAvatarUpdateActionType.Ignore;
				}
				if (!IsSomeCharacterTalkData())
				{
					NPCHFSMController hfsmController = _hfsmController;
					if (hfsmController != null)
					{
						NPCActionModel actionModel = hfsmController.ActionModel;
						if (actionModel != null && actionModel.CurrentStateType == NPCActionStateType.Greeting)
						{
							return NPCAvatarUpdateActionType.Executing;
						}
					}
					if (!IsChangingSite() && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.CutScene && !_model.IsCompleteFirstTalk && !(_elapsedTimeSinceInitialized < 5f))
					{
						NPCHFSMController hfsmController2 = _hfsmController;
						if (hfsmController2 != null)
						{
							NPCActionModel actionModel2 = hfsmController2.ActionModel;
							if (actionModel2 != null)
							{
								NPCActionStateType currentStateType = actionModel2.CurrentStateType;
								if ((uint)currentStateType > 7u)
								{
									return NPCAvatarUpdateActionType.NotExecutable;
								}
								if ((((1 << (int)currentStateType) & 3) | (int)((((uint)(1 << (int)currentStateType) >> 5) & 1) << 5) | (int)((((uint)(1 << (int)currentStateType) >> 7) & 1) << 7)) == 0)
								{
									return NPCAvatarUpdateActionType.NotExecutable;
								}
							}
						}
						if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
						{
							bool isCompleteFirstTalk = _model.IsCompleteFirstTalk;
							global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
							global::UnityEngine.Vector3 position2 = Position;
							NPCHFSMController hfsmController3 = _hfsmController;
							int num;
							int num2;
							if (hfsmController3 != null)
							{
								NPCActionModel actionModel3 = hfsmController3.ActionModel;
								if (actionModel3 == null)
								{
									num = 1;
									num2 = 1;
								}
								else
								{
									NPCActionStateType currentStateType2 = actionModel3.CurrentStateType;
									int num3 = ((((uint)currentStateType2 < 2u) ? 1 : 0) & 1) | (((((int)(currentStateType2 & NPCActionStateType.AutoMove) | (int)((uint)currentStateType2 >> 2 << 2)) == 5) ? 1 : 0) & 1);
									num2 = ((currentStateType2 != NPCActionStateType.Greeting) ? 1 : 0) & 1;
									num = num3;
								}
							}
							else
							{
								num = 1;
								num2 = 1;
							}
							if (isCompleteFirstTalk)
							{
								return NPCAvatarUpdateActionType.Executing;
							}
							if (!((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 1.5f))
							{
								return NPCAvatarUpdateActionType.Executing;
							}
							if (num == 0)
							{
								return NPCAvatarUpdateActionType.Executing;
							}
							if (num2 == 0)
							{
								return NPCAvatarUpdateActionType.Executing;
							}
							ExecuteGreeting();
							return NPCAvatarUpdateActionType.Executing;
						}
					}
				}
			}
			return NPCAvatarUpdateActionType.NotExecutable;
		}

		public void ForceChangePhotoMode()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel != null && (actionModel.CurrentStateType == NPCActionStateType.FixtureAction || actionModel.CurrentStateType == NPCActionStateType.FixtureActionIdle || actionModel.CurrentStateType == NPCActionStateType.PhotoShot))
				{
					return;
				}
			}
			if (_model.IsInFixtureTimeline)
			{
				return;
			}
			if (hfsmController != null)
			{
				NPCLowerStateBase currentLowerState = hfsmController.CurrentLowerState;
				if (currentLowerState != null)
				{
					bool blocksPhotoShotCapture = currentLowerState.BlocksPhotoShotCapture;
					bool? flag = null;
					flag = blocksPhotoShotCapture;
					if ((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u)
					{
						return;
					}
					hfsmController = _hfsmController;
					if (hfsmController == null)
					{
						goto IL_0214;
					}
				}
				NPCActionModel actionModel2 = hfsmController.ActionModel;
				if (actionModel2 != null && actionModel2.CurrentStateType == NPCActionStateType.Tweet)
				{
					return;
				}
			}
			IL_0214:
			if (!IsChangingSite())
			{
				StartPhotoMode();
			}
		}

		private bool TryStartCommonSomeCharacterTalkOnCommunication()
		{
			if (_hfsmController != null)
			{
				if (UnityEngine.Random.Range(0, 100) > 49)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalk> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalk>();
				foreach (MysekaiTalkData talk in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = talk.MasterMysekaiCharacterTalk;
					if (masterMysekaiCharacterTalk != null && masterMysekaiCharacterTalk.IsCommonSomeCharacterTalk)
					{
						int[] none0GameCharacterUnitIds = masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().None0GameCharacterUnitIds;
						if (none0GameCharacterUnitIds.Contains(_characterUnitId) && HasNearGroupMember(none0GameCharacterUnitIds))
						{
							list.Add(masterMysekaiCharacterTalk);
						}
					}
				}
				int count = list.Count;
				if (count == 0)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = list[UnityEngine.Random.Range(0, count)];
				return _hfsmController.TryStartCommonSomeCharacterTalk(masterTalk);
			}
			return false;
		}

		private bool HasNearGroupMember(int[] unitIds)
		{
			int num = unitIds.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				if ((uint)num2 >= (uint)unitIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int unitId;
				if ((unitId = unitIds[(nint)num2]) != _characterUnitId && _tempNearNpcList.Any((NPCAvatarPresenter npc) => npc._characterUnitId == unitId))
				{
					return result;
				}
				num3 = unitIds.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				result = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L < num3;
		}

		private void ExecuteGreeting()
		{
			if (TryCancelCurrentObjective())
			{
				_model.AIModel.ForceUpdateGreetingObjective(this);
				Stop();
			}
		}

		private void StartPhotoMode()
		{
			if (TryCancelCurrentObjective())
			{
				_model.AIModel.ForceUpdatePhotoShotObjective();
			}
		}

		public void SetEnableTutorialTalkIcon(bool enable)
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).SetEnableTutorialTalkIcon(this, enable);
		}

		public void SetEnableTalkIcon(bool enable)
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).SetEnableTalkIcon(this, enable);
		}

		public void RemoveTalkIcon()
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (layerComponent != null)
			{
				layerComponent.RemoveTalkIcon(this);
			}
		}

		public bool IsEnableNavigateTalkIcon()
		{
			return global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).GetEnableTalkIcon(this);
		}

		public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
		{
			_model.AIModel.ForceSetAITalkData(talkData);
		}

		public void ApplyReceivedAITalkData(NPCAvatarAITalkData talkData, int tweetId)
		{
			if (talkData != null)
			{
				NPCAvatarAIModel aIModel = _model.AIModel;
				int tweetId2 = aIModel.TweetId;
				if (tweetId != 0)
				{
					aIModel.SetTweetId(tweetId);
				}
				else
				{
					aIModel.SetTweetId(talkData.MasterMysekaiCharacterTalk);
				}
				_model.AIModel.SetAITalkDataDirectly(talkData);
				if (talkData.TargetFixture != null)
				{
					FixtureController targetFixture = talkData.TargetFixture;
					NPCAvatarModel model = _model;
					targetFixture.SetNPCOnlyTalkUsingFlag(type: talkData.NpcAvatarAITalkType, isUsing: true, talkCharacterCharacterUnitId: model.CharacterUnitId);
				}
				RefreshInlineTweetIfTweetIdArrivedLate(tweetId2);
			}
		}

		public void ClearReceivedAITalkData()
		{
			NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
			if (aITalkData != null)
			{
				aITalkData.TargetFixture?.SetNPCOnlyTalkUsingFlag(isUsing: false, _model.CharacterUnitId, aITalkData.NpcAvatarAITalkType);
				_model.AIModel.ClearAITalkData();
			}
		}

		private void RefreshInlineTweetIfTweetIdArrivedLate(int prevTweetId)
		{
			NPCAvatarModel model = _model;
			if (model.AIModel.TweetId == prevTweetId)
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				NPCActionModel actionModel = hfsmController.ActionModel;
				if (actionModel != null && actionModel.CurrentStateType == NPCActionStateType.Tweet)
				{
					NPCTweetUtility.HideTweet(this, model);
					DestroyGuestCentralTweetTransform();
					HFSMInlineTweetEnter();
				}
			}
		}

		public void ForceUpdateHighPriorityFixtureReactionObjective(global::Sekai.ApiData.MasterMysekaiCharacterTalk talk, FixtureController targetFixture)
		{
			_model.AIModel.ForceUpdateHighPriorityFixtureReactionObjective(talk, targetFixture);
		}

		public void ForceUpdateAfterEditReactionObjective()
		{
			_model.AIModel.ForceUpdateAfterEditReactionObjective();
		}

		public void ForceSetTweetData(int tweetId)
		{
			if (tweetId != 0)
			{
				_model.AIModel.SetTweetId(tweetId);
			}
		}

		public INPCAvatarAIModel GetAIModelForCreateTalk()
		{
			return _model.AIModel;
		}

		public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
		{
			_model.AIModel.SetCanInterruptTalkData(enable, type);
		}

		public void SetTransparencyEnabled(bool isShow)
		{
			_collisionObject.SetTransparencyEnabled(isShow);
			_model.SetVisible(isShow);
		}

		public void SetBlinkEnabled(bool isEnable)
		{
			_collisionObject.SetBlinkEnabled(isEnable);
		}

		public string GetCurrentMoveTypeMotionName()
		{
			return _model.GetCurrentMoveTypeMotionName();
		}

		public string GetIdleMotionName()
		{
			return _masterMysekaiCharacterTalkMotion.idleMotion;
		}

		public void SetLastSomeCharacterCommunicationTime(float time)
		{
			_model.SetLastSomeCharacterCommunicationTime(time);
		}

		public void ForceUpdateRandomWalkBackObjective()
		{
			if (TryCancelCurrentObjective())
			{
				_model.AIModel.ForceUpdateRandomWalkBackTalkData();
			}
		}

		public string GetCurrentAnimationName()
		{
			return _collisionObject.CurrentOriginalAnimationName;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowWarpEffect(bool showsAvatar, float animationDelayTime, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), global::System.Action onFinish = null)
		{
			await _collisionObject.ShowWarpEffect(showsAvatar, animationDelayTime, token, onFinish);
		}

		public void ShowWarpEffectImmediately()
		{
			_collisionObject?.ShowWarpEffectImmediately();
		}

		public void ClearUnmovableFixtureList()
		{
			_model.ClearUnmovableFixtureList();
		}

		public void SetTutorialForceOccurRandomMove(bool state)
		{
			_model.AIModel.SetTutorialForceOccurRandomMove(state);
		}

		private bool ForceExecuteReadTalkFixtureTalk(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			if (TryCancelCurrentObjective())
			{
				if (!_model.AIModel.ForceUpdateReadTalkFixtureTalk(masterTalk))
				{
					return false;
				}
				_model.AIModel.SetCanInterruptTalkData(enable: true, NPCObjectiveType.Talk);
				NPCAvatarModel model = _model;
				TrySetTalkDataSubCharacter(model.AIModel.AITalkData, model.CharacterUnitId);
				bool flag = ForceSetFixtureActionPointNearPosition();
				return true;
			}
			return false;
		}

		private void ForceExecuteNoneTalkFixtureActionObjective(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
		{
			if (TryCancelCurrentObjective())
			{
				_model.AIModel.ForceUpdateNoneTalkFixtureActionObjective(actionData);
				_model.AIModel.SetCanInterruptTalkData(enable: true, NPCObjectiveType.Talk);
				ForceSetFixtureActionPointNearPosition();
			}
		}

		private bool ForceSetFixtureActionPointNearPosition()
		{
			if (TalkData == null)
			{
				return false;
			}
			if (TalkData.MasterMysekaiCharacterTalk != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = (from id in TalkData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().GameCharacterUnitIds
					select global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(id) into character
					where character != null
					select character).ToList();
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(TalkData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().gameCharacterUnitId1);
				{
					foreach (NPCAvatarPresenter item in list)
					{
						NPCAvatarPresenter characterPresenter = item;
						if (nPCAvatarPresenter.TalkData.FixtureNpcActionLocateDataList.IsNullOrEmpty())
						{
							return false;
						}
						global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = nPCAvatarPresenter.TalkData.FixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => characterPresenter._characterUnitId == data.gameCharacterUnitId);
						if (fixtureNpcActionLocateData.gameCharacterUnitId == 0)
						{
							return false;
						}
						if (!global::UnityEngine.AI.NavMesh.SamplePosition(nPCAvatarPresenter.TalkData.TargetFixture.ActionPoints[fixtureNpcActionLocateData.index].StartLoc.transform.position, out var hit, 0.25f, -1))
						{
							return false;
						}
						characterPresenter.ForceSetPosition(((global::UnityEngine.AI.NavMeshHit)hit).position);
					}
					return true;
				}
			}
			global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData2 = TalkData.FixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => _characterUnitId == data.gameCharacterUnitId);
			if (fixtureNpcActionLocateData2.gameCharacterUnitId == 0)
			{
				return false;
			}
			if (!global::UnityEngine.AI.NavMesh.SamplePosition(TalkData.TargetFixture.ActionPoints[fixtureNpcActionLocateData2.index].StartLoc.transform.position, out var hit2, 0.25f, -1))
			{
				return false;
			}
			ForceSetPosition(((global::UnityEngine.AI.NavMeshHit)hit2).position);
			return true;
		}

		public bool ExecuteRandomFixtureAction()
		{
			global::System.Collections.Generic.List<int> unReadFixtureActionTalkId = MysekaiTalkUtility.GetUnReadFixtureActionTalkId(this);
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>();
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_characterUnitId);
			if (nPCAvatarPresenter == null)
			{
				return false;
			}
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> allFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction[] mysekaiCharacterTalkNoTalkMysekaiFixtureActions = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions();
			if (mysekaiCharacterTalkNoTalkMysekaiFixtureActions.Length >= 1)
			{
				_003C_003Ec__DisplayClass380_0 obj = new _003C_003Ec__DisplayClass380_0
				{
					allFixture = allFixture
				};
				long num = 0L;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = mysekaiCharacterTalkNoTalkMysekaiFixtureActions[(nint)num];
					if (_003CExecuteRandomFixtureAction_003Eg__IsTargetFixture_007C380_0(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction, ref obj) && masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.gameCharacterUnitId == nPCAvatarPresenter._characterUnitId && !global::CP.GameObjectUtility.IsNull(MysekaiTalkUtility.GetTargetNoTalkFixture(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction, nPCAvatarPresenter)))
					{
						list.Add(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction);
					}
					if (num + 1L >= mysekaiCharacterTalkNoTalkMysekaiFixtureActions.Length)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(unReadFixtureActionTalkId.RandomPick());
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2 = list.RandomPick();
			if (masterMysekaiCharacterTalk != null && masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2 != null)
			{
				float value = UnityEngine.Random.value;
				AvatarDataStore instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance;
				if (value > 0.5f)
				{
					NPCAvatarPresenter nPCAvatarPresenter2 = instance.FindNPC(masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().gameCharacterUnitId1);
					if (nPCAvatarPresenter2 == null)
					{
						return false;
					}
					if (nPCAvatarPresenter2.ForceExecuteReadTalkFixtureTalk(masterMysekaiCharacterTalk))
					{
						TrySetTalkDataSubCharacter(nPCAvatarPresenter2.TalkData, nPCAvatarPresenter2._characterUnitId);
						return false;
					}
					return false;
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = instance.FindNPC(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2.gameCharacterUnitId);
				if (nPCAvatarPresenter3 == null)
				{
					return false;
				}
				nPCAvatarPresenter3.ForceExecuteNoneTalkFixtureActionObjective(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2);
				return false;
			}
			if (masterMysekaiCharacterTalk != null)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(masterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup().gameCharacterUnitId1)?.ForceExecuteReadTalkFixtureTalk(masterMysekaiCharacterTalk) ?? false;
			}
			if (masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2 == null)
			{
				return false;
			}
			NPCAvatarPresenter nPCAvatarPresenter4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2.gameCharacterUnitId);
			if (nPCAvatarPresenter4 == null)
			{
				return false;
			}
			nPCAvatarPresenter4.ForceExecuteNoneTalkFixtureActionObjective(masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction2);
			return true;
		}

		private static void TrySetTalkDataSubCharacter(NPCAvatarAITalkData talkData, int mainCharacterUnitId)
		{
			if (talkData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
			if (nPCAvatarCharacters.Count < 2)
			{
				return;
			}
			foreach (NPCAvatarPresenter item in nPCAvatarCharacters)
			{
				if (item._characterUnitId != mainCharacterUnitId)
				{
					item.ForceUpdateSomeCharacterActionFixtureObjective(talkData);
					item.SetCanInterruptTalkData(enable: true, NPCObjectiveType.SubSomeCharacterCommunication);
				}
			}
		}

		public void IsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)
		{
			_model.AIModel.SetIsOverPrioritySomeCharacter(isOverPrioritySomeCharacter);
		}

		public NPCRandomMoveRange GetRandomMoveDistance()
		{
			return _model.GetRandomMoveDistance();
		}

		public void SetEnableTransformView(bool enable)
		{
			if (!(_collisionObject.TransformView == null))
			{
				_collisionObject.TransformView.enabled = enable;
			}
		}

		public void SetEnableSyncTransformRotate(bool enable)
		{
			if (!(_collisionObject.TransformView == null))
			{
				global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView transformView = _collisionObject.TransformView;
				if (transformView.IsSyncRotation != enable)
				{
					transformView.UpdateSyncInfo(transformView.IsSyncPosition, enable, transformView.IsSyncScale);
				}
			}
		}

		public void SetMeshRendererUpdateWhenOffScreen(bool isEnable)
		{
			if (!_model.IsDisposed)
			{
				_collisionObject.SetMeshRendererUpdateWhenOffScreen(isEnable);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask MultiCreateFixtureTimelineForNPCAsync(global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fixtureTimelineCts);
			await global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync(payload.fixtureAssetBundleName, payload.fixtureTimelineAssetName, fixture, characters, mainCharacter, payload.characterAndLocatorNumbers.ToList(), startedFixtureTimelineOccured, _fixtureTimelineCts.Token);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fixtureTimelineCts);
		}

		public async global::Cysharp.Threading.Tasks.UniTask MultiCreateImmediateFixtureTimelineForNPCAsync(global::Sekai.Mysekai.Multi.NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fixtureTimelineCts);
			await global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForNPCAsync(payload.fixtureAssetBundleName, payload.fixtureTimelineAssetName, fixture, characters, payload.characterAndLocatorNumbers.ToList(), _fixtureTimelineCts.Token);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fixtureTimelineCts);
		}

		public void CancelFixtureTimeline()
		{
			_fixtureTimelineCts.SafeCancel();
		}

		public void SetVisitCount(int visitCount)
		{
			_model.SetVisitCount(visitCount);
		}

		public void SetTalkIKEnabled(bool enabled)
		{
			IsEnableTalkIK = enabled;
		}

		public GridPosition GetCurrentSiteGridPosition()
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(_model.AIModel.CurrentSiteType);
			float z;
			float y;
			float x;
			if (site != null)
			{
				global::UnityEngine.Vector3 sitePosition = site.SiteModel.SitePosition;
				global::UnityEngine.Vector3 position = Position;
				float num = position.x - sitePosition.x;
				float num2 = position.y - sitePosition.y;
				z = position.z - sitePosition.z;
				y = num2;
				x = num;
			}
			else
			{
				global::UnityEngine.Vector3 position2 = Position;
				float x2 = position2.x;
				float y2 = position2.y;
				z = position2.z;
				y = y2;
				x = x2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			}.ToGridPosition();
		}

		public void SetBirthdayLua(string lua)
		{
			_model.SetBirthdayLua(lua);
		}

		public void SetEnableStopWhenIdleState(bool state)
		{
			_model.SetEnableStopWhenIdleState(state);
		}

		public bool IsOnNavMesh()
		{
			if (!global::CP.GameObjectUtility.IsNull(_collisionObject))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = _collisionObject.NavMeshAgent;
				if (global::CP.GameObjectUtility.IsNull(navMeshAgent))
				{
					return false;
				}
				return navMeshAgent.isOnNavMesh;
			}
			return false;
		}

		static NPCAvatarPresenter()
		{
			(float, float) tuple = default;
			_rangeIKTime = (minIKTime: 1f, maxIKTime: 3f);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CExecuteRandomFixtureAction_003Eg__IsTargetFixture_007C380_0([JetBrains.Annotations.NotNull] global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction action, ref _003C_003Ec__DisplayClass380_0 P_1)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator = P_1.allFixture.GetEnumerator();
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
					if (enumerator.Current.FixtureId == action.mysekaiFixtureId)
					{
						goto IL_009a;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00d0;
			}
			ex2 = null;
			IL_00d0:
			if (enumerator != null)
			{
				flag = false;
				goto IL_00fa;
			}
			flag = false;
			goto IL_0109;
			IL_009a:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00fa;
			}
			ex2 = null;
			IL_0109:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
			IL_00fa:
			enumerator.Dispose();
			goto IL_0109;
		}
	}
}
