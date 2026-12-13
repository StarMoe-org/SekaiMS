using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using MagicaCloth;
using SRF;
using Sekai.Extensions;
using Sekai.Mysekai.Data;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Rendering;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class NPCAvatarView : global::UnityEngine.MonoBehaviour, global::System.IDisposable, ICollisionObject, global::Sekai.Mysekai.Timeline.ITimelineNPCView
	{
		[global::System.SerializableAttribute]
		public struct AdditionalEyeTextureSet
		{
			public global::UnityEngine.Texture2D EyeTexture;

			public global::UnityEngine.Texture2D EyebrowMaskTexture;
		}

		private enum NearPlayerKind
		{
			None,
			NearMyself,
			NearOther
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CBlink_003Ed__150 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public NPCAvatarView _003C_003E4__this;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				global::System.Exception ex = default;
				bool flag = default;
				try
				{
					int num = _003C_003E1__state;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						goto IL_0f77;
					}
					NPCAvatarView nPCAvatarView = _003C_003E4__this;
					if ((uint)(num + -1) < 6u)
					{
						goto IL_0201;
					}
					if (!nPCAvatarView._cancellationTokenSource.IsCancellationRequested)
					{
						if (nPCAvatarView._isBlinkEnabled)
						{
							nPCAvatarView._isPlayingBlink = true;
							goto IL_0201;
						}
						nPCAvatarView.ChangeEyeTexture(nPCAvatarView._currentEyeBlinkPattern.OpenEyeIndex);
						global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Yield(nPCAvatarView._cancellationTokenSource.Token);
						if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							goto IL_0f77;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto end_IL_0006;
					IL_0f29:
					if (ex != null)
					{
						throw ex;
					}
					goto end_IL_0006;
					IL_0201:
					try
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter10;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter13;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
						if ((uint)(num + -1) <= 5u)
						{
							switch (num + -1)
							{
							case 5:
								break;
							case 4:
								awaiter9 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0c18;
							case 3:
								awaiter11 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0adc;
							case 2:
								awaiter10 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0967;
							case 1:
								awaiter13 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_07ba;
							default:
								awaiter5 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0645;
							}
							awaiter3 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							flag = (uint)num >> 31 != 0;
							if (nPCAvatarView._currentEyeBlinkPattern.BlinkEnabled)
							{
								int closeEyeIndex = nPCAvatarView._currentEyeBlinkPattern.CloseEyeIndex;
								flag = (uint)num >> 31 != 0;
								nPCAvatarView.ChangeEyeTexture(closeEyeIndex);
								flag = (uint)num >> 31 != 0;
								int millisecondsDelay = UnityEngine.Random.Range(100, 150);
								global::System.Threading.CancellationTokenSource cancellationTokenSource = nPCAvatarView._cancellationTokenSource;
								flag = (uint)num >> 31 != 0;
								flag = (uint)num >> 31 != 0;
								global::System.Threading.CancellationToken token = cancellationTokenSource.Token;
								flag = (uint)num >> 31 != 0;
								global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
								flag = (uint)num >> 31 != 0;
								if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
									flag = (uint)num >> 31 != 0;
									awaiter5 = awaiter4;
									goto IL_0645;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
								return;
							}
							int openEyeIndex = nPCAvatarView._currentEyeBlinkPattern.OpenEyeIndex;
							flag = (uint)num >> 31 != 0;
							nPCAvatarView.ChangeEyeTexture(openEyeIndex);
							flag = (uint)num >> 31 != 0;
							int millisecondsDelay2 = UnityEngine.Random.Range(3000, 5000);
							global::System.Threading.CancellationTokenSource cancellationTokenSource2 = nPCAvatarView._cancellationTokenSource;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							global::System.Threading.CancellationToken token2 = cancellationTokenSource2.Token;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay2, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token2);
							flag = (uint)num >> 31 != 0;
							if (task3.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								_003C_003E1__state = 6;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
								return;
							}
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
							flag = (uint)num >> 31 != 0;
							awaiter3 = awaiter8;
						}
						awaiter3.GetResult();
						goto end_IL_0201;
						IL_0967:
						awaiter10.GetResult();
						nPCAvatarView.ChangeEyeTexture(nPCAvatarView._currentEyeBlinkPattern.OpenEyeIndex);
						global::Cysharp.Threading.Tasks.UniTask task4 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(100, 150), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, nPCAvatarView._cancellationTokenSource.Token);
						if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter11 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
						}
						else
						{
							_003C_003E1__state = 4;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter12 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter12, ref this);
							return;
						}
						IL_0adc:
						awaiter11.GetResult();
						goto IL_0aeb;
						IL_0c18:
						awaiter9.GetResult();
						goto end_IL_0201;
						IL_0645:
						awaiter5.GetResult();
						nPCAvatarView.ChangeEyeTexture(nPCAvatarView._currentEyeBlinkPattern.OpenEyeIndex);
						global::Cysharp.Threading.Tasks.UniTask task5 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(100, 150), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, nPCAvatarView._cancellationTokenSource.Token);
						if (task5.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter13 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
						}
						else
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter14 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task5);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter14, ref this);
							return;
						}
						IL_07ba:
						awaiter13.GetResult();
						if (UnityEngine.Random.Range(0, 2) == 1)
						{
							nPCAvatarView.ChangeEyeTexture(nPCAvatarView._currentEyeBlinkPattern.CloseEyeIndex);
							global::Cysharp.Threading.Tasks.UniTask task6 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(100, 150), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, nPCAvatarView._cancellationTokenSource.Token);
							if (task6.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter10 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
								goto IL_0967;
							}
							_003C_003E1__state = 3;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter15 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter15, ref this);
							return;
						}
						IL_0aeb:
						global::Cysharp.Threading.Tasks.UniTask task7 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(3000, 5000), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, nPCAvatarView._cancellationTokenSource.Token);
						if (task7.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter9 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
							goto IL_0c18;
						}
						_003C_003E1__state = 5;
						_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
						flag = false;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter16 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task7);
						flag = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter16, ref this);
						return;
						end_IL_0201:;
					}
					catch (global::System.Exception ex2)
					{
						ex = ex2;
						if (flag)
						{
							goto IL_0f15;
						}
						goto IL_0f29;
					}
					if (flag)
					{
						ex = null;
						goto IL_0f15;
					}
					ex = null;
					goto IL_0f29;
					IL_0f77:
					awaiter.GetResult();
					goto end_IL_0006;
					IL_0f15:
					nPCAvatarView._isPlayingBlink = false;
					goto IL_0f29;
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

		private const int FACE_WIDTH_TEXTURE_COUNT = 4;

		private const int MIN_VALID_EYE_CELL_INDEX = 1;

		private const int EYE_TEXTURE_TRANSITION_CLOSE_MILLISECONDS = 300;

		public const float ANIMATION_BLEND_TIME = 0.5f;

		private const float TRANSPARENT_DISTANCE = 0.45f;

		private const float NEAR_PLAYER_CHECK_DISTANCE = 0.7f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_skinnedMeshRenderer")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer _headSkinnedMeshRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SkinnedMeshRenderer _bodySkinnedMeshRenderer;

		private global::UnityEngine.Material[] _materials;

		private global::UnityEngine.Material _eyeMaterial;

		private global::UnityEngine.Material _mouthMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _headTopRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _spineRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _hipsRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AI.NavMeshAgent _navMeshAgent;

		[global::UnityEngine.SerializeField]
		private MysekaiCharacterIK _charaIK;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _lightingHeadCenter;

		[global::UnityEngine.SerializeField]
		private AdditionalEyeTextureSet[] _additionalEyeTextureSets;

		private MysekaiUniqueID _uniqueID;

		private static readonly int MainTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTex");

		private static readonly int EyebrowTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowTex");

		private global::UnityEngine.Texture _defaultEyeTexture;

		private global::UnityEngine.Texture _defaultEyebrowTexture;

		private int _currentEyeTextureIndex;

		private int _lastFallbackLoggedEyeTextureIndex = -1;

		private int _eyeTextureTransitionGeneration;

		private readonly global::UnityEngine.Vector2 _eyeTextureSize;

		private readonly global::UnityEngine.Vector2 _eyeOneTextureSize;

		private readonly global::UnityEngine.Vector2 _mouthTextureSize;

		private readonly global::UnityEngine.Vector2 _mouthOneTextureSize;

		private readonly float _lipSyncThreshold = 0.1f;

		private bool _isBlinkEnabled;

		private bool _isEnableLipSync;

		private NPCAvatarEyeData _currentEyeBlinkPattern;

		private NPCAvatarLipSyncData _currentLipsyncPattern;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> _emoticonViews;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _otherNPCs;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::System.Threading.CancellationTokenSource _animationCancelTokenSource;

		private bool _isDisposed;

		private global::CriWare.CriAtomExOutputAnalyzer _analyzer;

		private string _lastPlayedAnimationName;

		private string _currentOriginalAnimationName;

		private readonly global::System.Collections.Generic.Dictionary<string, string> _originalAnimationNameMap;

		private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.AnimationClip> _animationNameClipMap;

		public static int LipSyncMiddleTimeMin = 30;

		public static int LipSyncMiddleTimeMax = 50;

		public static int LipSyncOpenTimeMin = 100;

		public static int LipSyncOpenTimeMax = 300;

		public static int LipSyncCloseTimeMin = 50;

		public static int LipSyncCloseTimeMax = 100;

		private bool _isPlayingBlink;

		private bool _isPlayingEyeTextureTransition;

		private bool _isPlayingLipSync;

		private const float NAVMESH_RADIUS = 0.3f;

		public const float NPC_TRANSPARENT_DISTANCE = 0.46f;

		private float _loopTime;

		private global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> _allMeshRenderers;

		private NearPlayerKind _nearPlayerKind;

		private PlayerAvatarPresenter _nearPlayer;

		private MysekaiCollisionBox2D _collisionBox2D;

		private global::DG.Tweening.Tweener _doLookAtTweener;

		private global::DG.Tweening.Tweener _doLocalRotateTweener;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData> _movePositionList;

		private global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView _transformView;

		private global::MagicaCloth.MagicaBoneCloth[] _magicaBoneCloths;

		private const float POSE_CONTINUITY_BLEND_DURATION_SECONDS = 0.25f;

		private bool _isPoseContinuityBlendRunning;

		private bool _hasEverPlayedAnimation;

		public bool IsWaitMoveIK => _charaIK.IsMovingAsync;

		private global::System.Threading.CancellationToken _ct => _cancellationTokenSource.Token;

		public string CurrentAnimationClipName
		{
			get
			{
				global::UnityEngine.AnimatorClipInfo animatorClipInfo = _animator.GetCurrentAnimatorClipInfo(0).FirstOrDefault();
				if (animatorClipInfo.clip != null)
				{
					return animatorClipInfo.clip.name;
				}
				return string.Empty;
			}
		}

		public global::UnityEngine.Animator Animator => _animator;

		public string CurrentOriginalAnimationName => _currentOriginalAnimationName;

		private bool IsTpsMode => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsVisible;

		public float Radius { get; }

		public MysekaiCollisionType CollisionType => MysekaiCollisionType.Character;

		public MysekaiUniqueID UniqueId => _uniqueID;

		public global::UnityEngine.Vector3 Position => transform.position;

		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent => _navMeshAgent;

		public NPCAvatarView NpcAvatarView => this;

		public int CharacterUnitId { get; private set; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MovePositionData> MovePositionList => _movePositionList;

		public bool Initialized { get; private set; }

		public float MoveSpeed { get; private set; }

		public global::UnityEngine.Transform HipObject => _hipsRoot;

		public MysekaiCollisionBox2D CollisionBox2D => _collisionBox2D;

		public global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView TransformView => _transformView;

		public bool IsEnabledIK => _charaIK.IsEnabledIK;

		public void Setup(int characterUnitId, MysekaiUniqueID uid, float defaultSpeed)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
			}
			_uniqueID = uid;
			CharacterUnitId = characterUnitId;
			SetupNavMeshAgent(defaultSpeed);
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			SetupMaterials();
			_currentEyeBlinkPattern = NPCAvatarEyeDataStore.FindBy(NPCAvatarDefaultFacialDataStore.FindBy(characterUnitId).EyePatternName);
			_currentLipsyncPattern = NPCAvatarLipSyncDataStore.FindBy(NPCAvatarDefaultFacialDataStore.FindBy(characterUnitId).MouthPatternName);
			_allMeshRenderers = GetAllMeshRenderers(transform);
			_charaIK.SetCharacterUnitID(characterUnitId);
			SetupAnimationNameMap();
			_charaIK.SetModelHipTransform(_hipsRoot);
			SetupCollisionBox2D();
			Initialized = true;
			if (_transformView == null)
			{
				_transformView = gameObject.GetComponent<global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView>();
			}
			_magicaBoneCloths = gameObject.GetComponentsInChildren<global::MagicaCloth.MagicaBoneCloth>();
		}

		private void SetupNavMeshAgent(float defaultSpeed)
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				_navMeshAgent = gameObject.AddComponent<global::UnityEngine.AI.NavMeshAgent>();
				_navMeshAgent.radius = 0.3f;
				_navMeshAgent.height = 0.98f;
				_navMeshAgent.avoidancePriority = 1;
				_navMeshAgent.autoBraking = false;
				_navMeshAgent.stoppingDistance = 0.1f;
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = _navMeshAgent;
				MoveSpeed = defaultSpeed;
				navMeshAgent.speed = defaultSpeed;
				_navMeshAgent.agentTypeID = MysekaiUtility.GetMysekaiAgentTypeId();
			}
		}

		private void SetupAnimationNameMap()
		{
			_originalAnimationNameMap.Clear();
			_animationNameClipMap.Clear();
			global::UnityEngine.AnimationClip[] animationClips = _animator.runtimeAnimatorController.animationClips;
			if (animationClips.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.AnimationClip animationClip = animationClips[(nint)num];
				string text = animationClip.name;
				string originAnimationName = MysekaiUtility.GetOriginAnimationName(text);
				_originalAnimationNameMap.Add(text, originAnimationName);
				_animationNameClipMap.Add(text, animationClip);
				if (num2 + 1 >= animationClips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public bool HasAnimation(string animationName)
		{
			return _originalAnimationNameMap.ContainsKey(animationName);
		}

		public void ClearLastPlayedAnimationName()
		{
			_lastPlayedAnimationName = null;
			_currentOriginalAnimationName = null;
		}

		public void StartPoseContinuityBlend(float durationSeconds, bool blendHipsPosition)
		{
			if (!_isPoseContinuityBlendRunning)
			{
				global::UnityEngine.Transform hipsRoot = _hipsRoot;
				if (!(hipsRoot == null))
				{
					_isPoseContinuityBlendRunning = true;
					PoseContinuityBlendAsync(hipsRoot, durationSeconds, blendHipsPosition).Forget();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PoseContinuityBlendAsync(global::UnityEngine.Transform hips, float durationSeconds, bool blendHipsPosition)
		{
			global::UnityEngine.AnimatorCullingMode previousCullingMode = ((_animator != null) ? _animator.cullingMode : global::UnityEngine.AnimatorCullingMode.AlwaysAnimate);
			if (_animator != null)
			{
				_animator.cullingMode = global::UnityEngine.AnimatorCullingMode.AlwaysAnimate;
			}
			try
			{
				global::UnityEngine.Transform[] bones = hips.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				global::UnityEngine.Quaternion[] capturedRotations = new global::UnityEngine.Quaternion[bones.Length];
				global::UnityEngine.Transform[] array = bones;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					capturedRotations[(nint)num2] = array[(nint)num2].localRotation;
					array = bones;
					num++;
					num2++;
				}
				global::UnityEngine.Quaternion rotation = hips.rotation;
				global::UnityEngine.Quaternion capturedHipsWorldRotation = rotation;
				global::UnityEngine.Vector3 capturedHipsWorldPosition = hips.position;
				float elapsedTime = 0f;
				while (elapsedTime < durationSeconds)
				{
					await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.PostLateUpdate);
					elapsedTime += global::UnityEngine.Time.deltaTime;
					if (hips == null || _isDisposed)
					{
						break;
					}
					float num3 = elapsedTime;
					global::UnityEngine.Transform[] array2 = bones;
					int num4 = array2.Length;
					if (num4 >= 2)
					{
						long num5 = 5L;
						uint num6 = (uint)num4;
						long num7 = 0L;
						while (true)
						{
							if ((uint)(num5 + -4L) >= num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Transform transform = array2[(nint)(num5 + -4L)];
							if (!(transform == null))
							{
								global::UnityEngine.Quaternion[] array3 = capturedRotations;
								if ((uint)(num5 + -4L) >= (uint)array3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (transform is null)
								{
									throw new global::System.NullReferenceException();
								}
								global::UnityEngine.Quaternion a = array3[(nint)(num7 + 1L)];
								global::UnityEngine.Quaternion localRotation = transform.localRotation;
								float t;
								if (!(num3 / durationSeconds < 0f))
								{
									float num8 = num3 / durationSeconds;
									float num9 = 1f;
									float num10 = num8;
									uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
									uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
									t = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
								}
								else
								{
									t = 0f;
								}
								transform.localRotation = global::UnityEngine.Quaternion.Slerp(a, localRotation, t);
							}
							array2 = bones;
							int num13 = array2.Length;
							if (num5 + -3L >= num13)
							{
								break;
							}
							num5++;
							num6 = (uint)num13;
							num7++;
						}
					}
					global::UnityEngine.Quaternion a2 = capturedHipsWorldRotation;
					global::UnityEngine.Quaternion rotation2 = hips.rotation;
					float t2;
					if (!(num3 / durationSeconds < 0f))
					{
						float num14 = num3 / durationSeconds;
						float num15 = 1f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						t2 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
					}
					else
					{
						t2 = 0f;
					}
					hips.rotation = global::UnityEngine.Quaternion.Slerp(a2, rotation2, t2);
					if (blendHipsPosition)
					{
						float x = capturedHipsWorldPosition.x;
						float y = capturedHipsWorldPosition.y;
						float z = capturedHipsWorldPosition.z;
						global::UnityEngine.Vector3 position = hips.position;
						global::UnityEngine.Vector3 position2 = default;
						float num24;
						if (!(num3 / durationSeconds < 0f))
						{
							float num19 = num3 / durationSeconds;
							float num20 = 1f;
							float num21 = num19;
							uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
							uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
							num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
						}
						else
						{
							num24 = 0f;
						}
						float num25 = 0f;
						float num26 = num24;
						uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
						uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
						position2.x = x + ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26)))))) * (position.x - x);
						float num34;
						if (!(num3 / durationSeconds < 0f))
						{
							float num29 = num3 / durationSeconds;
							float num30 = 1f;
							float num31 = num29;
							uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
							uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
							num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
						}
						else
						{
							num34 = 0f;
						}
						float num35 = 0f;
						float num36 = num34;
						uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
						uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
						position2.y = y + ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 & num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 > num35)) ? num35 : num36)))))) * (position.y - y);
						float num44;
						if (!(num3 / durationSeconds < 0f))
						{
							float num39 = num3 / durationSeconds;
							float num40 = 1f;
							float num41 = num39;
							uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
							uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
							num44 = ((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(num41 < num40)) ? num40 : num41))))));
						}
						else
						{
							num44 = 0f;
						}
						float num45 = 0f;
						float num46 = num44;
						uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
						uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
						position2.z = z + ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 & num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 > num45)) ? num45 : num46)))))) * (position.z - z);
						hips.position = position2;
					}
				}
			}
			finally
			{
				_isPoseContinuityBlendRunning = false;
				if (_animator != null)
				{
					_animator.cullingMode = previousCullingMode;
				}
			}
		}

		public void ResetMagicaBoneCloth()
		{
			if (_magicaBoneCloths.IsNullOrEmpty())
			{
				_magicaBoneCloths = gameObject.GetComponentsInChildren<global::MagicaCloth.MagicaBoneCloth>();
			}
			global::MagicaCloth.MagicaBoneCloth[] magicaBoneCloths = _magicaBoneCloths;
			if (magicaBoneCloths.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				magicaBoneCloths[(nint)num].ResetCloth();
				if (num2 + 1 >= magicaBoneCloths.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.NPCAvatarStencilManager>.Instance.Register(this);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.NPCAvatarStencilManager>.Instance.Remove(this);
		}

		public void SetupMaterials()
		{
			global::UnityEngine.SkinnedMeshRenderer headSkinnedMeshRenderer = _headSkinnedMeshRenderer;
			try
			{
				CacheFaceMaterials(headSkinnedMeshRenderer);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogError("マテリアル取得時に例外が発生しました");
				global::CP.LogUtility.LogException(exception);
			}
			bool flag = _headSkinnedMeshRenderer == null;
			_materials = (from m in gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true).SelectMany((global::UnityEngine.Renderer r) => r.sharedMaterials)
				where m != null
				select m).ToArray();
			global::UnityEngine.Material[] materials = _materials;
			if (materials.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					materials[(nint)num].ResetDither();
					if (num + 1L >= materials.Length)
					{
						break;
					}
					num++;
				}
			}
			new global::UnityEngine.GameObject("HeadLocator(Generated)").AddComponent<NPCAvatarHeadLocator>().Setup(transform, _materials);
		}

		private void CacheFaceMaterials(global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer)
		{
			if (!(skinnedMeshRenderer == null))
			{
				global::UnityEngine.Material[] sharedMaterials = skinnedMeshRenderer.sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Material material = sharedMaterials[(nint)num];
						string formatMessage;
						if (material == null)
						{
							formatMessage = $"キャラモデル {gameObject.name} の {num2 + 1} 番目のマテリアルが外れています。データが正しいか確認してください";
							goto IL_01d5;
						}
						if (material.name.Contains("_mouth"))
						{
							_mouthMaterial = material;
						}
						if (material.name.Contains("_eye"))
						{
							if (_eyeMaterial != null)
							{
								formatMessage = "キャラモデル " + gameObject.name + " の eyeマテリアルが複数存在します。データが正しいか確認してください";
								goto IL_01d5;
							}
							_eyeMaterial = new global::UnityEngine.Material(material);
							global::UnityEngine.Material eyeMaterial = _eyeMaterial;
							if (eyeMaterial is not null)
							{
								object obj = eyeMaterial;
								if (((!sharedMaterials.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							sharedMaterials[(nint)num] = eyeMaterial;
						}
						IL_02b5:
						if (num + 1L >= sharedMaterials.Length)
						{
							break;
						}
						num++;
						num2++;
						continue;
						IL_01d5:
						global::CP.LogUtility.LogError(formatMessage);
						goto IL_02b5;
					}
				}
				if (_mouthMaterial == null)
				{
					global::CP.LogUtility.LogError("キャラモデル " + gameObject.name + " の mouthマテリアルが存在しませんでした " + gameObject.name);
				}
				if (_eyeMaterial == null)
				{
					global::CP.LogUtility.LogError("キャラモデル " + gameObject.name + " の eyeマテリアルが存在しませんでした " + gameObject.name);
					return;
				}
				skinnedMeshRenderer.sharedMaterials = sharedMaterials;
				_defaultEyeTexture = _eyeMaterial.GetTexture(MainTex);
				_defaultEyebrowTexture = _eyeMaterial.GetTexture(EyebrowTex);
				_currentEyeTextureIndex = 0;
				RequestEyeTexturesFullMipmap();
				return;
			}
			throw new global::System.Exception("キャラモデル " + gameObject.name + " の SkinnedMeshRenderが存在しません。データが正しいかどうかを確認してください");
		}

		private void RequestEyeTexturesFullMipmap()
		{
			AdditionalEyeTextureSet[] additionalEyeTextureSets = _additionalEyeTextureSets;
			if (additionalEyeTextureSets == null || additionalEyeTextureSets.Length == 0)
			{
				return;
			}
			RequestFullMipmap(_defaultEyeTexture);
			RequestFullMipmap(_defaultEyebrowTexture);
			AdditionalEyeTextureSet[] additionalEyeTextureSets2 = _additionalEyeTextureSets;
			if (additionalEyeTextureSets2.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Texture2D eyeTexture = additionalEyeTextureSets2[(nint)num].EyeTexture;
				global::UnityEngine.Texture2D eyebrowMaskTexture = additionalEyeTextureSets2[(nint)num].EyebrowMaskTexture;
				RequestFullMipmap(eyeTexture);
				RequestFullMipmap(eyebrowMaskTexture);
				if (num + 1L >= additionalEyeTextureSets2.Length)
				{
					break;
				}
				num++;
			}
		}

		private void ClearEyeTexturesFullMipmapRequest()
		{
			AdditionalEyeTextureSet[] additionalEyeTextureSets = _additionalEyeTextureSets;
			if (additionalEyeTextureSets == null || additionalEyeTextureSets.Length == 0)
			{
				return;
			}
			ClearFullMipmapRequest(_defaultEyeTexture);
			ClearFullMipmapRequest(_defaultEyebrowTexture);
			AdditionalEyeTextureSet[] additionalEyeTextureSets2 = _additionalEyeTextureSets;
			if (additionalEyeTextureSets2.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Texture2D eyeTexture = additionalEyeTextureSets2[(nint)num].EyeTexture;
				global::UnityEngine.Texture2D eyebrowMaskTexture = additionalEyeTextureSets2[(nint)num].EyebrowMaskTexture;
				ClearFullMipmapRequest(eyeTexture);
				ClearFullMipmapRequest(eyebrowMaskTexture);
				if (num + 1L >= additionalEyeTextureSets2.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void RequestFullMipmap(global::UnityEngine.Texture texture)
		{
			global::UnityEngine.Texture2D texture2D = ((texture is not null) ? (texture as global::UnityEngine.Texture2D) : null);
			if (!(texture2D == null) && texture2D.streamingMipmaps)
			{
				texture2D.requestedMipmapLevel = 0;
			}
		}

		private static void ClearFullMipmapRequest(global::UnityEngine.Texture texture)
		{
			global::UnityEngine.Texture2D texture2D = ((texture is not null) ? (texture as global::UnityEngine.Texture2D) : null);
			if (!(texture2D == null) && texture2D.streamingMipmaps)
			{
				texture2D.ClearRequestedMipmapLevel();
			}
		}

		private void SetupCollisionBox2D()
		{
			float x = MysekaiConstants.CHARACTER_SIZE_XZ.x;
			float y = MysekaiConstants.CHARACTER_SIZE_XZ.y;
			_collisionBox2D = new MysekaiCollisionBox2D(global::UnityEngine.Vector2.zero, new global::UnityEngine.Vector2
			{
				x = x * 0.5f,
				y = y * 0.5f
			}, 0f);
		}

		public void UpdateView()
		{
			UpdateBlink();
			UpdateMouth();
		}

		private bool IsValidPlayerDistanceTransparent()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
				if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
				{
					return false;
				}
				if (nPCAvatarPresenter.IsTalking)
				{
					return false;
				}
				if (MysekaiUtility.IsPhotoShotMode())
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList;
				int num = 0;
				float num2 = float.MaxValue;
				bool flag = false;
				while (num < ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)list).Count)
				{
					PlayerAvatarPresenter playerAvatarPresenter = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList)[num];
					if (playerAvatarPresenter == null)
					{
						return false;
					}
					global::UnityEngine.Vector3 position = playerAvatarPresenter.Position;
					global::UnityEngine.Vector3 position2 = _hipsRoot.position;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 1.15f)
					{
						float epsilon = global::UnityEngine.Mathf.Epsilon;
						if (global::System.Math.Abs(((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2) - num2) < ((!(((!(global::System.Math.Abs(num2) > global::System.Math.Abs((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2))) ? global::System.Math.Abs((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2) : global::System.Math.Abs(num2)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num2) > global::System.Math.Abs((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2))) ? global::System.Math.Abs((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2) : global::System.Math.Abs(num2)) * 1E-06f)))
						{
							num2 = ((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2);
						}
						else
						{
							NearPlayerKind nearPlayerKind;
							if (playerAvatarPresenter != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player)
							{
								if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
								{
									return false;
								}
								nearPlayerKind = NearPlayerKind.NearOther;
							}
							else
							{
								nearPlayerKind = NearPlayerKind.NearMyself;
							}
							_nearPlayerKind = nearPlayerKind;
							_nearPlayer = playerAvatarPresenter;
							num2 = ((!(num2 < (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))))) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) : num2);
						}
					}
					list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList;
					int num3 = num + 1;
					flag = flag || (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 1.15f;
					num = num3;
				}
				if (flag)
				{
					return true;
				}
				_nearPlayerKind = NearPlayerKind.None;
				_nearPlayer = null;
				return false;
			}
			return false;
		}

		private bool IsValidNPCDistanceTransparent(float npcTransparentDistance, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> otherNPCs)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				if (otherNPCs.Count == 0)
				{
					return false;
				}
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
				if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
				{
					return false;
				}
				if (nPCAvatarPresenter.IsTalking)
				{
					return false;
				}
				if (IsPlayFixtureAction())
				{
					return false;
				}
				int num = 0;
				int count;
				while (true)
				{
					count = otherNPCs.Count;
					if (num >= count)
					{
						return false;
					}
					global::UnityEngine.Vector3 position = otherNPCs[num].HipTransform.position;
					global::UnityEngine.Vector3 position2 = _hipsRoot.position;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < npcTransparentDistance)
					{
						break;
					}
					num++;
				}
				return num < count;
			}
			return false;
		}

		private bool IsDitherEnable()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
				if (global::CP.GameObjectUtility.IsNull(nPCAvatarPresenter))
				{
					return false;
				}
				if (nPCAvatarPresenter.IsTalking)
				{
					return false;
				}
				return !MysekaiUtility.IsPhotoShotMode();
			}
			return false;
		}

		private bool IsPlayFixtureAction()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType != NPCActionStateType.FixtureAction)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType == NPCActionStateType.FixtureActionIdle)
				{
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType == NPCActionStateType.SomeNpcFixtureAction)
				{
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType == NPCActionStateType.SomeNpcFixtureActionIdle)
				{
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType == NPCActionStateType.MainSomeNpcFixtureAction)
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId).CurrentStateType == NPCActionStateType.MainSomeNpcFixtureActionIdle;
			}
			return true;
		}

		public void UpdateMovePositionList(global::System.Collections.Generic.IList<global::Sekai.Mysekai.MovePositionData> positions, bool needToOrder = true)
		{
			_movePositionList = (needToOrder ? OrderByStartDistance(positions) : positions).ToList();
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData> OrderByStartDistance(global::System.Collections.Generic.IList<global::Sekai.Mysekai.MovePositionData> positionDataList)
		{
			if (positionDataList.Any())
			{
				MovePositionData startPos = positionDataList.First();
				return positionDataList.OrderBy((MovePositionData position) =>
				{
					float x = ((MovePositionData)startPos).Position.x;
					float y = ((MovePositionData)startPos).Position.y;
					float z = ((MovePositionData)startPos).Position.z;
					return (float)global::System.Math.Sqrt((z - position.Position.z) * (z - position.Position.z) + ((x - position.Position.x) * (x - position.Position.x) + (y - position.Position.y) * (y - position.Position.y)));
				}).ToList();
			}
			return new global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData>();
		}

		public MovePositionData StepNextPosition()
		{
			MovePositionData result = _movePositionList.FirstOrDefault();
			_movePositionList.RemoveAt(0);
			return result;
		}

		public void ClearMovePositions()
		{
			_movePositionList.Clear();
		}

		public bool HasNextCorner()
		{
			return _movePositionList.Any();
		}

		private void UpdateMouth()
		{
			if (!_isPlayingLipSync)
			{
				LipSync().Forget();
			}
		}

		private void UpdateBlink()
		{
			if (!_isPlayingBlink && !_isPlayingEyeTextureTransition)
			{
				Blink().Forget();
			}
		}

		public void UpdateCollisionBox2D()
		{
			_collisionBox2D?.SetCenter(transform.position);
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CBlink_003Ed__150))]
		private global::Cysharp.Threading.Tasks.UniTask Blink()
		{
			_003CBlink_003Ed__150 obj = new _003CBlink_003Ed__150
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private async global::Cysharp.Threading.Tasks.UniTask LipSync()
		{
			if (_cancellationTokenSource.IsCancellationRequested)
			{
				return;
			}
			if (_isEnableLipSync)
			{
				global::CriWare.CriAtomExOutputAnalyzer analyzer = _analyzer;
				if (analyzer == null || !(analyzer.GetRms(0) < _lipSyncThreshold))
				{
					int middleLipSyncIndex = _currentLipsyncPattern.MiddleLipSyncIndex;
					_isPlayingLipSync = true;
					int num;
					if (middleLipSyncIndex != -1)
					{
						num = 6;
					}
					else
					{
						_ = _currentLipsyncPattern.CloseLipSyncIndex;
						num = 7;
					}
					try
					{
						global::Cysharp.Threading.Tasks.UniTask uniTask3 = default;
						global::Cysharp.Threading.Tasks.UniTask uniTask4 = default;
						global::Cysharp.Threading.Tasks.UniTask uniTask5 = default;
						global::Cysharp.Threading.Tasks.UniTask uniTask6 = default;
						global::Cysharp.Threading.Tasks.UniTask uniTask = default;
						global::Cysharp.Threading.Tasks.UniTask uniTask2 = default;
						switch (num)
						{
						case 6:
							ChangeMouthTexture(middleLipSyncIndex);
							uniTask3 = ChangeMouthTextureRandomTime(_currentLipsyncPattern.OpenLipSyncIndex, LipSyncMiddleTimeMin, LipSyncMiddleTimeMax);
							goto case 5;
						case 5:
							await uniTask3;
							uniTask4 = ChangeMouthTextureRandomTime(_currentLipsyncPattern.MiddleLipSyncIndex, LipSyncCloseTimeMin, LipSyncCloseTimeMax);
							goto case 4;
						case 4:
							await uniTask4;
							uniTask5 = ChangeMouthTextureRandomTime(_currentLipsyncPattern.CloseLipSyncIndex, LipSyncMiddleTimeMin, LipSyncMiddleTimeMax);
							goto case 3;
						case 3:
							await uniTask5;
							uniTask6 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(LipSyncCloseTimeMin, LipSyncCloseTimeMax), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
							goto case 2;
						case 2:
							await uniTask6;
							return;
						case 7:
							ChangeMouthTexture(_currentLipsyncPattern.CloseLipSyncIndex);
							uniTask = ChangeMouthTextureRandomTime(_currentLipsyncPattern.OpenLipSyncIndex, LipSyncCloseTimeMin, LipSyncCloseTimeMax);
							goto case 1;
						case 1:
							await uniTask;
							uniTask2 = global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(LipSyncOpenTimeMin, LipSyncOpenTimeMax), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
							break;
						}
						await uniTask2;
						return;
					}
					finally
					{
						_isPlayingLipSync = false;
					}
				}
				ChangeMouthTexture(_currentLipsyncPattern.CloseLipSyncIndex);
				await global::Cysharp.Threading.Tasks.UniTask.Yield(_cancellationTokenSource.Token);
			}
			else
			{
				ChangeMouthTexture(_currentLipsyncPattern.CloseLipSyncIndex);
				await global::Cysharp.Threading.Tasks.UniTask.Yield(_cancellationTokenSource.Token);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeMouthTextureRandomTime(int index, int rangeS, int rangeE)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(rangeS, rangeE), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			ChangeMouthTexture(index);
		}

		private void ChangeEyeTexture(int index, int? textureIndexOverride = null)
		{
			if (!(_headSkinnedMeshRenderer == null))
			{
				ApplyEyeTextureIfNeeded((!textureIndexOverride.HasValue) ? _currentEyeBlinkPattern.TextureIndex : textureIndexOverride.GetValueOrDefault());
				float x = _eyeOneTextureSize.x;
				float y = _eyeOneTextureSize.y;
				float x2 = _eyeTextureSize.x;
				float y2 = _eyeTextureSize.y;
				if (_eyeMaterial != null)
				{
					_eyeMaterial.SetTextureOffset(MainTex, new global::UnityEngine.Vector2
					{
						x = x * (float)(((index <= 1) ? 1 : index) + -1 - (int)((uint)((((index <= 1) ? 1 : index) + -1 >= 0) ? (((index <= 1) ? 1 : index) + -1) : (((index <= 1) ? 1 : index) + 2)) >> 2 << 2)) / x2,
						y = (float)((int)((uint)((((index <= 1) ? 1 : index) + -1 >= 0) ? (((index <= 1) ? 1 : index) + -1) : (((index <= 1) ? 1 : index) + 2)) >> 2 << 2) >> 2) * -y / y2
					});
				}
			}
		}

		private bool CanApplyEyeTexture(int textureIndex)
		{
			if (textureIndex != 0)
			{
				if ((uint)textureIndex >> 31 << 31 == 0)
				{
					AdditionalEyeTextureSet[] additionalEyeTextureSets = _additionalEyeTextureSets;
					if (additionalEyeTextureSets == null)
					{
						return false;
					}
					if (additionalEyeTextureSets.Length < textureIndex)
					{
						return false;
					}
					return additionalEyeTextureSets[textureIndex + -1].EyeTexture != null;
				}
				return false;
			}
			return true;
		}

		private void ApplyEyeTextureIfNeeded(int textureIndex)
		{
			int num;
			if (CanApplyEyeTexture(textureIndex))
			{
				num = textureIndex;
			}
			else
			{
				if (_lastFallbackLoggedEyeTextureIndex != textureIndex)
				{
					global::CP.LogUtility.LogError($"追加の目テクスチャが未設定のため標準テクスチャへフォールバックします character:{CharacterUnitId}, textureIndex:{textureIndex}");
					_lastFallbackLoggedEyeTextureIndex = textureIndex;
				}
				num = 0;
			}
			if (num != _currentEyeTextureIndex && !(_eyeMaterial == null))
			{
				global::UnityEngine.Texture value;
				global::UnityEngine.Material eyeMaterial;
				if (num != 0)
				{
					AdditionalEyeTextureSet[] additionalEyeTextureSets = _additionalEyeTextureSets;
					global::UnityEngine.Texture2D eyeTexture = additionalEyeTextureSets[num + -1].EyeTexture;
					global::UnityEngine.Texture2D eyebrowMaskTexture = additionalEyeTextureSets[num + -1].EyebrowMaskTexture;
					_eyeMaterial.SetTexture(MainTex, eyeTexture);
					value = ((!(eyebrowMaskTexture != null)) ? _defaultEyebrowTexture : eyebrowMaskTexture);
					eyeMaterial = _eyeMaterial;
				}
				else
				{
					_eyeMaterial.SetTexture(MainTex, _defaultEyeTexture);
					eyeMaterial = _eyeMaterial;
					value = _defaultEyebrowTexture;
				}
				eyeMaterial.SetTexture(EyebrowTex, value);
				_currentEyeTextureIndex = num;
			}
		}

		private void ChangeMouthTexture(int index)
		{
			if (!(_headSkinnedMeshRenderer == null))
			{
				float x = _mouthOneTextureSize.x;
				float y = _mouthOneTextureSize.y;
				float x2 = _mouthTextureSize.x;
				float y2 = _mouthTextureSize.y;
				if (_mouthMaterial != null)
				{
					_mouthMaterial.SetTextureOffset(MainTex, new global::UnityEngine.Vector2
					{
						x = x * (float)(((index <= 1) ? 1 : index) + -1 - (int)((uint)((((index <= 1) ? 1 : index) + -1 >= 0) ? (((index <= 1) ? 1 : index) + -1) : (((index <= 1) ? 1 : index) + 2)) >> 2 << 2)) / x2,
						y = (float)((int)((uint)((((index <= 1) ? 1 : index) + -1 >= 0) ? (((index <= 1) ? 1 : index) + -1) : (((index <= 1) ? 1 : index) + 2)) >> 2 << 2) >> 2) * -y / y2
					});
				}
			}
		}

		public void SetNavMeshAgentActive(bool isActive)
		{
			if (!global::CP.GameObjectUtility.IsNull(_navMeshAgent))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = _navMeshAgent;
				global::UnityEngine.AI.NavMeshAgent navMeshAgent2;
				float acceleration;
				if (isActive)
				{
					navMeshAgent.angularSpeed = 256f;
					navMeshAgent2 = _navMeshAgent;
					acceleration = 12f;
				}
				else
				{
					navMeshAgent.angularSpeed = 0f;
					navMeshAgent2 = _navMeshAgent;
					acceleration = 0f;
				}
				navMeshAgent2.acceleration = acceleration;
				SetStopNavMeshAgent(!isActive);
			}
		}

		public void SetStopNavMeshAgent(bool stop)
		{
			if (!global::CP.GameObjectUtility.IsNull(_navMeshAgent) && _navMeshAgent.isOnNavMesh)
			{
				_navMeshAgent.velocity = global::UnityEngine.Vector3.zero;
				_navMeshAgent.speed = 0f;
				_navMeshAgent.acceleration = 0f;
				_navMeshAgent.isStopped = stop;
			}
		}

		public void RestoreAnimation()
		{
			if (_animator.GetCurrentAnimatorClipInfo(0).Length != 0 && !string.IsNullOrEmpty(_lastPlayedAnimationName))
			{
				PlayAnimationAsync(MysekaiUtility.GetOriginAnimationName(_lastPlayedAnimationName) + "_L").Forget();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeAnimationWithSuffixAsync(int unitId, string originalAnimationName, bool hasExitTime, NPCAvatarMotioSuffixType type, global::System.Action onEndCallback = null, float animationSpeed = 1f, bool playEndMotion = true, float animationBlendTime = 0.5f)
		{
			if (string.IsNullOrEmpty(originalAnimationName))
			{
				return;
			}
			global::System.Threading.CancellationTokenSource animationCancelTokenSource = _animationCancelTokenSource;
			if (animationCancelTokenSource != null && !animationCancelTokenSource.IsCancellationRequested)
			{
				_animationCancelTokenSource.Cancel();
				_animationCancelTokenSource.Dispose();
				_animationCancelTokenSource = new global::System.Threading.CancellationTokenSource();
			}
			try
			{
				if (playEndMotion)
				{
					await TryPlayPrevEndAnimationAsync(hasExitTime, _animationCancelTokenSource.Token, animationBlendTime);
				}
				if ((uint)type <= 3u)
				{
					switch (type)
					{
					case NPCAvatarMotioSuffixType.OneShot:
						await PlaySuffixAnimationAsync(originalAnimationName, "_O", animationBlendTime, _animationCancelTokenSource.Token, null, animationSpeed);
						break;
					case NPCAvatarMotioSuffixType.End:
						await PlaySuffixAnimationAsync(originalAnimationName, "_E", animationBlendTime, _animationCancelTokenSource.Token, null, animationSpeed);
						break;
					case NPCAvatarMotioSuffixType.Loop:
						await PlaySuffixAnimationAsync(originalAnimationName, "_L", animationBlendTime, _animationCancelTokenSource.Token, null, animationSpeed);
						break;
					default:
						await PlaySuffixAnimationAsync(originalAnimationName, "_S", animationBlendTime, _animationCancelTokenSource.Token, null, animationSpeed);
						break;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				onEndCallback?.Invoke();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeAnimationAsync(int unitId, string animationName, bool hasExitTime, global::System.Action onEndCallback = null, float animationSpeed = 1f, bool playEndMotion = true, float animationBlendTime = 0.5f)
		{
			if (string.IsNullOrEmpty(animationName) || IsCurrentPlayingAnimationSameAs(animationName))
			{
				return;
			}
			global::System.Threading.CancellationTokenSource animationCancelTokenSource = _animationCancelTokenSource;
			if (animationCancelTokenSource != null && !animationCancelTokenSource.IsCancellationRequested)
			{
				_animationCancelTokenSource.Cancel();
				_animationCancelTokenSource.Dispose();
				_animationCancelTokenSource = new global::System.Threading.CancellationTokenSource();
			}
			try
			{
				global::System.Threading.CancellationToken ct = _animationCancelTokenSource.Token;
				if (playEndMotion)
				{
					await TryPlayPrevEndAnimationAsync(hasExitTime, ct, animationBlendTime);
					if (ct.IsCancellationRequested)
					{
						return;
					}
				}
				bool flag = animationName.EndsWith("_O");
				global::System.Threading.CancellationToken ct2 = ct;
				if (flag)
				{
					await PlayOneShotAnimationAsync(animationName, animationBlendTime, ct2, null, animationSpeed);
					return;
				}
				await PlaySuffixAnimationAsync(animationName, "_S", animationBlendTime, ct2, null, animationSpeed);
				await PlaySuffixAnimationAsync(animationName, "_L", animationBlendTime, ct, null, animationSpeed);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				onEndCallback?.Invoke();
			}
		}

		private bool IsCurrentPlayingAnimationSameAs(string animationName)
		{
			string originAnimationName = MysekaiUtility.GetOriginAnimationName(animationName);
			bool flag = string.IsNullOrEmpty(originAnimationName);
			string currentOriginalAnimationName = _currentOriginalAnimationName;
			return ((!flag) ? originAnimationName : animationName) == currentOriginalAnimationName;
		}

		private void CrossFadeAnimation(string animationName, float crossFadeTime, float animationSpeed = 1f)
		{
			if (_isDisposed || !_originalAnimationNameMap.TryGetValue(animationName, out var value) || global::CP.GameObjectUtility.IsNull(_animator))
			{
				return;
			}
			_currentOriginalAnimationName = value;
			_animator.enabled = true;
			_animator.speed = animationSpeed;
			if (string.IsNullOrEmpty(_lastPlayedAnimationName))
			{
				if (_hasEverPlayedAnimation)
				{
					StartPoseContinuityBlend(0.25f, blendHipsPosition: false);
				}
				global::Sekai.Extensions.AnimatorExtensions.PlayAsync(_animator, animationName, _cancellationTokenSource.Token).Forget();
				_lastPlayedAnimationName = animationName;
				_hasEverPlayedAnimation = true;
			}
			else if (!(_lastPlayedAnimationName == animationName))
			{
				_animator.CrossFadeInFixedTime(animationName, crossFadeTime);
				_lastPlayedAnimationName = animationName;
				_hasEverPlayedAnimation = true;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(string animationName, global::System.Action onEndCallback = null, float animationSpeed = 1f, float animationBlendTime = 0.5f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			using global::System.Threading.CancellationTokenSource linkedCts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, _cancellationTokenSource.Token);
			global::System.Threading.CancellationToken token = linkedCts.Token;
			CrossFadeAnimation(animationName, animationBlendTime, animationSpeed);
			global::UnityEngine.AnimationClip animationClip = FindAnimationClip(animationName);
			if (!(animationClip == null))
			{
				float length = animationClip.length;
				int millisecondsDelay;
				if (length * 1000f * animationSpeed == float.PositiveInfinity)
				{
					millisecondsDelay = int.MinValue;
				}
				else
				{
					float num = length * 1000f * animationSpeed;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
				onEndCallback?.Invoke();
			}
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private global::UnityEngine.AnimationClip FindAnimationClip(string animationName)
		{
			return _animationNameClipMap.GetValueOrDefault(animationName);
		}

		public bool TryGetAnimationClipLength(string fullAnimationName, out float length)
		{
			global::UnityEngine.AnimationClip animationClip = FindAnimationClip(fullAnimationName);
			bool flag = animationClip == null;
			length = ((!flag) ? animationClip.length : 0f);
			return !flag;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> TryPlayPrevEndAnimationAsync(bool hasExitTime, global::System.Threading.CancellationToken ct, float animationBlendTime)
		{
			bool result;
			if (hasExitTime)
			{
				result = true;
			}
			else
			{
				NPCAvatarView nPCAvatarView = this;
				if (!nPCAvatarView._ct.IsCancellationRequested)
				{
					string currentOriginalAnimationName = nPCAvatarView._currentOriginalAnimationName;
					string key = currentOriginalAnimationName + "_E";
					if (!nPCAvatarView._animator.runtimeAnimatorController.animationClips.Any((global::UnityEngine.AnimationClip clip) => clip == null))
					{
						if (nPCAvatarView._animationNameClipMap.ContainsKey(key))
						{
							await nPCAvatarView.PlaySuffixAnimationAsync(currentOriginalAnimationName, "_E", animationBlendTime, ct);
						}
						result = true;
						return result;
					}
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "AnimationClipがnullでした : " + currentOriginalAnimationName + " AnimationContlollerを確認してください");
				}
				result = false;
				return result;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlaySuffixAnimationAsync(string animationName, string suffix, float crossFadeTime, global::System.Threading.CancellationToken ct, global::System.Action onEndCallback = null, float animationSpeed = 1f)
		{
			string animationName2 = animationName + suffix;
			CrossFadeAnimation(animationName2, crossFadeTime, animationSpeed);
			if (suffix == "_L")
			{
				onEndCallback?.Invoke();
			}
			else if (!(_animator == null))
			{
				global::UnityEngine.AnimationClip animationClip = FindAnimationClip(animationName2);
				if (animationClip == null)
				{
					global::UnityEngine.Debug.LogError("Animation clip not found: " + animationName);
					return;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(animationClip.length / animationSpeed), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				onEndCallback?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayOneShotAnimationAsync(string animationName, float crossFadeTime, global::System.Threading.CancellationToken ct, global::System.Action onEndCallback = null, float animationSpeed = 1f)
		{
			CrossFadeAnimation(animationName, crossFadeTime, animationSpeed);
			global::UnityEngine.AnimationClip animationClip = FindAnimationClip(animationName);
			if (animationClip == null)
			{
				global::UnityEngine.Debug.LogError("Animation clip not found: " + animationName);
				return;
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(animationClip.length / animationSpeed), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			onEndCallback?.Invoke();
		}

		public void SetBlinkEnabled(string patternName, bool blinkEnabled)
		{
			_isBlinkEnabled = blinkEnabled;
			_currentEyeBlinkPattern = NPCAvatarEyeDataStore.FindBy(patternName);
			ChangeEyeTexture(_currentEyeBlinkPattern.OpenEyeIndex);
		}

		public void SetBlinkEnabled(bool blinkEnabled)
		{
			_isBlinkEnabled = blinkEnabled;
		}

		public void SetLipSyncEnabled(bool isEnabled, global::CriWare.CriAtomExOutputAnalyzer analyzer = null)
		{
			_isEnableLipSync = isEnabled;
			_analyzer = analyzer;
		}

		public void ShowEmoticon(AvatarEmoticonParticleView emoticonParticle, global::UnityEngine.Camera camera = null, bool isPlaySE = true, bool useRootTransform = true)
		{
			_emoticonViews.Add(emoticonParticle);
			SetEmoticonTransform(emoticonParticle, camera, useRootTransform, isPlaySE);
			SetParentEmoticon(emoticonParticle);
		}

		private void SetEmoticonTransform(AvatarEmoticonParticleView emoticonParticle, global::UnityEngine.Camera camera, bool useRootTransform, bool isPlaySE)
		{
			emoticonParticle.Setup(((!useRootTransform) ? _hipsRoot : transform).gameObject, camera, isPlaySE);
		}

		private void SetParentEmoticon(AvatarEmoticonParticleView emoticonParticle)
		{
			global::UnityEngine.Transform transform;
			global::UnityEngine.Transform parent;
			switch (emoticonParticle.AvatarEmoticonRootType)
			{
			default:
				transform = emoticonParticle.transform;
				parent = _hipsRoot;
				break;
			case AvatarEmoticonRootType.Face:
				transform = emoticonParticle.transform;
				parent = _headRoot;
				break;
			case AvatarEmoticonRootType.Spine:
				transform = emoticonParticle.transform;
				parent = _spineRoot;
				break;
			case AvatarEmoticonRootType.Hips:
				transform = emoticonParticle.transform;
				parent = _hipsRoot;
				break;
			}
			transform.SetParent(parent, worldPositionStays: false);
		}

		public void ShowEmoticon(AvatarEmoticonSpriteView emoticonSpriteView, global::UnityEngine.Camera camera = null, bool isPlaySE = true)
		{
			_emoticonViews.Add(emoticonSpriteView);
			emoticonSpriteView.Setup(_headTopRoot.gameObject, camera, isPlaySE);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DeleteEmoticonAsync(global::System.Threading.CancellationToken ct)
		{
			int i = 0;
			int num = 0;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> emoticonViews;
			while (true)
			{
				emoticonViews = _emoticonViews;
				if (num >= emoticonViews.Count)
				{
					break;
				}
				await emoticonViews[num].DisposeAsync(ct);
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			emoticonViews.Clear();
		}

		public void DestroyImmediateEmoticon()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> emoticonViews = _emoticonViews;
			for (int num = 0; num < emoticonViews.Count; num++)
			{
				emoticonViews[num].DisposeImmediate();
				emoticonViews = _emoticonViews;
			}
			emoticonViews.Clear();
		}

		public void ResetAnimatorParameters()
		{
			if (_animator == null)
			{
				return;
			}
			global::UnityEngine.AnimatorControllerParameter[] parameters = _animator.parameters;
			if (parameters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.AnimatorControllerParameter animatorControllerParameter = parameters[(nint)num];
				if (animatorControllerParameter.type == global::UnityEngine.AnimatorControllerParameterType.Bool)
				{
					_animator.SetBool(animatorControllerParameter.name, value: false);
				}
				else if (animatorControllerParameter.type == global::UnityEngine.AnimatorControllerParameterType.Trigger)
				{
					_animator.ResetTrigger(animatorControllerParameter.name);
				}
				if (num2 + 1 >= parameters.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetAnimatorParameter(string name, bool sts)
		{
			if (_animator == null)
			{
				return;
			}
			ResetAnimatorParameters();
			global::UnityEngine.AnimatorControllerParameter[] parameters = _animator.parameters;
			if (parameters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.AnimatorControllerParameter animatorControllerParameter = parameters[(nint)num];
				if (animatorControllerParameter.type == global::UnityEngine.AnimatorControllerParameterType.Bool && animatorControllerParameter.name == name)
				{
					_animator.SetBool(animatorControllerParameter.name, sts);
				}
				else if (animatorControllerParameter.type == global::UnityEngine.AnimatorControllerParameterType.Trigger && animatorControllerParameter.name == name)
				{
					_animator.SetTrigger(animatorControllerParameter.name);
				}
				if (num2 + 1 >= parameters.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateDitherAlpha(global::UnityEngine.Camera avatarCamera, global::Sekai.Mysekai.Data.MysekaiGraphicsConfig config)
		{
			bool flag = IsNearNPC();
			bool flag2 = IsValidPlayerDistanceTransparent();
			float num;
			if (!flag)
			{
				num = 1f;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _otherNPCs.GetEnumerator();
				float num2 = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Vector3 position = enumerator.Current.Position;
						global::UnityEngine.Vector3 position2 = transform.position;
						if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 0.46f)
						{
							num2 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
							break;
						}
						num2 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (!(num2 < 0.46f))
				{
					num = 1f;
				}
				else
				{
					if (!global::CP.GameObjectUtility.IsNull(_navMeshAgent))
					{
						_navMeshAgent.obstacleAvoidanceType = global::UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
					}
					float num8;
					if (!(num2 / 0.46f < 0f))
					{
						float num3 = num2 / 0.46f;
						float num4 = 1f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5)))))) * 0.8f + 0.2f;
					}
					else
					{
						num8 = 0.2f;
					}
					num = num8;
				}
			}
			float num9;
			if (flag2)
			{
				bool isTpsMode = IsTpsMode;
				NearPlayerKind nearPlayerKind = _nearPlayerKind;
				if (isTpsMode)
				{
					if ((uint)nearPlayerKind < 1u)
					{
						num9 = 1f;
					}
					else if ((uint)(nearPlayerKind + -1) > 1u)
					{
						num9 = 1f;
					}
					else
					{
						global::UnityEngine.Vector3 position3 = _nearPlayer.Position;
						global::UnityEngine.Vector3 position4 = transform.position;
						float num10 = (float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y)));
						float num11 = 0.45f;
						float num12 = num10;
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						float num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12)))))) / 0.45f;
						float num16 = 1f;
						float num17 = num15;
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						num9 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17)))))) * 0.8f + 0.2f;
					}
				}
				else
				{
					switch (nearPlayerKind)
					{
					default:
						num9 = 1f;
						break;
					case NearPlayerKind.NearMyself:
						num9 = GetDitherAlpha(avatarCamera, config);
						break;
					case NearPlayerKind.NearOther:
					{
						global::UnityEngine.Vector3 position5 = _nearPlayer.Position;
						global::UnityEngine.Vector3 position6 = transform.position;
						float num20 = (float)global::System.Math.Sqrt((position5.z - position6.z) * (position5.z - position6.z) + ((position5.x - position6.x) * (position5.x - position6.x) + (position5.y - position6.y) * (position5.y - position6.y)));
						float num21 = 0.45f;
						float num22 = num20;
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
						uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						float num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22)))))) / 0.45f;
						float num26 = 1f;
						float num27 = num25;
						uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
						uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
						num9 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27)))))) * 0.8f + 0.2f;
						break;
					}
					}
					global::UnityEngine.Vector3 position7 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
					global::UnityEngine.Vector3 position8 = transform.position;
					bool isTpsMode2 = IsTpsMode;
					if ((float)global::System.Math.Sqrt((position7.z - position8.z) * (position7.z - position8.z) + ((position7.x - position8.x) * (position7.x - position8.x) + (position7.y - position8.y) * (position7.y - position8.y))) < 1.15f && !isTpsMode2)
					{
						float ditherAlpha = GetDitherAlpha(avatarCamera, config);
						num9 = ((!(ditherAlpha < num9)) ? num9 : ditherAlpha);
					}
				}
			}
			else
			{
				num9 = 1f;
			}
			float num30;
			if (!IsTpsMode)
			{
				num30 = ((!(num9 < num)) ? num : num9);
			}
			else if (!IsDitherEnable())
			{
				num30 = ((!(num9 < num)) ? num : num9);
			}
			else
			{
				float ditherAlpha2 = GetDitherAlpha(avatarCamera, config);
				num30 = ((!(((!(num9 < num)) ? num : num9) < ditherAlpha2)) ? ditherAlpha2 : ((!(num9 < num)) ? num : num9));
			}
			SetDitherAlpha(num30);
			global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> allMeshRenderers = _allMeshRenderers;
			if (allMeshRenderers == null)
			{
				return;
			}
			foreach (global::UnityEngine.SkinnedMeshRenderer item in allMeshRenderers)
			{
				if (!(item == null))
				{
					item.shadowCastingMode = (global::UnityEngine.Rendering.ShadowCastingMode)(((num30 != 0f) ? 1 : 0) & 1);
				}
			}
		}

		private bool IsNearPlayer()
		{
			return IsValidPlayerDistanceTransparent();
		}

		private bool IsNearNPC()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> otherNPCs = _otherNPCs;
			int count = otherNPCs.Count;
			otherNPCs.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList;
			for (int num = 0; num < nPCList.Count; num++)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList[num];
				if (nPCAvatarPresenter.CharacterUnitId != CharacterUnitId)
				{
					_otherNPCs.Add(nPCAvatarPresenter);
				}
				nPCList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList;
			}
			return IsValidNPCDistanceTransparent(0.46f, _otherNPCs);
		}

		private float GetDitherAlpha(global::UnityEngine.Camera avatarCamera, global::Sekai.Mysekai.Data.MysekaiGraphicsConfig config)
		{
			global::UnityEngine.Vector3 vector = avatarCamera.WorldToScreenPoint(transform.position);
			float nearClipPlane = avatarCamera.nearClipPlane;
			bool flag = MysekaiUtility.IsPhotoShotMode();
			float npcDitherStartDistanceOffsetInPhotoMode = config.NpcDitherStartDistanceOffsetInPhotoMode;
			float npcDitherStartDistanceOffset = config.NpcDitherStartDistanceOffset;
			bool flag2 = MysekaiUtility.IsPhotoShotMode();
			float npcDitherDistanceFallOffInPhotoMode = config.NpcDitherDistanceFallOffInPhotoMode;
			float npcDitherDistanceFallOff = config.NpcDitherDistanceFallOff;
			float result;
			if (!((vector.z - (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode))) / (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode) + ((!flag2) ? npcDitherDistanceFallOff : npcDitherDistanceFallOffInPhotoMode) - (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode))) < 0f))
			{
				float num = (vector.z - (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode))) / (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode) + ((!flag2) ? npcDitherDistanceFallOff : npcDitherDistanceFallOffInPhotoMode) - (nearClipPlane + ((!flag) ? npcDitherStartDistanceOffset : npcDitherStartDistanceOffsetInPhotoMode)));
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				result = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		public void SetDitherAlpha(float alpha)
		{
			global::UnityEngine.Material[] materials = _materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = materials[(nint)num];
				if (!(material == null))
				{
					material.SetDitherAlpha(alpha);
				}
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeMaterialBrightnessAsync(float startBrightness, float endBrightness, float duration, global::System.Threading.CancellationToken ct)
		{
			if (_isDisposed)
			{
				return;
			}
			float time = global::UnityEngine.Time.time;
			float startTime = time;
			float endTime = time + duration;
			while (global::UnityEngine.Time.time < endTime && !ct.IsCancellationRequested)
			{
				float time2 = global::UnityEngine.Time.time;
				float num = startTime;
				NPCAvatarView nPCAvatarView = this;
				float num7;
				if (!((time2 - num) / duration < 0f))
				{
					float num2 = (time2 - num) / duration;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				nPCAvatarView.UpdateMaterialBrightness(startBrightness + num7 * (endBrightness - startBrightness));
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
		}

		public void SetTransparencyEnabled(bool isShow)
		{
			global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> allMeshRenderers = _allMeshRenderers;
			if (allMeshRenderers.Count == 0)
			{
				return;
			}
			foreach (global::UnityEngine.SkinnedMeshRenderer item in allMeshRenderers)
			{
				item.enabled = isShow;
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> GetAllMeshRenderers(global::UnityEngine.Transform parent)
		{
			global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> list = new global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer>();
			FindMeshRenderersRecursively(parent, list);
			return list;
		}

		private void FindMeshRenderersRecursively(global::UnityEngine.Transform current, global::System.Collections.Generic.List<global::UnityEngine.SkinnedMeshRenderer> meshRenderers)
		{
			global::UnityEngine.SkinnedMeshRenderer component = current.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
			if (component != null)
			{
				meshRenderers.Add(component);
			}
			foreach (object item in current)
			{
				if (item != null)
				{
					bool flag = item is global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Transform transform = item as global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				FindMeshRenderersRecursively(item as global::UnityEngine.Transform, meshRenderers);
			}
		}

		public void Dispose()
		{
			ClearEyeTexturesFullMipmapRequest();
			if (_eyeMaterial != null)
			{
				UnityEngine.Object.Destroy(_eyeMaterial);
				_eyeMaterial = null;
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				if (!cancellationTokenSource.IsCancellationRequested)
				{
					_cancellationTokenSource.Cancel();
				}
				if (!_emoticonViews.IsNullOrEmpty())
				{
					_emoticonViews.ForEach((IAvatarEmoticonView emoticonView) =>
					{
						if (!global::CP.GameObjectUtility.IsNull(emoticonView))
						{
							emoticonView.DisposeAsync(_cancellationTokenSource.Token).Forget();
						}
					});
				}
				_cancellationTokenSource.Dispose();
			}
			_doLookAtTweener?.Kill();
			_doLocalRotateTweener?.Kill();
			_cancellationTokenSource = null;
			_isDisposed = true;
			if (this != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public void ChangeEyePattern(string patternName, bool loadFromResources = false)
		{
			NPCAvatarEyeData currentEyeBlinkPattern = _currentEyeBlinkPattern;
			int closeEyeIndex = _currentEyeBlinkPattern.CloseEyeIndex;
			bool blinkEnabled = _currentEyeBlinkPattern.BlinkEnabled;
			int textureIndex = _currentEyeBlinkPattern.TextureIndex;
			try
			{
				NPCAvatarEyeData toPattern = (_currentEyeBlinkPattern = NPCAvatarEyeDataStore.FindBy(patternName, loadFromResources));
				if ((closeEyeIndex >= 1 || toPattern.CloseEyeIndex >= 1) && textureIndex != toPattern.TextureIndex)
				{
					int eyeTextureTransitionGeneration = _eyeTextureTransitionGeneration;
					_eyeTextureTransitionGeneration = eyeTextureTransitionGeneration + 1;
					PlayEyeTextureTransitionBlink(eyeTextureTransitionGeneration + 1, currentEyeBlinkPattern, toPattern).Forget();
				}
				else if (!_isPlayingEyeTextureTransition)
				{
					ChangeEyeTexture(_currentEyeBlinkPattern.OpenEyeIndex);
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.NullReferenceException)
				{
					string fullName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(CharacterUnitId).FullName;
					return;
				}
				throw ex;
			}
		}

		private bool CanPlayEyeTextureTransitionBlink(NPCAvatarEyeData from, NPCAvatarEyeData to)
		{
			if (from.TextureIndex == to.TextureIndex)
			{
				return false;
			}
			if (from.CloseEyeIndex > 0)
			{
				return true;
			}
			return to.CloseEyeIndex > 0;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayEyeTextureTransitionBlink(int generation, NPCAvatarEyeData fromPattern, NPCAvatarEyeData toPattern)
		{
			global::Cysharp.Threading.Tasks.UniTask<bool> uniTask = default;
			_isPlayingEyeTextureTransition = true;
			int closeEyeIndex = fromPattern.CloseEyeIndex;
			int textureIndex = default;
			int num;
			if (closeEyeIndex >= 1)
			{
				textureIndex = fromPattern.TextureIndex;
				num = 0;
			}
			else
			{
				_ = toPattern.TextureIndex;
				num = 1;
			}
			try
			{
				switch (num)
				{
				default:
					ChangeEyeTexture(closeEyeIndex, textureIndex);
					goto IL_0180;
				case 1:
					ChangeEyeTexture(toPattern.CloseEyeIndex, toPattern.TextureIndex);
					goto IL_0180;
				case 2:
					break;
					IL_0180:
					uniTask = global::Cysharp.Threading.Tasks.UniTask.Delay(300, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token).SuppressCancellationThrow();
					break;
				}
				if (!(await uniTask) && generation == _eyeTextureTransitionGeneration)
				{
					ChangeEyeTexture(_currentEyeBlinkPattern.OpenEyeIndex);
				}
			}
			finally
			{
				if (generation == _eyeTextureTransitionGeneration)
				{
					_isPlayingEyeTextureTransition = false;
				}
			}
		}

		public void ChangeLipSyncPattern(string patternName, bool loadFromResources = false)
		{
			try
			{
				_currentLipsyncPattern = NPCAvatarLipSyncDataStore.FindBy(patternName, loadFromResources);
				ChangeMouthTexture(_currentLipsyncPattern.CloseLipSyncIndex);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.NullReferenceException)
				{
					string fullName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(CharacterUnitId).FullName;
					return;
				}
				throw ex;
			}
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}

		public void SetCharaIKTarget(global::UnityEngine.Transform target)
		{
			if (!(_charaIK == null))
			{
				_charaIK.SetIKTarget(target);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> SetCharaIKTargetAsync(global::UnityEngine.Transform target, global::System.Threading.CancellationToken ct)
		{
			return !(_charaIK == null) && await _charaIK.SetIKTargetAsync(target, ct);
		}

		public void SetCharacterIsEnableIK(bool isOn)
		{
			MysekaiCharacterIK charaIK = _charaIK;
			if (isOn)
			{
				charaIK.EnableIK();
			}
			else
			{
				charaIK.DisableIK();
			}
		}

		public void StopMotion()
		{
			_animator.enabled = false;
		}

		public void ForceSetPosition(global::UnityEngine.Vector3 position)
		{
			if (!global::CP.GameObjectUtility.IsNull(_navMeshAgent))
			{
				if (!_navMeshAgent.updatePosition)
				{
					transform.position = position;
				}
				else
				{
					bool flag = _navMeshAgent.Warp(position);
				}
			}
			else
			{
				transform.position = position;
			}
			SendTransformForce();
		}

		public void SendTransformForce()
		{
			if (_transformView != null)
			{
				_transformView.Warp();
				_transformView.ForceSend();
			}
		}

		public void LookAtNavMeshCorner(float npcLookAtTime)
		{
			if (!_navMeshAgent.isStopped && _navMeshAgent.path.corners.Length >= 2)
			{
				global::UnityEngine.Vector3[] corners = _navMeshAgent.path.corners;
				if (1u >= (uint)corners.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = corners[1].x;
				float y = corners[1].y;
				float z = corners[1].z;
				global::UnityEngine.Vector3 position = transform.position;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y))) > 1E-05f)
				{
					float num = (x - position.x) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					float num2 = (y - position.y) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					num3 = (z - position.z) / (float)global::System.Math.Sqrt((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num4 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3[] corners2 = _navMeshAgent.path.corners;
				float z2 = corners2[1].z;
				float x2 = corners2[1].x;
				float y2 = corners2[1].y;
				DoLookAt(new global::UnityEngine.Vector3
				{
					x = num5 * 0.1f + x2,
					y = num4 * 0.1f + y2,
					z = num3 * 0.1f + z2
				}, npcLookAtTime);
			}
		}

		public void LookAt(global::UnityEngine.Vector3 targetPosition)
		{
			transform.LookAt(targetPosition);
		}

		public void DoLookAt(global::UnityEngine.Vector3 towards, float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::UnityEngine.Vector3? up = null)
		{
			global::DG.Tweening.Tweener doLookAtTweener = _doLookAtTweener;
			if (doLookAtTweener != null && doLookAtTweener.IsActive())
			{
				doLookAtTweener.Kill();
			}
			global::UnityEngine.Vector3? up2;
			if (up.HasValue)
			{
				up2 = up;
			}
			else
			{
				global::UnityEngine.Vector3 up3 = global::UnityEngine.Vector3.up;
				up2 = up;
				up2 = up3;
			}
			_doLookAtTweener = transform.DOLookAt(towards, duration, global::DG.Tweening.AxisConstraint.Y, up2).SetEase(ease).Play();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DoLookAtAsync(global::UnityEngine.Vector3 towards, float duration, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::UnityEngine.Vector3? up = null)
		{
			DoLookAt(towards, duration, ease, up);
			await _doLookAtTweener.ToAwaiter();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DoLookAtAsync(global::UnityEngine.Vector3 towards, float duration, global::System.Threading.CancellationToken token, global::DG.Tweening.Ease ease = global::DG.Tweening.Ease.Linear, global::UnityEngine.Vector3? up = null)
		{
			DoLookAt(towards, duration, ease, up);
			await _doLookAtTweener.ToAwaiter(token);
		}

		public void KillRotationTween()
		{
			global::DG.Tweening.Tweener doLookAtTweener = _doLookAtTweener;
			if (doLookAtTweener != null && doLookAtTweener.IsActive())
			{
				doLookAtTweener.Kill();
			}
		}

		public void DOLocalRotate(global::UnityEngine.Vector3 endValue, float duration, global::DG.Tweening.RotateMode mode)
		{
			global::DG.Tweening.Tweener doLocalRotateTweener = _doLocalRotateTweener;
			if (doLocalRotateTweener != null)
			{
				if (!doLocalRotateTweener.IsActive())
				{
					_doLocalRotateTweener = transform.DOLocalRotate(endValue, duration, mode);
					return;
				}
				doLocalRotateTweener.Kill();
			}
			_doLocalRotateTweener = transform.DOLocalRotate(endValue, duration, mode);
		}

		public async global::Cysharp.Threading.Tasks.UniTask DOLocalRotateAsync(global::UnityEngine.Vector3 endValue, float duration, global::DG.Tweening.RotateMode mode, global::System.Threading.CancellationToken token)
		{
			DOLocalRotate(endValue, duration, mode);
			await _doLocalRotateTweener.ToAwaiter(token);
		}

		public void SetLocalRotation(global::UnityEngine.Quaternion euler)
		{
			transform.localRotation = euler;
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays, global::UnityEngine.Vector3 localPosition)
		{
			transform.SetParent(parent, worldPositionStays);
			transform.localPosition = localPosition;
		}

		public void SetParent(global::UnityEngine.Transform parent, bool worldPositionStays = true)
		{
			transform.SetParent(parent, worldPositionStays);
		}

		public void Hide()
		{
			if (_navMeshAgent != null)
			{
				_navMeshAgent.enabled = false;
			}
			gameObject.transform.GetChildren().ForEach((global::UnityEngine.Transform child) =>
			{
				child.gameObject.SetActive(value: false);
			});
		}

		public void Show()
		{
			if (_navMeshAgent != null)
			{
				_navMeshAgent.enabled = true;
			}
			gameObject.SetActive(value: true);
			gameObject.transform.GetChildren().ForEach((global::UnityEngine.Transform child) =>
			{
				child.gameObject.SetActive(value: true);
			});
			if (Initialized)
			{
				RestoreAnimation();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMagicaClothManager>.Instance.RequestReset();
			}
		}

		public void ShowEditor()
		{
			if (_navMeshAgent != null)
			{
				_navMeshAgent.enabled = true;
			}
			gameObject.transform.GetChildren().ForEach((global::UnityEngine.Transform child) =>
			{
				child.gameObject.SetActive(value: true);
			});
			if (Initialized)
			{
				RestoreAnimation();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.NPCAvatarStencilManager>.Instance.Register(this);
			}
		}

		public global::UnityEngine.Transform GetIKTarget()
		{
			return _charaIK.Target;
		}

		public void UpdateMaterialStencil(int stencil)
		{
			CacheMaterialsIfNeeded();
			if (_materials.IsNullOrEmpty())
			{
				return;
			}
			global::UnityEngine.Material[] materials = _materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = materials[(nint)num];
				if (!(material == null))
				{
					material.TrySetInt(ShaderPropertyId.Character.EyebrowStencil, stencil);
				}
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}

		private void CacheMaterialsIfNeeded()
		{
			global::UnityEngine.Material[] materials = _materials;
			if (materials != null && materials.Length != 0)
			{
				return;
			}
			MysekaiMaterialBuilder mysekaiMaterialBuilder = new MysekaiMaterialBuilder();
			_materials = (from material in GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>().SelectMany((global::UnityEngine.SkinnedMeshRenderer r) => r.sharedMaterials)
				where material != null
				select material).ToArray();
			global::UnityEngine.Material[] materials2 = _materials;
			int num = materials2.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (mysekaiMaterialBuilder == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiMaterialBuilder.SetRenderQueue(materials2[(nint)num2]);
				int num4 = materials2.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}

		private void UpdateMaterialBrightness(float brightness)
		{
			if (_materials.IsNullOrEmpty())
			{
				return;
			}
			CacheMaterialsIfNeeded();
			global::UnityEngine.Material[] materials = _materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = materials[(nint)num];
				if (!(material == null))
				{
					material.TrySetFloat(ShaderPropertyId.Character.Brightness, brightness);
				}
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowWarpEffect(bool showsAvatar, float animationDelayTime, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), global::System.Action onFinish = null)
		{
			if (!(await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(animationDelayTime), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow()))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_arrival");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.JoinOtherMysekai, transform.position);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).SuppressCancellationThrow();
				if (_navMeshAgent != null)
				{
					_navMeshAgent.enabled = showsAvatar;
				}
				onFinish?.Invoke();
			}
		}

		public void ShowWarpEffectImmediately()
		{
			if (transform != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_arrival");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.JoinOtherMysekai, transform.position);
			}
		}

		public void SetMeshRendererUpdateWhenOffScreen(bool isEnable)
		{
			if (!(_headSkinnedMeshRenderer == null) && !(_bodySkinnedMeshRenderer == null))
			{
				_headSkinnedMeshRenderer.updateWhenOffscreen = isEnable;
				_bodySkinnedMeshRenderer.updateWhenOffscreen = isEnable;
			}
		}

		public NPCAvatarView()
		{
			_eyeTextureSize.x = 2048f;
			_eyeTextureSize.y = 2048f;
			_eyeOneTextureSize.x = 512f;
			_eyeOneTextureSize.y = 256f;
			_mouthTextureSize.x = 2048f;
			_mouthTextureSize.y = 1024f;
			_mouthOneTextureSize.x = 512f;
			_mouthOneTextureSize.y = 256f;
			_isBlinkEnabled = true;
			_emoticonViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView>();
			_otherNPCs = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			_animationCancelTokenSource = new global::System.Threading.CancellationTokenSource();
			_originalAnimationNameMap = new global::System.Collections.Generic.Dictionary<string, string>();
			_animationNameClipMap = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.AnimationClip>();
			Radius = global::Sekai.ClientConfig.Mysekai.NPCTalkRadius;
			_movePositionList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MovePositionData>();
		}
	}
}
