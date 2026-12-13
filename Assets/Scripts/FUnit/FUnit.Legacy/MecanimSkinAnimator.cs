using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public class MecanimSkinAnimator : ISkinAnimator
	{
		internal class MecanimAnimationSyncSource : global::FUnit.IAnimationSyncSource
		{
			private readonly global::UnityEngine.Animator animator;

			private global::UnityEngine.AnimationClip animationClip;

			private float playbackTime;

			private int animationHash;

			public global::UnityEngine.Animator MecanimAnimator => animator;

			public string Name
			{
				get
				{
					if (animationClip != null)
					{
						return animationClip.name;
					}
					return "";
				}
			}

			public bool Enabled => animationClip != null;

			public int Layer => 0;

			public float Time
			{
				get
				{
					return playbackTime;
				}
				set
				{
					if (!(this.animator == null) && !(animationClip == null))
					{
						global::UnityEngine.Animator animator = this.animator;
						playbackTime = value;
						animator.PlayInFixedTime(animationHash, 0, value);
					}
				}
			}

			public float NormalizedTime
			{
				get
				{
					if (!(this.animationClip != null))
					{
						return 0f;
					}
					global::UnityEngine.AnimationClip animationClip = this.animationClip;
					return playbackTime / animationClip.length;
				}
				set
				{
					if (!(this.animator == null) && !(animationClip == null))
					{
						float length = animationClip.length;
						global::UnityEngine.Animator animator = this.animator;
						playbackTime = length * value;
						animator.Play(animationHash, 0, value);
					}
				}
			}

			public float Length
			{
				get
				{
					if (animationClip != null)
					{
						return animationClip.length;
					}
					return 0f;
				}
			}

			public float Speed
			{
				get
				{
					return animator.speed;
				}
				set
				{
					animator.speed = value;
				}
			}

			public global::UnityEngine.WrapMode WrapMode
			{
				get
				{
					return global::UnityEngine.WrapMode.Loop;
				}
				set
				{
				}
			}

			public global::FUnit.IAnimationSyncSource SyncSource
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public MecanimAnimationSyncSource(global::UnityEngine.Animator sourceAnimator)
			{
				animator = sourceAnimator;
			}

			public void Play(global::UnityEngine.AnimationClip clipToPlay)
			{
				if (!(this.animator == null) && !(animationClip == clipToPlay))
				{
					animationClip = clipToPlay;
					playbackTime = 0f;
					int stateNameHash = global::UnityEngine.Animator.StringToHash(clipToPlay.name);
					global::UnityEngine.Animator animator = this.animator;
					animationHash = stateNameHash;
					animator.Play(stateNameHash, 0, 0f);
					this.animator.speed = 1f;
				}
			}

			public void Stop()
			{
				if (animator != null)
				{
					animator.speed = 0f;
				}
				animationClip = null;
				playbackTime = 0f;
				animationHash = 0;
			}

			public void SetController(global::UnityEngine.RuntimeAnimatorController newAnimatorController)
			{
				if (!(animator == null) && !(newAnimatorController == animator.runtimeAnimatorController))
				{
					animationClip = null;
					animator.runtimeAnimatorController = newAnimatorController;
					Stop();
					playbackTime = 0f;
					animationHash = 0;
				}
			}

			public void Update(float deltaTime)
			{
				if (!(animationClip == null))
				{
					global::UnityEngine.Animator animator = this.animator;
					playbackTime += animator.speed * deltaTime;
				}
			}
		}

		private const int DefaultAnimationLayer = 0;

		private MecanimAnimationSyncSource syncSource;

		private string[] animationNames;

		private CharaAnimationSet animationSet;

		public int LayerCount => syncSource.MecanimAnimator.layerCount;

		public global::FUnit.IAnimationSyncSource GetSyncSource(int layer)
		{
			return syncSource;
		}

		public static MecanimSkinAnimator Create(global::UnityEngine.GameObject sourceObject)
		{
			if (!(sourceObject == null))
			{
				global::UnityEngine.Animator component = sourceObject.GetComponent<global::UnityEngine.Animator>();
				if (component == null)
				{
					return null;
				}
				return new MecanimSkinAnimator(component);
			}
			return null;
		}

		public global::System.Collections.Generic.IList<string> GetAnimationNames()
		{
			return animationNames;
		}

		public bool Play(int layer, string animationName, global::UnityEngine.WrapMode wrapMode, float crossFadeTime)
		{
			int num = global::System.Array.IndexOf(animationNames, animationName);
			if ((uint)num >> 31 << 31 == 0)
			{
				CharaAnimationAsset charaAnimationAsset = animationSet.animations[num];
				syncSource.Play(charaAnimationAsset.skinAnimation);
			}
			return (uint)num >> 31 == 0;
		}

		public void Stop(int layer)
		{
			syncSource.Stop();
		}

		public void Update(float deltaTime)
		{
			syncSource.Update(deltaTime);
		}

		public void AddAnimationSet(CharaAnimationSet set)
		{
			if (!(set == null))
			{
				syncSource.SetController(set.animatorController);
				animationSet = set;
				animationNames = CacheAnimationNamesFromClips(animationSet, syncSource);
			}
			static string[] CacheAnimationNamesFromClips(CharaAnimationSet animationSet, MecanimAnimationSyncSource syncSource)
			{
				if (animationSet == null)
				{
					return global::System.Array.Empty<string>();
				}
				global::UnityEngine.AnimationClip[] animationClips = syncSource.MecanimAnimator.runtimeAnimatorController.animationClips;
				int num = animationClips.Length;
				string[] array = new string[num];
				if (num < 1)
				{
					return array;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = animationClips[(nint)num2].name;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
		}

		public void RemoveAnimationSet(CharaAnimationSet set)
		{
			if (!(set != animationSet))
			{
				syncSource.SetController(null);
				animationSet = null;
				animationNames = CacheAnimationNamesFromClips(animationSet, syncSource);
			}
			static string[] CacheAnimationNamesFromClips(CharaAnimationSet animationSet, MecanimAnimationSyncSource syncSource)
			{
				if (animationSet == null)
				{
					return global::System.Array.Empty<string>();
				}
				global::UnityEngine.AnimationClip[] animationClips = syncSource.MecanimAnimator.runtimeAnimatorController.animationClips;
				int num = animationClips.Length;
				string[] array = new string[num];
				if (num < 1)
				{
					return array;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = animationClips[(nint)num2].name;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
		}

		public void RemoveAllAnimations()
		{
			syncSource.SetController(null);
			animationSet = null;
			animationNames = CacheAnimationNamesFromClips(animationSet, syncSource);
			static string[] CacheAnimationNamesFromClips(CharaAnimationSet animationSet, MecanimAnimationSyncSource syncSource)
			{
				if (animationSet == null)
				{
					return global::System.Array.Empty<string>();
				}
				global::UnityEngine.AnimationClip[] animationClips = syncSource.MecanimAnimator.runtimeAnimatorController.animationClips;
				int num = animationClips.Length;
				string[] array = new string[num];
				if (num < 1)
				{
					return array;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = animationClips[(nint)num2].name;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
		}

		public void Destroy()
		{
			syncSource = null;
		}

		private MecanimSkinAnimator(global::UnityEngine.Animator sourceAnimator)
		{
			syncSource = new MecanimAnimationSyncSource(sourceAnimator);
			animationNames = CacheAnimationNamesFromClips(animationSet, syncSource);
			static string[] CacheAnimationNamesFromClips(CharaAnimationSet animationSet, MecanimAnimationSyncSource syncSource)
			{
				if (animationSet == null)
				{
					return global::System.Array.Empty<string>();
				}
				global::UnityEngine.AnimationClip[] animationClips = syncSource.MecanimAnimator.runtimeAnimatorController.animationClips;
				int num = animationClips.Length;
				string[] array = new string[num];
				if (num < 1)
				{
					return array;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = animationClips[(nint)num2].name;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
		}

		private void CacheAnimationNames()
		{
			animationNames = CacheAnimationNamesFromClips(animationSet, syncSource);
			static string[] CacheAnimationNamesFromClips(CharaAnimationSet animationSet, MecanimAnimationSyncSource syncSource)
			{
				if (animationSet == null)
				{
					return global::System.Array.Empty<string>();
				}
				global::UnityEngine.AnimationClip[] animationClips = syncSource.MecanimAnimator.runtimeAnimatorController.animationClips;
				int num = animationClips.Length;
				string[] array = new string[num];
				if (num < 1)
				{
					return array;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					array[(nint)num2] = animationClips[(nint)num2].name;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
		}
	}
}
