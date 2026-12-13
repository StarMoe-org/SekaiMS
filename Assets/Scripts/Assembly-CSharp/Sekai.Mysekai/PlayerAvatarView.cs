using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Avatar;
using Sekai.Core.VirtualLive;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarView : global::UnityEngine.MonoBehaviour, global::System.IDisposable, ICollisionOwner, global::Sekai.Mysekai.Timeline.ITimelinePlayerView
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform avatarRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Core.VirtualLive.AvatarCameraRoot cameraRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventSystemGestureHandler gestureHandler;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.TextMesh userNameMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Multi.MysekaiNetworkTransformView _transformView;

		private float _npcRepulsionForce = 1f;

		public global::System.Action<global::Sekai.Mysekai.ICollisionObject> onEnterCollision;

		public global::System.Action<global::Sekai.Mysekai.ICollisionObject> onExitCollision;

		private bool isAnimation;

		private bool _enableObstacleAvoidance;

		private global::UnityEngine.AI.NavMeshAgent navMeshAgent;

		private global::UnityEngine.AI.NavMeshObstacle obstacle;

		private bool existAvater;

		private global::UnityEngine.ParticleSystem _siteMovingEffect;

		private string _uuid;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView> _emoticonViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.IAvatarEmoticonView>();

		private PlayerAvatar avatar;

		private global::UnityEngine.Transform _headTopObject;

		private global::UnityEngine.Transform _avatarHip;

		private global::UnityEngine.GameObject _leftArmObj;

		private global::UnityEngine.GameObject _rightArmObj;

		private global::UnityEngine.GameObject _stepObj;

		public global::UnityEngine.Transform AvatarRoot => avatarRoot;

		public float NpcRepulsionForce => _npcRepulsionForce;

		public global::UnityEngine.Transform Transform { get; private set; }

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				return transform.position;
			}
			set
			{
				transform.position = value;
			}
		}

		public global::UnityEngine.Quaternion Rotation
		{
			get
			{
				return transform.rotation;
			}
			set
			{
				transform.rotation = value;
			}
		}

		public string UUID => _uuid;

		public global::UnityEngine.AI.NavMeshAgent NavMeshAgent { get; private set; }

		public global::System.Action<global::Sekai.Mysekai.PlayerAvatarView> OnClick { get; set; }

		public bool IsAnimation => isAnimation;

		private MysekaiAudienceAvatarInfo AvatarInfo { get; set; }

		public global::System.Action<global::Sekai.Mysekai.PlayerAvatar> OnUpdateAvatar { get; set; }

		private float MoveSpeedWeight { get; set; } = 1f;

		public readonly float DefaultMoveSpeed = 2.5f;

		private readonly global::System.Collections.Generic.List<string> _stepObjLoadedAssetBundleNames = new global::System.Collections.Generic.List<string>();

		public const float PLAYER_RADIUS = 0.15f;

		public global::UnityEngine.Transform Spine { get; private set; }

		public global::UnityEngine.Transform RightArm { get; private set; }

		private global::UnityEngine.Transform RightFoot { get; set; }

		private global::UnityEngine.Transform LeftFoot { get; set; }

		public global::UnityEngine.Transform LeftArm { get; private set; }

		public global::UnityEngine.Transform Step { get; private set; }

		public global::UnityEngine.Transform Head { get; private set; }

		public global::UnityEngine.GameObject StepItemObject => _stepObj;

		public PlayerAvatar Avatar
		{
			get
			{
				return avatar;
			}
			set
			{
				avatar = value;
				existAvater = avatar != null;
			}
		}

		public global::UnityEngine.Collider GestureCollider { get; private set; }

		public PlayerAvatarView ViewObject => this;

		public global::UnityEngine.Animator Animator => avatar.Animator;

		public float Radius => navMeshAgent?.radius ?? 0.15f;

		public MysekaiCollisionBox2D AdditionalCollisionBox { get; private set; }

		public MysekaiPlayerHUD PlayerHud { get; set; }

		public bool IsMine => AvatarInfo.IsMine;

		public bool IsVisible
		{
			get
			{
				if (existAvater)
				{
					return avatar.Visible;
				}
				return false;
			}
		}

		public string UserId => AvatarInfo.UserId;

		public global::UnityEngine.Transform GetAvatarHip()
		{
			return _avatarHip;
		}

		public global::UnityEngine.Transform GetAvatarHead()
		{
			return Head;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySiteMovingEffect(float moveSiteDuration, global::System.Threading.CancellationToken cancellationToken)
		{
			_siteMovingEffect.Play();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(moveSiteDuration), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
			_siteMovingEffect.Stop();
		}

		public void StopSiteMovingEffect()
		{
			_siteMovingEffect.Stop();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(string uuid, MysekaiAudienceAvatarInfo avatarInfo, global::System.Threading.CancellationToken ct)
		{
			_uuid = uuid;
			if (avatarInfo.IsMine)
			{
				NavMeshAgent = gameObject.AddComponent<global::UnityEngine.AI.NavMeshAgent>();
				NavMeshAgent.height = 0.98f;
				NavMeshAgent.agentTypeID = MysekaiUtility.GetMysekaiAgentTypeId();
			}
			Transform = transform;
			AvatarInfo = avatarInfo;
			gameObject.name = "Player" + avatarInfo.UserId;
			global::UnityEngine.TextMesh textMesh = userNameMesh;
			string nickName = avatarInfo.NickName;
			textMesh.text = ((nickName != null) ? nickName : "");
			userNameMesh.gameObject.SetActive(value: false);
			await ActivateAsync(ct);
			if (!ct.IsCancellationRequested)
			{
				GetSpine();
				GetArm();
				GetFoot();
				GetHead();
				GetHip();
				CreateHeadTopObject();
				SetUpAdditionalCollisionBox();
			}
		}

		private void CreateHeadTopObject()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localPosition = new global::UnityEngine.Vector3
			{
				y = 0.85f
			};
			_headTopObject = gameObject.transform;
		}

		private void SetUpAdditionalCollisionBox()
		{
			AdditionalCollisionBox = new MysekaiCollisionBox2D(global::UnityEngine.Vector2.zero, new global::UnityEngine.Vector2
			{
				x = 0.25f,
				y = 0.5f
			}, 0f);
		}

		public void ChangeAdditionalCollisionBox(float x, float z)
		{
			AdditionalCollisionBox = new MysekaiCollisionBox2D(global::UnityEngine.Vector2.zero, new global::UnityEngine.Vector2
			{
				x = x,
				y = z
			}, 0f);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void OnAnimationFinished()
		{
			isAnimation = false;
		}

		public float GetCurrentAnimationDuration()
		{
			return avatar.AnimationLength;
		}

		private async global::Cysharp.Threading.Tasks.UniTask ActivateAsync(global::System.Threading.CancellationToken ct)
		{
			GestureCollider = gestureHandler.GetComponent<global::UnityEngine.Collider>();
			if (AvatarInfo.IsMine)
			{
				navMeshAgent = gameObject.AddComponent<global::UnityEngine.AI.NavMeshAgent>();
				if (navMeshAgent == null)
				{
					navMeshAgent = gameObject.GetComponent<global::UnityEngine.AI.NavMeshAgent>();
				}
			}
			await CreatePlayerAvatarAsync(AvatarInfo.AvatarData.Value, ct);
		}

		private void GetSpine()
		{
			Spine = avatarRoot.transform.FindDeep("Spine");
		}

		private void GetArm()
		{
			RightArm = avatarRoot.transform.FindDeep("Penlight_R");
			LeftArm = avatarRoot.transform.FindDeep("Penlight_L");
		}

		private void GetFoot()
		{
			RightFoot = avatarRoot.transform.FindDeep("Foot_R");
			LeftFoot = avatarRoot.transform.FindDeep("Foot_L");
			Step = avatarRoot.transform.FindDeep("Root");
		}

		private void GetHead()
		{
			Head = avatarRoot.transform.FindDeep("Head");
		}

		private void GetHip()
		{
			_avatarHip = avatarRoot.transform.FindDeep("Hips");
		}

		public void OnEnterCollision(ICollisionObject mysekaiCollisionObject)
		{
			onEnterCollision?.Invoke(mysekaiCollisionObject);
		}

		public void OnExitCollision(ICollisionObject mysekaiCollisionObject)
		{
			onExitCollision?.Invoke(mysekaiCollisionObject);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreatePlayerAvatarAsync(global::Sekai.Avatar.AvatarData data, global::System.Threading.CancellationToken ct)
		{
			Avatar = await global::Sekai.Utility.AvatarUtility.CreateMysekaiPlayerAvatarAsync(data, avatarRoot, global::UnityEngine.LayerMask.NameToLayer("Lobby"), AvatarInfo.UserId, ct);
			if (!ct.IsCancellationRequested)
			{
				avatar.SetAnimatorCullingMode(global::UnityEngine.AnimatorCullingMode.AlwaysAnimate);
				avatar.SetPlayableUpdateMode(global::CP.PlayableUpdateMode.Auto);
				if (!AvatarInfo.IsMine)
				{
					cameraRoot.enabled = false;
				}
				PlayerAvatar playerAvatar = avatar;
				cameraRoot.HeightRoot = playerAvatar.HeadRoot;
				ChangeMotion(AvatarInfo.AvatarMotion.Value, 0.25f, global::CP.PlayableAnimatorLoopType.FollowAnimationClip);
				UpdateAnimationSpeed(AvatarInfo.AnimationSpeed.Value);
				SetAvatarAlpha(AvatarInfo.Alpha.Value);
				MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = AvatarInfo;
				GestureCollider.enabled = !mysekaiAudienceAvatarInfo.IsMine;
				PlayerAvatar playerAvatar2 = avatar;
				global::System.Delegate obj = global::System.Delegate.Combine(playerAvatar2.MotionCallback, new global::System.Action(OnAnimationFinished));
				if (obj is not null && !(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				playerAvatar2.MotionCallback = obj as global::System.Action;
			}
		}

		public void UpdateAnimationSpeed(float speed)
		{
			if (existAvater)
			{
				avatar.AnimationSpeed = speed;
			}
		}

		public void SetRightPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			if (existAvater)
			{
				avatar.ChangeRightPenlightColor(colorData);
			}
		}

		public void SetAvatarAlpha(float alpha)
		{
			if (existAvater)
			{
				avatar.SetAvatarAlpha(alpha);
			}
		}

		public void SetLeftPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			if (existAvater)
			{
				avatar.ChangeLeftPenlightColor(colorData);
			}
		}

		public void SetNavMeshAgentActive(bool isActive)
		{
			if (!(this.navMeshAgent == null))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent;
				float acceleration;
				if (isActive)
				{
					SetNavMeshAgentSpeed(MoveSpeedWeight);
					this.navMeshAgent.angularSpeed = 256f;
					navMeshAgent = this.navMeshAgent;
					acceleration = 12f;
				}
				else
				{
					this.navMeshAgent.speed = 0f;
					this.navMeshAgent.angularSpeed = 0f;
					navMeshAgent = this.navMeshAgent;
					acceleration = 0f;
				}
				navMeshAgent.acceleration = acceleration;
				this.navMeshAgent.radius = 0.15f;
				this.navMeshAgent.updateRotation = false;
				SetNavMeshObstacleAvoidance();
			}
		}

		public void SetNavMeshAgentSpeed(float speedWeight)
		{
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = this.navMeshAgent;
			MoveSpeedWeight = speedWeight;
			navMeshAgent.speed = DefaultMoveSpeed * speedWeight;
		}

		public void SetEnableObstacleAvoidance(bool enable)
		{
			_enableObstacleAvoidance = enable;
			SetNavMeshObstacleAvoidance();
		}

		private void SetNavMeshObstacleAvoidance()
		{
			if (!(navMeshAgent == null))
			{
				navMeshAgent.obstacleAvoidanceType = (global::UnityEngine.AI.ObstacleAvoidanceType)((_enableObstacleAvoidance ? 1u : 0u) << 2);
			}
		}

		private global::UnityEngine.AI.ObstacleAvoidanceType GetNavMeshObstacleAvoidance()
		{
			return (global::UnityEngine.AI.ObstacleAvoidanceType)((_enableObstacleAvoidance ? 1u : 0u) << 2);
		}

		public void PlayAnimation(string animationName, float fadeTime = 0.25f, float animationSpeed = 1f)
		{
			PlayerAvatar playerAvatar = avatar;
			isAnimation = true;
			playerAvatar.AnimationSpeed = animationSpeed;
			avatar.ChangeMotion(animationName, fadeTime);
		}

		public void PlayAnimation(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0.25f, float animationSpeed = 1f)
		{
			PlayerAvatar playerAvatar = avatar;
			isAnimation = true;
			playerAvatar.AnimationSpeed = animationSpeed;
			avatar.ChangeMotion(motion, fadeTime);
		}

		public float GetAnimationTime(string animationName)
		{
			return avatar.GetAnimationTime(animationName);
		}

		public string GetCurrentAnimationName()
		{
			return avatar.CurrentAnimationName;
		}

		public void ChangeMotion(global::Sekai.MasterAvatarMotion motion)
		{
			ChangeMotion(motion, 0.25f, global::CP.PlayableAnimatorLoopType.FollowAnimationClip);
		}

		public void ChangeMotion(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0.25f, global::CP.PlayableAnimatorLoopType loopType = global::CP.PlayableAnimatorLoopType.FollowAnimationClip)
		{
			if (motion != null && existAvater)
			{
				avatar.ChangeMotion(motion, (motion != global::Sekai.Avatar.AvatarConfig.ClapMotion) ? fadeTime : 0f, loopType);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateAvatar(global::Sekai.Avatar.AvatarData data)
		{
			if (existAvater)
			{
				await avatar.UpdateAvatarAsync(data);
				OnUpdateAvatar?.Invoke(avatar);
				PlayerAvatar playerAvatar = avatar;
				cameraRoot.HeightRoot = playerAvatar.HeadRoot;
			}
		}

		public void Dispose()
		{
			if (avatar != null)
			{
				avatar.Dispose();
			}
			UnloadStepItemAssetBundle();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void UpdateDitherValue(float value)
		{
			avatar.UpdateDitherValue(value);
		}

		public float GetDitherValue()
		{
			return avatar.GetDitherValue();
		}

		public void ForceSetPosition(global::UnityEngine.Vector3 position)
		{
			if (existAvater)
			{
				if (navMeshAgent.updatePosition)
				{
					bool flag = navMeshAgent.Warp(position);
				}
				else
				{
					Transform.position = position;
				}
				SendTransformForce();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask DeleteEmoticon()
		{
			_emoticonViews.ForEach((IAvatarEmoticonView emoticon) =>
			{
				emoticon.DisposeAsync(this.GetCancellationTokenOnDestroy()).Forget();
			});
		}

		public void ShowEmoticon(AvatarEmoticonSpriteView emoticonSpriteView, global::UnityEngine.Camera camera = null, bool isPlaySE = true)
		{
			emoticonSpriteView.Setup(_headTopObject.gameObject, camera, isPlaySE);
			_emoticonViews.Add(emoticonSpriteView);
		}

		private bool IsPlayArrivalSe()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId != 1)
				{
					return true;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq != 1)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowWarpEffect(bool showsAvatar)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Edit)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(MysekaiConstants.WARP_DELAY_TIME), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
				if (IsPlayArrivalSe())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_arrival");
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.JoinOtherMysekai, transform.position);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
				if (NavMeshAgent != null)
				{
					NavMeshAgent.enabled = showsAvatar;
				}
				avatar.SetVisible(showsAvatar);
			}
		}

		public void SetVisible(bool isVisible)
		{
			avatar.SetVisible(isVisible);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
			avatar.SetVisible(isVisible: true);
		}

		public void SendTransformForce()
		{
			_transformView.Warp();
			_transformView.ForceSend();
		}

		public void UpdateAvatarItem(string handDirection, AvatarItem item, string assetBundleName, string fileName)
		{
			if (handDirection == "Left")
			{
				if (_leftArmObj != null)
				{
					UnityEngine.Object.Destroy(_leftArmObj);
				}
				_leftArmObj = null;
				if (item != AvatarItem.None)
				{
					_leftArmObj = global::Sekai.Utility.AvatarUtility.CreateMysekaiAvatarItem(assetBundleName, fileName, LeftArm);
				}
			}
			else if (handDirection == "Right")
			{
				if (_rightArmObj != null)
				{
					UnityEngine.Object.Destroy(_rightArmObj);
				}
				_rightArmObj = null;
				if (item != AvatarItem.None)
				{
					_rightArmObj = global::Sekai.Utility.AvatarUtility.CreateMysekaiAvatarItem(assetBundleName, fileName, RightArm);
				}
			}
		}

		public void UpdateStepItemObject(string assetBundleName, string fileName)
		{
			ClearStepItemObject();
			_stepObjLoadedAssetBundleNames.Add(assetBundleName);
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(assetBundleName, fileName + ".prefab");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("モデルのロードエラー AssetBundle" + assetBundleName + " FileName" + fileName);
				return;
			}
			_stepObj = global::CP.GameObjectUtility.Instantiate(gameObject, Step);
			_stepObj.transform.localPosition = global::UnityEngine.Vector3.zero;
			_stepObj.transform.localRotation = global::UnityEngine.Quaternion.identity;
		}

		public void ClearStepItemObject()
		{
			if (_stepObj != null)
			{
				UnityEngine.Object.Destroy(_stepObj);
				_stepObj = null;
			}
		}

		private void UnloadStepItemAssetBundle()
		{
			if (!_stepObjLoadedAssetBundleNames.Any())
			{
				return;
			}
			foreach (string stepObjLoadedAssetBundleName in _stepObjLoadedAssetBundleNames)
			{
				global::Sekai.AssetBundleUtility.UnloadAssetBundle(stepObjLoadedAssetBundleName);
			}
			global::System.Collections.Generic.List<string> stepObjLoadedAssetBundleNames = _stepObjLoadedAssetBundleNames;
			int count = stepObjLoadedAssetBundleNames.Count;
			stepObjLoadedAssetBundleNames.Clear();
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

		public void ClearAvatarItem()
		{
			UpdateAvatarItem("Left", AvatarItem.None, "", "");
			UpdateAvatarItem("Right", AvatarItem.None, "", "");
		}

		public async global::Cysharp.Threading.Tasks.UniTask DisplaySiteWarpEffectIfRequired(bool showsAvatar)
		{
			if (!AvatarInfo.IsMine)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_arrival");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.JoinOtherMysekai, transform.position);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.20000000298023224), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
				if (NavMeshAgent != null)
				{
					NavMeshAgent.enabled = showsAvatar;
				}
				avatar.SetVisible(showsAvatar);
			}
		}

		public void SetAvatarVisibilityIfInSamePlace()
		{
			MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = AvatarInfo;
			bool isMine = mysekaiAudienceAvatarInfo.IsMine;
			avatar.SetVisible(isMine || mysekaiAudienceAvatarInfo.Place.Value == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value);
		}
	}
}
