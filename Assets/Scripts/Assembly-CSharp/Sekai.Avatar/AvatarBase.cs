using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.Avatar
{
	public abstract class AvatarBase : global::UnityEngine.MonoBehaviour
	{
		protected global::UnityEngine.SkinnedMeshRenderer modelRenderer;

		protected float animationOffset;

		protected global::CP.PlayableAnimator playableAnimator;

		protected AvatarMotionLoader motionLoader;

		protected global::System.Threading.CancellationTokenSource gestureCancellationTokenSource;

		protected global::UnityEngine.Transform parent;

		protected global::UnityEngine.Transform cameraRotationPivot;

		protected global::UnityEngine.Texture2D ditherTexture;

		protected global::System.Collections.Generic.Dictionary<string, global::Sekai.Avatar.AvatarMotionData> motionDict = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Avatar.AvatarMotionData>();

		protected global::System.Collections.Generic.Dictionary<string, string> loopMotionNameDict = new global::System.Collections.Generic.Dictionary<string, string>();

		protected bool visible;

		protected float alpha = 1f;

		protected global::UnityEngine.Transform[] transformArray;

		public global::UnityEngine.Animator Animator { get; protected set; }

		public global::UnityEngine.Transform LeftPenlightRoot { get; protected set; }

		public global::UnityEngine.Transform RightPenlightRoot { get; protected set; }

		public global::Sekai.Core.VirtualLive.Penlight LeftPenlight { get; protected set; }

		public global::Sekai.Core.VirtualLive.Penlight RightPenlight { get; protected set; }

		public global::UnityEngine.Transform AccessoryRoot { get; private set; }

		public AvatarControlMode ControlMode { get; protected set; }

		public bool AdjustRhythm { get; protected set; }

		public bool Visible => visible;

		public string CurrentAnimationName => playableAnimator?.GetCurrentAnimationName(0);

		public global::System.Action MotionCallback { get; set; }

		public float AnimationSpeed
		{
			get
			{
				if (playableAnimator != null)
				{
					return playableAnimator.GetSpeed(0);
				}
				return 1f;
			}
			set
			{
				playableAnimator?.SetSpeed(0, value);
			}
		}

		public float AnimationLength
		{
			get
			{
				if (playableAnimator != null)
				{
					return playableAnimator.GetCurrentAnimationClip(0).length;
				}
				return 0f;
			}
		}

		public virtual void Setup(global::UnityEngine.Transform parent)
		{
			this.parent = parent;
			if (IsDisposed())
			{
				ditherTexture = global::UnityEngine.Resources.Load<global::UnityEngine.Texture2D>("Core/VirtualLive/Avatar/BayerMatrix");
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = modelRenderer;
				if (skinnedMeshRenderer is not null)
				{
					skinnedMeshRenderer.sharedMaterial.SetTexture(global::Sekai.ShaderPropertyID.DITHER_TEX_ID, ditherTexture);
				}
				animationOffset = UnityEngine.Random.Range(-1f, 1f);
				modelRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				transformArray = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>();
				AccessoryRoot = transformArray.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face");
			}
		}

		protected void SetupPenlight()
		{
			if (LeftPenlightRoot == null || RightPenlightRoot == null)
			{
				global::UnityEngine.Transform[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>();
				LeftPenlightRoot = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_L");
				RightPenlightRoot = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_R");
			}
			global::UnityEngine.GameObject original = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Core/VirtualLive/Prefab/Penlight");
			RightPenlight = UnityEngine.Object.Instantiate(original, RightPenlightRoot).GetComponent<global::Sekai.Core.VirtualLive.Penlight>();
			LeftPenlight = UnityEngine.Object.Instantiate(original, LeftPenlightRoot).GetComponent<global::Sekai.Core.VirtualLive.Penlight>();
		}

		protected void SetLeftPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			modelRenderer.sharedMaterial.SetInt(global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_ACTIVE_ID, (colorData.IsOff ? 1 : 0) ^ 1);
			global::UnityEngine.Material sharedMaterial = modelRenderer.sharedMaterial;
			int lEFT_PENLIGHT_COLOR_ID = global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_COLOR_ID;
			global::Sekai.Core.VirtualLive.PenlightColorData colorData2 = colorData;
			float a;
			float b;
			float g;
			float r;
			if (!colorData2.ExistMasterPenlightColor)
			{
				a = colorData2.SubGameCharacterPenlightColor.PenlightColor.a;
				b = colorData2.SubGameCharacterPenlightColor.PenlightColor.b;
				g = colorData2.SubGameCharacterPenlightColor.PenlightColor.g;
				r = colorData2.SubGameCharacterPenlightColor.PenlightColor.r;
			}
			else
			{
				a = colorData2.MasterPenlightColor.Color.a;
				b = colorData2.MasterPenlightColor.Color.b;
				g = colorData2.MasterPenlightColor.Color.g;
				r = colorData2.MasterPenlightColor.Color.r;
			}
			sharedMaterial.SetColor(lEFT_PENLIGHT_COLOR_ID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			LeftPenlight?.ChangeColor(colorData2);
		}

		protected void SetRightPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			modelRenderer.sharedMaterial.SetInt(global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_ACTIVE_ID, (colorData.IsOff ? 1 : 0) ^ 1);
			global::UnityEngine.Material sharedMaterial = modelRenderer.sharedMaterial;
			int rIGHT_PENLIGHT_COLOR_ID = global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_COLOR_ID;
			global::Sekai.Core.VirtualLive.PenlightColorData colorData2 = colorData;
			float a;
			float b;
			float g;
			float r;
			if (!colorData2.ExistMasterPenlightColor)
			{
				a = colorData2.SubGameCharacterPenlightColor.PenlightColor.a;
				b = colorData2.SubGameCharacterPenlightColor.PenlightColor.b;
				g = colorData2.SubGameCharacterPenlightColor.PenlightColor.g;
				r = colorData2.SubGameCharacterPenlightColor.PenlightColor.r;
			}
			else
			{
				a = colorData2.MasterPenlightColor.Color.a;
				b = colorData2.MasterPenlightColor.Color.b;
				g = colorData2.MasterPenlightColor.Color.g;
				r = colorData2.MasterPenlightColor.Color.r;
			}
			sharedMaterial.SetColor(rIGHT_PENLIGHT_COLOR_ID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			RightPenlight?.ChangeColor(colorData2);
		}

		protected bool IsDisposed()
		{
			bool flag = parent == null;
			if (flag)
			{
				if (!(this != null))
				{
					return !flag;
				}
				if (!(gameObject != null))
				{
					return !flag;
				}
				UnityEngine.Object.Destroy(gameObject);
			}
			return !flag;
		}

		public void SetPlayableUpdateMode(global::CP.PlayableUpdateMode updateMode)
		{
			playableAnimator.SetUpdateMode(updateMode);
		}

		public void SetAvatarAlpha(float alpha)
		{
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = modelRenderer;
			this.alpha = alpha;
			skinnedMeshRenderer.sharedMaterial.SetFloat(global::Sekai.ShaderPropertyID.ALPHA_ID, alpha);
		}

		public void SetVisible(bool isVisible)
		{
			if (visible != isVisible)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = modelRenderer;
				visible = isVisible;
				skinnedMeshRenderer.enabled = isVisible;
			}
		}

		public void SetControlMode(AvatarControlMode controlMode)
		{
			ControlMode = controlMode;
		}

		public void SetAnimatorCullingMode(global::UnityEngine.AnimatorCullingMode cullingMode)
		{
			Animator.cullingMode = cullingMode;
		}

		protected virtual void SetupAnimation()
		{
		}

		public abstract void PlayIdle(float fadeTime = 0.1f);

		public bool ChangeMotion(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0.25f, global::CP.PlayableAnimatorLoopType loopType = global::CP.PlayableAnimatorLoopType.FollowAnimationClip)
		{
			AvatarMotionData avatarMotionData = default;
			return ChangeMotion(new AvatarMotionData(motion), fadeTime, loopType);
		}

		public bool ChangeMotion(AvatarMotionData motion, float fadeTime = 0.25f, global::CP.PlayableAnimatorLoopType loopType = global::CP.PlayableAnimatorLoopType.FollowAnimationClip, int layerIndex = 0)
		{
			motionDict[motion.assetbundleName] = motion;
			return ChangeMotion(motion.assetbundleName, fadeTime, loopType, layerIndex);
		}

		public bool ChangeMotion(string motionName, float fadeTime = 0.25f, global::CP.PlayableAnimatorLoopType loopType = global::CP.PlayableAnimatorLoopType.FollowAnimationClip, int layerIndex = 0)
		{
			if (!(playableAnimator == null))
			{
				if (!playableAnimator.ExistsAnimation(motionName))
				{
					global::UnityEngine.AnimationClip animationClip = motionLoader.LoadMotion(motionName);
					if (animationClip == null)
					{
						return false;
					}
					playableAnimator.RegisterAnimationClip(layerIndex, animationClip, motionName);
				}
				bool flag = SetupLoopMotion(motionName, layerIndex);
				playableAnimator.SetSpeed(layerIndex, 1f);
				global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(layerIndex, motionName, fadeTime, loopType);
				return true;
			}
			return false;
		}

		public float GetAnimationTime(string motionName)
		{
			if (playableAnimator.ExistsAnimation(motionName))
			{
				return playableAnimator.GetAnimationTime(motionName);
			}
			global::UnityEngine.AnimationClip animationClip = motionLoader.LoadMotion(motionName);
			if (animationClip != null)
			{
				return animationClip.length;
			}
			return 0f;
		}

		protected bool SetupLoopMotion(string baseMotionName, int layerIndex)
		{
			string text = baseMotionName + "_loop";
			if (!playableAnimator.ExistsAnimation(text))
			{
				global::UnityEngine.AnimationClip animationClip = motionLoader.LoadMotion(text);
				if (animationClip == null)
				{
					return false;
				}
				playableAnimator.RegisterAnimationClip(layerIndex, animationClip, text);
				loopMotionNameDict[baseMotionName] = text;
				return true;
			}
			loopMotionNameDict[baseMotionName] = text;
			return true;
		}

		public void GestureMotion(AvatarMotionData motion, float progress, float speed)
		{
			string currentAnimationName = playableAnimator.GetCurrentAnimationName(0);
			float time;
			if (currentAnimationName != motion.assetbundleName)
			{
				bool flag = ChangeMotion(motion, 0f, global::CP.PlayableAnimatorLoopType.FollowAnimationClip, 1);
				time = progress;
			}
			else
			{
				float animationNormalizeTime = playableAnimator.GetAnimationNormalizeTime(1);
				time = animationNormalizeTime + (progress - animationNormalizeTime) * 0.1f;
			}
			playableAnimator.SetSpeed(1, speed);
			playableAnimator.SetAnimationNormalizeTime(1, time);
			if (currentAnimationName != AvatarConfig.RunMotion.assetbundleName)
			{
				PlayIdle();
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = gestureCancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				gestureCancellationTokenSource.Dispose();
			}
			gestureCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			GestureWeightTask(gestureCancellationTokenSource.Token).Forget();
		}

		protected void OnFinishMotion(string motionName, int loopCount)
		{
			if (!this.playableAnimator.GetCurrentAnimationClip(0).isLooping)
			{
				bool flag = loopMotionNameDict.TryGetValue(motionName, out var value);
				global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
				if (flag)
				{
					playableAnimator.ChangeAnimation(0, value, 0f).Update();
				}
				else if (playableAnimator.GetAnimationNormalizeTime(0) >= 1f)
				{
					global::CP.SystemUtility.SafeCallback(MotionCallback);
					PlayIdle();
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask GestureWeightTask(global::System.Threading.CancellationToken token)
		{
			playableAnimator.SetLayerWeight(1, 1f);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => playableAnimator.GetAnimationNormalizeTime(1) < 1f, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			float fadeStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			while (true)
			{
				if (token.IsCancellationRequested)
				{
					return;
				}
				float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
				float num = fadeStartTime;
				if (realtimeSinceStartup - num > 0.2f)
				{
					break;
				}
				playableAnimator.SetLayerWeight(1, (realtimeSinceStartup - num) / -0.2f + 1f);
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			playableAnimator.SetLayerWeight(1, 0f);
		}

		private void OnDestroy()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = gestureCancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				gestureCancellationTokenSource.Dispose();
			}
		}
	}
}
