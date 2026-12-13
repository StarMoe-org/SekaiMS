using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Rendering;
using Sekai.Scripts;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureIdleAnimation : global::UnityEngine.MonoBehaviour
	{
		private const int FACE_WIDTH_TEXTURE_COUNT = 4;

		private static readonly int MainTex_X = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTexOffsetX");

		private static readonly int MainTex_Y = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTexOffsetY");

		private readonly global::UnityEngine.Vector2 _eyeTextureSize;

		private readonly global::UnityEngine.Vector2 _eyeOneTextureSize;

		private readonly global::UnityEngine.Vector2 _mouthTextureSize;

		private readonly global::UnityEngine.Vector2 _mouthOneTextureSize;

		private readonly int _lipSyncOpenTimeMin;

		private readonly int _lipSyncOpenTimeMax;

		private readonly int _lipSyncCloseTimeMin;

		private readonly int _lipSyncCloseTimeMax;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _eyeMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _mouthMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _spriteRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _headRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _spineRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _hipsRoot;

		private int _fixtureId;

		private NPCAvatarEyeData _currentEyeBlinkPattern;

		private NPCAvatarLipSyncData _currentLipSyncPattern;

		private global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline _defaultActionTimeLineMaster;

		private global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline _talkWaitActionTimeLineMaster;

		private global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] _actionTimeLineMasterList;

		private global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline _prevAnimation;

		private FixtureIdleAnimationState _currentState = FixtureIdleAnimationState.WAIT;

		private global::Sekai.Scripts.FixtureIdleAnimationController _currentAction;

		private global::Sekai.ApiData.MasterMysekaiFixture _masterFixture;

		private FixtureIdleAnimationItem _item;

		private bool _isEnableLipSync;

		private global::CriWare.CriAtomExOutputAnalyzer _analyzer;

		private readonly float _lipSyncThreshold;

		private bool _isPlayingLipSync;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> _emoticonViews;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		public global::UnityEngine.Animator Animator => _animator;

		public FixtureIdleAnimationState CurrentState => _currentState;

		public global::Sekai.Scripts.FixtureIdleAnimationController CurrentAction => _currentAction;

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(int fixtureId)
		{
			_fixtureId = fixtureId;
			_item = GetComponentInChildren<FixtureIdleAnimationItem>();
			LoadMasterData();
			SetupMaterial();
			await LoadAssetBundle();
			ChangeInitializeAnimation();
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadAssetBundle()
		{
			try
			{
				string assetBundleName = global::Sekai.AssetBundleNames.GetFixtureTimelineAssetBundleName(_masterFixture.assetbundleName);
				global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(assetBundleName, global::System.Threading.CancellationToken.None);
				if (this == null)
				{
					if (assetBundleLoader != null)
					{
						global::Sekai.AssetBundleUtility.UnloadAssetBundle(assetBundleName);
					}
				}
				else
				{
					_assetBundleLoader = assetBundleLoader;
				}
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("モーションリストの読み込みに失敗:" + ex.Message);
			}
		}

		public void SetupMaterial()
		{
			_eyeMaterial = null;
			_mouthMaterial = null;
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Material mat = sharedMaterials[(nint)num3];
						if (!(_eyeMaterial == null) || !TrySetEyeMaterial(mat))
						{
							if (_mouthMaterial == null)
							{
								bool flag = TrySetMouthMaterial(mat);
							}
							if (_eyeMaterial != null && _mouthMaterial != null)
							{
								break;
							}
						}
						if (num3 + 1L >= sharedMaterials.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private bool TrySetEyeMaterial(global::UnityEngine.Material mat)
		{
			bool flag = mat.name.Contains("eye");
			if (flag)
			{
				_eyeMaterial = mat;
			}
			return flag;
		}

		private bool TrySetMouthMaterial(global::UnityEngine.Material mat)
		{
			bool flag = mat.name.Contains("mouth");
			if (flag)
			{
				_mouthMaterial = mat;
			}
			return flag;
		}

		public void LoadMasterData()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.ExistsInstance)
			{
				return;
			}
			_masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_fixtureId);
			if (_masterFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] masterMysekaiFixtureIdleTimelines = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureIdleTimelines(_fixtureId);
				_defaultActionTimeLineMaster = masterMysekaiFixtureIdleTimelines.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline data) => data.FixtureIdleTimelineType == global::Sekai.MysekaiFixtureIdleTimelineType.initial);
				_actionTimeLineMasterList = masterMysekaiFixtureIdleTimelines.Where((global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline data) => data.FixtureIdleTimelineType == global::Sekai.MysekaiFixtureIdleTimelineType.lottery && data.lotteryWeight > 0).ToArray();
				_talkWaitActionTimeLineMaster = masterMysekaiFixtureIdleTimelines.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline data) => data.FixtureIdleTimelineType == global::Sekai.MysekaiFixtureIdleTimelineType.pending);
			}
			else
			{
				global::CP.LogUtility.LogError("家具のマスタがありません: ID " + _fixtureId);
			}
		}

		public void UpdateMouth()
		{
			if (!_isPlayingLipSync)
			{
				LipSync().Forget();
			}
		}

		public void ChangeEyeBlinkPattern(string patternName)
		{
			_currentEyeBlinkPattern = NPCAvatarEyeDataStore.FindBy(patternName);
			ChangeEyeOffset(_currentEyeBlinkPattern.OpenEyeIndex);
		}

		public void ChangeMouthPattern(string patternName)
		{
			_currentLipSyncPattern = NPCAvatarLipSyncDataStore.FindBy(patternName);
			ChangeMouthOffset(_currentLipSyncPattern.CloseLipSyncIndex);
		}

		public void ChangeEyeOffset(int index)
		{
			if (!(_eyeMaterial == null))
			{
				float x = _eyeOneTextureSize.x;
				float y = _eyeOneTextureSize.y;
				float x2 = _eyeTextureSize.x;
				float y2 = _eyeTextureSize.y;
				_eyeMaterial.SetFloat(MainTex_X, x * (float)(index - (int)((uint)((index >= 0) ? index : (index + 3)) >> 2 << 2)) / x2);
				_eyeMaterial.SetFloat(MainTex_Y, (float)((int)((uint)((index >= 0) ? index : (index + 3)) >> 2 << 2) >> 2) * -y / y2);
			}
		}

		public void ChangeMouthOffset(int index)
		{
			if (!(_mouthMaterial == null))
			{
				float x = _mouthOneTextureSize.x;
				float y = _mouthOneTextureSize.y;
				float x2 = _mouthTextureSize.x;
				float y2 = _mouthTextureSize.y;
				_mouthMaterial.SetFloat(MainTex_X, x * (float)(index - (int)((uint)((index >= 0) ? index : (index + 3)) >> 2 << 2)) / x2);
				_mouthMaterial.SetFloat(MainTex_Y, (float)((int)((uint)((index >= 0) ? index : (index + 3)) >> 2 << 2) >> 2) * -y / y2);
			}
		}

		public void ChangeIdleIfNeeded()
		{
			if (!global::CP.GameObjectUtility.IsNull(_assetBundleLoader))
			{
				string assetbundleName = _defaultActionTimeLineMaster.assetbundleName;
				global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(assetbundleName + ".prefab");
				if (!(gameObject == null))
				{
					ChangeFixtureCharacterAction(gameObject.GetComponent<global::Sekai.Scripts.FixtureIdleAnimationController>(), FixtureIdleAnimationState.WAIT);
				}
			}
		}

		public void ChangeInitializeAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_assetBundleLoader))
			{
				global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("initialize.prefab");
				if (!(gameObject == null))
				{
					ChangeFixtureCharacterAction(gameObject.GetComponent<global::Sekai.Scripts.FixtureIdleAnimationController>(), FixtureIdleAnimationState.TALK_WAIT);
					ChangeEyeOffset(0);
					ChangeMouthOffset(0);
				}
			}
		}

		public void InitializeItem()
		{
			if (!global::CP.GameObjectUtility.IsNull(_item))
			{
				_item.InitializeItemRoot();
			}
		}

		public void ChangeNotTalkAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_assetBundleLoader))
			{
				string assetbundleName = LotteryRandomAction().assetbundleName;
				global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(assetbundleName + ".prefab");
				if (!(gameObject == null))
				{
					ChangeFixtureCharacterAction(gameObject.GetComponent<global::Sekai.Scripts.FixtureIdleAnimationController>(), FixtureIdleAnimationState.RANDOM_ACTION);
				}
			}
		}

		private global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline LotteryRandomAction()
		{
			global::System.Collections.Generic.List<(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline, int)> list = new global::System.Collections.Generic.List<(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline, int)>();
			global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline[] actionTimeLineMasterList = _actionTimeLineMasterList;
			int num3;
			global::System.Collections.Generic.List<(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline, int)>.Enumerator enumerator;
			if (actionTimeLineMasterList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline masterMysekaiFixtureIdleTimeline = actionTimeLineMasterList[(nint)num];
					if (masterMysekaiFixtureIdleTimeline != _prevAnimation)
					{
						int lotteryWeight = masterMysekaiFixtureIdleTimeline.lotteryWeight;
						(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline, int) tuple = default;
						list.Add((masterMysekaiFixtureIdleTimeline, lotteryWeight + num2));
						num2 = lotteryWeight + num2;
					}
					if (num + 1L >= actionTimeLineMasterList.Length)
					{
						break;
					}
					num++;
				}
				num3 = UnityEngine.Random.Range(0, num2);
				enumerator = list.GetEnumerator();
			}
			else
			{
				num3 = UnityEngine.Random.Range(0, 0);
				enumerator = list.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					(global::Sekai.ApiData.MasterMysekaiFixtureIdleTimeline, int) current = enumerator.Current;
					if (num3 > current.Item2)
					{
						continue;
					}
					(_prevAnimation, _) = current;
					return current.Item1;
				}
				return null;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void ChangeTalkWaitAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_assetBundleLoader))
			{
				string assetbundleName = _talkWaitActionTimeLineMaster.assetbundleName;
				global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(assetbundleName + ".prefab");
				if (!(gameObject == null))
				{
					ChangeFixtureCharacterAction(gameObject.GetComponent<global::Sekai.Scripts.FixtureIdleAnimationController>(), FixtureIdleAnimationState.TALK_WAIT);
				}
			}
		}

		private void ChangeFixtureCharacterAction(global::Sekai.Scripts.FixtureIdleAnimationController action, FixtureIdleAnimationState next)
		{
			if (_currentAction != null)
			{
				_currentAction.Stop();
				UnityEngine.Object.Destroy(_currentAction.gameObject);
			}
			InitializeItem();
			_currentState = next;
			_currentAction = UnityEngine.Object.Instantiate(action, transform);
			_currentAction.Setup();
			_currentAction.BindAnimator(this);
			_currentAction.BindFixtureCharacter(this);
			_currentAction.Play();
		}

		public void OnReceiveChangeEyeEvent(int index)
		{
			ChangeEyeOffset(index);
		}

		public void OnReceiveChangeMouthEvent(int index)
		{
			ChangeMouthOffset(index);
		}

		public void ChangeTalkTimeline(string actionName)
		{
			if (!global::CP.GameObjectUtility.IsNull(_assetBundleLoader))
			{
				global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(actionName + ".prefab");
				if (!(gameObject == null))
				{
					ChangeFixtureCharacterAction(gameObject.GetComponent<global::Sekai.Scripts.FixtureIdleAnimationController>(), FixtureIdleAnimationState.TALKING);
				}
			}
		}

		public void StartLipSync(global::CriWare.CriAtomExOutputAnalyzer analyzer)
		{
			_analyzer = analyzer;
			_isEnableLipSync = true;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
		}

		public void StopLipSync()
		{
			_isEnableLipSync = false;
			_isPlayingLipSync = false;
			_analyzer = null;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}

		private async global::Cysharp.Threading.Tasks.UniTask LipSync()
		{
			if (!_isEnableLipSync)
			{
				return;
			}
			try
			{
				global::CriWare.CriAtomExOutputAnalyzer analyzer = _analyzer;
				if (analyzer != null && analyzer.GetRms(0) < _lipSyncThreshold)
				{
					ChangeMouthOffset(_currentLipSyncPattern.CloseLipSyncIndex);
					await global::Cysharp.Threading.Tasks.UniTask.Yield(_cancellationTokenSource.Token);
					return;
				}
				int closeLipSyncIndex = _currentLipSyncPattern.CloseLipSyncIndex;
				_isPlayingLipSync = true;
				ChangeMouthOffset(closeLipSyncIndex);
				await ChangeMouthTextureRandomTime(_currentLipSyncPattern.OpenLipSyncIndex, _lipSyncCloseTimeMin, _lipSyncCloseTimeMax);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(_lipSyncOpenTimeMin, _lipSyncOpenTimeMax), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			}
			finally
			{
				int closeLipSyncIndex2 = _currentLipSyncPattern.CloseLipSyncIndex;
				_isPlayingLipSync = false;
				ChangeMouthOffset(closeLipSyncIndex2);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeMouthTextureRandomTime(int index, int rangeS, int rangeE)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(UnityEngine.Random.Range(rangeS, rangeE + 1), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			ChangeMouthOffset(index);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowEmoticonAsync(string emoticonName, bool isPlaySe, global::UnityEngine.Camera camera = null)
		{
			IAvatarEmoticonView avatarEmoticonView = await EmoticonFactory.CreateEmoticonAsync(emoticonName);
			if (avatarEmoticonView == null)
			{
				global::CP.LogUtility.LogError("EmoticonViewの生成に失敗しました: " + emoticonName);
				return;
			}
			switch (avatarEmoticonView.AvatarEmoticonViewType)
			{
			case AvatarEmoticonViewType.Sprite:
				ShowEmoticonSprite(avatarEmoticonView, camera, isPlaySe);
				break;
			case AvatarEmoticonViewType.Particle:
				ShowEmoticonParticle(avatarEmoticonView, camera, isPlaySe);
				break;
			}
		}

		public void ShowEmoticonParticle(IAvatarEmoticonView emoticonView, global::UnityEngine.Camera targetCamera, bool isPlaySe)
		{
			AvatarEmoticonParticleView avatarEmoticonParticleView = ((emoticonView != null) ? (emoticonView as AvatarEmoticonParticleView) : null);
			if (!(avatarEmoticonParticleView == null))
			{
				_emoticonViews.Add(avatarEmoticonParticleView);
				avatarEmoticonParticleView.Setup(gameObject, targetCamera, isPlaySe);
				avatarEmoticonParticleView.transform.SetParent(transform, worldPositionStays: false);
				avatarEmoticonParticleView.transform.localPosition = global::UnityEngine.Vector3.zero;
				SetParentEmoticon(avatarEmoticonParticleView);
			}
		}

		private void SetParentEmoticon(AvatarEmoticonParticleView emoticonParticle)
		{
			global::UnityEngine.GameObject gameObject = base.gameObject;
			switch (emoticonParticle.AvatarEmoticonRootType)
			{
			case AvatarEmoticonRootType.Face:
				if (!global::CP.GameObjectUtility.IsNull(_headRoot))
				{
					gameObject = _headRoot;
				}
				break;
			case AvatarEmoticonRootType.Spine:
				if (!global::CP.GameObjectUtility.IsNull(_spineRoot))
				{
					gameObject = _spineRoot;
				}
				break;
			default:
				if (!global::CP.GameObjectUtility.IsNull(_hipsRoot))
				{
					gameObject = _hipsRoot;
				}
				break;
			}
			emoticonParticle.transform.SetParent(gameObject.transform, worldPositionStays: false);
		}

		public void ShowEmoticonSprite(IAvatarEmoticonView emoticonView, global::UnityEngine.Camera targetCamera, bool isPlaySe)
		{
			AvatarEmoticonSpriteView avatarEmoticonSpriteView = ((emoticonView != null) ? (emoticonView as AvatarEmoticonSpriteView) : null);
			if (!(avatarEmoticonSpriteView == null))
			{
				_emoticonViews.Add(avatarEmoticonSpriteView);
				avatarEmoticonSpriteView.Setup((!global::CP.GameObjectUtility.IsNull(_spriteRoot)) ? _spriteRoot.gameObject : gameObject, targetCamera, isPlaySe);
			}
		}

		public void DeleteEmoticon()
		{
			if (_emoticonViews.IsNullOrEmpty())
			{
				return;
			}
			foreach (IAvatarEmoticonView item in new global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView>(_emoticonViews))
			{
				item.DisposeImmediate();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> emoticonViews = _emoticonViews;
			int count = emoticonViews.Count;
			emoticonViews.Clear();
		}

		public void Destroy()
		{
			if (_currentAction != null)
			{
				_currentAction.Stop();
				UnityEngine.Object.Destroy(_currentAction.gameObject);
			}
			if (_assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.BundleName, unloadLoadedAssets: true);
				_assetBundleLoader = null;
			}
		}

		public FixtureIdleAnimation()
		{
			_eyeTextureSize.x = 2048f;
			_eyeTextureSize.y = 2048f;
			_eyeOneTextureSize.x = 512f;
			_eyeOneTextureSize.y = 256f;
			_mouthTextureSize.x = 2048f;
			_mouthTextureSize.y = 1024f;
			_mouthOneTextureSize.x = 512f;
			_mouthOneTextureSize.y = 256f;
			_lipSyncOpenTimeMin = 100;
			_lipSyncOpenTimeMax = 300;
			_lipSyncCloseTimeMin = 50;
			_lipSyncCloseTimeMax = 100;
			_lipSyncThreshold = 0.1f;
			_emoticonViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView>();
		}
	}
}
